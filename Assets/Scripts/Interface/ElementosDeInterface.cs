using ColetorDeCristais.Tema;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>Peças de uGUI criadas em código para a tela de ofertas. Nada aqui recebe cliques por padrão.</summary>
    internal static class ElementosDeInterface
    {
        /// <summary>Um retângulo vazio, centrado no pai.</summary>
        public static RectTransform CriarRetangulo(Transform pai, string nome)
        {
            var objeto = new GameObject(nome);
            objeto.transform.SetParent(pai, false);
            return objeto.AddComponent<RectTransform>();
        }

        /// <summary>Uma faixa horizontal do pai: a distância do topo, a altura e a margem dos lados.</summary>
        public static RectTransform Area(Transform pai, string nome, float topo, float altura, float margemDosLados)
        {
            var area = CriarRetangulo(pai, nome);
            area.anchorMin = new Vector2(0f, 1f);
            area.anchorMax = new Vector2(1f, 1f);
            area.offsetMin = new Vector2(margemDosLados, -topo - altura);
            area.offsetMax = new Vector2(-margemDosLados, -topo);
            return area;
        }

        /// <summary>Uma imagem lisa que ocupa o pai, menos a margem (negativa passa dos lados dele).</summary>
        public static UnityEngine.UI.Image CriarImagem(Transform pai, string nome, Color cor, float margem)
        {
            var retangulo = CriarRetangulo(pai, nome);
            retangulo.anchorMin = Vector2.zero;
            retangulo.anchorMax = Vector2.one;
            retangulo.offsetMin = new Vector2(margem, margem);
            retangulo.offsetMax = new Vector2(-margem, -margem);
            var imagem = retangulo.gameObject.AddComponent<UnityEngine.UI.Image>();
            imagem.color = cor;
            imagem.raycastTarget = false;
            return imagem;
        }

        /// <summary>
        /// Um texto centrado que quebra linha e diminui até o tamanho mínimo para caber na área. O estilo é o normal:
        /// sem negrito artificial.
        /// </summary>
        /// <param name="sombra">Distância da sombra preta (zero: sem sombra).</param>
        public static UnityEngine.UI.Text ConfigurarTexto(GameObject objeto, Font fonte, int tamanho, int tamanhoMinimo,
            Color cor, float sombra)
        {
            var texto = objeto.AddComponent<UnityEngine.UI.Text>();
            texto.font = fonte;
            texto.fontSize = tamanho;
            texto.fontStyle = FontStyle.Normal;
            texto.alignment = TextAnchor.MiddleCenter;
            texto.color = cor;
            texto.supportRichText = false;
            texto.raycastTarget = false;
            texto.horizontalOverflow = HorizontalWrapMode.Wrap;
            texto.verticalOverflow = VerticalWrapMode.Truncate;
            texto.resizeTextForBestFit = true;
            texto.resizeTextMinSize = Mathf.Min(tamanhoMinimo, tamanho);
            texto.resizeTextMaxSize = tamanho;
            if (sombra > 0f)
            {
                var efeito = objeto.AddComponent<UnityEngine.UI.Shadow>();
                efeito.effectColor = CoresDoCartaz.Preto;
                efeito.effectDistance = new Vector2(sombra, -sombra);
            }

            return texto;
        }
    }
}
