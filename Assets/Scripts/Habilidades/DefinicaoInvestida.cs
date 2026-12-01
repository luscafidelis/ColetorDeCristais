using UnityEngine;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Valores da investida, guardados como asset (ScriptableObject) e ajustáveis no Inspector.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Investida</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Investida", menuName = "Coletor de Cristais/Definição de Investida")]
    public class DefinicaoInvestida : ScriptableObject
    {
        [Tooltip("Velocidade da investida = velocidade de movimento atual × este valor. Bônus de velocidade aumentam a investida.")]
        [Min(0.01f)]
        [SerializeField] private float multiplicadorDeVelocidade = 5f;

        [Tooltip("Duração da investida, em segundos.")]
        [Min(0.01f)]
        [SerializeField] private float duracao = 0.25f;

        [Tooltip("Tempo até poder usar de novo, em segundos, contado a partir do início da investida.")]
        [Min(0f)]
        [SerializeField] private float recarga = 5f;

        [Tooltip("Menor recarga possível, em segundos, por mais reduções que o personagem tenha.")]
        [Min(0f)]
        [SerializeField] private float recargaMinima = 0.5f;

        [Tooltip("Segundos segurando o botão até a carga ficar cheia (só com itens de carga).")]
        [Min(0f)]
        [SerializeField] private float tempoDeCarga = 1f;

        [Tooltip("Dano de um acerto com o tamanho e a velocidade de referência, sem carga.")]
        [Min(0.01f)]
        [SerializeField] private float danoDeReferencia = 1f;

        [Tooltip("Tamanho em que vale o dano de referência. O dano acompanha a raiz do tamanho.")]
        [Min(0.01f)]
        [SerializeField] private float tamanhoDeReferencia = 1f / 3f;

        [Tooltip("Velocidade de movimento, em m/s, em que vale o dano de referência. O dano acompanha a velocidade.")]
        [Min(0.01f)]
        [SerializeField] private float velocidadeDeReferencia = 3.5f;

        /// <summary>Menor recarga possível, em segundos. Nunca é maior que a recarga do asset.</summary>
        public float RecargaMinima => Mathf.Min(recargaMinima, recarga);

        /// <summary>Segundos segurando o botão até a carga ficar cheia.</summary>
        public float TempoDeCarga => tempoDeCarga;

        /// <summary>Os valores do asset.</summary>
        /// <exception cref="System.ArgumentException">Se algum valor for inválido.</exception>
        public ParametrosDeInvestida Parametros => new ParametrosDeInvestida(multiplicadorDeVelocidade, duracao, recarga);

        /// <summary>Os valores do dano.</summary>
        /// <exception cref="System.ArgumentException">Se algum valor do dano for inválido.</exception>
        public ParametrosDeDanoDaInvestida ParametrosDeDano =>
            new ParametrosDeDanoDaInvestida(danoDeReferencia, tamanhoDeReferencia, velocidadeDeReferencia);
    }
}
