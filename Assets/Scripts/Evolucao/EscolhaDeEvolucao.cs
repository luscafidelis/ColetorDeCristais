using System;
using System.Collections.Generic;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Partida;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Escolhas ao subir de nível: com uma escolha pendente (<see cref="ProgressoDeExperiencia"/>), para o jogo,
    /// mostra as ofertas no <see cref="PainelDeEscolha"/>, aplica a escolhida e continua.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Roda antes da investida e da partida (<see cref="DefaultExecutionOrderAttribute"/>), logo depois das
    /// coletas do passo de física.</item>
    /// <item>A pausa (<see cref="PausaDoJogo"/>) não desliga os controles do jogador. O botão da investida fica
    /// bloqueado durante a escolha e só volta no quadro seguinte ao fechamento, para confirmar não disparar nada.</item>
    /// <item>Com a pausa do jogador aberta (<see cref="PausaDaPartida"/>), nenhuma escolha abre.</item>
    /// <item>No quadro em que a pausa começa, ainda passa tempo. Por isso, a partida também confere
    /// <see cref="SegurandoAPartida"/>: uma escolha pendente vem antes do fim da onda. A derrota vem antes da
    /// escolha e fecha o painel.</item>
    /// <item>Escolhas em fila aparecem uma depois da outra, sem o jogo voltar no meio.</item>
    /// <item>Sem nenhuma opção, ou com um erro ao mostrar as ofertas, a escolha pendente é descartada com um registro
    /// no Console: o jogo nunca fica parado sem painel.</item>
    /// </list>
    /// </remarks>
    [DefaultExecutionOrder(-20)]
    [RequireComponent(typeof(ControladorDaPartida))]
    public class EscolhaDeEvolucao : MonoBehaviour
    {
        [Tooltip("Fonte da tela de ofertas. Sem ela, vale a fonte da HUD, com um aviso.")]
        [SerializeField] private Font fonte;

        private readonly PausaDoJogo _pausa = new PausaDoJogo();
        private readonly Random _sorteio = new Random();
        private readonly List<OpcaoDeEvolucao> _opcoes = new List<OpcaoDeEvolucao>();
        private ControladorDaPartida _partida;
        private ExperienciaDoJogador _experiencia;
        private ColetorDoJogador _coletor;
        private InvestidaDoJogador _investida;
        private PausaDaPartida _pausaDoJogador;
        private PainelDeEscolha _painel;
        private int _quadroDoFechamento = -1;

        /// <summary>
        /// Uma oferta foi escolhida, depois dos efeitos. Um erro em quem escuta vai para o Console, e o jogo continua.
        /// </summary>
        public event Action<OpcaoDeEvolucao> OfertaAplicada;

        /// <summary>As opções na tela (vazia sem uma escolha aberta).</summary>
        public IReadOnlyList<OpcaoDeEvolucao> Opcoes => _opcoes;

        /// <summary>Indica se há uma escolha na tela.</summary>
        public bool Aberta => _opcoes.Count > 0;

        /// <summary>Painel das ofertas (nulo se o componente não puder funcionar).</summary>
        public PainelDeEscolha Painel => _painel;

        /// <summary>Indica se há uma escolha pendente, que precisa vir antes do tempo e do fim da onda.</summary>
        public bool SegurandoAPartida => isActiveAndEnabled && _painel != null && Progresso.EscolhasPendentes > 0;

        /// <summary>
        /// Indica se há uma escolha na tela, pendente ou fechada neste quadro: nada mais pode pausar o jogo. Volta a ser
        /// falso no quadro seguinte ao fechamento, junto com o botão do Bote.
        /// </summary>
        public bool Ocupada => Aberta || SegurandoAPartida || _quadroDoFechamento >= 0;

        private ProgressoDeExperiencia Progresso => _experiencia.Progresso;

        // Numa onda ou na luta com um chefe.
        private bool EmJogo => _partida.Ciclo != null && _partida.Ciclo.EmJogo;

        private void Awake()
        {
            _partida = GetComponent<ControladorDaPartida>();
            _pausaDoJogador = GetComponent<PausaDaPartida>();
            var jogador = _partida.Jogador;
            if (jogador != null)
            {
                _experiencia = jogador.GetComponent<ExperienciaDoJogador>();
                _coletor = jogador.GetComponent<ColetorDoJogador>();
                _investida = jogador.GetComponent<InvestidaDoJogador>();
            }

            if (_experiencia == null || _experiencia.Definicao == null || _coletor == null)
            {
                Debug.LogError($"{name}: as escolhas precisam de um jogador com ColetorDoJogador e ExperienciaDoJogador com definição; elas não vão funcionar.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            // Depois do Awake de todos: o progresso já existe, se a definição for válida.
            if (_experiencia.Progresso == null)
            {
                enabled = false;
                return;
            }

            if (fonte == null)
            {
                Debug.LogWarning($"{name}: a tela de ofertas não tem fonte; vai usar a da HUD.", this);
            }

            _painel = PainelDeEscolha.Criar(transform, fonte);
            _painel.Escolhida += indice => Escolher(indice);
        }

        private void OnDisable()
        {
            Fechar();
            LiberarEntrada();
        }

        private void Update()
        {
            if (Aberta)
            {
                if (!EmJogo)
                {
                    Fechar(); // derrota
                }

                return;
            }

            if (_quadroDoFechamento >= 0 && Time.frameCount > _quadroDoFechamento)
            {
                LiberarEntrada();
            }

            if (EmJogo && SegurandoAPartida && (_pausaDoJogador == null || !_pausaDoJogador.Aberta))
            {
                AbrirProxima();
            }
        }

        /// <summary>
        /// Aplica uma das opções na tela e passa para a próxima escolha ou volta ao jogo. Chamado pelo painel; público
        /// para testes pela CLI.
        /// </summary>
        /// <param name="indice">Posição da opção na tela, a partir de zero.</param>
        /// <returns><c>false</c> se não havia escolha aberta, se o índice não existe ou se o jogo já parou (ex.: derrota).</returns>
        public bool Escolher(int indice)
        {
            if (indice < 0 || indice >= _opcoes.Count)
            {
                return false;
            }

            if (!EmJogo)
            {
                Fechar();
                return false;
            }

            var escolhida = _opcoes[indice];
            _opcoes.Clear();
            // Desconta antes de aplicar: nenhum erro de um efeito pode repetir a escolha nem deixar o jogo parado.
            Progresso.ConcluirEscolha();
            try
            {
                Debug.Log($"Oferta escolhida: {escolhida.Nome}.", this);
                _coletor.AplicarEfeitos(escolhida.Efeitos);
                OfertaAplicada?.Invoke(escolhida);
            }
            catch (Exception excecao)
            {
                Debug.LogException(excecao, this);
            }

            AbrirProxima();
            return true;
        }

        /// <summary>Mostra estas opções em vez de sortear, para conferir os cartazes pela CLI. Precisa de uma escolha aberta.</summary>
        /// <param name="opcoes">Opções a mostrar (pelo menos uma, sem nulos).</param>
        /// <returns><c>false</c> se não havia escolha aberta ou opções.</returns>
        public bool TrocarOpcoes(IReadOnlyList<OpcaoDeEvolucao> opcoes)
        {
            if (!Aberta || opcoes == null || opcoes.Count == 0)
            {
                return false;
            }

            _opcoes.Clear();
            _opcoes.AddRange(opcoes);
            _painel.Mostrar(Progresso.NivelDaEscolha, _opcoes);
            return true;
        }

        // Mostra a próxima escolha pendente que tiver opções; sem nenhuma, volta ao jogo.
        private void AbrirProxima()
        {
            while (EmJogo && Progresso.EscolhasPendentes > 0)
            {
                try
                {
                    if (SortearOpcoes())
                    {
                        _painel.Mostrar(Progresso.NivelDaEscolha, _opcoes);
                        BloquearEntrada();
                        _pausa.Pausar();
                        return;
                    }

                    Debug.LogWarning($"{name}: nenhuma opção pode ser oferecida; a escolha do nível {Progresso.NivelDaEscolha} foi descartada.", this);
                }
                catch (Exception excecao)
                {
                    Debug.LogException(excecao, this);
                }

                _opcoes.Clear();
                Progresso.ConcluirEscolha();
            }

            Fechar();
        }

        private bool SortearOpcoes()
        {
            _opcoes.Clear();
            var definicao = _experiencia.Definicao;
            var disponiveis = definicao.Disponiveis(_coletor);
            foreach (var indice in SorteioDeOpcoes.Sortear(disponiveis.Count, definicao.OpcoesPorEscolha, _sorteio))
            {
                _opcoes.Add(disponiveis[indice]);
            }

            return Aberta;
        }

        private void Fechar()
        {
            _opcoes.Clear();
            if (_painel != null)
            {
                _painel.Esconder();
            }

            if (_pausa.Ativa)
            {
                _pausa.Retomar();
                _quadroDoFechamento = Time.frameCount;
            }
        }

        private void BloquearEntrada()
        {
            _quadroDoFechamento = -1;
            if (_investida != null)
            {
                _investida.BloquearEntrada(this);
            }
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
