using System;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// Valores das poças de sangue do chão (C# puro), validados no construtor: largura, borda irregular, união com as
    /// vizinhas, o tempo para espalhar e a limpeza.
    /// </summary>
    /// <remarks>
    /// A união segue um campo de contribuições (ver <see cref="CampoDeSangue"/>). O <see cref="Suporte"/> é até onde,
    /// em raios da poça, a contribuição dela chega. Ele sai da <see cref="FolgaDaUniao"/>: duas poças da largura padrão
    /// com essa folga entre as bordas ficam ligadas por uma ponte de sangue no meio, e mais longe ficam separadas.
    /// </remarks>
    public readonly struct ParametrosDoSangue
    {
        // Duas contribuições iguais no meio das poças somam o limiar quando cada uma vale 2^(-1/3) do limiar.
        private static readonly float FracaoNaPonte = Mathf.Pow(2f, -1f / 3f);

        /// <summary>
        /// Cria e valida os valores.
        /// </summary>
        /// <param name="larguraDaPoca">Largura de uma poça na escala 1, em metros (maior que zero).</param>
        /// <param name="variacaoDaBorda">Quanto a borda varia em volta do raio, em fração dele (de 0 a menos de 0,5).</param>
        /// <param name="folgaDaUniao">Maior espaço entre as bordas de duas poças da largura padrão que ainda as une, em
        /// metros (maior que zero).</param>
        /// <param name="tempoParaEspalhar">Segundos para a poça crescer do zero ao tamanho (zero: aparece pronta).</param>
        /// <param name="limpezaPorSegundo">Quanto de poça, em m² por segundo, um faxineiro limpa (zero: não limpa).</param>
        /// <exception cref="ArgumentException">Se algum valor não for finito ou estiver fora da faixa.</exception>
        public ParametrosDoSangue(float larguraDaPoca, float variacaoDaBorda, float folgaDaUniao, float tempoParaEspalhar,
            float limpezaPorSegundo = 0f)
        {
            if (!Finito(larguraDaPoca) || larguraDaPoca <= 0f)
            {
                throw new ArgumentException("A largura da poça precisa ser finita e maior que zero.", nameof(larguraDaPoca));
            }

            if (!Finito(variacaoDaBorda) || variacaoDaBorda < 0f || variacaoDaBorda >= 0.5f)
            {
                throw new ArgumentException("A variação da borda precisa ficar entre 0 e menos de 0,5.", nameof(variacaoDaBorda));
            }

            if (!Finito(folgaDaUniao) || folgaDaUniao <= 0f)
            {
                throw new ArgumentException("A folga da união precisa ser finita e maior que zero.", nameof(folgaDaUniao));
            }

            if (!Finito(tempoParaEspalhar) || tempoParaEspalhar < 0f)
            {
                throw new ArgumentException("O tempo para espalhar precisa ser finito e não negativo.", nameof(tempoParaEspalhar));
            }

            if (!Finito(limpezaPorSegundo) || limpezaPorSegundo < 0f)
            {
                throw new ArgumentException("A limpeza por segundo precisa ser finita e não negativa.", nameof(limpezaPorSegundo));
            }

            LarguraDaPoca = larguraDaPoca;
            VariacaoDaBorda = variacaoDaBorda;
            FolgaDaUniao = folgaDaUniao;
            TempoParaEspalhar = tempoParaEspalhar;
            LimpezaPorSegundo = limpezaPorSegundo;

            var meio = 1f + folgaDaUniao / larguraDaPoca;
            Suporte = Mathf.Sqrt((meio * meio - FracaoNaPonte) / (1f - FracaoNaPonte));
        }

        /// <summary>Largura de uma poça na escala 1, em metros.</summary>
        public float LarguraDaPoca { get; }

        /// <summary>Quanto a borda varia em volta do raio, em fração dele.</summary>
        public float VariacaoDaBorda { get; }

        /// <summary>Maior espaço entre as bordas de duas poças da largura padrão que ainda as une, em metros.</summary>
        public float FolgaDaUniao { get; }

        /// <summary>Segundos para a poça crescer do zero ao tamanho.</summary>
        public float TempoParaEspalhar { get; }

        /// <summary>Quanto de poça, em m² por segundo, um faxineiro limpa.</summary>
        public float LimpezaPorSegundo { get; }

        /// <summary>Até onde, em raios da poça, a contribuição dela no campo chega (sempre maior que 1).</summary>
        public float Suporte { get; }

        /// <summary>Indica se os valores foram validados (falso no <c>default</c>).</summary>
        public bool Valido => Suporte > 1f;

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
