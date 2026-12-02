using System;
using System.Collections.Generic;

namespace ColetorDeCristais.Partida
{
    /// <summary>
    /// Valores da <see cref="CicloDaPartida"/>: duração de cada onda, quantidade de ondas da arena e as ondas cujo chefe
    /// luta em cena. O construtor valida.
    /// </summary>
    public readonly struct ParametrosDaPartida
    {
        private readonly int[] _ondasComLuta;

        /// <summary>Duração de cada onda, em segundos.</summary>
        public float DuracaoDaOnda { get; }

        /// <summary>Ondas por arena; o chefe da última é o chefe da arena.</summary>
        public int QuantidadeDeOndas { get; }

        /// <summary>Ondas cujo chefe luta em cena (vazia se nenhuma), sem repetições.</summary>
        public IReadOnlyList<int> OndasComLuta => _ondasComLuta ?? Array.Empty<int>();

        /// <param name="duracaoDaOnda">Maior que zero e finita.</param>
        /// <param name="quantidadeDeOndas">Um ou mais.</param>
        /// <param name="ondasComLuta">Ondas cujo chefe luta em cena (nulo: nenhuma). Cada uma vai de 1 à penúltima: o
        /// chefe da arena não luta. Repetições contam uma vez.</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public ParametrosDaPartida(float duracaoDaOnda, int quantidadeDeOndas, IEnumerable<int> ondasComLuta = null)
        {
            if (float.IsNaN(duracaoDaOnda) || float.IsInfinity(duracaoDaOnda) || duracaoDaOnda <= 0f)
            {
                throw new ArgumentException("A duração da onda precisa ser finita e maior que zero.", nameof(duracaoDaOnda));
            }

            if (quantidadeDeOndas < 1)
            {
                throw new ArgumentException("A arena precisa de pelo menos uma onda.", nameof(quantidadeDeOndas));
            }

            var lutas = new List<int>();
            if (ondasComLuta != null)
            {
                foreach (var onda in ondasComLuta)
                {
                    if (onda < 1 || onda >= quantidadeDeOndas)
                    {
                        throw new ArgumentException(
                            "Uma onda com luta vai de 1 à penúltima (o chefe da arena não luta).", nameof(ondasComLuta));
                    }

                    if (!lutas.Contains(onda))
                    {
                        lutas.Add(onda);
                    }
                }
            }

            DuracaoDaOnda = duracaoDaOnda;
            QuantidadeDeOndas = quantidadeDeOndas;
            _ondasComLuta = lutas.ToArray();
        }

        /// <summary>Indica se o chefe desta onda luta em cena.</summary>
        public bool TemLuta(int onda) => Array.IndexOf(_ondasComLuta ?? Array.Empty<int>(), onda) >= 0;
    }
}
