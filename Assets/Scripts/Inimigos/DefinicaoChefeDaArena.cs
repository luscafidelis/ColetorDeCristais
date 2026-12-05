using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Valores do chefe da arena do Mercadinho (<see cref="ChefeDaArena"/>), guardados como asset (ScriptableObject) e
    /// ajustáveis no Inspector. Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição do Chefe da
    /// Arena</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "ChefeDaArena", menuName = "Coletor de Cristais/Definição do Chefe da Arena")]
    public class DefinicaoChefeDaArena : ScriptableObject
    {
        [Tooltip("Velocidade, em metros por segundo.")]
        [Min(0.01f)]
        [SerializeField] private float velocidade = 2f;

        [Tooltip("Distância, em metros, que ele deixa até o Carniça ou um obstáculo à frente.")]
        [Min(0f)]
        [SerializeField] private float folga = 0.1f;

        [Header("Toque")]
        [Tooltip("Maior espaço entre o chefe e o Carniça, em metros, que ainda conta como toque.")]
        [Min(0f)]
        [SerializeField] private float alcanceDoToque = 0.15f;

        [Tooltip("Quanto o toque do chefe tira do tamanho do Carniça.")]
        [Min(0.001f)]
        [SerializeField] private float danoDoToque = 0.25f;

        [Tooltip("Distância, em metros, que o toque do chefe joga o Carniça para trás.")]
        [Min(0f)]
        [SerializeField] private float distanciaDoTranco = 3f;

        /// <summary>Os valores, validados.</summary>
        /// <exception cref="System.ArgumentException">Se algum valor for inválido.</exception>
        public ParametrosDoChefeDaArena Parametros =>
            new ParametrosDoChefeDaArena(velocidade, folga, alcanceDoToque, danoDoToque, distanciaDoTranco);
    }
}
