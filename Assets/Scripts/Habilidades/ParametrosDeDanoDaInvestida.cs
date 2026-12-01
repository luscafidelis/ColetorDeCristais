using System;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Valores e conta do dano de um acerto da <see cref="Investida"/>: um dano de referência, que vale com o tamanho e a
    /// velocidade de referência, sem carga. O construtor valida tudo.
    /// </summary>
    /// <remarks>
    /// <c>dano = referência × raiz(tamanho ÷ referência) × (velocidade ÷ referência) × (1 + bônus da carga)</c>, sem limite.
    /// </remarks>
    public readonly struct ParametrosDeDanoDaInvestida
    {
        /// <summary>Dano de um acerto com o tamanho e a velocidade de referência, sem carga.</summary>
        public float DanoDeReferencia { get; }

        /// <summary>Tamanho em que vale o dano de referência.</summary>
        public float TamanhoDeReferencia { get; }

        /// <summary>Velocidade de movimento, em m/s, em que vale o dano de referência.</summary>
        public float VelocidadeDeReferencia { get; }

        /// <param name="danoDeReferencia">Maior que zero.</param>
        /// <param name="tamanhoDeReferencia">Maior que zero.</param>
        /// <param name="velocidadeDeReferencia">Maior que zero, em m/s.</param>
        /// <exception cref="ArgumentException">Se algum valor não for finito e maior que zero.</exception>
        public ParametrosDeDanoDaInvestida(float danoDeReferencia, float tamanhoDeReferencia, float velocidadeDeReferencia)
        {
            ValidarPositivo(danoDeReferencia, nameof(danoDeReferencia));
            ValidarPositivo(tamanhoDeReferencia, nameof(tamanhoDeReferencia));
            ValidarPositivo(velocidadeDeReferencia, nameof(velocidadeDeReferencia));

            DanoDeReferencia = danoDeReferencia;
            TamanhoDeReferencia = tamanhoDeReferencia;
            VelocidadeDeReferencia = velocidadeDeReferencia;
        }

        /// <summary>Dano de um acerto.</summary>
        /// <param name="tamanho">Tamanho do personagem; negativo conta como zero.</param>
        /// <param name="velocidadeDeMovimento">
        /// Velocidade normal do personagem, em m/s, sem o multiplicador da investida; negativa conta como zero.
        /// </param>
        /// <param name="bonusDaCarga">
        /// Bônus da carga (<see cref="GatilhoDaInvestida.Bonus"/>; ex.: 0,5 para +50%); negativo conta como zero.
        /// </param>
        /// <returns>Dano finito e não negativo, sem limite além do maior <c>float</c>.</returns>
        /// <exception cref="ArgumentException">Se algum valor não for finito.</exception>
        public float Calcular(float tamanho, float velocidadeDeMovimento, float bonusDaCarga)
        {
            ValidarFinito(tamanho, nameof(tamanho));
            ValidarFinito(velocidadeDeMovimento, nameof(velocidadeDeMovimento));
            ValidarFinito(bonusDaCarga, nameof(bonusDaCarga));

            var doTamanho = Math.Sqrt(Math.Max(0d, tamanho) / TamanhoDeReferencia);
            var daVelocidade = Math.Max(0d, velocidadeDeMovimento) / VelocidadeDeReferencia;
            var daCarga = 1d + Math.Max(0d, bonusDaCarga);
            return (float)Math.Min(float.MaxValue, DanoDeReferencia * doTamanho * daVelocidade * daCarga);
        }

        private static void ValidarFinito(float valor, string nome)
        {
            if (float.IsNaN(valor) || float.IsInfinity(valor))
            {
                throw new ArgumentException("O valor precisa ser um número finito.", nome);
            }
        }

        private static void ValidarPositivo(float valor, string nome)
        {
            ValidarFinito(valor, nome);
            if (valor <= 0f)
            {
                throw new ArgumentException("O valor precisa ser maior que zero.", nome);
            }
        }
    }
}
