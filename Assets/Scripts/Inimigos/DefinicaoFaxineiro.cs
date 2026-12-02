using System.Collections.Generic;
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

        [Header("Toque")]
        [Tooltip("Maior espaço entre o faxineiro e o Carniça, em metros, que ainda conta como toque.")]
        [Min(0f)]
        [SerializeField] private float alcanceDoToque = 0.15f;

        [Tooltip("Quanto a batida do faxineiro tira do tamanho do Carniça.")]
        [Min(0f)]
        [SerializeField] private float danoDoToque = 1f / 12f;

        [Tooltip("Distância, em metros, que a batida do faxineiro joga o Carniça para trás.")]
        [Min(0f)]
        [SerializeField] private float distanciaDoTranco = 1.5f;

        [Tooltip("Menor tamanho do Carniça que come o faxineiro só de encostar.")]
        [Min(0.01f)]
        [SerializeField] private float tamanhoParaComer = 1.5f;

        [Tooltip("Se o Carniça pode comer este faxineiro só de encostar (a partir do 'Tamanho Para Comer'). Desligado, " +
                 "só o Bote o derruba (ex.: o chefe).")]
        [SerializeField] private bool podeSerComido = true;

        [Header("Perseguição")]
        [Tooltip("Distância entre as bordas, em metros, em que ele começa a perseguir o Carniça (com o caminho livre).")]
        [Min(0f)]
        [SerializeField] private float distanciaParaPerseguir = 3f;

        [Tooltip("Distância entre as bordas, em metros, a partir da qual ele desiste de perseguir.")]
        [Min(0f)]
        [SerializeField] private float distanciaParaDesistir = 5f;

        [Header("Itens")]
        [Tooltip("Prefab da carne que ele derruba ao morrer.")]
        [SerializeField] private GameObject prefabDaCarne;

        [Tooltip("Quantas carnes ele derruba ao morrer.")]
        [Min(0)]
        [SerializeField] private int carnes = 1;

        [Tooltip("Se ele também derruba um drop aleatório: um produto ou alguns cristais de experiência.")]
        [SerializeField] private bool dropAleatorio = true;

        [Tooltip("Chance de o drop aleatório ser um produto (0,5 = 50%); senão, são cristais.")]
        [Range(0f, 1f)]
        [SerializeField] private float chanceDeProduto = 0.5f;

        [Tooltip("Produtos do drop aleatório; um deles é sorteado, com a mesma chance para cada um.")]
        [SerializeField] private List<GameObject> produtos = new List<GameObject>();

        [Tooltip("Prefab do cristal de experiência do drop aleatório.")]
        [SerializeField] private GameObject prefabDoCristal;

        [Tooltip("Quantos cristais caem quando o drop aleatório não é um produto.")]
        [Min(0)]
        [SerializeField] private int cristaisNoDrop = 2;

        [Tooltip("Raio da roda em que os itens caem, em volta de onde ele morreu, em metros.")]
        [Min(0f)]
        [SerializeField] private float raioDosItens = 0.5f;

        [Tooltip("Altura, em metros, em que os itens ficam no chão (a mesma dos outros itens).")]
        [Min(0f)]
        [SerializeField] private float alturaDosItens = 0.8f;

        [Tooltip("Duração da queda dos itens, em segundos.")]
        [Min(0f)]
        [SerializeField] private float duracaoDaQuedaDosItens = 0.4f;

        [Tooltip("Quanto o arco da queda dos itens sobe, em metros.")]
        [Min(0f)]
        [SerializeField] private float alturaDoArcoDosItens = 0.6f;

        /// <summary>Velocidade da ronda, em metros por segundo.</summary>
        public float Velocidade => velocidade;

        /// <summary>Distância que ele deixa até o que está à frente antes de virar, em metros.</summary>
        public float FolgaParaVirar => folgaParaVirar;

        /// <summary>Segundos que o corpo fica caído depois da animação de morrer.</summary>
        public float TempoCaido => tempoCaido;

        /// <summary>Maior espaço entre as bordas que ainda conta como toque, em metros.</summary>
        public float AlcanceDoToque => alcanceDoToque;

        /// <summary>Quanto a batida do faxineiro tira do tamanho do Carniça.</summary>
        public float DanoDoToque => danoDoToque;

        /// <summary>Distância do tranco da batida do faxineiro, em metros.</summary>
        public float DistanciaDoTranco => distanciaDoTranco;

        /// <summary>Menor tamanho do Carniça que come o faxineiro só de encostar.</summary>
        public float TamanhoParaComer => tamanhoParaComer;

        /// <summary>Se o Carniça pode comer este faxineiro só de encostar.</summary>
        public bool PodeSerComido => podeSerComido;

        /// <summary>Distância entre as bordas em que ele começa a perseguir o Carniça, em metros.</summary>
        public float DistanciaParaPerseguir => distanciaParaPerseguir;

        /// <summary>Distância entre as bordas a partir da qual ele desiste de perseguir, em metros.</summary>
        public float DistanciaParaDesistir => distanciaParaDesistir;

        /// <summary>Prefab da carne que ele derruba ao morrer.</summary>
        public GameObject PrefabDaCarne => prefabDaCarne;

        /// <summary>Quantas carnes ele derruba ao morrer.</summary>
        public int Carnes => carnes;

        /// <summary>Se ele também derruba um drop aleatório.</summary>
        public bool DropAleatorio => dropAleatorio;

        /// <summary>Chance de o drop aleatório ser um produto, de 0 a 1.</summary>
        public float ChanceDeProduto => chanceDeProduto;

        /// <summary>Produtos do drop aleatório.</summary>
        public IReadOnlyList<GameObject> Produtos => produtos;

        /// <summary>Prefab do cristal de experiência do drop aleatório.</summary>
        public GameObject PrefabDoCristal => prefabDoCristal;

        /// <summary>Quantos cristais caem quando o drop aleatório não é um produto.</summary>
        public int CristaisNoDrop => cristaisNoDrop;

        /// <summary>Raio da roda em que os itens caem, em metros.</summary>
        public float RaioDosItens => raioDosItens;

        /// <summary>Altura dos itens no chão, em metros.</summary>
        public float AlturaDosItens => alturaDosItens;

        /// <summary>Duração da queda dos itens, em segundos.</summary>
        public float DuracaoDaQuedaDosItens => duracaoDaQuedaDosItens;

        /// <summary>Quanto o arco da queda dos itens sobe, em metros.</summary>
        public float AlturaDoArcoDosItens => alturaDoArcoDosItens;
    }
}
