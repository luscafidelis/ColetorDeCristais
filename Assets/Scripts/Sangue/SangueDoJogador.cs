using System;
using System.Collections.Generic;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// O sangue do chão no Carniça: enquanto o centro dele está sobre o sangue, a recarga do Bote passa mais rápido e o
    /// chão fica escorregadio. Sujo de sangue, ele mancha as paredes e os móveis em que bate.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A cada quadro, <see cref="Conferir"/> pergunta ao <see cref="SangueNoChao"/> se há sangue sob o centro do
    /// Carniça. Uma poça ou várias dão o mesmo efeito, e as pontes entre poças também contam.</item>
    /// <item><b>Recarga:</b> no sangue, põe um modificador só no <see cref="InvestidaDoJogador.RitmoDaRecarga"/>
    /// (<see cref="RecargaNaPoca"/>); ao sair, tira.</item>
    /// <item><b>Escorregar:</b> no sangue, liga o <see cref="MovimentoDoJogador.Escorregar"/>; ao sair, o controle volta a
    /// ser imediato. Um tranco do <see cref="CorpoDoJogador"/> no sangue zera a velocidade do andar, que recomeça
    /// parado.</item>
    /// <item>O ritmo e a aceleração vêm da <see cref="DefinicaoSangue"/> do <see cref="SangueNoChao"/>.</item>
    /// <item><b>Sujo:</b> no sangue e por <see cref="DefinicaoSangue.TempoSujo"/> depois de sair, no tempo do jogo
    /// (<see cref="Sujo"/>). Sujo, cada batida do <see cref="CharacterController"/> numa parede ou num móvel (ver
    /// <see cref="MarcasDeSangue.PodeManchar"/>), andando, no Bote ou empurrado, vira uma mancha no ponto batido, com a
    /// <see cref="DefinicaoSangue.LarguraDaManchaDoCarnica"/> vezes a largura dele, se não houver outra da mesma superfície
    /// a menos de <see cref="DefinicaoSangue.EspacoEntreManchas"/>. As batidas do quadro são guardadas
    /// (<see cref="Tocar"/>) e só viram manchas no fim do quadro (<see cref="Manchar"/>, no <c>LateUpdate</c>): quem
    /// trata uma batida no mesmo quadro vê a parede como estava antes dela. Sem <see cref="Marcas"/>, não mancha
    /// nada.</item>
    /// <item><b>Ricochete grátis:</b> liga o <see cref="InvestidaDoJogador.ParedeEnsanguentada"/> ao
    /// <see cref="ManchadaAntesDoBote"/>: o Bote que bate num ponto manchado ricocheteia de graça, mas só se a mancha já
    /// existia quando ele começou. No fim de cada quadro fora de um Bote, guarda quantas manchas as <see cref="Marcas"/>
    /// já criaram. Assim, o Bote sujo que mancha uma parede limpa não ganha ricochete grátis nela no quadro seguinte,
    /// ainda empurrando; a mancha vale a partir do próximo Bote.</item>
    /// <item>Desligado, tira os dois efeitos.</item>
    /// <item>Sem <see cref="SangueNoChao"/>, sem definição ou com valores inválidos, registra um erro e se desliga.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(InvestidaDoJogador), typeof(MovimentoDoJogador))]
    public class SangueDoJogador : MonoBehaviour
    {
        [Tooltip("O sangue do chão do nível.")]
        [SerializeField] private SangueNoChao sangue;

        [Tooltip("As manchas de sangue nas paredes e nos móveis do nível (sem elas, o Carniça sujo não mancha nada).")]
        [SerializeField] private MarcasDeSangue marcas;

        private InvestidaDoJogador _investida;
        private MovimentoDoJogador _movimento;
        private CorpoDoJogador _corpo;
        private Modificador _modificador;
        private float _aceleracao;
        private CharacterController _controlador;
        private float _sujeira;
        private int _manchasAntesDoBote;
        private readonly List<(Collider Colisor, Vector3 Ponto, Vector3 Normal)> _toques =
            new List<(Collider, Vector3, Vector3)>();

        /// <summary>O sangue do chão do nível.</summary>
        public SangueNoChao Sangue => sangue;

        /// <summary>Indica se o centro do Carniça estava sobre o sangue na última conferência.</summary>
        public bool NoSangue { get; private set; }

        /// <summary>As manchas de sangue nas paredes e nos móveis do nível (pode ser nulo).</summary>
        public MarcasDeSangue Marcas => marcas;

        /// <summary>Indica se o Carniça está sujo de sangue: no sangue ou há pouco tempo fora dele.</summary>
        public bool Sujo => NoSangue || _sujeira > 0f;

        /// <summary>Indica se um ponto de uma superfície tem mancha de sangue (falso sem <see cref="Marcas"/>).</summary>
        /// <param name="colisor">A superfície.</param>
        /// <param name="ponto">O ponto, no mundo.</param>
        public bool TemManchaEm(Collider colisor, Vector3 ponto) => marcas != null && marcas.TemManchaEm(colisor, ponto);

        /// <summary>
        /// Indica se um ponto de uma superfície tem uma mancha que já existia quando o Bote em andamento começou (fora de
        /// um Bote: no fim do último quadro). Falso sem <see cref="Marcas"/>.
        /// </summary>
        /// <param name="colisor">A superfície.</param>
        /// <param name="ponto">O ponto, no mundo.</param>
        public bool ManchadaAntesDoBote(Collider colisor, Vector3 ponto) =>
            marcas != null && marcas.TemManchaEm(colisor, ponto, _manchasAntesDoBote);

        /// <summary>Quantas batidas do quadro esperam para virar manchas.</summary>
        public int ToquesGuardados => _toques.Count;

        private void Awake()
        {
            _investida = GetComponent<InvestidaDoJogador>();
            _investida.ParedeEnsanguentada = ManchadaAntesDoBote;
            _movimento = GetComponent<MovimentoDoJogador>();
            _corpo = GetComponent<CorpoDoJogador>();
            _controlador = GetComponent<CharacterController>();
            if (sangue == null || sangue.Definicao == null)
            {
                Debug.LogError($"{name}: falta o sangue do chão ou a definição dele; o sangue não muda nada no Carniça.",
                    this);
                enabled = false;
                return;
            }

            try
            {
                _modificador = RecargaNaPoca.CriarModificador(sangue.Definicao.RitmoDaRecargaNaPoca, this);
                _aceleracao = sangue.Definicao.AceleracaoNaPoca;
                if (float.IsNaN(_aceleracao) || float.IsInfinity(_aceleracao) || _aceleracao <= 0f)
                {
                    throw new ArgumentException("A aceleração no sangue precisa ser finita e maior que zero.");
                }
            }
            catch (ArgumentException erro)
            {
                _modificador = null;
                Debug.LogError($"{name}: valor do sangue inválido em {sangue.Definicao.name}: {erro.Message}", this);
                enabled = false;
            }
        }

        private void Update()
        {
            Conferir();
            Secar(Time.deltaTime);
        }

        private void LateUpdate()
        {
            Manchar();
            if (_investida != null && !_investida.EmInvestida)
            {
                _manchasAntesDoBote = marcas != null ? marcas.Criadas : 0;
            }
        }

        private void OnDisable()
        {
            Sair();
            _toques.Clear();
        }

        private void OnControllerColliderHit(ControllerColliderHit batida) =>
            Tocar(batida.collider, batida.point, batida.normal);

        /// <summary>
        /// Passa o tempo da sujeira: no sangue, ela volta ao <see cref="DefinicaoSangue.TempoSujo"/>; fora, diminui.
        /// Público para testes pela CLI.
        /// </summary>
        /// <param name="segundos">Tempo do quadro, no tempo do jogo.</param>
        public void Secar(float segundos)
        {
            if (NoSangue)
            {
                _sujeira = marcas != null && marcas.Manchas != null ? marcas.Definicao.TempoSujo : 0f;
            }
            else if (segundos > 0f)
            {
                _sujeira = Mathf.Max(0f, _sujeira - segundos);
            }
        }

        /// <summary>
        /// Guarda uma batida do Carniça para virar mancha no fim do quadro, se ele estiver sujo e a superfície puder ser
        /// manchada. Chamado pelo <c>OnControllerColliderHit</c>; público para testes pela CLI.
        /// </summary>
        /// <param name="colisor">O colisor batido.</param>
        /// <param name="ponto">O ponto da batida, no mundo.</param>
        /// <param name="normal">Para onde a superfície aponta no ponto batido.</param>
        /// <returns><c>true</c> se a batida foi guardada.</returns>
        public bool Tocar(Collider colisor, Vector3 ponto, Vector3 normal)
        {
            if (_modificador == null || marcas == null || marcas.Manchas == null || !Sujo
                || !MarcasDeSangue.PodeManchar(colisor, normal))
            {
                return false;
            }

            _toques.Add((colisor, ponto, normal));
            return true;
        }

        /// <summary>
        /// Transforma as batidas guardadas em manchas (chamado no fim de cada quadro; público para testes pela CLI).
        /// </summary>
        /// <returns>Quantas manchas novas apareceram.</returns>
        public int Manchar()
        {
            if (_toques.Count == 0)
            {
                return 0;
            }

            var novas = 0;
            if (marcas != null && marcas.Manchas != null)
            {
                var definicao = marcas.Definicao;
                var largura = definicao.LarguraDaManchaDoCarnica * LarguraDoCarnica();
                foreach (var (colisor, ponto, normal) in _toques)
                {
                    if (marcas.Manchar(colisor, ponto, normal, largura, definicao.EspacoEntreManchas) != null)
                    {
                        novas++;
                    }
                }
            }

            _toques.Clear();
            return novas;
        }

        // A largura do Carniça: o diâmetro do CharacterController com a escala dele.
        private float LarguraDoCarnica()
        {
            var escala = Mathf.Abs(transform.lossyScale.x);
            return _controlador != null ? 2f * _controlador.radius * escala : escala;
        }

        /// <summary>
        /// Confere se o centro do Carniça está sobre o sangue e liga ou desliga os efeitos. Público para testes pela CLI.
        /// </summary>
        public void Conferir()
        {
            if (_modificador == null)
            {
                return;
            }

            var agora = sangue.Contem(transform.position);
            if (agora != NoSangue)
            {
                if (agora)
                {
                    _investida.RitmoDaRecarga.AdicionarModificador(_modificador);
                    _movimento.Escorregar(_aceleracao);
                    NoSangue = true;
                }
                else
                {
                    Sair();
                }
            }

            if (NoSangue && _corpo != null && _corpo.EmTranco)
            {
                _movimento.ZerarVelocidade();
            }
        }

        private void Sair()
        {
            if (NoSangue)
            {
                if (_investida != null)
                {
                    _investida.RitmoDaRecarga.RemoverModificador(_modificador);
                }

                if (_movimento != null)
                {
                    _movimento.PararDeEscorregar();
                }
            }

            NoSangue = false;
        }
    }
}
