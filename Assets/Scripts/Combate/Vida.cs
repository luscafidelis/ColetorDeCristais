using System;

namespace ColetorDeCristais.Combate
{
    /// <summary>
    /// Vida de um inimigo, em C# puro: começa cheia, perde o dano recebido, pode ser curada até a máxima e acaba uma única
    /// vez.
    /// </summary>
    /// <remarks>
    /// Um resto de até 0,01% da vida máxima conta como zero. Sem isso, o arredondamento dos números poderia exigir um
    /// acerto a mais (ex.: três danos de 1/3 contra a vida 1).
    /// </remarks>
    public sealed class Vida
    {
        private const double Tolerancia = 0.0001d;

        // Em double: somar muitos danos em float aumentaria o erro de arredondamento.
        private double _atual;

        /// <summary>Vida no começo.</summary>
        public float Maxima { get; }

        /// <summary>Vida que resta (zero depois que acaba).</summary>
        public float Atual => (float)_atual;

        /// <summary>Indica se a vida já acabou.</summary>
        public bool Acabou => _atual <= 0d;

        /// <param name="maxima">Vida no começo, finita e maior que zero.</param>
        /// <exception cref="ArgumentException">Se a vida máxima não for finita e maior que zero.</exception>
        public Vida(float maxima)
        {
            if (!Finito(maxima) || maxima <= 0f)
            {
                throw new ArgumentException("A vida máxima precisa ser finita e maior que zero.", nameof(maxima));
            }

            Maxima = maxima;
            _atual = maxima;
        }

        /// <summary>Tira vida. Um dano zero ou depois que a vida acabou é ignorado.</summary>
        /// <param name="dano">Quanto tirar (finito e não negativo).</param>
        /// <returns>O que o dano fez; <see cref="ResultadoDoDano.Morte"/> só acontece uma vez.</returns>
        /// <exception cref="ArgumentException">Se o dano for negativo ou não finito.</exception>
        public ResultadoDoDano ReceberDano(float dano)
        {
            if (!Finito(dano) || dano < 0f)
            {
                throw new ArgumentException("O dano precisa ser finito e não negativo.", nameof(dano));
            }

            if (Acabou || dano == 0f)
            {
                return ResultadoDoDano.Ignorado;
            }

            _atual -= dano;
            if (_atual > Maxima * Tolerancia)
            {
                return ResultadoDoDano.Dano;
            }

            _atual = 0d;
            return ResultadoDoDano.Morte;
        }

        /// <summary>Devolve vida, sem passar da máxima. Uma cura zero ou depois que a vida acabou é ignorada.</summary>
        /// <param name="valor">Quanto devolver (finito e não negativo).</param>
        /// <returns>Quanto a vida subiu de fato (zero se já estava cheia ou acabou).</returns>
        /// <exception cref="ArgumentException">Se o valor for negativo ou não finito.</exception>
        public float Curar(float valor)
        {
            if (!Finito(valor) || valor < 0f)
            {
                throw new ArgumentException("A cura precisa ser finita e não negativa.", nameof(valor));
            }

            if (Acabou || valor == 0f)
            {
                return 0f;
            }

            var antes = _atual;
            _atual = Math.Min(Maxima, _atual + valor);
            return (float)(_atual - antes);
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
