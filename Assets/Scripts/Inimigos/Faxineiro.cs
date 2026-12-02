using System;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O faxineiro, inimigo do Mercadinho: ronda de leste a oeste, vira logo antes de bater em algo, persegue o Carniça
    /// quando ele chega perto e cai com o Bote.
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
    /// <item>Toque: a cada quadro da onda, depois de andar, confere se encostou no Carniça (<see cref="Tocar"/>), pelas
    /// regras da <see cref="ToqueDoFaxineiro"/>. Os componentes do Carniça vêm do <see cref="ControladorDoNivel"/>. Sem
    /// nível no pai, não há toque.</item>
    /// <item>Com um bloqueio pronto na barreira de gelo, perto do Carniça, ele anda mais devagar, como os carrinhos: a
    /// distância vai do centro do Carniça até a borda do faxineiro.</item>
    /// <item>Perseguição (<see cref="Mover"/>): pelas regras da <see cref="PerseguicaoDoFaxineiro"/>, com a distância entre
    /// as bordas e o caminho reto até o Carniça (<see cref="CaminhoLivreAteOJogador"/>). Perseguindo, anda em linha reta
    /// até ele, na mesma velocidade, e para na folga. Ao desistir, volta à ronda no sentido em x para onde estava
    /// virado.</item>
    /// <item>Um carrinho que o alcança o empurra (<see cref="SerEmpurrado"/>) na direção em que anda, sem dano. Ele não
    /// atravessa o que está atrás: sem espaço, o carrinho vira.</item>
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

        // Distância extra, em metros, para ele ficar fora do carrinho que o empurra.
        private const float FolgaDoEmpurrao = 0.01f;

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

        /// <summary>A perseguição do Carniça. Criada no <c>Start</c>; nula sem definição ou com valores inválidos.</summary>
        public PerseguicaoDoFaxineiro Perseguicao { get; private set; }

        /// <summary>Quanto ele andou no último passo, no chão (x = X, y = Z do mundo; zero se não andou).</summary>
        public Vector2 UltimoPasso { get; private set; }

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
            try
            {
                Perseguicao = new PerseguicaoDoFaxineiro(definicao.DistanciaParaPerseguir, definicao.DistanciaParaDesistir);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos de perseguição em {definicao.name} ({erro.Message}); ele não persegue.", this);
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

            var emJogo = _nivel == null || _nivel.EmJogo;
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
        /// Persegue o Carniça ou anda a ronda pelo tempo dado (público para testes pela CLI). Atualiza a perseguição com a
        /// distância entre as bordas e, só quando ela permite perseguir, com o caminho até ele. Sem o Carniça (sem nível
        /// no pai ou com o personagem desligado), desiste.
        /// </summary>
        /// <param name="segundos">Tempo do passo (não negativo).</param>
        /// <returns>Se ele andou alguma coisa.</returns>
        public bool Mover(float segundos)
        {
            if (definicao == null || Morto)
            {
                UltimoPasso = Vector2.zero;
                return false;
            }

            if (Perseguicao != null)
            {
                var estava = Perseguicao.Perseguindo;
                var controle = _nivel != null ? _nivel.ControleDoJogador : null;
                if (controle == null || !controle.enabled || !controle.gameObject.activeInHierarchy)
                {
                    Perseguicao.Parar();
                }
                else
                {
                    var distancia = ToqueDoFaxineiro.Folga(NoChao(transform.position), Raio,
                        NoChao(controle.transform.position), RaioDe(controle));
                    var perto = distancia <= Perseguicao.DistanciaParaDesistir;
                    Perseguicao.Atualizar(distancia, perto && CaminhoLivreAte(controle));
                }

                if (Perseguicao.Perseguindo)
                {
                    return Perseguir(segundos, controle);
                }

                if (estava)
                {
                    VoltarARonda();
                }
            }

            return Andar(segundos);
        }

        /// <summary>
        /// Indica se nada além do Carniça está no caminho reto até ele, medido com a cápsula do faxineiro (público para
        /// testes pela CLI). Falso sem o Carniça.
        /// </summary>
        public bool CaminhoLivreAteOJogador()
        {
            var controle = _nivel != null ? _nivel.ControleDoJogador : null;
            return controle != null && CaminhoLivreAte(controle);
        }

        /// <summary>Anda a ronda pelo tempo dado (público para testes pela CLI).</summary>
        /// <param name="segundos">Tempo do passo (não negativo).</param>
        /// <returns>Se ele andou alguma coisa.</returns>
        public bool Andar(float segundos)
        {
            UltimoPasso = Vector2.zero;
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
            UltimoPasso = new Vector2(deslocamento, 0f);
            return true;
        }

        /// <summary>
        /// Empurrado por um carrinho que andou e o alcançou (chamado pelo <see cref="CarrinhoVaiEVem"/>; público para
        /// testes pela CLI): sai da frente na direção do movimento do carrinho, sem dano e sem atravessar o que estiver
        /// atrás.
        /// </summary>
        /// <param name="baseDoCarrinho">Base do carrinho já na posição nova.</param>
        /// <param name="movimento">Quanto o carrinho andou neste quadro, no chão.</param>
        /// <param name="carrinho">O carrinho, que não conta como obstáculo na medida (pode ser nulo).</param>
        /// <returns>Se ele ficou sem espaço para sair da frente (o carrinho não deve andar).</returns>
        public bool SerEmpurrado(Retangulo baseDoCarrinho, Vector2 movimento, Transform carrinho)
        {
            if (Morto || _colisor == null || !_colisor.enabled)
            {
                return false;
            }

            var empurrao = Empurrao.Calcular(baseDoCarrinho, movimento, NoChao(transform.position), Raio, FolgaDoEmpurrao);
            if (empurrao == Vector2.zero)
            {
                return false;
            }

            var tamanho = empurrao.magnitude;
            var direcao = new Vector3(empurrao.x, 0f, empurrao.y) / tamanho;
            var livre = EspacoLivre(direcao, tamanho + FolgaDoEmpurrao, carrinho);
            var passo = Empurrao.Limitar(empurrao, livre, out var semSaida);
            transform.position += new Vector3(passo.x, 0f, passo.y);
            return semSaida;
        }

        // Um passo em linha reta até o Carniça, virado para ele.
        private bool Perseguir(float segundos, CharacterController controle)
        {
            UltimoPasso = Vector2.zero;
            var ateOJogador = NoChao(controle.transform.position) - NoChao(transform.position);
            if (ateOJogador.sqrMagnitude < 1e-8f)
            {
                return false;
            }

            var direcao = new Vector3(ateOJogador.x, 0f, ateOJogador.y).normalized;
            transform.rotation = Quaternion.LookRotation(direcao);
            var distancia = definicao.Velocidade * segundos;
            var folga = definicao.FolgaParaVirar;
            var livre = EspacoLivre(direcao, distancia + folga + AlcanceExtra);
            var passo = PerseguicaoDoFaxineiro.Passo(ateOJogador, distancia, livre, folga);
            if (passo == Vector2.zero)
            {
                return false;
            }

            transform.position += new Vector3(passo.x, 0f, passo.y);
            UltimoPasso = passo;
            return true;
        }

        // Volta à ronda no sentido em x para onde estava virado (indo para o norte ou o sul, mantém o sentido de antes).
        private void VoltarARonda()
        {
            var x = transform.forward.x;
            if (Mathf.Abs(x) > 0.01f)
            {
                Ronda.Apontar(x);
            }

            Virar();
        }

        private bool CaminhoLivreAte(CharacterController controle)
        {
            var ateOJogador = NoChao(controle.transform.position) - NoChao(transform.position);
            var distancia = ateOJogador.magnitude;
            if (distancia < 1e-4f)
            {
                return true;
            }

            var direcao = new Vector3(ateOJogador.x, 0f, ateOJogador.y) / distancia;
            return float.IsPositiveInfinity(EspacoLivre(direcao, distancia, controle.transform));
        }

        private static float RaioDe(CharacterController controle)
        {
            var escala = controle.transform.lossyScale;
            return controle.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
        }

        /// <summary>
        /// Confere o toque com o Carniça e faz o que ele manda (público para testes pela CLI). Se o faxineiro andou até o
        /// Carniça durante um Bote, o contato vai primeiro para as regras do Bote
        /// (<see cref="InvestidaDoJogador.TocarInimigo"/>). Depois, um Carniça grande o bastante o come (se
        /// <see cref="DefinicaoFaxineiro.PodeSerComido"/>), e um menor, fora de um Bote, leva a batida fraca.
        /// </summary>
        /// <returns>O que o toque fez (<see cref="ReacaoAoToque.Nenhuma"/> sem nível, sem definição, morto ou sem
        /// encostar).</returns>
        public ReacaoAoToque Tocar()
        {
            var controle = _nivel != null ? _nivel.ControleDoJogador : null;
            var corpo = _nivel != null ? _nivel.CorpoDoJogador : null;
            if (definicao == null || Morto || controle == null || corpo == null)
            {
                return ReacaoAoToque.Nenhuma;
            }

            var meu = NoChao(transform.position);
            var jogador = NoChao(controle.transform.position);
            var folga = ToqueDoFaxineiro.Folga(meu, Raio, jogador, RaioDe(controle));
            if (!ToqueDoFaxineiro.Encostou(folga, definicao.AlcanceDoToque))
            {
                return ReacaoAoToque.Nenhuma;
            }

            var direcao = ToqueDoFaxineiro.DirecaoDoTranco(meu, jogador, Ronda.Sentido);
            var investida = _nivel.InvestidaDoJogador;
            var emBote = investida != null && investida.EmInvestida;
            var tratado = emBote && ToqueDoFaxineiro.AndaParaOJogador(UltimoPasso, meu, jogador)
                && investida.TocarInimigo(_vida, new Vector3(direcao.x, 0f, direcao.y), _colisor) != ReacaoAoInimigo.Ignora;
            if (Morto)
            {
                return ReacaoAoToque.Nenhuma;
            }

            var paraComer = definicao.PodeSerComido ? definicao.TamanhoParaComer : float.PositiveInfinity;
            var reacao = ToqueDoFaxineiro.Escolher(true, emBote, tratado, corpo.Tamanho.ValorFinal, paraComer);
            if (reacao == ReacaoAoToque.Comer)
            {
                _vida.ReceberDano(_vida.Atual);
            }
            else if (reacao == ReacaoAoToque.Bater)
            {
                corpo.ReceberBatida(direcao, definicao.DanoDoToque, definicao.DistanciaDoTranco);
            }

            return reacao;
        }

        // Quanto a barreira do Carniça muda a velocidade, pela distância do centro dele até a borda do faxineiro.
        private float FatorDaBarreira()
        {
            var barreira = _nivel != null ? _nivel.BarreiraDoJogador : null;
            if (barreira == null)
            {
                return 1f;
            }

            var distancia = Vector2.Distance(NoChao(transform.position), NoChao(barreira.transform.position)) - Raio;
            return barreira.FatorDeVelocidade(Mathf.Max(distancia, 0f));
        }

        private float Raio
        {
            get
            {
                var escala = transform.lossyScale;
                return _colisor.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
            }
        }

        private static Vector2 NoChao(Vector3 ponto) => new Vector2(ponto.x, ponto.z);

        /// <summary>
        /// Quanto ele pode andar no sentido dado (+1 leste, −1 oeste) até algo que o segure, olhando até o alcance
        /// (infinito se não houver nada).
        /// </summary>
        public float EspacoLivre(int sentido, float alcance) => EspacoLivre(new Vector3(sentido, 0f, 0f), alcance);

        /// <summary>
        /// Quanto ele pode andar na direção dada (no chão, de comprimento 1) até algo que o segure, olhando até o alcance
        /// (infinito se não houver nada).
        /// </summary>
        /// <param name="direcao">Direção do movimento, de comprimento 1.</param>
        /// <param name="alcance">Até onde olhar, em metros.</param>
        /// <param name="ignorar">Um objeto que não segura (com os filhos), como o Carniça ao medir o caminho até ele.</param>
        public float EspacoLivre(Vector3 direcao, float alcance, Transform ignorar = null)
        {
            var escala = transform.lossyScale;
            var raio = _colisor.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
            var altura = Mathf.Max(_colisor.height * Mathf.Abs(escala.y), 2f * raio);
            var meia = altura * 0.5f - raio;
            var centro = transform.TransformPoint(_colisor.center);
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
                if (acerto.collider.transform.IsChildOf(transform) || acerto.normal.y > ChaoMinimo
                    || (ignorar != null && acerto.collider.transform.IsChildOf(ignorar)))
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
