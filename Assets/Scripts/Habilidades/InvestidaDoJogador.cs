using System.Collections.Generic;
using ColetorDeCristais.Atributos;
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
    /// <item><b>Carga:</b> com algum item de carga, segurar o botão carrega e soltar dispara. Carregando, o personagem
    /// fica parado e só gira. A carga aumenta a duração, então cada ricochete recomeça a distância já aumentada.</item>
    /// <item><b>Ricochete:</b> qualquer superfície vertical sólida serve (paredes, peças do mercado, carrinhos). Com
    /// ricochetes, o avanço do quadro é dividido em passos curtos, para a batida não deslizar muito pela superfície
    /// antes de mudar a direção. Sem ricochetes, o avanço é um passo só e a parede o segura.</item>
    /// <item><see cref="EntradaBloqueada"/> ignora o botão sem desligar o componente: desligar cancelaria a investida
    /// em andamento, e o personagem cairia se estivesse sobre um vão.</item>
    /// </list>
    /// </remarks>
    [DefaultExecutionOrder(-10)]
    [RequireComponent(typeof(CharacterController), typeof(MovimentoDoJogador))]
    public class InvestidaDoJogador : MonoBehaviour
    {
        // Maior passo do avanço com ricochetes, em metros.
        private const float PassoComRicochete = 0.1f;

        // Só evita um número que não caiba num inteiro; na prática, não limita os ricochetes.
        private const float MaximoDeRicochetes = 1 << 20;

        [Tooltip("Ação da investida (botão). No projeto: InputSystem_Actions > Player/Investida.")]
        [SerializeField] private InputActionReference acaoInvestida;

        [Tooltip("Valores da investida (asset DefinicaoInvestida).")]
        [SerializeField] private DefinicaoInvestida definicao;

        private CharacterController _controlador;
        private MovimentoDoJogador _movimento;
        private bool _suspendeuMovimento;
        private bool _travouOsPes;
        private bool _bateu;
        private Vector3 _normalDaBatida;
        private Collider _colisorDaBatida;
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
        /// quando <see cref="EmInvestida"/> já ficou falso.
        /// </summary>
        public bool AplicandoInvestida { get; private set; }

        /// <summary>Libera a investida (chamado pelo efeito do item coletável).</summary>
        public void Liberar() => Investida.Liberar();

        private void Awake()
        {
            _controlador = GetComponent<CharacterController>();
            _movimento = GetComponent<MovimentoDoJogador>();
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
                if (Investida.RicochetesRestantes > 0 && Investida.EmAndamento)
                {
                    passo = Mathf.Min(passo, PassoComRicochete / Investida.Velocidade.magnitude);
                }

                deltaTempo -= passo;
                var deslocamento = Investida.Atualizar(passo);
                if (deslocamento != Vector3.zero)
                {
                    Mover(deslocamento);
                }
            }
            while (deltaTempo > 0f);
        }

        private void Mover(Vector3 deslocamento)
        {
            _bateu = false;
            AplicandoInvestida = true;
            _controlador.Move(deslocamento);
            AplicandoInvestida = false;
            if (_bateu)
            {
                Ricochetear(_normalDaBatida, _colisorDaBatida);
            }
        }

        private void OnControllerColliderHit(ControllerColliderHit batida)
        {
            // Um Move pode bater em mais de uma coisa (ex.: o chão e a parede): vale a batida mais de frente.
            if (AplicandoInvestida
                && (!_bateu || Vector3.Dot(batida.normal, transform.forward) < Vector3.Dot(_normalDaBatida, transform.forward)))
            {
                _bateu = true;
                _normalDaBatida = batida.normal;
                _colisorDaBatida = batida.collider;
            }
        }

        /// <summary>
        /// Tenta ricochetear num obstáculo que andou até o personagem (ex.: um carrinho) durante a investida.
        /// </summary>
        /// <param name="normal">Para onde o obstáculo empurra o personagem.</param>
        /// <param name="colisor">Colisor do obstáculo.</param>
        /// <returns><c>true</c> se a investida ricocheteou.</returns>
        public bool TentarRicochetear(Vector3 normal, Collider colisor) =>
            Investida.EmAndamento && Ricochetear(normal, colisor);

        /// <summary>Indica se a investida em andamento já ricocheteou neste colisor.</summary>
        public bool RicocheteouEm(Collider colisor) => Investida.EmAndamento && _ondeRicocheteou.Contains(colisor);

        private bool Ricochetear(Vector3 normal, Collider colisor)
        {
            if (!Investida.TentarRicochetear(normal))
            {
                return false;
            }

            if (colisor != null)
            {
                _ondeRicocheteou.Add(colisor);
            }

            transform.rotation = Quaternion.LookRotation(Investida.Velocidade, Vector3.up);
            return true;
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
            if (!Investida.TentarIniciar(direcao, _movimento.Velocidade.ValorFinal, CalcularParametros(carga), ricochetes))
            {
                return false;
            }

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

            var bonus = Mathf.Clamp01(carga) * GatilhoDaInvestida.BonusMaximo(ItensDeCarga.ValorFinal);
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
