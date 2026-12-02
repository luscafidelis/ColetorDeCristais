using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Valores do reaparecimento dos faxineiros (<see cref="ReaparecimentoDosFaxineiros"/>), guardados como asset
    /// (ScriptableObject) e ajustáveis no Inspector. Crie pelo menu
    /// <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Reaparecimento</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "ReaparecimentoDosFaxineiros", menuName = "Coletor de Cristais/Definição de Reaparecimento")]
    public class DefinicaoReaparecimento : ScriptableObject
    {
        [Tooltip("O prefab do faxineiro (com Faxineiro e CapsuleCollider).")]
        [SerializeField] private GameObject prefab;

        [Tooltip("A primeira onda em que eles reaparecem.")]
        [Min(1)]
        [SerializeField] private int primeiraOnda = 2;

        [Tooltip("Segundos de onda entre um faxineiro e o próximo.")]
        [Min(0.01f)]
        [SerializeField] private float intervalo = 20f;

        [Tooltip("Quantos podem estar vivos ao mesmo tempo, no máximo.")]
        [Min(1)]
        [SerializeField] private int maximoDeVivos = 3;

        [Tooltip("Quanto, em metros, em volta do faxineiro também precisa ficar fora da tela ao reaparecer.")]
        [Min(0f)]
        [SerializeField] private float margemDaTela = 1f;

        [Tooltip("Espaço livre, em metros, em volta da cápsula do faxineiro no lugar em que ele reaparece.")]
        [Min(0f)]
        [SerializeField] private float folgaEmVolta = 0.1f;

        [Tooltip("Quantos lugares sortear, por quadro, antes de tentar de novo no quadro seguinte.")]
        [Min(1)]
        [SerializeField] private int tentativas = 200;

        /// <summary>O prefab do faxineiro.</summary>
        public GameObject Prefab => prefab;

        /// <summary>A primeira onda em que eles reaparecem.</summary>
        public int PrimeiraOnda => primeiraOnda;

        /// <summary>Segundos de onda entre um faxineiro e o próximo.</summary>
        public float Intervalo => intervalo;

        /// <summary>Quantos podem estar vivos ao mesmo tempo, no máximo.</summary>
        public int MaximoDeVivos => maximoDeVivos;

        /// <summary>Quanto em volta do faxineiro também precisa ficar fora da tela, em metros.</summary>
        public float MargemDaTela => margemDaTela;

        /// <summary>Espaço livre em volta da cápsula do faxineiro no lugar em que ele reaparece, em metros.</summary>
        public float FolgaEmVolta => folgaEmVolta;

        /// <summary>Quantos lugares sortear por quadro.</summary>
        public int Tentativas => tentativas;
    }
}
