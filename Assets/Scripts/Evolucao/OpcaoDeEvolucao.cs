using System.Collections.Generic;
using ColetorDeCristais.Cristais;
using UnityEngine;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Um item que pode ser oferecido ao subir de nível: os textos e a imagem do cartaz e os efeitos aplicados.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Evolução &gt; Opção</i> e coloque o asset na
    /// lista da <see cref="DefinicaoEvolucao"/>.
    /// </summary>
    /// <remarks>
    /// Os textos usam a fonte do cartaz, que não tem alguns caracteres (sinal de menos, travessões, ×, ª, º e •):
    /// para valores negativos, use o hífen. Um teste confere todos os textos dos assets.
    /// </remarks>
    [CreateAssetMenu(fileName = "NovaOpcao", menuName = "Coletor de Cristais/Evolução/Opção")]
    public class OpcaoDeEvolucao : ScriptableObject
    {
        [Tooltip("Nome do item no cartaz.")]
        [SerializeField] private string nome = "Item";

        [Tooltip("Preço de brincadeira, o maior texto do cartaz (ex.: 6,66). Só o número: o cartaz já mostra o R$. Não custa nada.")]
        [SerializeField] private string preco = "0,00";

        [Tooltip("Unidade do preço (ex.: KG, UN).")]
        [SerializeField] private string unidade = "UN";

        [Tooltip("O que o item faz.")]
        [TextArea]
        [SerializeField] private string explicacao = "";

        [Tooltip("Duração ou condição, em letras menores. Pode ficar vazio.")]
        [TextArea]
        [SerializeField] private string observacao = "";

        [Tooltip("Imagem do item no cartaz.")]
        [SerializeField] private Sprite imagem;

        [Tooltip("Efeitos aplicados ao escolher, em ordem. Podem ser os mesmos dos itens do chão.")]
        [SerializeField] private List<EfeitoDeCristal> efeitos = new List<EfeitoDeCristal>();

        /// <summary>Nome do item.</summary>
        public string Nome => nome;

        /// <summary>Preço de brincadeira, só o número: o cartaz põe o R$.</summary>
        public string Preco => preco;

        /// <summary>Unidade do preço.</summary>
        public string Unidade => unidade;

        /// <summary>O que o item faz.</summary>
        public string Explicacao => explicacao;

        /// <summary>Duração ou condição (pode ser vazia).</summary>
        public string Observacao => observacao;

        /// <summary>Imagem do item.</summary>
        public Sprite Imagem => imagem;

        /// <summary>Efeitos aplicados ao escolher.</summary>
        public IReadOnlyList<EfeitoDeCristal> Efeitos => efeitos;

        /// <summary>Indica se a opção tem algum efeito. Sem efeitos, ela não faria nada e não é oferecida.</summary>
        public bool TemEfeito => efeitos.Exists(efeito => efeito != null);

        /// <summary>Indica se a opção pode ser oferecida agora: tem efeito e todos eles podem ser oferecidos.</summary>
        /// <param name="coletor">O jogador que receberia os efeitos.</param>
        public bool PodeSerOferecida(ColetorDoJogador coletor) =>
            TemEfeito && efeitos.TrueForAll(efeito => efeito == null || efeito.PodeSerOferecido(coletor));
    }
}
