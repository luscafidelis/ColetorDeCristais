using ColetorDeCristais.Inimigos;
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
    /// <item>Se o personagem não tem para onde ir (<see cref="Empurrao.SemSaida"/>, com o espaço livre medido por um
    /// <c>CapsuleCast</c>), o carrinho dá a batida, não anda nesse quadro e volta do mesmo lugar
    /// (<see cref="VaiEVem.TempoDaVolta"/>), sem girar. Ele vira antes de faltar espaço para as duas peles.</item>
    /// <item>Quando empurra (bateu de frente), também dá a batida no <see cref="ColetorDeCristais.Corpo.CorpoDoJogador"/>:
    /// dano, tranco na direção do movimento do carrinho e invulnerabilidade. Encostar de lado não faz nada.</item>
    /// <item>Se a investida ricocheteou neste carrinho, ele não dá a batida até ela acabar (mas continua empurrando). Se
    /// o carrinho alcançar primeiro o personagem que vinha contra ele, isso também conta como ricochete.</item>
    /// <item>Perto da <see cref="ColetorDeCristais.Corpo.BarreiraDoJogador"/>, o tempo dele passa mais devagar: ele fica
    /// lento sem pular de posição.</item>
    /// <item>Depois do personagem, empurra os <see cref="Faxineiro"/>s que alcança (<see cref="Faxineiro.SerEmpurrado"/>),
    /// sem dano. Se algum fica sem espaço, ele também vira, sem batida.</item>
    /// <item>O <see cref="ChefeDaArena"/> vivo não é empurrado: se ele está ao alcance, à frente do carrinho, o carrinho
    /// vira, sem batida.</item>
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

        // A cápsula da medida é um pouco menor, para não contar o que só encosta de lado.
        private const float FolgaDaMedida = 0.01f;

        // Até cerca de 45 graus da frente, a superfície segura o personagem. Mais inclinada, ele desliza nela.
        private const float FrenteMinima = 0.7f;

        // Reaproveitado, para a medida não criar lixo na memória.
        private static readonly RaycastHit[] Acertos = new RaycastHit[16];

        // Até onde, além da base, ele procura faxineiros para empurrar, em metros.
        private const float MargemDosVizinhos = 0.5f;

        // Reaproveitado, como os acertos.
        private static readonly Collider[] Vizinhos = new Collider[16];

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
            if (_nivel.EmJogo)
            {
                Andar(Time.deltaTime * FatorDaBarreira());
            }
        }

        private void Andar(float segundos)
        {
            var velocidade = _nivel.Definicao.VelocidadeDosCarrinhos;
            var anterior = transform.position;
            var nova = VaiEVem.Posicao(_inicio, _fim, velocidade, _tempo + segundos, fase);
            // Empurra antes de andar, para o carrinho não entrar no personagem. Se ele não tem para onde ir, vira.
            var movimento = new Vector2(nova.x - anterior.x, nova.z - anterior.z);
            var posicao = new Vector2(nova.x, nova.z);
            if (Empurrar(movimento, posicao) || EmpurrarFaxineiros(movimento, posicao))
            {
                _tempo = VaiEVem.TempoDaVolta(Vector3.Distance(_inicio, _fim), velocidade, _tempo, fase);
                return;
            }

            _tempo += segundos;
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

        // Empurra o personagem e dá a batida. Devolve true se ele continuar na frente, sem ter para onde ir.
        private bool Empurrar(Vector2 movimento, Vector2 posicao)
        {
            var controle = _nivel.ControleDoJogador;
            if (controle == null || !controle.enabled)
            {
                return false;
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
            if (empurrao != Vector2.zero)
            {
                controle.Move(new Vector3(empurrao.x, 0f, empurrao.y));
                jogador = controle.transform.position;
            }

            var noChao = new Vector2(jogador.x, jogador.z);
            var baseAnterior = new Retangulo(posicao - movimento + _deslocamentoDaBase, _tamanhoDaBase);
            // Só mede o espaço com o carrinho perto do personagem.
            var necessario = Empurrao.EspacoNecessario(controle.skinWidth);
            var espacoLivre = movimento != Vector2.zero && baseDoCarrinho.DistanciaAte(noChao) < raio + necessario
                ? EspacoLivre(controle, raio, movimento.normalized, necessario)
                : float.PositiveInfinity;
            var semSaida = Empurrao.SemSaida(baseAnterior, baseDoCarrinho, noChao, raio, controle.skinWidth, espacoLivre);
            if (empurrao == Vector2.zero && !semSaida)
            {
                return false;
            }

            // Um ricochete neste carrinho, na batida da investida ou agora, troca a batida pelo desvio.
            var investida = _nivel.InvestidaDoJogador;
            if (investida != null && (investida.RicocheteouEm(_colisor)
                    || investida.TentarRicochetear(new Vector3(movimento.x, 0f, movimento.y), _colisor)))
            {
                return semSaida;
            }

            // Bateu de frente: o personagem leva dano e é jogado para trás, na direção em que o carrinho anda.
            // O empurrão continua a cada quadro em que o carrinho o alcança, mesmo sem uma nova batida.
            var corpo = _nivel.CorpoDoJogador;
            if (corpo != null)
            {
                corpo.ReceberBatida(movimento);
            }

            return semSaida;
        }

        // Empurra os faxineiros que o carrinho alcança, sem dano. Devolve true se algum ficar sem ter para onde ir ou se o
        // chefe da arena estiver à frente.
        private bool EmpurrarFaxineiros(Vector2 movimento, Vector2 posicao)
        {
            if (movimento == Vector2.zero)
            {
                return false;
            }

            var baseDoCarrinho = new Retangulo(posicao + _deslocamentoDaBase, _tamanhoDaBase);
            var limites = _colisor.bounds;
            var centro = new Vector3(baseDoCarrinho.Centro.x, limites.center.y, baseDoCarrinho.Centro.y);
            var meio = new Vector3(_tamanhoDaBase.x * 0.5f + MargemDosVizinhos, limites.extents.y,
                _tamanhoDaBase.y * 0.5f + MargemDosVizinhos);
            var quantos = Physics.OverlapBoxNonAlloc(centro, meio, Vizinhos, Quaternion.identity, Physics.AllLayers,
                QueryTriggerInteraction.Ignore);
            var semSaida = false;
            for (var i = 0; i < quantos; i++)
            {
                var faxineiro = Vizinhos[i].GetComponent<Faxineiro>();
                if (faxineiro != null && faxineiro.SerEmpurrado(baseDoCarrinho, movimento, transform))
                {
                    semSaida = true;
                }

                var chefe = Vizinhos[i].GetComponentInParent<ChefeDaArena>();
                if (chefe != null && !chefe.Morto)
                {
                    var ateOChefe = new Vector2(chefe.transform.position.x, chefe.transform.position.z) - baseDoCarrinho.Centro;
                    if (Vector2.Dot(ateOChefe, movimento) > 0f)
                    {
                        semSaida = true;
                    }
                }
            }

            return semSaida;
        }

        // Quanto o personagem pode andar na direção dada até algo que o segure (infinito se não houver nada no alcance).
        private float EspacoLivre(CharacterController controle, float raio, Vector2 direcao, float alcance)
        {
            var raioDaMedida = Mathf.Max(raio - FolgaDaMedida, 0.001f);
            var meia = Mathf.Max(controle.height * Mathf.Abs(controle.transform.lossyScale.y) * 0.5f - raio, 0f);
            var centro = controle.transform.TransformPoint(controle.center);
            var sentido = new Vector3(direcao.x, 0f, direcao.y);
            var quantos = Physics.CapsuleCastNonAlloc(centro + Vector3.down * meia, centro + Vector3.up * meia, raioDaMedida,
                sentido, Acertos, alcance + FolgaDaMedida, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            if (quantos == Acertos.Length)
            {
                // Lista cheia: o mais perto pode ter ficado de fora.
                return 0f;
            }

            var menor = float.PositiveInfinity;
            for (var i = 0; i < quantos; i++)
            {
                var acerto = Acertos[i];
                if (acerto.collider != _colisor && !acerto.collider.transform.IsChildOf(controle.transform)
                    && Vector3.Dot(acerto.normal, sentido) < -FrenteMinima)
                {
                    menor = Mathf.Min(menor, Mathf.Max(acerto.distance - FolgaDaMedida, 0f));
                }
            }

            return menor;
        }
    }
}
