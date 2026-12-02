using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Valores do faxineiro, guardados como asset (ScriptableObject) e ajustáveis no Inspector.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Faxineiro</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Faxineiro", menuName = "Coletor de Cristais/Definição de Faxineiro")]
    public class DefinicaoFaxineiro : ScriptableObject
    {
        [Tooltip("Velocidade da ronda, em metros por segundo.")]
        [Min(0f)]
        [SerializeField] private float velocidade = 1.5f;

        [Tooltip("Distância que ele deixa até o que está à frente antes de virar, em metros.")]
        [Min(0f)]
        [SerializeField] private float folgaParaVirar = 0.1f;

        [Tooltip("Segundos que o corpo fica caído depois da animação de morrer, antes de sumir.")]
        [Min(0f)]
        [SerializeField] private float tempoCaido = 1f;

        [Header("Toque")]
        [Tooltip("Maior espaço entre o faxineiro e o Carniça, em metros, que ainda conta como toque.")]
        [Min(0f)]
        [SerializeField] private float alcanceDoToque = 0.15f;

        [Tooltip("Quanto a batida do faxineiro tira do tamanho do Carniça.")]
        [Min(0f)]
        [SerializeField] private float danoDoToque = 1f / 12f;

        [Tooltip("Distância, em metros, que a batida do faxineiro joga o Carniça para trás.")]
        [Min(0f)]
        [SerializeField] private float distanciaDoTranco = 1.5f;

        [Tooltip("Menor tamanho do Carniça que come o faxineiro só de encostar.")]
        [Min(0.01f)]
        [SerializeField] private float tamanhoParaComer = 1.5f;

        /// <summary>Velocidade da ronda, em metros por segundo.</summary>
        public float Velocidade => velocidade;

        /// <summary>Distância que ele deixa até o que está à frente antes de virar, em metros.</summary>
        public float FolgaParaVirar => folgaParaVirar;

        /// <summary>Segundos que o corpo fica caído depois da animação de morrer.</summary>
        public float TempoCaido => tempoCaido;

        /// <summary>Maior espaço entre as bordas que ainda conta como toque, em metros.</summary>
        public float AlcanceDoToque => alcanceDoToque;

        /// <summary>Quanto a batida do faxineiro tira do tamanho do Carniça.</summary>
        public float DanoDoToque => danoDoToque;

        /// <summary>Distância do tranco da batida do faxineiro, em metros.</summary>
        public float DistanciaDoTranco => distanciaDoTranco;

        /// <summary>Menor tamanho do Carniça que come o faxineiro só de encostar.</summary>
        public float TamanhoParaComer => tamanhoParaComer;
    }
}
