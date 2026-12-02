using System;
using ColetorDeCristais.Corpo;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O que o faxineiro derruba ao morrer e onde cada item cai, em C# puro: as carnes e, se houver, um drop aleatório,
    /// que é um produto ou alguns cristais de experiência.
    /// </summary>
    public static class ItensDoFaxineiro
    {
        /// <summary>
        /// Sorteia os itens a partir de dois números de 0 (inclusive) a 1 (exclusive), como os de
        /// <c>System.Random.NextDouble()</c>.
        /// </summary>
        /// <param name="carnes">Quantas carnes caem sempre (zero ou mais).</param>
        /// <param name="comDropAleatorio">Se também cai o drop aleatório.</param>
        /// <param name="chanceDeProduto">Chance de o drop aleatório ser um produto, de 0 a 1; senão, são cristais. Fora da
        /// faixa, vale o limite mais perto.</param>
        /// <param name="cristais">Quantos cristais caem quando o drop aleatório não é um produto (zero ou mais).</param>
        /// <param name="quantidadeDeProdutos">Quantos produtos há na lista. Sem nenhum, o drop aleatório é sempre de
        /// cristais.</param>
        /// <param name="sorteioDoTipo">Decide entre produto e cristais: produto quando é menor que a chance.</param>
        /// <param name="sorteioDoProduto">Escolhe o produto, com a mesma chance para cada um.</param>
        /// <exception cref="ArgumentException">Se uma quantidade for negativa ou um número for NaN.</exception>
        public static ItensSorteados Sortear(int carnes, bool comDropAleatorio, float chanceDeProduto, int cristais,
            int quantidadeDeProdutos, double sorteioDoTipo, double sorteioDoProduto)
        {
            if (carnes < 0 || cristais < 0 || quantidadeDeProdutos < 0)
            {
                throw new ArgumentException("As quantidades não podem ser negativas.");
            }

            if (double.IsNaN(sorteioDoProduto))
            {
                throw new ArgumentException("O sorteio não pode ser NaN.", nameof(sorteioDoProduto));
            }

            if (!comDropAleatorio)
            {
                return new ItensSorteados(carnes, -1, 0);
            }

            // Também confere se a chance e o sorteio do tipo são NaN.
            var produto = SorteioDeDrop.Sorteou(chanceDeProduto, sorteioDoTipo);
            if (!produto || quantidadeDeProdutos == 0)
            {
                return new ItensSorteados(carnes, -1, cristais);
            }

            var indice = (int)Math.Floor(Math.Min(Math.Max(sorteioDoProduto, 0d), 1d) * quantidadeDeProdutos);
            return new ItensSorteados(carnes, Math.Min(indice, quantidadeDeProdutos - 1), 0);
        }

        /// <summary>Sorteia os itens com um gerador (ver a outra forma).</summary>
        /// <exception cref="ArgumentNullException">Se o gerador for nulo.</exception>
        /// <exception cref="ArgumentException">Se uma quantidade for negativa ou a chance for NaN.</exception>
        public static ItensSorteados Sortear(int carnes, bool comDropAleatorio, float chanceDeProduto, int cristais,
            int quantidadeDeProdutos, Random sorteio)
        {
            if (sorteio == null)
            {
                throw new ArgumentNullException(nameof(sorteio));
            }

            return Sortear(carnes, comDropAleatorio, chanceDeProduto, cristais, quantidadeDeProdutos,
                sorteio.NextDouble(), sorteio.NextDouble());
        }

        /// <summary>
        /// Onde cai um dos itens, no chão (x = X, y = Z do mundo): um item sozinho cai no centro; vários, numa roda em
        /// volta dele, igualmente espaçados.
        /// </summary>
        /// <param name="centro">Onde o faxineiro morreu.</param>
        /// <param name="indice">Qual item, de 0 a <paramref name="total"/> − 1.</param>
        /// <param name="total">Quantos itens caem (1 ou mais).</param>
        /// <param name="raio">Raio da roda, em metros (zero ou mais).</param>
        /// <param name="giro">Ângulo do primeiro item, em radianos.</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa ou não for finito.</exception>
        public static Vector2 Posicao(Vector2 centro, int indice, int total, float raio, float giro)
        {
            if (total < 1 || indice < 0 || indice >= total)
            {
                throw new ArgumentException("O índice precisa estar entre 0 e o total − 1, com o total maior que zero.");
            }

            if (float.IsNaN(raio) || float.IsInfinity(raio) || raio < 0f || float.IsNaN(giro) || float.IsInfinity(giro)
                || float.IsNaN(centro.x) || float.IsInfinity(centro.x) || float.IsNaN(centro.y) || float.IsInfinity(centro.y))
            {
                throw new ArgumentException("O centro, o raio e o giro precisam ser finitos, e o raio, não negativo.");
            }

            if (total == 1)
            {
                return centro;
            }

            var angulo = giro + 2f * Mathf.PI * indice / total;
            return centro + raio * new Vector2(Mathf.Cos(angulo), Mathf.Sin(angulo));
        }
    }
}
