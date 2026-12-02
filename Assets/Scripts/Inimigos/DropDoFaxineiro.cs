using System.Collections.Generic;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Derruba os itens do faxineiro quando ele morre, seja pelo Bote, seja comido: as carnes e o drop aleatório da
    /// <see cref="DefinicaoFaxineiro"/>, sorteados por <see cref="ItensDoFaxineiro"/>.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Os itens saem do meio do faxineiro e caem em arco (<see cref="QuedaDoItem"/>) numa roda em volta de onde ele
    /// morreu, dentro do grupo de itens do nível. Só podem ser coletados no chão.</item>
    /// <item>Um lugar da roda dentro de um vão, atrás de uma parede ou sem espaço em volta não é usado: o item tenta a
    /// metade do raio e, por fim, cai no centro.</item>
    /// <item>Precisa de um <see cref="ControladorDoNivel"/> no pai, que dá o sorteio e o grupo de itens. Sem ele, não
    /// derruba nada.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(Faxineiro))]
    public class DropDoFaxineiro : MonoBehaviour
    {
        // Espaço livre em volta do item no chão, como o dos produtos das prateleiras.
        private const float RaioLivre = 0.4f;

        private static readonly RaycastHit[] _batidasDoRaio = new RaycastHit[16];
        private static readonly Collider[] _colisoresEmVolta = new Collider[16];

        private Faxineiro _faxineiro;
        private VidaDoInimigo _vida;
        private bool _avisouSemPrefab;

        private void Awake()
        {
            _faxineiro = GetComponent<Faxineiro>();
            _vida = GetComponent<VidaDoInimigo>();
            _vida.Morreu += AoMorrer;
        }

        private void OnDestroy()
        {
            if (_vida != null)
            {
                _vida.Morreu -= AoMorrer;
            }
        }

        private void AoMorrer() => Derrubar();

        /// <summary>
        /// Sorteia e derruba os itens agora (chamado na morte; público para testes pela CLI).
        /// </summary>
        /// <returns>Os itens criados (vazia sem definição ou sem nível no pai).</returns>
        public IReadOnlyList<GameObject> Derrubar()
        {
            var criados = new List<GameObject>();
            var definicao = _faxineiro != null ? _faxineiro.Definicao : null;
            var nivel = GetComponentInParent<ControladorDoNivel>();
            if (definicao == null || nivel == null)
            {
                return criados;
            }

            var sorteio = nivel.Sorteio;
            var itens = ItensDoFaxineiro.Sortear(definicao.Carnes, definicao.DropAleatorio, definicao.ChanceDeProduto,
                definicao.CristaisNoDrop, definicao.Produtos.Count, sorteio);
            var prefabs = new List<GameObject>();
            for (var i = 0; i < itens.Carnes; i++)
            {
                prefabs.Add(definicao.PrefabDaCarne);
            }

            if (itens.TemProduto)
            {
                prefabs.Add(definicao.Produtos[itens.Produto]);
            }

            for (var i = 0; i < itens.Cristais; i++)
            {
                prefabs.Add(definicao.PrefabDoCristal);
            }

            if (prefabs.Contains(null))
            {
                if (!_avisouSemPrefab)
                {
                    _avisouSemPrefab = true;
                    Debug.LogWarning($"{name}: falta um prefab de item em {definicao.name}; esse item não cai.", this);
                }

                prefabs.RemoveAll(prefab => prefab == null);
            }

            var posicao = transform.position;
            var centro = new Vector2(posicao.x, posicao.z);
            var altura = posicao.y + definicao.AlturaDosItens;
            var inicio = new Vector3(posicao.x, posicao.y + definicao.AlturaDosItens * 0.5f, posicao.z);
            var giro = (float)(sorteio.NextDouble() * 2.0 * Mathf.PI);
            for (var i = 0; i < prefabs.Count; i++)
            {
                var lugar = EscolherLugar(centro, i, prefabs.Count, giro, altura, definicao, nivel);
                var fim = new Vector3(lugar.x, altura, lugar.y);
                var item = Instantiate(prefabs[i], inicio, Quaternion.identity, nivel.GrupoDeItens);
                QuedaDoItem.Derrubar(item, inicio, fim, definicao.DuracaoDaQuedaDosItens, definicao.AlturaDoArcoDosItens);
                criados.Add(item);
            }

            return criados;
        }

        // O lugar da roda, se estiver livre; senão, na metade do raio; por fim, o centro.
        private Vector2 EscolherLugar(Vector2 centro, int indice, int total, float giro, float altura,
            DefinicaoFaxineiro definicao, ControladorDoNivel nivel)
        {
            foreach (var raio in new[] { definicao.RaioDosItens, definicao.RaioDosItens * 0.5f })
            {
                var lugar = ItensDoFaxineiro.Posicao(centro, indice, total, raio, giro);
                if (raio > 0f && LugarLivre(centro, lugar, altura, definicao, nivel))
                {
                    return lugar;
                }
            }

            return centro;
        }

        // Fora dos vãos, com linha reta livre a partir do centro e espaço em volta, como os produtos das prateleiras.
        private static bool LugarLivre(Vector2 centro, Vector2 lugar, float altura, DefinicaoFaxineiro definicao,
            ControladorDoNivel nivel)
        {
            if (nivel.Definicao != null)
            {
                foreach (var vao in nivel.Definicao.Vaos)
                {
                    if (vao.Valido && vao.Contem(lugar))
                    {
                        return false;
                    }
                }
            }

            var origem = new Vector3(centro.x, altura, centro.y);
            var destino = new Vector3(lugar.x, altura, lugar.y);
            var caminho = destino - origem;
            var batidas = Physics.RaycastNonAlloc(origem, caminho.normalized, _batidasDoRaio, caminho.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < batidas; i++)
            {
                if (EhObstaculo(_batidasDoRaio[i].collider, nivel))
                {
                    return false;
                }
            }

            // A esfera fica na altura do item e não alcança o chão.
            var raio = Mathf.Min(RaioLivre, Mathf.Max(0.01f, definicao.AlturaDosItens * 0.9f));
            var emVolta = Physics.OverlapSphereNonAlloc(destino, raio, _colisoresEmVolta,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < emVolta; i++)
            {
                if (EhObstaculo(_colisoresEmVolta[i], nivel))
                {
                    return false;
                }
            }

            // Com uma lista cheia, pode haver um obstáculo que não coube nela: o lugar não é usado.
            return batidas < _batidasDoRaio.Length && emVolta < _colisoresEmVolta.Length;
        }

        // O Carniça, os carrinhos e os inimigos se movem: não seguram um item.
        private static bool EhObstaculo(Collider colisor, ControladorDoNivel nivel)
        {
            var jogador = nivel.ControleDoJogador;
            return (jogador == null || !colisor.transform.IsChildOf(jogador.transform))
                   && colisor.GetComponentInParent<CarrinhoVaiEVem>() == null
                   && colisor.GetComponentInParent<VidaDoInimigo>() == null;
        }
    }
}
