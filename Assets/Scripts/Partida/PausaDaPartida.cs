using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Interface;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ColetorDeCristais.Partida
{
    /// <summary>
    /// Pausa do jogador: durante uma onda ou a luta com um chefe, o botão de pausa para o jogo e mostra os itens obtidos
    /// (<see cref="PainelDeItens"/>). O mesmo botão volta ao jogo.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Roda depois das ofertas e antes da investida e da partida (<see cref="DefaultExecutionOrderAttribute"/>).
    /// Com uma oferta aberta ou pendente, a pausa não abre. Com a pausa aberta, nenhuma oferta abre.</item>
    /// <item>A pausa (<see cref="PausaDoJogo"/>) não desliga os controles do jogador, porque isso cancelaria um Bote
    /// em andamento. O botão do Bote fica bloqueado e só volta no quadro seguinte ao fechamento.</item>
    /// <item>No quadro em que a pausa abre, ainda passa tempo. Por isso, a partida também confere
    /// <see cref="Aberta"/>: a onda não acaba com a pausa aberta. Uma derrota nesse quadro fecha a pausa.</item>
    /// <item>O botão só abre a pausa se o jogo (onda ou luta) já estava em andamento no quadro anterior. Assim, quando
    /// ele vale como "qualquer tecla" para passar do chefe, não pausa a onda que começa.</item>
    /// </list>
    /// </remarks>
    [DefaultExecutionOrder(-15)]
    [RequireComponent(typeof(ControladorDaPartida), typeof(AvisosDeItens))]
    public class PausaDaPartida : MonoBehaviour
    {
        [Tooltip("Ação do botão de pausa (Player/Pausar).")]
        [SerializeField] private InputActionReference acaoPausar;

        [Tooltip("Fonte da tela de pausa. Sem ela, vale a fonte da HUD, com um aviso.")]
        [SerializeField] private Font fonte;

        private readonly PausaDoJogo _pausa = new PausaDoJogo();
        private ControladorDaPartida _partida;
        private AvisosDeItens _avisos;
        private EscolhaDeEvolucao _escolha;
        private InvestidaDoJogador _investida;
        private OpcaoDeEvolucao _avisoLido;
        private bool _emJogoNoQuadroAnterior;
        private int _quadroDoFechamento = -1;

        /// <summary>Indica se a pausa está aberta.</summary>
        public bool Aberta => _pausa.Ativa;

        /// <summary>A tela de pausa.</summary>
        public PainelDeItens Painel { get; private set; }

        // Numa onda ou na luta com um chefe.
        private bool EmJogo => _partida.Ciclo != null && _partida.Ciclo.EmJogo;

        private void Awake()
        {
            _partida = GetComponent<ControladorDaPartida>();
            _avisos = GetComponent<AvisosDeItens>();
            _escolha = GetComponent<EscolhaDeEvolucao>();
            _investida = _partida.Jogador != null ? _partida.Jogador.GetComponent<InvestidaDoJogador>() : null;
            if (fonte == null)
            {
                Debug.LogWarning($"{name}: a tela de pausa não tem fonte; vai usar a da HUD.", this);
            }

            Painel = PainelDeItens.Criar(transform, fonte);
        }

        private void OnEnable()
        {
            if (acaoPausar != null)
            {
                acaoPausar.action.Enable();
            }
            else
            {
                Debug.LogWarning($"{name}: a ação de pausa não foi definida no Inspector.", this);
            }
        }

        private void OnDisable()
        {
            if (acaoPausar != null)
            {
                acaoPausar.action.Disable();
            }

            Fechar();
            LiberarEntrada();
        }

        private void Update() => Atualizar(acaoPausar != null && acaoPausar.action.WasPressedThisFrame());

        // O quadro inteiro, com o botão à parte, para os testes.
        private void Atualizar(bool apertou)
        {
            var emJogoAntes = _emJogoNoQuadroAnterior;
            _emJogoNoQuadroAnterior = EmJogo;

            if (Aberta)
            {
                if (apertou || !EmJogo) // o botão ou uma derrota
                {
                    Fechar();
                }

                return;
            }

            if (_quadroDoFechamento >= 0 && Time.frameCount > _quadroDoFechamento)
            {
                LiberarEntrada();
            }

            if (apertou && emJogoAntes)
            {
                Abrir();
            }
        }

        /// <summary>
        /// Para o jogo e mostra os itens: abre no item do cartaz lateral ou, sem ele, no último obtido. Público para
        /// testes pela CLI.
        /// </summary>
        /// <returns><c>false</c> se a pausa já estava aberta, fora de uma onda e da luta com um chefe ou com uma oferta aberta
        /// ou pendente.</returns>
        public bool Abrir()
        {
            if (Aberta || !isActiveAndEnabled || !EmJogo || (_escolha != null && _escolha.Ocupada))
            {
                return false;
            }

            _avisoLido = _avisos.Fila.Atual;
            Painel.Mostrar(_avisos.Historico, _avisoLido != null ? _avisoLido : _avisos.Historico.Ultimo);
            _quadroDoFechamento = -1;
            if (_investida != null)
            {
                _investida.BloquearEntrada(this);
            }

            _pausa.Pausar();
            return true;
        }

        /// <summary>
        /// Volta ao jogo. O cartaz lateral que estava na tela ao pausar sai, porque já foi lido. Sem efeito com a pausa
        /// fechada.
        /// </summary>
        public void Fechar()
        {
            if (!Aberta)
            {
                return;
            }

            // O jogo volta primeiro: um erro no painel ou nos avisos não o deixa parado.
            _pausa.Retomar();
            _quadroDoFechamento = Time.frameCount;
            if (Painel != null)
            {
                Painel.Esconder();
            }

            if (_avisoLido != null && ReferenceEquals(_avisoLido, _avisos.Fila.Atual))
            {
                _avisos.Fila.Dispensar();
            }

            _avisoLido = null;
        }

        private void LiberarEntrada()
        {
            _quadroDoFechamento = -1;
            if (_investida != null)
            {
                _investida.LiberarEntrada(this);
            }
        }
    }
}
