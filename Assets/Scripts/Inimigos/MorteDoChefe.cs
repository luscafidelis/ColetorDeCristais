using System;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O tempo da queda do chefe da arena quando morre (C# puro): ele tomba para trás, fica um tempo no chão e some.
    /// </summary>
    public readonly struct MorteDoChefe
    {
        /// <summary>Quanto ele leva para tombar, em segundos (zero ou mais).</summary>
        public float TempoTombando { get; }

        /// <summary>Quanto ele fica no chão depois de tombar, em segundos (zero ou mais).</summary>
        public float TempoCaido { get; }

        /// <summary>O tempo inteiro, da morte até sumir.</summary>
        public float Duracao => TempoTombando + TempoCaido;

        /// <exception cref="ArgumentException">Se algum tempo for negativo ou não finito.</exception>
        public MorteDoChefe(float tempoTombando, float tempoCaido)
        {
            if (!Valido(tempoTombando))
            {
                throw new ArgumentException("O tempo tombando precisa ser finito e não negativo.", nameof(tempoTombando));
            }

            if (!Valido(tempoCaido))
            {
                throw new ArgumentException("O tempo caído precisa ser finito e não negativo.", nameof(tempoCaido));
            }

            TempoTombando = tempoTombando;
            TempoCaido = tempoCaido;
        }

        /// <summary>Quanto ele já tombou, de 0 (em pé) a 1 (deitado), pelo tempo desde a morte.</summary>
        /// <param name="tempo">Segundos desde a morte.</param>
        public float Inclinacao(float tempo)
        {
            if (TempoTombando <= 0f)
            {
                return 1f;
            }

            var fracao = tempo / TempoTombando;
            return fracao <= 0f ? 0f : fracao >= 1f ? 1f : fracao;
        }

        /// <summary>Indica se ele já sumiu, pelo tempo desde a morte.</summary>
        /// <param name="tempo">Segundos desde a morte.</param>
        public bool Sumiu(float tempo) => tempo >= Duracao;

        private static bool Valido(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor) && valor >= 0f;
    }
}
