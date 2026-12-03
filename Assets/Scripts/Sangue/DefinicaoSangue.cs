using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// Valores do sangue (poças do chão), guardados como asset (ScriptableObject) e ajustáveis no Inspector. Crie pelo
    /// menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Sangue</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Sangue", menuName = "Coletor de Cristais/Definição de Sangue")]
    public class DefinicaoSangue : ScriptableObject
    {
        [Tooltip("Largura de uma poça deixada por quem tem escala 1, em metros. Quem é maior deixa uma poça maior.")]
        [Min(0.01f)]
        [SerializeField] private float larguraDaPoca = 1.2f;

        [Tooltip("Quanto a borda da poça varia em volta do raio, em fração dele (de 0 a menos de 0,5).")]
        [Range(0f, 0.49f)]
        [SerializeField] private float variacaoDaBorda = 0.15f;

        [Tooltip("Maior espaço, em metros, entre as bordas de duas poças da largura padrão que ainda as une por uma ponte.")]
        [Min(0.01f)]
        [SerializeField] private float folgaDaUniao = 0.5f;

        [Tooltip("Segundos para a poça crescer do zero ao tamanho (zero: aparece pronta).")]
        [Min(0f)]
        [SerializeField] private float tempoParaEspalhar = 0.5f;

        [Tooltip("Quantas vezes mais rápido a recarga do Bote passa com o centro do Carniça no sangue (1: sem efeito).")]
        [Min(0.01f)]
        [SerializeField] private float ritmoDaRecargaNaPoca = 4f;

        [Tooltip("No sangue, quanto a velocidade do Carniça pode mudar por segundo, em m/s² (menor: escorrega mais).")]
        [Min(0.01f)]
        [SerializeField] private float aceleracaoNaPoca = 6f;

        [Tooltip("Quanto de poça, em m² por segundo, um faxineiro vivo limpa ao passar por cima (zero: não limpa).")]
        [Min(0f)]
        [SerializeField] private float limpezaPorSegundo = 0.5f;

        /// <summary>Largura de uma poça na escala 1, em metros.</summary>
        public float LarguraDaPoca => larguraDaPoca;

        /// <summary>Quanto a borda varia em volta do raio, em fração dele.</summary>
        public float VariacaoDaBorda => variacaoDaBorda;

        /// <summary>Maior espaço entre as bordas de duas poças da largura padrão que ainda as une, em metros.</summary>
        public float FolgaDaUniao => folgaDaUniao;

        /// <summary>Segundos para a poça crescer do zero ao tamanho.</summary>
        public float TempoParaEspalhar => tempoParaEspalhar;

        /// <summary>Quantas vezes mais rápido a recarga do Bote passa com o centro do Carniça no sangue.</summary>
        public float RitmoDaRecargaNaPoca => ritmoDaRecargaNaPoca;

        /// <summary>No sangue, quanto a velocidade do Carniça pode mudar por segundo, em m/s².</summary>
        public float AceleracaoNaPoca => aceleracaoNaPoca;

        /// <summary>Quanto de poça, em m² por segundo, um faxineiro vivo limpa.</summary>
        public float LimpezaPorSegundo => limpezaPorSegundo;

        /// <summary>
        /// Os valores das poças, validados.
        /// </summary>
        /// <exception cref="System.ArgumentException">Se algum valor for inválido (ver <see cref="ParametrosDoSangue"/>).</exception>
        public ParametrosDoSangue Parametros =>
            new ParametrosDoSangue(larguraDaPoca, variacaoDaBorda, folgaDaUniao, tempoParaEspalhar, limpezaPorSegundo);
    }
}
