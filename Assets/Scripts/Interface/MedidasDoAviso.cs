using System;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Medidas do cartaz lateral de item novo, em C# puro, em unidades de referência (tela de 1080 de altura).
    /// </summary>
    public static class MedidasDoAviso
    {
        /// <summary>Distância entre o cartaz e o topo da tela.</summary>
        public const float Topo = 130f;

        /// <summary>Distância entre o cartaz e o lado direito da tela.</summary>
        public const float Margem = 30f;

        /// <summary>
        /// Espaço reservado para o mapa, do meio da tela para a direita, medido quando o Mercadinho cabia inteiro na tela.
        /// Com a câmera que segue o personagem, o mapa pode passar daí, e o cartaz cobre parte dele.
        /// </summary>
        public const float MetadeDoMapa = 540f;

        /// <summary>Menor espaço entre o cartaz e a <see cref="MetadeDoMapa"/>, quando a tela tem largura para isso.</summary>
        public const float Folga = 10f;

        /// <summary>Maior escala do cartaz.</summary>
        public const float EscalaMaxima = 0.85f;

        /// <summary>Menor escala do cartaz, usada em telas estreitas: ele continua legível.</summary>
        public const float EscalaMinima = 0.7f;

        /// <summary>Segundos da entrada do cartaz, que desliza da direita.</summary>
        public const float DuracaoDaEntrada = 0.25f;

        /// <summary>Escala do cartaz para caber entre a <see cref="MetadeDoMapa"/> e o lado da tela, dentro dos limites.</summary>
        /// <param name="larguraDaTela">Largura da tela, em unidades de referência (maior que zero).</param>
        /// <exception cref="ArgumentException">Se a largura estiver fora da faixa.</exception>
        public static float Escala(float larguraDaTela)
        {
            if (float.IsNaN(larguraDaTela) || float.IsInfinity(larguraDaTela) || larguraDaTela <= 0f)
            {
                throw new ArgumentException("A largura da tela precisa ser finita e maior que zero.", nameof(larguraDaTela));
            }

            var espaco = larguraDaTela * 0.5f - MetadeDoMapa - Folga - Margem;
            return Math.Max(EscalaMinima, Math.Min(EscalaMaxima, espaco / MedidasDosCartazes.Largura));
        }

        /// <summary>
        /// Quanto o cartaz ainda está deslocado para a direita: começa fora da tela e desacelera até zero.
        /// </summary>
        /// <param name="tempo">Segundos desde que o cartaz apareceu (valores negativos contam como zero).</param>
        /// <param name="escala">Escala do cartaz.</param>
        public static float Deslocamento(float tempo, float escala)
        {
            var falta = 1f - Math.Max(0f, Math.Min(1f, tempo / DuracaoDaEntrada));
            return (MedidasDosCartazes.Largura * escala + Margem) * falta * falta;
        }
    }
}
