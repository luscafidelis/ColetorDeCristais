using System;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// O sangue do chão no Carniça: enquanto o centro dele está sobre o sangue, a recarga do Bote passa mais rápido e o
    /// chão fica escorregadio.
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
    /// <item>Desligado, tira os dois efeitos.</item>
    /// <item>Sem <see cref="SangueNoChao"/>, sem definição ou com valores inválidos, registra um erro e se desliga.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(InvestidaDoJogador), typeof(MovimentoDoJogador))]
    public class SangueDoJogador : MonoBehaviour
    {
        [Tooltip("O sangue do chão do nível.")]
        [SerializeField] private SangueNoChao sangue;

        private InvestidaDoJogador _investida;
        private MovimentoDoJogador _movimento;
        private CorpoDoJogador _corpo;
        private Modificador _modificador;
        private float _aceleracao;

        /// <summary>O sangue do chão do nível.</summary>
        public SangueNoChao Sangue => sangue;

        /// <summary>Indica se o centro do Carniça estava sobre o sangue na última conferência.</summary>
        public bool NoSangue { get; private set; }

        private void Awake()
        {
            _investida = GetComponent<InvestidaDoJogador>();
            _movimento = GetComponent<MovimentoDoJogador>();
            _corpo = GetComponent<CorpoDoJogador>();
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

        private void Update() => Conferir();

        private void OnDisable() => Sair();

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
