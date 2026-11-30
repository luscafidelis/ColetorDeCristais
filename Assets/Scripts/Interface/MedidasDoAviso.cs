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
        /// Largura do cartaz, a mesma em qualquer tela: 40% de um cartaz da tela de ofertas. Ele é montado já nesse
        /// tamanho, sem escala, para as letras pequenas ficarem nítidas.
        /// </summary>
        public const float Largura = 164f;

        /// <summary>Altura do cartaz.</summary>
        public const float Altura = 282f;

        /// <summary>Menor letra da dica.</summary>
        public const int LetraMinimaDaDica = 18;

        /// <summary>Letra do lembrete.</summary>
        public const int LetraDoLembrete = 15;

        /// <summary>Segundos da entrada do cartaz, que desliza da direita.</summary>
        public const float DuracaoDaEntrada = 0.25f;

        /// <summary>
        /// Quanto o cartaz ainda está deslocado para a direita: começa fora da tela e desacelera até zero.
        /// </summary>
        /// <param name="tempo">Segundos desde que o cartaz apareceu (valores negativos contam como zero).</param>
        public static float Deslocamento(float tempo)
        {
            var falta = 1f - Math.Max(0f, Math.Min(1f, tempo / DuracaoDaEntrada));
            return (Largura + Margem) * falta * falta;
        }
    }
}
