using System;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>Sorteio das opções de uma escolha, em C# puro: índices diferentes, todos com a mesma chance.</summary>
    public static class SorteioDeOpcoes
    {
        /// <summary>Sorteia índices sem repetir.</summary>
        /// <param name="disponiveis">Quantas opções podem ser oferecidas (zero ou mais).</param>
        /// <param name="quantidade">Quantas mostrar (zero ou mais).</param>
        /// <param name="sorteio">Gerador de números aleatórios.</param>
        /// <returns>Índices diferentes de 0 a <paramref name="disponiveis"/> - 1; menos que o pedido se não houver
        /// opções suficientes.</returns>
        /// <exception cref="ArgumentNullException">Se o gerador for nulo.</exception>
        /// <exception cref="ArgumentException">Se alguma quantidade for negativa.</exception>
        public static int[] Sortear(int disponiveis, int quantidade, Random sorteio)
        {
            if (sorteio == null)
            {
                throw new ArgumentNullException(nameof(sorteio));
            }

            if (disponiveis < 0 || quantidade < 0)
            {
                throw new ArgumentException("As quantidades não podem ser negativas.");
            }

            var indices = new int[disponiveis];
            for (var i = 0; i < disponiveis; i++)
            {
                indices[i] = i;
            }

            // Embaralha só o começo (Fisher-Yates): as primeiras posições já são a amostra.
            var sorteados = new int[Math.Min(disponiveis, quantidade)];
            for (var i = 0; i < sorteados.Length; i++)
            {
                var outro = sorteio.Next(i, disponiveis);
                (indices[i], indices[outro]) = (indices[outro], indices[i]);
                sorteados[i] = indices[i];
            }

            return sorteados;
        }
    }
}
