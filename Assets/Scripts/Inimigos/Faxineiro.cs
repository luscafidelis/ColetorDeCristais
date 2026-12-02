using ColetorDeCristais.Combate;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O faxineiro, inimigo do Mercadinho: ronda de leste a oeste, vira logo antes de bater em algo e cai com o Bote.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A regra da ronda fica na <see cref="RondaDoFaxineiro"/>. Aqui, o espaço livre nos dois sentidos é medido
    /// com um <c>CapsuleCast</c> do próprio <c>CapsuleCollider</c>, e o objeto anda pelo <c>transform</c>, sem física.
    /// Como ele para antes de encostar, não entra nas paredes, nas peças nem no personagem.</item>
    /// <item>O <c>CapsuleCollider</c> fica um pouco acima do chão, para a medida não contar o piso.</item>
    /// <item>Fora de uma onda (<see cref="ControladorDoNivel.EmJogo"/> do nível no pai), ele para. Sem nível no pai, anda
    /// sempre. Com o jogo pausado (<c>Time.deltaTime</c> zero), nada muda.</item>
    /// <item>A vida é a <see cref="VidaDoInimigo"/> do mesmo objeto. Ao morrer, desliga o colisor (o Carniça e os outros
    /// passam pelo corpo), toca a animação de morrer, fica caído pelo <see cref="DefinicaoFaxineiro.TempoCaido"/> e
    /// some.</item>
    /// <item>O <c>Animator</c> do modelo recebe o bool <c>Andando</c> e o gatilho <c>Morrer</c>.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(VidaDoInimigo))]
    public class Faxineiro : MonoBehaviour
    {
        [Tooltip("Valores do faxineiro (asset DefinicaoFaxineiro).")]
        [SerializeField] private DefinicaoFaxineiro definicao;

        [Tooltip("Animator do modelo (opcional).")]
        [SerializeField] private Animator animador;

        [Tooltip("Animação de morrer (opcional): o corpo fica caído depois que ela termina.")]
        [SerializeField] private AnimationClip animacaoDeMorrer;

        [Tooltip("Começa andando para o leste (+x). Desligado, começa para o oeste.")]
        [SerializeField] private bool comecaParaOLeste = true;

        // A cápsula da medida é um pouco mais fina, para não contar o que só encosta de lado.
        private const float FolgaDaMedida = 0.01f;

        // Superfícies viradas para cima (o piso) não seguram a ronda.
        private const float ChaoMinimo = 0.7f;

        // Quanto além do passo e da folga a medida olha.
        private const float AlcanceExtra = 0.5f;

        private static readonly int ParametroAndando = Animator.StringToHash("Andando");
        private static readonly int ParametroMorrer = Animator.StringToHash("Morrer");

        // Reaproveitado, para a medida não criar lixo na memória.
        private static readonly RaycastHit[] Acertos = new RaycastHit[16];

        private ControladorDoNivel _nivel;
        private CapsuleCollider _colisor;
        private VidaDoInimigo _vida;
        private float _tempoMorto;

        /// <summary>A ronda (sentido e se está parado). Criada no <c>Awake</c>.</summary>
        public RondaDoFaxineiro Ronda { get; private set; }

        /// <summary>Valores do faxineiro.</summary>
        public DefinicaoFaxineiro Definicao => definicao;

        /// <summary>Indica se ele morreu.</summary>
        public bool Morto => _vida != null && _vida.Morto;

        /// <summary>Segundos da morte até sumir: a animação de morrer mais o tempo caído.</summary>
        public float DuracaoDoCorpo =>
            (animacaoDeMorrer != null ? animacaoDeMorrer.length : 0f) + (definicao != null ? definicao.TempoCaido : 0f);

        private void Awake()
        {
            _colisor = GetComponent<CapsuleCollider>();
            _vida = GetComponent<VidaDoInimigo>();
            Ronda = new RondaDoFaxineiro(comecaParaOLeste ? 1f : -1f);
            _vida.Morreu += Morrer;
            Virar();
        }

        private void Start()
        {
            if (definicao == null)
            {
                Debug.LogError($"{name}: o faxineiro precisa de uma DefinicaoFaxineiro; ele não vai andar.", this);
                enabled = false;
                return;
            }

            _nivel = GetComponentInParent<ControladorDoNivel>();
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
            if (segundos <= 0f)
            {
                return;
            }

            if (Morto)
            {
                _tempoMorto += segundos;
                if (_tempoMorto >= DuracaoDoCorpo)
                {
                    Destroy(gameObject);
                }

                return;
            }

            var andando = (_nivel == null || _nivel.EmJogo) && Andar(segundos);
            if (animador != null)
            {
                animador.SetBool(ParametroAndando, andando);
            }
        }

        /// <summary>Anda a ronda pelo tempo dado (público para testes pela CLI).</summary>
        /// <param name="segundos">Tempo do passo (não negativo).</param>
        /// <returns>Se ele andou alguma coisa.</returns>
        public bool Andar(float segundos)
        {
            if (definicao == null || Morto)
            {
                return false;
            }

            var distancia = definicao.Velocidade * segundos;
            var folga = definicao.FolgaParaVirar;
            var alcance = distancia + folga + AlcanceExtra;
            var livreAFrente = EspacoLivre(Ronda.Sentido, alcance);
            // O espaço atrás só importa quando ele vai virar.
            var livreAtras = livreAFrente - distancia < folga ? EspacoLivre(-Ronda.Sentido, alcance) : float.PositiveInfinity;
            var deslocamento = Ronda.Passo(distancia, livreAFrente, livreAtras, folga);
            Virar();
            if (deslocamento == 0f)
            {
                return false;
            }

            transform.position += new Vector3(deslocamento, 0f, 0f);
            return true;
        }

        /// <summary>
        /// Quanto ele pode andar no sentido dado (+1 leste, −1 oeste) até algo que o segure, olhando até o alcance
        /// (infinito se não houver nada).
        /// </summary>
        public float EspacoLivre(int sentido, float alcance)
        {
            var escala = transform.lossyScale;
            var raio = _colisor.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
            var altura = Mathf.Max(_colisor.height * Mathf.Abs(escala.y), 2f * raio);
            var meia = altura * 0.5f - raio;
            var centro = transform.TransformPoint(_colisor.center);
            var direcao = new Vector3(sentido, 0f, 0f);
            var quantos = Physics.CapsuleCastNonAlloc(centro + Vector3.down * meia, centro + Vector3.up * meia,
                Mathf.Max(raio - FolgaDaMedida, 0.001f), direcao, Acertos, alcance + FolgaDaMedida, Physics.AllLayers,
                QueryTriggerInteraction.Ignore);
            if (quantos == Acertos.Length)
            {
                // Lista cheia: o mais perto pode ter ficado de fora.
                return 0f;
            }

            var menor = float.PositiveInfinity;
            for (var i = 0; i < quantos; i++)
            {
                var acerto = Acertos[i];
                if (acerto.collider.transform.IsChildOf(transform) || acerto.normal.y > ChaoMinimo)
                {
                    continue;
                }

                menor = Mathf.Min(menor, Mathf.Max(acerto.distance - FolgaDaMedida, 0f));
            }

            return menor;
        }

        private void Virar() => transform.rotation = Quaternion.LookRotation(new Vector3(Ronda.Sentido, 0f, 0f));

        private void Morrer()
        {
            _colisor.enabled = false;
            _tempoMorto = 0f;
            if (animador != null)
            {
                animador.SetBool(ParametroAndando, false);
                animador.SetTrigger(ParametroMorrer);
            }
        }
    }
}
