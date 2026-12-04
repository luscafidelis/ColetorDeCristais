using System;
using System.Collections.Generic;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Movimento;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Investida do jogador: lê o botão (<see cref="GatilhoDaInvestida"/>), pede os cálculos à <see cref="Investida"/> e
    /// aplica o deslocamento no <see cref="CharacterController"/>, que trata as colisões (a parede para o avanço ou,
    /// com ricochetes, muda a direção dele).
    /// Começa bloqueada; um item coletável a libera (<see cref="Liberar"/>).
    /// </summary>
    /// <remarks>
    /// Roda antes do <see cref="MovimentoDoJogador"/> (<see cref="DefaultExecutionOrderAttribute"/>) e o
    /// suspende durante o avanço, para os dois não moverem o personagem no mesmo quadro.
    /// A direção é a da entrada de movimento; sem entrada, para onde o personagem está virado.
    /// A velocidade é a de movimento no início (com os bônus) × o multiplicador da <see cref="DefinicaoInvestida"/>.
    /// <list type="bullet">
    /// <item>A recarga, a duração, os ricochetes e os itens de carga são <see cref="Atributo"/>s: os itens aplicam
    /// modificadores neles, e cada investida usa os valores do momento em que começa. As bases vêm da definição.</item>
    /// <item>O <see cref="RitmoDaRecarga"/> (base 1) também é um <see cref="Atributo"/>: ele faz a recarga passar mais
    /// rápido ou mais devagar a cada quadro, sem mudar o avanço (ex.: o sangue do chão).</item>
    /// <item><b>Carga:</b> com algum item de carga, segurar o botão carrega e soltar dispara. Carregando, o personagem
    /// fica parado e só gira. A carga aumenta a duração, então cada ricochete recomeça a distância já aumentada.</item>
    /// <item><b>Ricochete:</b> qualquer superfície vertical sólida serve (paredes, peças do mercado, carrinhos). Com
    /// ricochetes, o avanço do quadro é dividido em passos curtos, para a batida não deslizar muito pela superfície
    /// antes de mudar a direção. Sem ricochetes, o avanço é um passo só e a parede o segura.</item>
    /// <item><b>Inimigos:</b> o que tem <see cref="VidaDoInimigo"/> (no objeto do colisor ou num pai dele) segue as
    /// regras da <see cref="AcertosDaInvestida"/>. Se o inimigo morre, o personagem deixa de colidir com ele, volta ao
    /// começo do passo e o repete, então não se desvia nem perde distância.</item>
    /// <item><see cref="EntradaBloqueada"/> ignora o botão sem desligar o componente: desligar cancelaria a investida
    /// em andamento, e o personagem cairia se estivesse sobre um vão.</item>
    /// </list>
    /// </remarks>
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(CharacterController), typeof(MovimentoDoJogador))]
    public class InvestidaDoJogador : MonoBehaviour
    {
        // Maior passo do avanço com ricochetes (ou com paredes que podem dar ricochete grátis), em metros.
        private const float PassoComRicochete = 0.1f;

        // Só evita um número que não caiba num inteiro; na prática, não limita os ricochetes.
        private const float MaximoDeRicochetes = 1 << 20;

        [Tooltip("Ação da investida (botão). No projeto: InputSystem_Actions > Player/Investida.")]
        [SerializeField] private InputActionReference acaoInvestida;

        [Tooltip("Valores da investida (asset DefinicaoInvestida).")]
        [SerializeField] private DefinicaoInvestida definicao;

        // Uma batida do passo atual. Sem inimigo, é uma parede, uma peça, um carrinho ou o chão.
        private readonly struct Batida
        {
            public Batida(Collider colisor, Vector3 ponto, Vector3 normal, VidaDoInimigo inimigo)
            {
                Colisor = colisor;
                Ponto = ponto;
                Normal = normal;
                Inimigo = inimigo;
                EmInimigo = inimigo != null;
            }

            public Collider Colisor { get; }

            public Vector3 Ponto { get; }

            public Vector3 Normal { get; }

            public VidaDoInimigo Inimigo { get; }

            // Guardado à parte: um inimigo destruído depois da batida passa a ser igual a nulo.
            public bool EmInimigo { get; }
        }

        private CharacterController _controlador;
        private MovimentoDoJogador _movimento;
        private CorpoDoJogador _corpo;
        private AcertosDaInvestida _acertos;
        private bool _suspendeuMovimento;
        private bool _travouOsPes;
        private float _velocidadeNoInicio;
        private float _bonusDaCarga;
        private int _indiceDoObstaculo;
        private readonly List<Batida> _batidas = new List<Batida>();
        private readonly List<(Collider Colisor, Vector3 Posicao)> _obstaculosBatidos = new List<(Collider, Vector3)>();
        private readonly HashSet<Collider> _ondeRicocheteou = new HashSet<Collider>();
        private readonly HashSet<object> _bloqueios = new HashSet<object>();

        /// <summary>Estado da habilidade (liberada, em andamento, recarga).</summary>
        public Investida Investida { get; } = new Investida();

        /// <summary>Botão da investida e carga.</summary>
        public GatilhoDaInvestida Gatilho { get; } = new GatilhoDaInvestida();

        /// <summary>Segundos até poder usar a investida de novo. Nulo se a definição faltar.</summary>
        public Atributo Recarga { get; private set; }

        /// <summary>Duração da investida, em segundos (a distância acompanha). Nulo se a definição faltar.</summary>
        public Atributo Duracao { get; private set; }

        /// <summary>Quantas vezes cada investida pode ricochetear (base 0).</summary>
        public Atributo Ricochetes { get; } = new Atributo(0f, valorMinimo: 0f, valorMaximo: MaximoDeRicochetes);

        /// <summary>Quantos itens de carga o personagem tem (base 0). Com 1 ou mais, o botão carrega a investida.</summary>
        public Atributo ItensDeCarga { get; } = new Atributo(0f, valorMinimo: 0f);

        /// <summary>
        /// Quantos segundos de recarga passam a cada segundo de jogo (base 1, mínimo 0). Vale a cada quadro, inclusive no
        /// meio de uma recarga.
        /// </summary>
        public Atributo RitmoDaRecarga { get; } = new Atributo(1f, valorMinimo: 0f);

        /// <summary>
        /// Indica se o botão é ignorado, sem cancelar a investida em andamento nem a carga (ex.: jogo pausado). Vale
        /// enquanto alguém que chamou <see cref="BloquearEntrada"/> ainda não tiver liberado.
        /// </summary>
        public bool EntradaBloqueada => _bloqueios.Count > 0;

        /// <summary>Passa a ignorar o botão. Cada tela tem o próprio bloqueio: uma não libera o da outra.</summary>
        /// <param name="origem">Quem bloqueia (o mesmo objeto precisa liberar). Bloquear de novo não muda nada.</param>
        public void BloquearEntrada(object origem) => _bloqueios.Add(origem);

        /// <summary>Tira o bloqueio de quem chamou <see cref="BloquearEntrada"/>. Sem bloqueio, não muda nada.</summary>
        /// <param name="origem">Quem bloqueou.</param>
        public void LiberarEntrada(object origem) => _bloqueios.Remove(origem);

        /// <summary>Indica se o personagem está no meio de uma investida.</summary>
        public bool EmInvestida => Investida.EmAndamento;

        /// <summary>
        /// Verdadeiro só durante o <c>CharacterController.Move</c> do avanço da investida: as batidas
        /// (<c>OnControllerColliderHit</c>) que acontecem nesse momento são da investida. Inclui o último quadro,
        /// quando <see cref="EmInvestida"/> já ficou falso. O passo pode ser descartado e refeito, então quem reage a uma
        /// batida usa o <see cref="Bateu"/>.
        /// </summary>
        public bool AplicandoInvestida { get; private set; }

        /// <summary>
        /// Avisa cada batida do avanço em algo que não é um inimigo, com o colisor e a posição do personagem na hora. Vem
        /// depois do passo e não inclui as batidas de um passo descartado (ver a parte dos inimigos acima).
        /// </summary>
        public event Action<Collider, Vector3> Bateu;

        /// <summary>Libera a investida (chamado pelo efeito do item coletável).</summary>
        public void Liberar() => Investida.Liberar();

        private void Awake()
        {
            _controlador = GetComponent<CharacterController>();
            _movimento = GetComponent<MovimentoDoJogador>();
            _corpo = GetComponent<CorpoDoJogador>();
            _acertos = new AcertosDaInvestida(Investida);
            if (definicao == null)
            {
                Debug.LogError($"{name}: a investida não tem DefinicaoInvestida; ela não vai funcionar.", this);
                return;
            }

            var parametros = definicao.Parametros;
            Recarga = new Atributo(parametros.Recarga, valorMinimo: definicao.RecargaMinima);
            Duracao = new Atributo(parametros.Duracao, valorMinimo: 0.01f);
        }

        private void OnEnable()
        {
            if (acaoInvestida != null)
            {
                acaoInvestida.action.Enable();
            }
            else
            {
                Debug.LogWarning($"{name}: a ação da investida não foi definida no Inspector.", this);
            }
        }

        private void OnDisable()
        {
            if (acaoInvestida != null)
            {
                acaoInvestida.action.Disable();
            }

            // Desligada no meio de uma investida (ex.: jogador travado no fim da onda), ela para ali:
            // sem isso, o resto do avanço aconteceria sozinho quando o componente voltasse.
            Investida.Cancelar();
            Gatilho.Cancelar();

            if (_movimento != null)
            {
                AjustarSuspensao(false);
                AjustarPes(false);
            }
        }

        private void Update()
        {
            LerBotao();
            Avancar(Time.deltaTime);
            AjustarSuspensao(Investida.EmAndamento);
            AjustarPes(Gatilho.Carregando);
        }

        private void LerBotao()
        {
            if (acaoInvestida == null || definicao == null)
            {
                return;
            }

            var acao = acaoInvestida.action;
            var podeCarregar = Investida.Pronta && ItensDeCarga.ValorFinal >= 1f;
            if (Gatilho.Atualizar(acao.WasPressedThisFrame(), acao.IsPressed(), EntradaBloqueada, podeCarregar,
                    Time.deltaTime, definicao.TempoDeCarga))
            {
                TentarIniciar(Gatilho.Carga);
            }
        }

        // Faz o avanço do quadro. O tempo todo do quadro passa para a Investida, mesmo fora de um avanço (recarga).
        private void Avancar(float deltaTempo)
        {
            do
            {
                var passo = deltaTempo;
                if ((Investida.RicochetesRestantes > 0 || ParedeEnsanguentada != null) && Investida.EmAndamento)
                {
                    passo = Mathf.Min(passo, PassoComRicochete / Investida.Velocidade.magnitude);
                }

                deltaTempo -= passo;
                var deslocamento = Investida.Atualizar(passo, RitmoDaRecarga.ValorFinal);
                if (deslocamento != Vector3.zero)
                {
                    Mover(deslocamento);
                }
            }
            while (deltaTempo > 0f);
        }

        private void Mover(Vector3 deslocamento)
        {
            var inicio = transform.position;
            while (true)
            {
                _batidas.Clear();
                _obstaculosBatidos.Clear();
                _indiceDoObstaculo = -1;
                AplicandoInvestida = true;
                _controlador.Move(deslocamento);
                AplicandoInvestida = false;
                if (!TratarBatidas())
                {
                    break;
                }

                // O inimigo que morreu parou ou desviou este passo: repete do começo, agora sem ele no caminho.
                transform.position = inicio;
                Physics.SyncTransforms();
            }

            foreach (var (colisor, posicao) in _obstaculosBatidos)
            {
                if (colisor != null)
                {
                    Bateu?.Invoke(colisor, posicao);
                }
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit batida)
        {
            if (!AplicandoInvestida)
            {
                return;
            }

            var inimigo = batida.collider.GetComponentInParent<VidaDoInimigo>();
            if (inimigo == null)
            {
                _obstaculosBatidos.Add((batida.collider, transform.position));

                // Um Move pode bater em mais de um obstáculo (ex.: o chão e a parede): vale a batida mais de frente.
                if (_indiceDoObstaculo >= 0)
                {
                    var anterior = _batidas[_indiceDoObstaculo].Normal;
                    if (Vector3.Dot(batida.normal, transform.forward) >= Vector3.Dot(anterior, transform.forward))
                    {
                        return;
                    }

                    _batidas.RemoveAt(_indiceDoObstaculo);
                }

                _indiceDoObstaculo = _batidas.Count;
            }

            _batidas.Add(new Batida(batida.collider, batida.point, batida.normal, inimigo));
        }

        // Trata as batidas do passo na ordem em que aconteceram, até um ricochete: o que veio depois dele só aconteceu
        // porque o personagem deslizou. Devolve true se um inimigo morto parou ou desviou o passo e já não faz mais isso.
        private bool TratarBatidas()
        {
            foreach (var batida in _batidas)
            {
                if (!batida.EmInimigo)
                {
                    if (Ricochetear(batida.Normal, batida.Colisor, batida.Ponto))
                    {
                        return false;
                    }

                    continue;
                }

                if (batida.Inimigo == null)
                {
                    continue;
                }

                var reacao = ReagirAoInimigo(batida.Inimigo, batida.Normal, batida.Colisor, out var liberou);
                // Quem escuta a morte pode ter cancelado a investida (ex.: fim da onda): nesse caso, ela para aqui.
                if (reacao == ReacaoAoInimigo.Atravessa && liberou && Investida.PodeBater)
                {
                    return true;
                }

                if (reacao == ReacaoAoInimigo.Ricocheteia)
                {
                    return false;
                }
            }

            return false;
        }

        private ReacaoAoInimigo ReagirAoInimigo(VidaDoInimigo inimigo, Vector3 normal, Collider colisor, out bool liberou)
        {
            liberou = false;
            var reacao = _acertos.Tocar(inimigo, normal, CalcularDano());
            if (reacao == ReacaoAoInimigo.Ricocheteia)
            {
                RegistrarRicochete(colisor);
            }
            else if (reacao == ReacaoAoInimigo.Atravessa)
            {
                liberou = DeixarDeColidir(inimigo, colisor);
            }

            return reacao;
        }

        // Faz o personagem deixar de colidir com um inimigo morto. Devolve true se isso liberou o colisor tocado. Se ele já
        // estava liberado, ou se não deu para liberar, devolve false, para o passo não se repetir sem fim.
        private bool DeixarDeColidir(VidaDoInimigo inimigo, Collider tocado)
        {
            var jaLiberado = Colide(tocado) && Physics.GetIgnoreCollision(_controlador, tocado);

            // Quem escuta a morte pode já ter destruído o inimigo, só o componente dele ou só o colisor.
            if (inimigo != null)
            {
                foreach (var colisor in inimigo.GetComponentsInChildren<Collider>())
                {
                    // Um filho com a própria vida é outro inimigo.
                    if (Colide(colisor) && colisor.GetComponentInParent<VidaDoInimigo>() == inimigo)
                    {
                        Physics.IgnoreCollision(_controlador, colisor);
                    }
                }
            }

            if (!Colide(tocado))
            {
                return true;
            }

            Physics.IgnoreCollision(_controlador, tocado);
            return !jaLiberado && Physics.GetIgnoreCollision(_controlador, tocado);
        }

        private static bool Colide(Collider colisor) =>
            colisor != null && colisor.enabled && !colisor.isTrigger && colisor.gameObject.activeInHierarchy;

        /// <summary>
        /// Trata o contato com um inimigo que andou até o personagem durante a investida. Os contatos causados pelo avanço
        /// do personagem já são tratados por este componente.
        /// </summary>
        /// <param name="inimigo">O inimigo tocado.</param>
        /// <param name="normal">Para onde a superfície do inimigo aponta (para fora dele).</param>
        /// <param name="colisor">Colisor do inimigo que tocou o personagem. Pode ser nulo.</param>
        /// <returns>O que a investida faz; <see cref="ReacaoAoInimigo.Ignora"/> fora de uma investida. Se for
        /// <see cref="ReacaoAoInimigo.Atravessa"/>, o personagem deixa de colidir com o inimigo.</returns>
        /// <exception cref="ArgumentNullException">Se o inimigo for nulo durante uma investida.</exception>
        /// <exception cref="ArgumentException">Se a normal não for finita durante uma investida.</exception>
        public ReacaoAoInimigo TocarInimigo(VidaDoInimigo inimigo, Vector3 normal, Collider colisor) =>
            Investida.EmAndamento ? ReagirAoInimigo(inimigo, normal, colisor, out _) : ReacaoAoInimigo.Ignora;

        /// <summary>
        /// O dano que um acerto causaria agora: usa a velocidade e a carga da última investida que começou e o tamanho
        /// atual. É zero antes da primeira, sem definição ou com valores inválidos nela.
        /// </summary>
        public float CalcularDano()
        {
            if (definicao == null)
            {
                return 0f;
            }

            try
            {
                var tamanho = _corpo != null ? _corpo.Tamanho.ValorFinal : transform.localScale.y;
                return definicao.ParametrosDeDano.Calcular(tamanho, _velocidadeNoInicio, _bonusDaCarga);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos para o dano em {definicao.name} ({erro.Message}); a investida não causa dano.", this);
                return 0f;
            }
        }

        /// <summary>
        /// Tenta ricochetear num obstáculo que andou até o personagem (ex.: um carrinho) durante a investida.
        /// </summary>
        /// <param name="normal">Para onde o obstáculo empurra o personagem.</param>
        /// <param name="colisor">Colisor do obstáculo.</param>
        /// <returns><c>true</c> se a investida ricocheteou.</returns>
        public bool TentarRicochetear(Vector3 normal, Collider colisor) =>
            Investida.EmAndamento && Ricochetear(normal, colisor, null);

        /// <summary>Indica se a investida em andamento já ricocheteou neste colisor.</summary>
        public bool RicocheteouEm(Collider colisor) => Investida.EmAndamento && _ondeRicocheteou.Contains(colisor);

        /// <summary>
        /// Diz se o ponto batido de uma superfície tem sangue (quem liga é o <c>SangueDoJogador</c>). Nulo: nenhuma
        /// parede está ensanguentada.
        /// </summary>
        public Func<Collider, Vector3, bool> ParedeEnsanguentada { get; set; }

        /// <summary>
        /// Indica se uma batida numa superfície dá ricochete grátis: o ponto batido já tinha sangue
        /// (<see cref="ParedeEnsanguentada"/>). A batida que suja uma parede limpa ainda é um ricochete normal.
        /// </summary>
        /// <param name="colisor">A superfície batida.</param>
        /// <param name="ponto">O ponto batido, no mundo.</param>
        public bool RicocheteGratis(Collider colisor, Vector3 ponto) =>
            colisor != null && ParedeEnsanguentada != null && ParedeEnsanguentada(colisor, ponto);

        // Sem ponto (ex.: um carrinho que andou até o personagem), nunca é grátis.
        private bool Ricochetear(Vector3 normal, Collider colisor, Vector3? ponto)
        {
            var gratis = ponto.HasValue && RicocheteGratis(colisor, ponto.Value);
            if (!Investida.TentarRicochetear(normal, gratis))
            {
                return false;
            }

            RegistrarRicochete(colisor);
            return true;
        }

        private void RegistrarRicochete(Collider colisor)
        {
            if (colisor != null)
            {
                _ondeRicocheteou.Add(colisor);
            }

            transform.rotation = Quaternion.LookRotation(Investida.Velocidade, Vector3.up);
        }

        /// <summary>Descarta a carga sem disparar nem gastar a recarga (ex.: o personagem levou uma batida).</summary>
        public void CancelarCarga()
        {
            Gatilho.Cancelar();
            AjustarPes(false);
        }

        /// <summary>Tenta começar uma investida sem carga agora (chamada direta, ex.: testes pela CLI).</summary>
        /// <returns><c>true</c> se a investida começou.</returns>
        public bool TentarIniciar() => TentarIniciar(0f);

        /// <summary>Tenta começar uma investida agora (botão ou chamada direta, ex.: testes pela CLI).</summary>
        /// <param name="carga">Quanto ela está carregada, de 0 a 1. Sem itens de carga, não muda nada.</param>
        /// <returns><c>true</c> se a investida começou.</returns>
        public bool TentarIniciar(float carga)
        {
            if (definicao == null || _movimento == null || _movimento.Velocidade == null || Duracao == null)
            {
                return false;
            }

            var direcao = Investida.CalcularDirecao(_movimento.LerEntrada(), transform.forward, CalculadoraDeMovimento.EntradaMinima);
            var ricochetes = Mathf.FloorToInt(Ricochetes.ValorFinal);
            var velocidade = _movimento.Velocidade.ValorFinal;
            if (!Investida.TentarIniciar(direcao, velocidade, CalcularParametros(carga), ricochetes))
            {
                return false;
            }

            _velocidadeNoInicio = velocidade;
            _bonusDaCarga = GatilhoDaInvestida.Bonus(carga, ItensDeCarga.ValorFinal);
            _acertos.Reiniciar();
            _ondeRicocheteou.Clear();
            transform.rotation = Quaternion.LookRotation(direcao, Vector3.up);
            AjustarSuspensao(true);
            return true;
        }

        /// <summary>Os valores que uma investida teria agora: os da definição com os bônus e a carga.</summary>
        /// <param name="carga">Quanto ela está carregada, de 0 a 1 (valores fora da faixa são limitados).</param>
        /// <remarks>A carga entra como um modificador da duração que só existe durante esta conta.</remarks>
        public ParametrosDeInvestida CalcularParametros(float carga)
        {
            // As bases são lidas de novo, para um ajuste do asset no Inspector valer na próxima investida.
            var parametros = definicao.Parametros;
            Recarga.ValorBase = parametros.Recarga;
            Duracao.ValorBase = parametros.Duracao;

            var bonus = GatilhoDaInvestida.Bonus(carga, ItensDeCarga.ValorFinal);
            var daCarga = new Modificador(bonus, TipoModificador.PercentualMultiplicativo, origem: this);
            Duracao.AdicionarModificador(daCarga);
            var duracao = Duracao.ValorFinal;
            Duracao.RemoverModificador(daCarga);
            return new ParametrosDeInvestida(parametros.MultiplicadorDeVelocidade, duracao, Recarga.ValorFinal);
        }

        private void AjustarPes(bool travar)
        {
            if (travar == _travouOsPes)
            {
                return;
            }

            _travouOsPes = travar;
            _movimento.SoGirar = travar;
        }

        // Só escreve em MovimentoDoJogador.Suspenso no início e no fim da investida, para não
        // apagar a cada quadro uma suspensão pedida por outro sistema.
        private void AjustarSuspensao(bool suspender)
        {
            if (suspender == _suspendeuMovimento)
            {
                return;
            }

            _suspendeuMovimento = suspender;
            _movimento.Suspenso = suspender;
        }
    }
}
