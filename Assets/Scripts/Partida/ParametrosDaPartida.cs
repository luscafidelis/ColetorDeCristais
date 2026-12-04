using System;
using System.Collections.Generic;

namespace ColetorDeCristais.Partida
{
    /// <summary>
    /// Valores da <see cref="CicloDaPartida"/>: duração de cada onda, quantidade de ondas da arena, as ondas cujo chefe
    /// luta em cena e o tempo da apresentação do chefe da arena antes da luta. O construtor valida.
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

        /// <summary>
        /// Segundos da apresentação do chefe da arena quando ele luta: o jogo para, e a luta começa sozinha depois. Zero: a
        /// luta começa na hora.
        /// </summary>
        public float TempoDeApresentacao { get; }

        /// <param name="duracaoDaOnda">Maior que zero e finita.</param>
        /// <param name="quantidadeDeOndas">Um ou mais.</param>
        /// <param name="ondasComLuta">Ondas cujo chefe luta em cena (nulo: nenhuma). Cada uma vai de 1 à última; a última
        /// é a luta com o chefe da arena. Repetições contam uma vez.</param>
        /// <param name="tempoDeApresentacao">Segundos da apresentação do chefe da arena antes da luta (zero ou mais, finito).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public ParametrosDaPartida(float duracaoDaOnda, int quantidadeDeOndas, IEnumerable<int> ondasComLuta = null,
            float tempoDeApresentacao = 0f)
        {
            if (float.IsNaN(tempoDeApresentacao) || float.IsInfinity(tempoDeApresentacao) || tempoDeApresentacao < 0f)
            {
                throw new ArgumentException("O tempo da apresentação precisa ser finito e não negativo.",
                    nameof(tempoDeApresentacao));
            }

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
                    if (onda < 1 || onda > quantidadeDeOndas)
                    {
                        throw new ArgumentException("Uma onda com luta vai de 1 à última.", nameof(ondasComLuta));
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
            TempoDeApresentacao = tempoDeApresentacao;
        }

        /// <summary>Indica se o chefe desta onda luta em cena.</summary>
        public bool TemLuta(int onda) => Array.IndexOf(_ondasComLuta ?? Array.Empty<int>(), onda) >= 0;
    }
}
