using UnityEngine;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>
    /// Valores da câmera que segue o personagem, guardados como asset (ScriptableObject) e ajustáveis no Inspector. Uma
    /// mudança vale a partir do próximo Play.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Câmera</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Camera", menuName = "Coletor de Cristais/Definição de Câmera")]
    public class DefinicaoCamera : ScriptableObject
    {
        [Header("Ângulos")]
        [Tooltip("Quanto a câmera olha para baixo, em graus. Precisa ser maior que metade da lente.")]
        [Range(1f, 89f)]
        [SerializeField] private float inclinacao = 60f;

        [Tooltip("Campo de visão vertical, em graus.")]
        [Range(1f, 170f)]
        [SerializeField] private float lente = 60f;

        [Header("Zoom")]
        [Tooltip("Distância da câmera, em metros, até o tamanho inicial. Com os ângulos padrão, em 16:9, a largura de piso no " +
                 "meio da tela é cerca de 2,05 vezes a distância.")]
        [Min(0.1f)]
        [SerializeField] private float distanciaInicial = 7.8f;

        [Tooltip("Distância da câmera, em metros, a partir do tamanho final.")]
        [Min(0.1f)]
        [SerializeField] private float distanciaMaxima = 9.7f;

        [Tooltip("Tamanho do personagem em que a câmera começa a se afastar.")]
        [Min(0f)]
        [SerializeField] private float tamanhoInicial = 1f / 3f;

        [Tooltip("Tamanho do personagem em que a câmera para de se afastar.")]
        [Min(0.01f)]
        [SerializeField] private float tamanhoFinal = 1f;

        [Header("Movimento")]
        [Tooltip("Suavidade do movimento, em segundos. Maior: a câmera demora mais para alcançar o personagem. Zero: sem " +
                 "suavidade.")]
        [Min(0f)]
        [SerializeField] private float tempoParaSeguir = 0.15f;

        [Tooltip("Suavidade do zoom, em segundos. Zero: sem suavidade.")]
        [Min(0f)]
        [SerializeField] private float tempoDoZoom = 0.5f;

        [Tooltip("Duração da ida da câmera até o chefe, e também da volta, em segundos. Zero: na hora.")]
        [Min(0f)]
        [SerializeField] private float tempoAteOChefe = 0.6f;

        [Header("Área segura da tela (onde o personagem fica)")]
        [Tooltip("Margem em cada lado, em fração da largura da tela.")]
        [Range(0f, 0.49f)]
        [SerializeField] private float margemDosLados = 0.08f;

        [Tooltip("Margem em cima, em fração da altura da tela (o cronômetro da HUD).")]
        [Range(0f, 0.49f)]
        [SerializeField] private float margemDeCima = 0.2f;

        [Tooltip("Margem embaixo, em fração da altura da tela (os ícones e a barra de nível da HUD).")]
        [Range(0f, 0.49f)]
        [SerializeField] private float margemDeBaixo = 0.2f;

        [Header("Fundo")]
        [Tooltip("Cor lisa do que fica fora do mapa.")]
        [SerializeField] private Color corDoFundo = new Color32(0x14, 0x09, 0x0B, 0xFF);

        /// <summary>Os valores da câmera.</summary>
        /// <exception cref="System.ArgumentException">Se algum valor do asset for inválido.</exception>
        public ParametrosDaCamera Parametros => new ParametrosDaCamera(
            inclinacao,
            lente,
            new MargensDaTela(margemDosLados, margemDeCima, margemDeBaixo),
            new ZoomDaCamera(distanciaInicial, distanciaMaxima, tamanhoInicial, tamanhoFinal),
            tempoParaSeguir,
            tempoDoZoom,
            tempoAteOChefe);

        /// <summary>Cor lisa do que fica fora do mapa.</summary>
        public Color CorDoFundo => corDoFundo;
    }
}
