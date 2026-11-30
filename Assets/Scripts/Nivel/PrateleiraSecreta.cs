using ColetorDeCristais.Cristais;
using UnityEngine;

namespace ColetorDeCristais.Nivel
{
    /// <summary>
    /// Peça do mercado com o segredo (prateleira, geladeira, freezer, bancada...): uma investida contra ela derruba um
    /// produto sorteado, uma vez só (<see cref="EstadoDaPrateleira"/>). A batida chega pelo
    /// <see cref="ImpactoDaInvestida"/> do jogador, então o colisor precisa ficar neste mesmo objeto.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O produto sai da lista da peça ou, se ela estiver vazia, da lista do <see cref="DefinicaoNivel"/> do
    /// <see cref="ControladorDoNivel"/> no pai. O afastamento e a altura vêm sempre do nível.</item>
    /// <item>Ele sai do alto da face batida (<c>alturaDaPeca</c>, porque a colisão pode ser mais alta) e cai em arco (<see cref="QuedaDoItem"/>) na frente dela, para um lado
    /// sorteado; só pode ser coletado depois de chegar ao chão.</item>
    /// <item>Só cai num lugar onde dá para pegá-lo: fora dos vãos, sem obstáculo em volta e com linha reta livre até o
    /// personagem. Os carrinhos (que andam), o jogador e os triggers não contam como obstáculo. Se nenhum lugar servir,
    /// não cai nada e a peça continua disponível.</item>
    /// <item>Com <see cref="BoxCollider"/>, o giro da peça em Y entra na conta; com outro colisor, vale a caixa
    /// alinhada aos eixos que o envolve.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(Collider))]
    public class PrateleiraSecreta : MonoBehaviour
    {
        // Espaço livre em volta do produto no chão: metade da maior dimensão dos modelos (0,8 m).
        private const float RaioLivre = 0.4f;

        private static readonly RaycastHit[] _batidasDoRaio = new RaycastHit[16];
        private static readonly Collider[] _colisoresEmVolta = new Collider[16];

        [Tooltip("Produtos que podem cair desta peça; um deles é sorteado. Vazia: usa a lista do nível.")]
        [SerializeField] private GameObject[] produtos = new GameObject[0];

        [Tooltip("Altura da peça, de onde o produto sai (m). Zero: o topo da colisão, que pode ser mais alta que a peça.")]
        [SerializeField] private float alturaDaPeca;

        private readonly EstadoDaPrateleira _estado = new EstadoDaPrateleira();
        private ControladorDoNivel _nivel;
        private Collider _colisor;
        private bool _avisouSemProduto;

        /// <summary>Indica se a peça já derrubou o produto dela.</summary>
        public bool Derrubou => _estado.Derrubou;

        private void Awake()
        {
            _nivel = GetComponentInParent<ControladorDoNivel>();
            _colisor = GetComponent<Collider>();
        }

