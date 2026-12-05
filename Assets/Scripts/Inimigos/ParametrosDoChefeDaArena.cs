using System;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Valores do <see cref="ChefeDaArena"/>, validados no construtor: a velocidade, a folga até o Carniça e o toque
    /// (alcance, dano e tranco).
    /// </summary>
    public readonly struct ParametrosDoChefeDaArena
    {
        /// <summary>Velocidade, em metros por segundo (maior que zero).</summary>
        public float Velocidade { get; }

        /// <summary>Distância, em metros, que ele deixa até o Carniça ou um obstáculo à frente (zero ou mais).</summary>
        public float Folga { get; }

        /// <summary>Maior espaço entre as bordas, em metros, que ainda conta como toque (zero ou mais).</summary>
        public float AlcanceDoToque { get; }

        /// <summary>Quanto o toque tira do tamanho do Carniça (maior que zero).</summary>
        public float DanoDoToque { get; }

        /// <summary>Distância, em metros, que o toque joga o Carniça (zero ou mais).</summary>
        public float DistanciaDoTranco { get; }

        /// <exception cref="ArgumentException">Se algum valor não for finito ou estiver fora da faixa.</exception>
        public ParametrosDoChefeDaArena(float velocidade, float folga, float alcanceDoToque, float danoDoToque,
            float distanciaDoTranco)
        {
            if (!Finito(velocidade) || velocidade <= 0f)
            {
                throw new ArgumentException("A velocidade precisa ser finita e maior que zero.", nameof(velocidade));
            }

            if (!Finito(folga) || folga < 0f)
            {
                throw new ArgumentException("A folga precisa ser finita e não negativa.", nameof(folga));
            }

            if (!Finito(alcanceDoToque) || alcanceDoToque < 0f)
            {
                throw new ArgumentException("O alcance do toque precisa ser finito e não negativo.", nameof(alcanceDoToque));
            }

            if (!Finito(danoDoToque) || danoDoToque <= 0f)
            {
                throw new ArgumentException("O dano do toque precisa ser finito e maior que zero.", nameof(danoDoToque));
            }

            if (!Finito(distanciaDoTranco) || distanciaDoTranco < 0f)
            {
                throw new ArgumentException("A distância do tranco precisa ser finita e não negativa.",
                    nameof(distanciaDoTranco));
            }

            Velocidade = velocidade;
            Folga = folga;
            AlcanceDoToque = alcanceDoToque;
            DanoDoToque = danoDoToque;
            DistanciaDoTranco = distanciaDoTranco;
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
