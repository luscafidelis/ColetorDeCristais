using System;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// O sangue do chão no Carniça: enquanto o centro dele está sobre o sangue, a recarga do Bote passa mais rápido.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A cada quadro, <see cref="Conferir"/> pergunta ao <see cref="SangueNoChao"/> se há sangue sob o centro do
    /// Carniça e põe ou tira um modificador só no <see cref="InvestidaDoJogador.RitmoDaRecarga"/>
    /// (<see cref="RecargaNaPoca"/>). Uma poça ou várias dão o mesmo efeito, e as pontes entre poças também contam.</item>
    /// <item>O ritmo vem da <see cref="DefinicaoSangue"/> do <see cref="SangueNoChao"/>.</item>
    /// <item>Desligado, tira o modificador.</item>
    /// <item>Sem <see cref="SangueNoChao"/>, sem definição ou com o ritmo inválido, registra um erro e se desliga.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(InvestidaDoJogador))]
    public class SangueDoJogador : MonoBehaviour
    {
        [Tooltip("O sangue do chão do nível.")]
        [SerializeField] private SangueNoChao sangue;

        private InvestidaDoJogador _investida;
        private Modificador _modificador;

        /// <summary>O sangue do chão do nível.</summary>
        public SangueNoChao Sangue => sangue;

        /// <summary>Indica se o centro do Carniça estava sobre o sangue na última conferência.</summary>
        public bool NoSangue { get; private set; }

        private void Awake()
        {
            _investida = GetComponent<InvestidaDoJogador>();
            if (sangue == null || sangue.Definicao == null)
            {
                Debug.LogError($"{name}: falta o sangue do chão ou a definição dele; a poça não acelera a recarga.", this);
                enabled = false;
                return;
            }

            try
            {
                _modificador = RecargaNaPoca.CriarModificador(sangue.Definicao.RitmoDaRecargaNaPoca, this);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valor do sangue inválido em {sangue.Definicao.name}: {erro.Message}", this);
                enabled = false;
            }
        }

        private void Update() => Conferir();

        private void OnDisable() => Sair();

        /// <summary>
        /// Confere se o centro do Carniça está sobre o sangue e põe ou tira o modificador da recarga. Público para testes
        /// pela CLI.
        /// </summary>
        public void Conferir()
        {
            if (_modificador == null)
            {
                return;
            }

            var agora = sangue.Contem(transform.position);
            if (agora == NoSangue)
            {
                return;
            }

            if (agora)
            {
                _investida.RitmoDaRecarga.AdicionarModificador(_modificador);
                NoSangue = true;
            }
            else
            {
                Sair();
            }
        }

        private void Sair()
        {
            if (NoSangue && _investida != null)
            {
                _investida.RitmoDaRecarga.RemoverModificador(_modificador);
            }

            NoSangue = false;
        }
    }
}
