using System;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Faixa do cartaz de oferta, desenhada sem imagem: um retângulo que termina numa ponta para baixo, no meio.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class FaixaDoCartaz : UnityEngine.UI.MaskableGraphic
    {
        // Parte da altura ocupada pela ponta.
        private const float AlturaDaPonta = 0.35f;

        /// <summary>
        /// Os 5 pontos da faixa, no sentido horário a partir do canto superior esquerdo: os dois de cima, o fim do lado
        /// direito, a ponta e o fim do lado esquerdo.
        /// </summary>
        /// <param name="area">Retângulo que a faixa ocupa, com a ponta.</param>
        /// <param name="fracaoDaPonta">Parte da altura ocupada pela ponta, de 0 a 1.</param>
        /// <exception cref="ArgumentException">Se a fração estiver fora da faixa.</exception>
        public static Vector2[] Pontos(Rect area, float fracaoDaPonta)
        {
            if (float.IsNaN(fracaoDaPonta) || fracaoDaPonta < 0f || fracaoDaPonta > 1f)
            {
                throw new ArgumentException("A fração da ponta vai de 0 a 1.", nameof(fracaoDaPonta));
            }

            var fimDosLados = area.yMin + area.height * fracaoDaPonta;
            return new[]
            {
                new Vector2(area.xMin, area.yMax),
                new Vector2(area.xMax, area.yMax),
                new Vector2(area.xMax, fimDosLados),
                new Vector2(area.center.x, area.yMin),
                new Vector2(area.xMin, fimDosLados),
            };
        }

        /// <inheritdoc />
        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper malha)
        {
            malha.Clear();
            foreach (var ponto in Pontos(GetPixelAdjustedRect(), AlturaDaPonta))
            {
                malha.AddVert(ponto, color, Vector2.zero);
            }

            // A forma é convexa: um leque a partir do primeiro ponto cobre tudo.
            malha.AddTriangle(0, 1, 2);
            malha.AddTriangle(0, 2, 3);
            malha.AddTriangle(0, 3, 4);
        }
    }
}
