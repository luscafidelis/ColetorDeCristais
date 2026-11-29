using System;

namespace ColetorDeCristais.Corpo
{
    /// <summary>
    /// Bloqueios da barreira de gelo, em C# puro: quantos estão prontos, quantos cabem e a recarga.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Um bloqueio novo já chega pronto.</item>
    /// <item>Com algum bloqueio gasto, volta um de cada vez, até o total. Um bloqueio gasto durante uma recarga não a
    /// reinicia: espera a vez dele.</item>
    /// <item>Cada recarga usa o tempo do momento em que começa; uma recarga em andamento não muda.</item>
    /// </list>
    /// </remarks>
    public sealed class BarreiraDeGelo
    {
        /// <summary>Quantos bloqueios a barreira tem no máximo.</summary>
        public int Total { get; private set; }

        /// <summary>Quantos bloqueios estão prontos.</summary>
        public int Prontos { get; private set; }

        /// <summary>Segundos até o próximo bloqueio voltar (zero com todos prontos).</summary>
        public float RecargaRestante { get; private set; }

        /// <summary>Indica se há pelo menos um bloqueio pronto.</summary>
        public bool Ativa => Prontos > 0;

        /// <summary>Muda o total. Os bloqueios a mais chegam prontos; se o total diminuir, os prontos não passam dele.</summary>
        /// <exception cref="ArgumentException">Se o total for negativo.</exception>
        public void DefinirTotal(int total)
        {
            if (total < 0)
            {
                throw new ArgumentException("O total não pode ser negativo.", nameof(total));
            }

            Prontos = total > Total ? Prontos + (total - Total) : Math.Min(Prontos, total);
            Total = total;
            if (Prontos >= Total)
            {
                RecargaRestante = 0f;
            }
        }

        /// <summary>Gasta um bloqueio, se houver, e começa a recarga se ela estiver parada.</summary>
        /// <param name="recarga">Segundos para um bloqueio voltar.</param>
        /// <returns><c>true</c> se a batida foi bloqueada.</returns>
        /// <exception cref="ArgumentException">Se a recarga não for finita e maior que zero.</exception>
        public bool TentarBloquear(float recarga)
        {
            ValidarRecarga(recarga);
            if (!Ativa)
            {
                return false;
            }

            Prontos--;
            if (RecargaRestante <= 0f)
            {
                RecargaRestante = recarga;
            }

            return true;
        }

        /// <summary>Faz o tempo da recarga passar.</summary>
        /// <param name="deltaTempo">Segundos desde o último quadro (zero ou mais).</param>
        /// <param name="recarga">Segundos para um bloqueio voltar, usados pelas recargas que começarem agora.</param>
        /// <exception cref="ArgumentException">Se o tempo for negativo ou não finito, ou a recarga não for maior que zero.</exception>
        public void Atualizar(float deltaTempo, float recarga)
        {
            if (float.IsNaN(deltaTempo) || float.IsInfinity(deltaTempo) || deltaTempo < 0f)
            {
                throw new ArgumentException("O tempo do quadro precisa ser finito e não negativo.", nameof(deltaTempo));
            }

            ValidarRecarga(recarga);
            while (Prontos < Total)
            {
                if (deltaTempo < RecargaRestante)
                {
                    RecargaRestante -= deltaTempo;
                    return;
                }

                // O que sobra do quadro já conta para o próximo bloqueio.
                deltaTempo -= RecargaRestante;
                Prontos++;
                RecargaRestante = Prontos < Total ? recarga : 0f;
            }
        }

        private static void ValidarRecarga(float recarga)
        {
            if (float.IsNaN(recarga) || float.IsInfinity(recarga) || recarga <= 0f)
            {
                throw new ArgumentException("A recarga precisa ser finita e maior que zero.", nameof(recarga));
            }
        }
    }
}
