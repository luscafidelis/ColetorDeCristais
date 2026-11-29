using UnityEngine;

namespace ColetorDeCristais.Corpo
{
    /// <summary>
    /// Valores da barreira de gelo, guardados como asset (ScriptableObject) e ajustáveis no Inspector.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Barreira</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Barreira", menuName = "Coletor de Cristais/Definição de Barreira")]
    public class DefinicaoBarreira : ScriptableObject
    {
        [Tooltip("Segundos para um bloqueio voltar, antes das reduções.")]
        [Min(0.01f)]
        [SerializeField] private float recarga = 20f;

        [Tooltip("Menor recarga possível, em segundos, por mais reduções que o personagem tenha.")]
        [Min(0.01f)]
        [SerializeField] private float recargaMinima = 0.5f;

        [Tooltip("Raio, em metros a partir do centro do personagem, em que os carrinhos ficam lentos.")]
        [Min(0.01f)]
        [SerializeField] private float raio = 2f;

        [Tooltip("Quanto os carrinhos perdem de velocidade dentro do raio (0,5 = 50%).")]
        [Range(0f, 1f)]
        [SerializeField] private float lentidao = 0.5f;

        [Header("Anel no chão")]
        [Tooltip("Material do anel que mostra o raio da barreira.")]
        [SerializeField] private Material materialDoAnel;

        [Tooltip("Largura do anel, em metros.")]
        [Min(0.01f)]
        [SerializeField] private float larguraDoAnel = 0.12f;

        [Tooltip("Altura do anel acima dos pés do personagem, em metros.")]
        [SerializeField] private float alturaDoAnel = 0.03f;

        /// <summary>Segundos para um bloqueio voltar, antes das reduções.</summary>
        public float Recarga => recarga;

        /// <summary>Menor recarga possível.</summary>
        public float RecargaMinima => recargaMinima;

        /// <summary>Raio da lentidão, em metros, antes dos bônus.</summary>
        public float Raio => raio;

        /// <summary>Quanto os carrinhos perdem de velocidade dentro do raio (0 a 1).</summary>
        public float Lentidao => lentidao;

        /// <summary>Material do anel (nulo: o anel não aparece).</summary>
        public Material MaterialDoAnel => materialDoAnel;

        /// <summary>Largura do anel, em metros.</summary>
        public float LarguraDoAnel => larguraDoAnel;

        /// <summary>Altura do anel acima dos pés do personagem.</summary>
        public float AlturaDoAnel => alturaDoAnel;
    }
}
