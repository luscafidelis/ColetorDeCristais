using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Tema;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Versão simples de um cartaz de oferta para as paredes: a faixa, a imagem e o preço, sem nome nem efeito. Lê a
    /// imagem e o preço do mesmo asset da oferta. Não tem colisão.
    /// </summary>
    /// <remarks>
    /// Cria um Canvas no mundo quando o jogo começa, então o desenho não aparece na Editor fora do Play Mode. A posição
    /// do objeto é o meio da base do cartaz. Sem rotação, a frente dele fica para o sul (-Z); a rotação e a escala do
    /// objeto mudam o cartaz inteiro. As medidas ficam em <see cref="MedidasDoCartazDeParede"/>.
    /// </remarks>
    public class CartazDeParede : MonoBehaviour
    {
        // Pixels de letra por unidade do Canvas. O cartaz é pequeno na tela: com mais que isso, as letras seriam
        // reduzidas demais ao desenhar e ficariam serrilhadas.
        private const float PixelsPorUnidade = 1f;

        [Tooltip("A oferta do cartaz (imagem e preço).")]
        [SerializeField] private OpcaoDeEvolucao oferta;

        [Tooltip("Fonte dos textos. Sem ela, vale a fonte da HUD.")]
        [SerializeField] private Font fonte;

        /// <summary>A oferta do cartaz.</summary>
        public OpcaoDeEvolucao Oferta => oferta;

        private void Awake()
        {
            if (oferta == null)
            {
                Debug.LogError($"{name}: o cartaz de parede não tem oferta; ele não vai aparecer.", this);
                return;
            }

            Montar();
        }

        private void Montar()
        {
            var raiz = ElementosDeInterface.CriarRetangulo(transform, "Cartaz");
            var canvas = raiz.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            raiz.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>().dynamicPixelsPerUnit = PixelsPorUnidade;
            raiz.pivot = new Vector2(0.5f, 0f);
            raiz.sizeDelta = new Vector2(MedidasDoCartazDeParede.LarguraDoDesenho, MedidasDoCartazDeParede.AlturaDoDesenho);
            raiz.localPosition = Vector3.zero;
            raiz.localRotation = Quaternion.identity;
            raiz.localScale = Vector3.one / MedidasDoCartazDeParede.UnidadesPorMetro;

            var letras = ElementosDeInterface.FonteOuPadrao(fonte);
            ElementosDeInterface.CriarImagem(raiz, "Moldura", CoresDoCartaz.Vermelho, 0f);
            ElementosDeInterface.CriarImagem(raiz, "Fundo", CoresDoCartaz.Fundo, 5f);
            var faixa = ElementosDeInterface.Area(raiz, "Faixa", 0f, 78f, 0f).gameObject.AddComponent<FaixaDoCartaz>();
            faixa.color = CoresDoCartaz.Vermelho;
            faixa.raycastTarget = false;
            Texto(raiz, "TextoDaFaixa", letras, 4f, 48f, 40, CoresDoCartaz.Branco).text = CartazDeOferta.TextoDaFaixa;

            var imagem = ElementosDeInterface.Area(raiz, "Imagem", 76f, 92f, 12f).gameObject.AddComponent<UnityEngine.UI.Image>();
            imagem.sprite = oferta.Imagem;
            imagem.enabled = oferta.Imagem != null;
            imagem.preserveAspect = true;
            imagem.raycastTarget = false;

            Texto(raiz, "Preco", letras, 168f, 66f, 64, CoresDoCartaz.Vermelho).text = oferta.Preco;
        }

        private static UnityEngine.UI.Text Texto(Transform pai, string nome, Font fonte, float topo, float altura,
            int tamanho, Color cor)
        {
            var area = ElementosDeInterface.Area(pai, nome, topo, altura, 7f);
            return ElementosDeInterface.ConfigurarTexto(area.gameObject, fonte, tamanho,
                CartazDeOferta.TamanhoMinimoDoTexto, cor, 0f);
        }
    }
}
