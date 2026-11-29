using UnityEngine;

namespace ColetorDeCristais.Nivel
{
    /// <summary>
    /// Carrinho (ou outro obstáculo) que vai e volta entre a posição inicial e um ponto, e empurra o personagem.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A posição vem de <see cref="VaiEVem"/> pelo tempo acumulado, então não depende da taxa de quadros.
    /// A velocidade vem do <see cref="DefinicaoNivel"/> do <see cref="ControladorDoNivel"/> no pai.</item>
    /// <item>Para fora de uma onda (<see cref="ControladorDoNivel.EmJogo"/>).</item>
    /// <item>A cada quadro, calcula o <see cref="Empurrao"/> com a base do <c>BoxCollider</c> na posição nova e o raio
    /// (mais a pele) do <c>CharacterController</c> do jogador, move o jogador com <c>CharacterController.Move</c>
    /// (as paredes e prateleiras seguram o personagem) e só depois anda.</item>
    /// <item>Quando empurra (bateu de frente), também dá a batida no <see cref="ColetorDeCristais.Corpo.CorpoDoJogador"/>:
    /// dano, tranco na direção do movimento do carrinho e invulnerabilidade. Encostar de lado não faz nada.</item>
    /// <item>Se a investida ricocheteou neste carrinho, ele não dá a batida até ela acabar (mas continua empurrando). Se
    /// o carrinho alcançar primeiro o personagem que vinha contra ele, isso também conta como ricochete.</item>
    /// <item>Perto da <see cref="ColetorDeCristais.Corpo.BarreiraDoJogador"/>, o tempo dele passa mais devagar: ele fica
    /// lento sem pular de posição.</item>
    /// <item>A base é um retângulo alinhado aos eixos: o carrinho não gira.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(BoxCollider))]
    public class CarrinhoVaiEVem : MonoBehaviour
    {
        [Tooltip("Ponto da volta, em relação à posição inicial (em metros, no mundo).")]
        [SerializeField] private Vector3 pontoDeVolta = new Vector3(0f, 0f, 5f);

        [Tooltip("Adianto do ciclo, de 0 a 1 (0,5 começa no ponto da volta), para os carrinhos não andarem juntos.")]
        [Range(0f, 1f)]
        [SerializeField] private float fase;

        private ControladorDoNivel _nivel;
        private Collider _colisor;
        private Vector3 _inicio;
        private Vector3 _fim;
        private Vector2 _tamanhoDaBase;
        private Vector2 _deslocamentoDaBase;
        private float _tempo;

        private void Start()
        {
            _nivel = GetComponentInParent<ControladorDoNivel>();
            if (_nivel == null || _nivel.Definicao == null)
            {
                Debug.LogError($"{name}: o carrinho precisa estar dentro de um ControladorDoNivel com definição; ele não vai andar.", this);
                enabled = false;
                return;
            }

            _inicio = transform.position;
            _fim = _inicio + pontoDeVolta;
            _colisor = GetComponent<BoxCollider>();
            var limites = _colisor.bounds;
            _tamanhoDaBase = new Vector2(limites.size.x, limites.size.z);
            _deslocamentoDaBase = new Vector2(limites.center.x - _inicio.x, limites.center.z - _inicio.z);
            transform.position = VaiEVem.Posicao(_inicio, _fim, _nivel.Definicao.VelocidadeDosCarrinhos, 0f, fase);
        }

        private void Update()
        {
            if (!_nivel.EmJogo)
            {
                return;
            }

            _tempo += Time.deltaTime * FatorDaBarreira();
            var anterior = transform.position;
            var nova = VaiEVem.Posicao(_inicio, _fim, _nivel.Definicao.VelocidadeDosCarrinhos, _tempo, fase);
            // Empurra antes de andar: se o carrinho entrasse no personagem primeiro, o CharacterController
            // resolveria a sobreposição subindo em cima dele (e, sem gravidade, ficaria lá em cima).
            Empurrar(new Vector2(nova.x - anterior.x, nova.z - anterior.z), new Vector2(nova.x, nova.z));
            transform.position = nova;
        }

        // Quanto a barreira do jogador muda a velocidade, pela distância do centro dele até a base do carrinho.
        private float FatorDaBarreira()
        {
            var barreira = _nivel.BarreiraDoJogador;
            if (barreira == null)
            {
                return 1f;
            }

            var posicao = new Vector2(transform.position.x, transform.position.z);
            var jogador = barreira.transform.position;
            var baseDoCarrinho = new Retangulo(posicao + _deslocamentoDaBase, _tamanhoDaBase);
            return barreira.FatorDeVelocidade(baseDoCarrinho.DistanciaAte(new Vector2(jogador.x, jogador.z)));
        }

        private void Empurrar(Vector2 movimento, Vector2 posicao)
        {
            var controle = _nivel.ControleDoJogador;
            if (controle == null || !controle.enabled)
            {
                return;
            }

            var baseDoCarrinho = new Retangulo(posicao + _deslocamentoDaBase, _tamanhoDaBase);
            var jogador = controle.transform.position;
            // O raio do CharacterController cresce com a escala do personagem (o tamanho do CorpoDoJogador).
            var escala = controle.transform.lossyScale;
            var raio = controle.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
            // A folga inclui a "pele" do CharacterController, para ele não começar o Move já encostado no carrinho.
            // Usa a maior entre a pele com e sem escala: sobrar folga só empurra um pouco mais.
            var pele = controle.skinWidth * Mathf.Max(1f, Mathf.Abs(escala.x));
            var empurrao = Empurrao.Calcular(baseDoCarrinho, movimento, new Vector2(jogador.x, jogador.z), raio, pele + 0.01f);
            if (empurrao == Vector2.zero)
            {
                return;
            }

            controle.Move(new Vector3(empurrao.x, 0f, empurrao.y));
            // Um ricochete neste carrinho, na batida da investida ou agora, troca a batida pelo desvio.
            var investida = _nivel.InvestidaDoJogador;
            if (investida != null && (investida.RicocheteouEm(_colisor)
                    || investida.TentarRicochetear(new Vector3(movimento.x, 0f, movimento.y), _colisor)))
            {
                return;
            }

            // Bateu de frente: o personagem leva dano e é jogado para trás, na direção em que o carrinho anda.
            // O empurrão continua a cada quadro, para o carrinho nunca entrar no personagem.
            var corpo = _nivel.CorpoDoJogador;
            if (corpo != null)
            {
                corpo.ReceberBatida(movimento);
            }
        }
    }
}
