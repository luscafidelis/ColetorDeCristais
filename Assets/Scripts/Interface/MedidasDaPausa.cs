using System;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Medidas da tela de pausa, em C# puro, em unidades de referência (tela de 1080 de altura): um conjunto com a grade
    /// de itens à esquerda, o cartaz à direita e o lembrete embaixo da grade.
    /// </summary>
    public static class MedidasDaPausa
    {
        /// <summary>Itens por linha da grade.</summary>
        public const int Colunas = 5;

        /// <summary>Linhas da grade.</summary>
        public const int Linhas = 4;

        /// <summary>Quantos itens cabem na grade.</summary>
        public const int Capacidade = Colunas * Linhas;

        /// <summary>Largura de um item da grade.</summary>
        public const float LarguraDaCelula = 150f;

        /// <summary>Altura de um item da grade.</summary>
        public const float AlturaDaCelula = 160f;

        /// <summary>Espaço entre os itens da grade.</summary>
        public const float Espaco = 16f;

        /// <summary>Espaço entre a grade e o cartaz.</summary>
        public const float EspacoDoCartaz = 60f;

        /// <summary>Altura do lembrete, embaixo da grade.</summary>
        public const float AlturaDoLembrete = 56f;

        /// <summary>Menor espaço entre o conjunto e os lados da tela.</summary>
        public const float Margem = 40f;

        /// <summary>Largura da grade.</summary>
        public const float LarguraDaGrade = Colunas * LarguraDaCelula + (Colunas - 1) * Espaco;

        /// <summary>Altura da grade.</summary>
        public const float AlturaDaGrade = Linhas * AlturaDaCelula + (Linhas - 1) * Espaco;

        /// <summary>Largura do conjunto: a grade e o cartaz.</summary>
        public const float Largura = LarguraDaGrade + EspacoDoCartaz + MedidasDosCartazes.Largura;

        /// <summary>Altura do conjunto: a grade, um espaço e o lembrete. O cartaz cabe nela.</summary>
        public const float Altura = AlturaDaGrade + Espaco + AlturaDoLembrete;

        /// <summary>Centro de um item da grade, em relação ao centro do conjunto.</summary>
        /// <param name="indice">Posição do item: da esquerda para a direita e de cima para baixo, a partir de zero.</param>
        /// <exception cref="ArgumentException">Se o índice não couber na grade.</exception>
        public static Vector2 Celula(int indice)
        {
            if (indice < 0 || indice >= Capacidade)
            {
                throw new ArgumentException("O índice precisa caber na grade.", nameof(indice));
            }

            return new Vector2(
                -Largura * 0.5f + LarguraDaCelula * 0.5f + indice % Colunas * (LarguraDaCelula + Espaco),
                Altura * 0.5f - AlturaDaCelula * 0.5f - indice / Colunas * (AlturaDaCelula + Espaco));
        }

        /// <summary>
        /// Item ao lado de outro na grade. Para baixo, numa coluna que a última linha não tem, vai para o último item.
        /// </summary>
        /// <param name="indice">Item de partida.</param>
        /// <param name="direcao">Um passo: (1, 0) direita, (-1, 0) esquerda, (0, 1) cima ou (0, -1) baixo.</param>
        /// <param name="quantidade">Quantos itens a grade mostra.</param>
        /// <returns>O índice do item, ou -1 se não houver nenhum nessa direção.</returns>
        public static int Vizinho(int indice, Vector2Int direcao, int quantidade)
        {
            if (indice < 0 || indice >= quantidade)
            {
                return -1;
            }

            var coluna = indice % Colunas + direcao.x;
            var linha = indice / Colunas - direcao.y;
            var ultimaLinha = (quantidade - 1) / Colunas;
            if (coluna < 0 || coluna >= Colunas || linha < 0 || linha > ultimaLinha)
            {
                return -1;
            }

            var vizinho = linha * Colunas + coluna;
            if (vizinho < quantidade)
            {
                return vizinho;
            }

            return direcao.y < 0 ? quantidade - 1 : -1;
        }

        /// <summary>
        /// Escala do conjunto para ele caber nos lados da tela e entre o título e a HUD: 1 se couber, menos se não.
        /// </summary>
        /// <param name="larguraDaTela">Largura da tela, em unidades de referência (maior que zero).</param>
        /// <exception cref="ArgumentException">Se a largura estiver fora da faixa.</exception>
        public static float Escala(float larguraDaTela)
        {
            if (float.IsNaN(larguraDaTela) || float.IsInfinity(larguraDaTela) || larguraDaTela <= 0f)
            {
                throw new ArgumentException("A largura da tela precisa ser finita e maior que zero.", nameof(larguraDaTela));
            }

            var pelaAltura = (MedidasDosCartazes.AlturaDaTela - MedidasDosCartazes.AlturaDoTitulo
                - MedidasDosCartazes.AlturaDaHud - 2f * MedidasDosCartazes.Folga) / Altura;
            return Math.Min(1f, Math.Min(pelaAltura, larguraDaTela / (Largura + 2f * Margem)));
        }
    }
}
