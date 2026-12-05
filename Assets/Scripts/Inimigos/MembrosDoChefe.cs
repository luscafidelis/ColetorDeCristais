using System;
using System.Collections.Generic;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Quais membros do chefe da arena faltam, pela vida (C# puro): cai um membro a cada parte da vida perdida, na ordem
    /// da lista, e, quando ele recupera vida, volta o último que caiu.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Cada membro vale <c>vida máxima / total de membros</c> (com vida 3 e 3 membros, 1 ponto de vida cada).
    /// Faltam tantos membros quantas partes inteiras da vida foram perdidas (arredondando para baixo), de 0 até o
    /// total.</item>
    /// <item>Um resto de até 0,01% de uma parte conta como parte inteira, como na <see cref="Combate.Vida"/>: sem isso,
    /// três danos de 1/3 poderiam não derrubar o membro de 1 ponto.</item>
    /// <item>Com a vida no fim (morte), faltam todos: o último da lista é o golpe final.</item>
    /// </list>
    /// </remarks>
    public sealed class MembrosDoChefe
    {
        private const double Tolerancia = 0.0001d;

        /// <summary>Quantos membros ele tem.</summary>
        public int Total { get; }

        /// <summary>Quantos faltam agora (os primeiros da lista).</summary>
        public int Faltando { get; private set; }

        /// <param name="total">Quantos membros (zero ou mais).</param>
        /// <exception cref="ArgumentException">Se o total for negativo.</exception>
        public MembrosDoChefe(int total)
        {
            if (total < 0)
            {
                throw new ArgumentException("O total de membros não pode ser negativo.", nameof(total));
            }

            Total = total;
        }

        /// <summary>Indica se o membro do índice dado falta.</summary>
        /// <param name="indice">Índice na lista (de 0 a <see cref="Total"/> - 1).</param>
        public bool Falta(int indice) => indice >= 0 && indice < Faltando;

        /// <summary>Quantos membros faltam com a vida dada.</summary>
        /// <param name="maxima">Vida máxima (finita e maior que zero).</param>
        /// <param name="atual">Vida atual (finita; fica entre zero e a máxima).</param>
        /// <param name="total">Quantos membros (zero ou mais).</param>
        /// <exception cref="ArgumentException">Se algum valor for inválido.</exception>
        public static int FaltandoPelaVida(float maxima, float atual, int total)
        {
            if (float.IsNaN(maxima) || float.IsInfinity(maxima) || maxima <= 0f)
            {
                throw new ArgumentException("A vida máxima precisa ser finita e maior que zero.", nameof(maxima));
            }

            if (float.IsNaN(atual) || float.IsInfinity(atual))
            {
                throw new ArgumentException("A vida atual precisa ser finita.", nameof(atual));
            }

            if (total < 0)
            {
                throw new ArgumentException("O total de membros não pode ser negativo.", nameof(total));
            }

            if (total == 0)
            {
                return 0;
            }

            var perdida = Math.Min(Math.Max((double)maxima - atual, 0d), maxima);
            var partes = Math.Floor(perdida / ((double)maxima / total) + Tolerancia);
            return (int)Math.Min(Math.Max(partes, 0d), total);
        }

        /// <summary>
        /// Atualiza os membros pela vida e diz o que mudou.
        /// </summary>
        /// <param name="maxima">Vida máxima (finita e maior que zero).</param>
        /// <param name="atual">Vida atual (finita).</param>
        /// <param name="caidos">Recebe os índices dos membros que caíram agora, na ordem em que caem.</param>
        /// <param name="voltaram">Recebe os índices dos membros que voltaram agora, do último que caiu para o
        /// primeiro.</param>
        /// <exception cref="ArgumentException">Se algum valor for inválido.</exception>
        /// <exception cref="ArgumentNullException">Se alguma lista for nula.</exception>
        public void Atualizar(float maxima, float atual, List<int> caidos, List<int> voltaram)
        {
            if (caidos == null)
            {
                throw new ArgumentNullException(nameof(caidos));
            }

            if (voltaram == null)
            {
                throw new ArgumentNullException(nameof(voltaram));
            }

            caidos.Clear();
            voltaram.Clear();
            var novo = FaltandoPelaVida(maxima, atual, Total);
            for (var i = Faltando; i < novo; i++)
            {
                caidos.Add(i);
            }

            for (var i = Faltando - 1; i >= novo; i--)
            {
                voltaram.Add(i);
            }

            Faltando = novo;
        }
    }
}
