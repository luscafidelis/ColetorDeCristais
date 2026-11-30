using System.Linq;
using UnityEngine;

namespace ColetorDeCristais.Testes.Apoio
{
    /// <summary>Apoio aos testes que conferem se um texto cabe na área dele.</summary>
    internal static class AjusteDoTexto
    {
        /// <summary>
        /// Cabe se, no menor tamanho permitido, a altura com as quebras de linha e a palavra mais larga couberem na
        /// área.
        /// </summary>
        public static bool Cabe(UnityEngine.UI.Text texto)
        {
            var area = ((RectTransform)texto.transform).rect.size;
            var ajuste = texto.GetGenerationSettings(area);
            ajuste.scaleFactor = 1f;
            ajuste.resizeTextForBestFit = false;
            ajuste.fontSize = texto.resizeTextMinSize;
            ajuste.verticalOverflow = VerticalWrapMode.Overflow;
            var gerador = new TextGenerator();
            var altura = gerador.GetPreferredHeight(texto.text, ajuste);
            ajuste.horizontalOverflow = HorizontalWrapMode.Overflow;
            var palavra = texto.text.Split(' ', '\n').Max(parte => gerador.GetPreferredWidth(parte, ajuste));
            return altura <= area.y && palavra <= area.x;
        }

        /// <summary>Quantas linhas o texto ocupa na largura da área dele, com a menor letra permitida.</summary>
        public static int Linhas(UnityEngine.UI.Text texto)
        {
            var ajuste = texto.GetGenerationSettings(((RectTransform)texto.transform).rect.size);
            ajuste.scaleFactor = 1f;
            ajuste.resizeTextForBestFit = false;
            ajuste.fontSize = texto.resizeTextMinSize;
            ajuste.verticalOverflow = VerticalWrapMode.Overflow;
            var gerador = new TextGenerator();
            gerador.Populate(texto.text, ajuste);
            return gerador.lineCount;
        }
    }
}
