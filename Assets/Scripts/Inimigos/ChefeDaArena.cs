using System;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O chefe da arena do Mercadinho, que luta na última onda: persegue o Carniça, machuca com o toque e cai com o Bote.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>É o objeto do chefe da <see cref="Partida.ApresentacaoDoChefe"/>, guardado desligado na cena: ele só fica
    /// ligado na apresentação e na luta com o chefe da arena. Só anda e toca na luta (<see cref="EmLuta"/>): fica parado
    /// na apresentação, na pausa, nas ofertas e no quadro em que a onda começa, antes de ser escondido.</item>
    /// <item>Persegue em linha reta (<see cref="Mover"/>): anda até o Carniça e para na folga, sem entrar no que estiver no
    /// caminho, medido com a própria cápsula (<see cref="MedidaDaCapsula"/>). Até o Carniça, a folga também vale no chão,
    /// entre as bordas, porque ele cabe sob a base arredondada da cápsula. Anda pelo <c>transform</c>, sem física.</item>
    /// <item>Toque (<see cref="Tocar"/>): pelas regras da <see cref="ToqueDoFaxineiro"/>, mas nunca é comido. Fora de um
    /// Bote, encostar dá ao Carniça a batida do chefe, com o dano e o tranco da definição. Durante um Bote, o contato em
    /// que ele anda até o Carniça vai para as regras do Bote (<see cref="InvestidaDoJogador.TocarInimigo"/>).</item>
    /// <item>Com um bloqueio pronto na barreira de gelo, perto do Carniça, anda mais devagar, como os faxineiros.</item>
    /// <item>A vida é a <see cref="VidaDoInimigo"/> do mesmo objeto. Quando acaba, desliga o colisor e chama
    /// <see cref="Partida.ControladorDaPartida.VencerLuta"/>, que leva à vitória.</item>
    /// <item>Sem definição, sem nível, ou com valores inválidos, registra um erro e não faz nada.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(VidaDoInimigo))]
    public class ChefeDaArena : MonoBehaviour
    {
        [Tooltip("Valores do chefe (asset DefinicaoChefeDaArena).")]
        [SerializeField] private DefinicaoChefeDaArena definicao;

        [Tooltip("O nível da cena: o Carniça, se o jogo está correndo e a partida.")]
        [SerializeField] private ControladorDoNivel nivel;

        [Tooltip("Animator do modelo (opcional), com o bool Andando.")]
        [SerializeField] private Animator animador;

        // Quanto além do passo e da folga a medida olha.
        private const float AlcanceExtra = 0.5f;

        private static readonly int ParametroAndando = Animator.StringToHash("Andando");

        private CapsuleCollider _colisor;
        private VidaDoInimigo _vida;
        private bool _pronto;

        /// <summary>Os valores validados (válidos só depois do <c>Awake</c>, com a definição certa).</summary>
        public ParametrosDoChefeDaArena Parametros { get; private set; }

        /// <summary>Quanto ele andou no último passo, no chão (x = X, y = Z do mundo; zero se não andou).</summary>
        public Vector2 UltimoPasso { get; private set; }

        /// <summary>Indica se ele morreu.</summary>
        public bool Morto => _vida != null && _vida.Morto;

        /// <summary>A vida do chefe.</summary>
        public VidaDoInimigo Vida => _vida;

        /// <summary>
        /// Indica se ele luta agora: pronto, com o nível em jogo (<see cref="ControladorDoNivel.EmJogo"/>) e, se houver
        /// partida, na luta com o chefe da arena (<see cref="Partida.CicloDaPartida.EmLutaDaArena"/>).
        /// </summary>
        public bool EmLuta
        {
            get
            {
                if (!_pronto || !nivel.EmJogo)
                {
                    return false;
                }

                var partida = nivel.Partida;
                return partida == null || partida.Ciclo == null || partida.Ciclo.EmLutaDaArena;
            }
        }

        private void Awake()
        {
            _colisor = GetComponent<CapsuleCollider>();
            _vida = GetComponent<VidaDoInimigo>();
            _vida.Morreu -= Morrer;
            _vida.Morreu += Morrer;
            if (definicao == null || nivel == null)
            {
                Debug.LogError($"{name}: o chefe da arena precisa da definição e do nível; ele não vai lutar.", this);
                enabled = false;
                return;
            }

            try
            {
                Parametros = definicao.Parametros;
                _pronto = true;
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos em {definicao.name} ({erro.Message}); ele não vai lutar.", this);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            if (_vida != null)
            {
                _vida.Morreu -= Morrer;
            }
        }

        private void Update()
        {
            var segundos = Time.deltaTime;
            if (segundos <= 0f || Morto)
            {
                return;
            }

            var emJogo = EmLuta;
            var andando = emJogo && Mover(segundos * FatorDaBarreira());
            if (emJogo)
            {
                Tocar();
            }

            if (animador != null && !Morto)
            {
                animador.SetBool(ParametroAndando, andando);
            }
        }

        /// <summary>
        /// Anda em linha reta até o Carniça pelo tempo dado e para na folga, sem entrar no que estiver no caminho (público
        /// para testes pela CLI). Sem o Carniça (desligado ou fora da cena), fica parado.
        /// </summary>
        /// <param name="segundos">Tempo do passo (não negativo).</param>
        /// <returns>Se ele andou alguma coisa.</returns>
        public bool Mover(float segundos)
        {
            UltimoPasso = Vector2.zero;
            var controle = _pronto ? nivel.ControleDoJogador : null;
            if (controle == null || Morto || !controle.enabled || !controle.gameObject.activeInHierarchy)
            {
                return false;
            }

            var ateOJogador = NoChao(controle.transform.position) - NoChao(transform.position);
            if (ateOJogador.sqrMagnitude < 1e-8f)
            {
                return false;
            }

            var direcao = new Vector3(ateOJogador.x, 0f, ateOJogador.y).normalized;
            transform.rotation = Quaternion.LookRotation(direcao);
            var distancia = Parametros.Velocidade * segundos;
            var livre = MedidaDaCapsula.EspacoLivre(_colisor, direcao, distancia + Parametros.Folga + AlcanceExtra);
            // O Carniça pequeno cabe sob a base arredondada da cápsula, onde a medida não o vê: o espaço até ele também
            // conta no chão, entre as bordas, como no toque.
            var ateABorda = ateOJogador.magnitude - MedidaDaCapsula.Raio(_colisor) - RaioDe(controle);
            livre = Mathf.Min(livre, Mathf.Max(ateABorda, 0f));
            var passo = PerseguicaoDoFaxineiro.Passo(ateOJogador, distancia, livre, Parametros.Folga);
            if (passo == Vector2.zero)
            {
                return false;
            }

            transform.position += new Vector3(passo.x, 0f, passo.y);
            UltimoPasso = passo;
            return true;
        }

        /// <summary>
        /// Confere o toque com o Carniça e faz o que ele manda (público para testes pela CLI). Se o chefe andou até o
        /// Carniça durante um Bote, o contato vai primeiro para as regras do Bote. Fora de um Bote, o Carniça leva a batida
        /// do chefe, em qualquer tamanho.
        /// </summary>
        /// <returns>O que o toque fez (<see cref="ReacaoAoToque.Nenhuma"/> sem nível, morto ou sem encostar).</returns>
        public ReacaoAoToque Tocar()
        {
            var controle = _pronto ? nivel.ControleDoJogador : null;
            var corpo = _pronto ? nivel.CorpoDoJogador : null;
            if (Morto || controle == null || corpo == null)
            {
                return ReacaoAoToque.Nenhuma;
            }

            var meu = NoChao(transform.position);
            var jogador = NoChao(controle.transform.position);
            var folga = ToqueDoFaxineiro.Folga(meu, MedidaDaCapsula.Raio(_colisor), jogador, RaioDe(controle));
            if (!ToqueDoFaxineiro.Encostou(folga, Parametros.AlcanceDoToque))
            {
                return ReacaoAoToque.Nenhuma;
            }

            var sentido = transform.forward.x < 0f ? -1 : 1;
            var direcao = ToqueDoFaxineiro.DirecaoDoTranco(meu, jogador, sentido);
            var investida = nivel.InvestidaDoJogador;
            var emBote = investida != null && investida.EmInvestida;
            var tratado = emBote && ToqueDoFaxineiro.AndaParaOJogador(UltimoPasso, meu, jogador)
                && investida.TocarInimigo(_vida, new Vector3(direcao.x, 0f, direcao.y), _colisor) != ReacaoAoInimigo.Ignora;
            if (Morto)
            {
                return ReacaoAoToque.Nenhuma;
            }

            var reacao = ToqueDoFaxineiro.Escolher(true, emBote, tratado, corpo.Tamanho.ValorFinal, float.PositiveInfinity);
            if (reacao == ReacaoAoToque.Bater)
            {
                corpo.ReceberBatida(direcao, Parametros.DanoDoToque, Parametros.DistanciaDoTranco);
            }

            return reacao;
        }

        // Quanto a barreira do Carniça muda a velocidade, pela distância do centro dele até a borda do chefe.
        private float FatorDaBarreira()
        {
            var barreira = nivel.BarreiraDoJogador;
            if (barreira == null)
            {
                return 1f;
            }

            var distancia = Vector2.Distance(NoChao(transform.position), NoChao(barreira.transform.position))
                - MedidaDaCapsula.Raio(_colisor);
            return barreira.FatorDeVelocidade(Mathf.Max(distancia, 0f));
        }

        private static float RaioDe(CharacterController controle)
        {
            var escala = controle.transform.lossyScale;
            return controle.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
        }

        private static Vector2 NoChao(Vector3 ponto) => new Vector2(ponto.x, ponto.z);

        private void Morrer()
        {
            _colisor.enabled = false;
            if (animador != null)
            {
                animador.SetBool(ParametroAndando, false);
            }

            if (_pronto && nivel.Partida != null)
            {
                nivel.Partida.VencerLuta();
            }
        }
    }
}