        /// <summary>Registra uma batida do personagem. Público para o <see cref="ImpactoDaInvestida"/> e testes pela CLI.</summary>
        /// <param name="personagem">Posição do personagem no mundo.</param>
        /// <param name="emInvestida">Se a batida foi durante uma investida.</param>
        /// <returns>O produto que caiu, ou nulo.</returns>
        public GameObject ReceberBatida(Vector3 personagem, bool emInvestida)
        {
            if (_nivel == null || _nivel.Definicao == null || !_estado.PodeDerrubar(emInvestida))
            {
                return null;
            }

            var definicao = _nivel.Definicao;
            var opcoes = EstadoDaPrateleira.ListaDeProdutos(produtos, definicao.Produtos);
            var indice = EstadoDaPrateleira.SortearProduto(opcoes.Count, _nivel.Sorteio);
            if (indice < 0 || opcoes[indice] == null)
            {
                // Uma batida pode se repetir a cada quadro da investida: avisa uma vez só.
                if (!_avisouSemProduto)
                {
                    _avisouSemProduto = true;
                    Debug.LogWarning($"{name}: a peça e o nível não têm o produto para derrubar.", this);
                }

                return null;
            }

            var baseDaPeca = BaseDaPeca(out var giro);
            var noChaoDoPersonagem = new Vector2(personagem.x, personagem.z);
            var lado = _nivel.Sorteio.Next(2) == 0 ? -1f : 1f;
            var achou = EstadoDaPrateleira.TentarEscolherLugar(
                baseDaPeca, giro, noChaoDoPersonagem, definicao.AfastamentoDoProduto,
                lado * definicao.DeslocamentoLateralDoProduto,
                candidato => LugarLivre(noChaoDoPersonagem, candidato, definicao), out var noChao);
            if (!achou || !_estado.TentarDerrubar(emInvestida))
            {
                return null;
            }

            var posicao = new Vector3(noChao.x, definicao.AlturaDoProduto, noChao.y);
            // Sai do alto da face batida, na frente do personagem, e cai em arco até o chão.
            var naFace = EstadoDaPrateleira.PosicaoDoProduto(baseDaPeca, giro, noChaoDoPersonagem, 0f, 0f);
            var limites = _colisor.bounds;
            var alturaDaSaida = EstadoDaPrateleira.AlturaDaSaida(limites.min.y, limites.max.y, alturaDaPeca);
            var inicio = new Vector3(naFace.x, alturaDaSaida, naFace.y);
            var produto = Instantiate(opcoes[indice], inicio, Quaternion.identity, _nivel.GrupoDeItens);
            QuedaDoItem.Derrubar(produto, inicio, posicao, definicao.DuracaoDaQuedaDoProduto, definicao.AlturaDoArcoDoProduto);
            return produto;
        }

        // A base da peça nos eixos dela e o giro em Y. Os limites (bounds) de uma caixa girada são maiores que a peça.
        private Retangulo BaseDaPeca(out float giro)
        {
            if (_colisor is BoxCollider caixa)
            {
                var centro = caixa.transform.TransformPoint(caixa.center);
                var escala = caixa.transform.lossyScale;
                giro = caixa.transform.eulerAngles.y;
                return new Retangulo(new Vector2(centro.x, centro.z),
                    new Vector2(Mathf.Abs(caixa.size.x * escala.x), Mathf.Abs(caixa.size.z * escala.z)));
            }

            giro = 0f;
            var limites = _colisor.bounds;
            return new Retangulo(new Vector2(limites.center.x, limites.center.z), new Vector2(limites.size.x, limites.size.z));
        }

        // Se o produto pode cair no lugar: fora dos vãos, com linha reta livre até o personagem e espaço em volta.
        private bool LugarLivre(Vector2 personagem, Vector2 lugar, DefinicaoNivel definicao)
        {
            foreach (var vao in definicao.Vaos)
            {
                if (vao.Valido && vao.Contem(lugar))
                {
                    return false;
                }
            }

            var origem = new Vector3(personagem.x, definicao.AlturaDoProduto, personagem.y);
            var destino = new Vector3(lugar.x, definicao.AlturaDoProduto, lugar.y);
            var caminho = destino - origem;
            var batidas = Physics.RaycastNonAlloc(origem, caminho.normalized, _batidasDoRaio, caminho.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < batidas; i++)
            {
                if (EhObstaculo(_batidasDoRaio[i].collider))
                {
                    return false;
                }
            }

            // A esfera fica na altura do produto e não alcança o chão.
            var raio = Mathf.Min(RaioLivre, Mathf.Max(0.01f, definicao.AlturaDoProduto * 0.9f));
            var emVolta = Physics.OverlapSphereNonAlloc(destino, raio, _colisoresEmVolta,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < emVolta; i++)
            {
                if (EhObstaculo(_colisoresEmVolta[i]))
                {
                    return false;
                }
            }

            // Com uma lista cheia, pode haver um obstáculo que não coube nela: o lugar não é usado.
            return batidas < _batidasDoRaio.Length && emVolta < _colisoresEmVolta.Length;
        }

        private bool EhObstaculo(Collider colisor)
        {
            var jogador = _nivel.ControleDoJogador;
            return (jogador == null || !colisor.transform.IsChildOf(jogador.transform))
                   && colisor.GetComponentInParent<CarrinhoVaiEVem>() == null;
        }
    }
}
