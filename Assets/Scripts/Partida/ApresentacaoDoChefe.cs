using UnityEngine;

namespace ColetorDeCristais.Partida
{
    /// <summary>
    /// Mostra o chefe da cena durante a vez dele (<see cref="CicloDaPartida.EmChefe"/>, inclusive a apresentação antes da
    /// luta) e na luta com o chefe da arena (<see cref="CicloDaPartida.EmLutaDaArena"/>), e o esconde no resto da partida.
    /// Na vez de um chefe que não luta, qualquer tecla conta como chefe derrotado (pelo <see cref="ControladorDaPartida"/>).
    /// Na luta com o chefe de outra onda (trazido pelo nível), ele não aparece.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Fica no mesmo objeto do <see cref="ControladorDaPartida"/> (o <c>Partida</c> da cena). O chefe é um
    /// objeto da cena, guardado desligado: ligar o objeto reinicia o <c>Animator</c> no estado padrão
    /// (<c>Parado</c>).</item>
    /// <item>Sem chefe no campo <i>Chefe</i>, o componente registra um erro e se desliga.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(ControladorDaPartida))]
    public class ApresentacaoDoChefe : MonoBehaviour
    {
        [Tooltip("Objeto do chefe na cena (ex.: uma instância de VisualChefeTutorial), guardado desligado.")]
        [SerializeField] private GameObject chefe;

        private ControladorDaPartida _controlador;

        /// <summary>O objeto do chefe na cena (nulo se faltar). Fica desligado fora da vez dele.</summary>
        public GameObject Chefe => chefe;

        /// <summary>Indica se o chefe aparece: na vez de um chefe (da onda ou da arena) e na luta com o chefe da arena.</summary>
        /// <param name="ciclo">Estado da partida (nulo: a partida não funciona, e o chefe não aparece).</param>
        public static bool DeveAparecer(CicloDaPartida ciclo) => ciclo != null && (ciclo.EmChefe || ciclo.EmLutaDaArena);

        /// <summary>
        /// Indica se a câmera vai até o chefe: só na vez dele, com o jogo parado (inclusive a apresentação). Na luta, ela
        /// segue o jogador.
        /// </summary>
        /// <param name="ciclo">Estado da partida (nulo: não vai).</param>
        public static bool CameraVaiAteOChefe(CicloDaPartida ciclo) => ciclo != null && ciclo.EmChefe;

        private void Awake()
        {
            _controlador = GetComponent<ControladorDaPartida>();
            if (chefe == null)
            {
                Debug.LogError($"{name}: a apresentação do chefe não tem o objeto do chefe; ele não aparece.", this);
                enabled = false;
                return;
            }

            chefe.SetActive(false);
        }

        private void LateUpdate()
        {
            var mostrar = DeveAparecer(_controlador.Ciclo);
            if (chefe.activeSelf != mostrar)
            {
                chefe.SetActive(mostrar);
            }
        }
    }
}
