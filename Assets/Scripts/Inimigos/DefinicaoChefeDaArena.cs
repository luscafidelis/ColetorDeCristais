using System.Collections.Generic;
using ColetorDeCristais.Cristais;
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

        [Header("Membros")]
        [Tooltip("Os membros que caem, na ordem: um a cada parte da vida perdida (vida máxima / quantidade). O último cai com o golpe final.")]
        [SerializeField] private List<MembroDoChefe> membros = new List<MembroDoChefe>();

        [Tooltip("Quanto o pedaço de um membro voa além da borda do chefe, em metros, para o lado do membro.")]
        [Min(0f)]
        [SerializeField] private float distanciaDoPedaco = 0.6f;

        [Header("Carne")]
        [Tooltip("O item que ele come (a carne crua). A carne estragada é outro item e não conta.")]
        [SerializeField] private DefinicaoCristal carne;

        [Tooltip("Até onde, em metros, da borda dele até o centro da carne, ele vai buscar uma carne antes de perseguir o Carniça.")]
        [Min(0f)]
        [SerializeField] private float alcanceDaCarne = 6f;

        [Tooltip("Quanta vida cada carne comida devolve, sem passar da máxima.")]
        [Min(0f)]
        [SerializeField] private float vidaPorCarne = 1f;

        [Header("Morte")]
        [Tooltip("Prefab da carne que cai quando ele morre.")]
        [SerializeField] private GameObject prefabDaCarne;

        [Tooltip("Quantas carnes caem quando ele morre.")]
        [Min(0)]
        [SerializeField] private int carnes = 4;

        [Tooltip("Distância, em metros, do centro dele até as carnes, numa roda em volta.")]
        [Min(0f)]
        [SerializeField] private float raioDasCarnes = 1.2f;

        [Tooltip("Quanto ele leva para tombar para trás, em segundos.")]
        [Min(0f)]
        [SerializeField] private float tempoTombando = 0.5f;

        [Tooltip("Quanto ele fica no chão depois de tombar, em segundos, antes de sumir e de vir a vitória.")]
        [Min(0f)]
        [SerializeField] private float tempoCaido = 1f;

        [Header("Queda dos itens")]
        [Tooltip("Altura dos itens no chão, em metros (a dos itens do chão).")]
        [Min(0f)]
        [SerializeField] private float alturaDosItens = 0.8f;

        [Tooltip("Duração da queda de cada item, em segundos.")]
        [Min(0f)]
        [SerializeField] private float duracaoDaQuedaDosItens = 0.4f;

        [Tooltip("Quanto o arco da queda sobe, em metros.")]
        [Min(0f)]
        [SerializeField] private float alturaDoArcoDosItens = 0.6f;

        /// <summary>Os membros que caem, na ordem.</summary>
        public IReadOnlyList<MembroDoChefe> Membros => membros;

        /// <summary>Quanto o pedaço de um membro voa além da borda do chefe, em metros.</summary>
        public float DistanciaDoPedaco => distanciaDoPedaco;

        /// <summary>O item que ele come (nulo: não come nada).</summary>
        public DefinicaoCristal Carne => carne;

        /// <summary>Até onde ele vai buscar uma carne, da borda dele até o centro dela, em metros.</summary>
        public float AlcanceDaCarne => alcanceDaCarne;

        /// <summary>Quanta vida cada carne comida devolve.</summary>
        public float VidaPorCarne => vidaPorCarne;

        /// <summary>Prefab da carne que cai quando ele morre.</summary>
        public GameObject PrefabDaCarne => prefabDaCarne;

        /// <summary>Quantas carnes caem quando ele morre.</summary>
        public int Carnes => carnes;

        /// <summary>Distância do centro dele até as carnes, em metros.</summary>
        public float RaioDasCarnes => raioDasCarnes;

        /// <summary>Altura dos itens no chão, em metros.</summary>
        public float AlturaDosItens => alturaDosItens;

        /// <summary>Duração da queda de cada item, em segundos.</summary>
        public float DuracaoDaQuedaDosItens => duracaoDaQuedaDosItens;

        /// <summary>Quanto o arco da queda sobe, em metros.</summary>
        public float AlturaDoArcoDosItens => alturaDoArcoDosItens;

        /// <summary>O tempo da queda do corpo, validado.</summary>
        /// <exception cref="System.ArgumentException">Se algum tempo for inválido.</exception>
        public MorteDoChefe Morte => new MorteDoChefe(tempoTombando, tempoCaido);

        /// <summary>Os valores, validados.</summary>
        /// <exception cref="System.ArgumentException">Se algum valor for inválido.</exception>
        public ParametrosDoChefeDaArena Parametros =>
            new ParametrosDoChefeDaArena(velocidade, folga, alcanceDoToque, danoDoToque, distanciaDoTranco);
    }
}
