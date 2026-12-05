using System;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Um membro do chefe da arena que cai (na lista da <see cref="DefinicaoChefeDaArena"/>): o osso que some do modelo e
    /// o item que cai no lugar dele.
    /// </summary>
    [Serializable]
    public class MembroDoChefe
    {
        [Tooltip("Nome do osso do modelo (ex.: l.arm.1). Ele e os filhos somem quando o membro cai.")]
        [SerializeField] private string osso;

        [Tooltip("Prefab do item que cai no lugar do membro (o pedaço coletável).")]
        [SerializeField] private GameObject pedaco;

        /// <param name="osso">Nome do osso.</param>
        /// <param name="pedaco">Prefab do pedaço.</param>
        public MembroDoChefe(string osso, GameObject pedaco)
        {
            this.osso = osso;
            this.pedaco = pedaco;
        }

        /// <summary>Nome do osso do modelo.</summary>
        public string Osso => osso;

        /// <summary>Prefab do item que cai no lugar do membro.</summary>
        public GameObject Pedaco => pedaco;
    }
}
