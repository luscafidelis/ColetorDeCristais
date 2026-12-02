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

        /// <summary>Velocidade da ronda, em metros por segundo.</summary>
        public float Velocidade => velocidade;

        /// <summary>Distância que ele deixa até o que está à frente antes de virar, em metros.</summary>
        public float FolgaParaVirar => folgaParaVirar;

        /// <summary>Segundos que o corpo fica caído depois da animação de morrer.</summary>
        public float TempoCaido => tempoCaido;
    }
}
