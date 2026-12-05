using UnityEngine;
using UnityEngine.AI;

namespace ColetorDeCristais.Nivel
{
    /// <summary>
    /// Liga ao jogo a malha de navegação do nível (um <see cref="NavMeshData"/> gravado como asset): entra no
    /// <see cref="NavMesh"/> ao ligar o componente e sai ao desligar.
    /// </summary>
    /// <remarks>
    /// No Mercadinho, a malha é a do chefe da arena, gerada pelo <c>MontadorDoMercadinho</c> com a cápsula dele e só com a
    /// geometria que não se move (piso, paredes, peças e móveis). Ela usa o tipo de agente 0 (<see cref="TipoDoAgente"/>),
    /// com o raio do chefe gravado nos dados, porque é a única malha do jogo.
    /// </remarks>
    public class MalhaDeNavegacao : MonoBehaviour
    {
        /// <summary>O tipo de agente da malha, usado nas buscas de caminho.</summary>
        public const int TipoDoAgente = 0;

        [Tooltip("Dados da malha (asset NavMeshData gerado pelo montador).")]
        [SerializeField] private NavMeshData dados;

        private NavMeshDataInstance _instancia;

        /// <summary>Os dados da malha (nulo se faltar).</summary>
        public NavMeshData Dados => dados;

        /// <summary>Indica se a malha está no <see cref="NavMesh"/>.</summary>
        public bool Ligada => _instancia.valid;

        /// <summary>O filtro das buscas na malha: o <see cref="TipoDoAgente"/> e todas as áreas.</summary>
        public static NavMeshQueryFilter Filtro => new NavMeshQueryFilter
        {
            agentTypeID = TipoDoAgente,
            areaMask = NavMesh.AllAreas,
        };

        private void OnEnable()
        {
            if (dados == null)
            {
                Debug.LogError($"{name}: a malha de navegação não tem dados; o chefe vai andar em linha reta.", this);
                return;
            }

            if (!_instancia.valid)
            {
                _instancia = NavMesh.AddNavMeshData(dados, transform.position, transform.rotation);
            }
        }

        private void OnDisable()
        {
            if (_instancia.valid)
            {
                _instancia.Remove();
            }
        }
    }
}
