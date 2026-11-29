using ColetorDeCristais.Tema;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Peças de uGUI criadas em código para as telas de ofertas e de pausa e para os cartazes. Nada aqui recebe cliques
    /// por padrão.
    /// </summary>
    internal static class ElementosDeInterface
    {
        /// <summary>A fonte pedida ou, se ela faltar, a da HUD.</summary>
        public static Font FonteOuPadrao(Font fonte) =>
            fonte != null ? fonte : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        /// <summary>
        /// Adiciona ao objeto um Canvas em <c>Screen Space - Camera</c>, que aparece nas capturas da câmera, com 1080
        /// unidades de altura.
        /// </summary>
        /// <param name="objeto">O objeto da tela.</param>
        /// <param name="ordem">Ordem de desenho (a HUD usa 0).</param>
        public static void ConfigurarCanvas(GameObject objeto, int ordem)
        {
            var canvas = objeto.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = Camera.main;
            canvas.planeDistance = 1f;
            canvas.sortingOrder = ordem;
            var escalador = objeto.AddComponent<UnityEngine.UI.CanvasScaler>();
            escalador.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalador.referenceResolution = new Vector2(1920f, MedidasDosCartazes.AlturaDaTela);
            escalador.matchWidthOrHeight = 1f;
        }

        /// <summary>Escurece o jogo e cria a faixa do título no topo da tela.</summary>
        /// <param name="tela">A tela (o retângulo do Canvas).</param>
        /// <param name="fonte">Fonte do título.</param>
        /// <returns>O texto do título, vazio.</returns>
        public static UnityEngine.UI.Text CriarFundoETitulo(Transform tela, Font fonte)
        {
            CriarImagem(tela, "Veu", CoresDoCartaz.VeuDoJogo, -10f);
            // Cobre o contador e o cronômetro da HUD, que ficariam misturados com o título.
            Area(tela, "FundoDoTitulo", -10f, MedidasDosCartazes.AlturaDoTitulo + 10f, -10f)
                .gameObject.AddComponent<UnityEngine.UI.Image>().color = CoresDoCartaz.Preto;
            return ConfigurarTexto(Area(tela, "Titulo", 30f, 110f, 40f).gameObject, fonte, 88, 48, CoresDoCartaz.Fundo, 5f);
        }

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
