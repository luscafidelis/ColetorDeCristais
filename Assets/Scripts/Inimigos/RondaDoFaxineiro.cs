using System;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// A ronda do faxineiro, em C# puro: ele anda de leste a oeste e vira logo antes de bater em algo.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O sentido é <c>+1</c> (leste, +x) ou <c>-1</c> (oeste, −x).</item>
    /// <item>A cada passo, quem chama mede o espaço livre nos dois sentidos. Se o passo deixaria menos que a folga à
    /// frente, ele vira e anda o passo no outro sentido, no máximo até a folga. Ele nunca anda mais do que o espaço
    /// livre menos a folga, então não entra no que está à frente.</item>
    /// <item>Sem espaço nos dois sentidos, ele fica parado (<see cref="Parado"/>), virado para o último sentido.</item>
    /// <item>Vira no máximo uma vez por passo.</item>
    /// </list>
    /// </remarks>
    public class RondaDoFaxineiro
    {
        /// <summary>Cria a ronda.</summary>
        /// <param name="sentido">Sentido inicial: positivo é leste, negativo é oeste (zero não vale).</param>
        /// <exception cref="ArgumentException">Se o sentido for zero ou não finito.</exception>
        public RondaDoFaxineiro(float sentido)
        {
            if (!Finito(sentido) || sentido == 0f)
            {
                throw new ArgumentException("O sentido precisa ser positivo (leste) ou negativo (oeste).", nameof(sentido));
            }

            Sentido = sentido > 0f ? 1 : -1;
        }

        /// <summary>Sentido atual: <c>+1</c> (leste) ou <c>-1</c> (oeste).</summary>
        public int Sentido { get; private set; }

        /// <summary>Muda o sentido sem andar (ex.: ao voltar à ronda depois de uma perseguição).</summary>
        /// <param name="sentido">Positivo: leste; negativo: oeste.</param>
        /// <exception cref="ArgumentException">Se o sentido for zero ou não for finito.</exception>
        public void Apontar(float sentido)
        {
            if (!Finito(sentido) || sentido == 0f)
            {
                throw new ArgumentException("O sentido precisa ser positivo (leste) ou negativo (oeste).", nameof(sentido));
            }

            Sentido = sentido > 0f ? 1 : -1;
        }

        /// <summary>Indica se o último passo não andou nada (sem espaço nos dois sentidos ou passo zero).</summary>
        public bool Parado { get; private set; }

        /// <summary>Calcula o passo e vira, se for preciso.</summary>
        /// <param name="distancia">Quanto ele andaria neste passo, em metros (finito e não negativo).</param>
        /// <param name="livreAFrente">Espaço livre no sentido atual, em metros (não negativo; infinito vale).</param>
        /// <param name="livreAtras">Espaço livre no sentido contrário, em metros (não negativo; infinito vale).</param>
        /// <param name="folga">Distância que ele deixa até o que está à frente, em metros (finita e não negativa).</param>
        /// <returns>O deslocamento em x, com o sinal do sentido em que andou.</returns>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public float Passo(float distancia, float livreAFrente, float livreAtras, float folga)
        {
            if (!Finito(distancia) || distancia < 0f)
            {
                throw new ArgumentException("A distância precisa ser finita e não negativa.", nameof(distancia));
            }

            ConferirLivre(livreAFrente, nameof(livreAFrente));
            ConferirLivre(livreAtras, nameof(livreAtras));
            if (!Finito(folga) || folga < 0f)
            {
                throw new ArgumentException("A folga precisa ser finita e não negativa.", nameof(folga));
            }

            var livre = livreAFrente;
            if (livreAFrente - distancia < folga)
            {
                Sentido = -Sentido;
                livre = livreAtras;
            }

            var andou = Math.Min(distancia, Math.Max(livre - folga, 0f));
            Parado = andou <= 0f;
            return andou * Sentido;
        }

        private static void ConferirLivre(float livre, string nome)
        {
            if (float.IsNaN(livre) || livre < 0f)
            {
                throw new ArgumentException("O espaço livre precisa ser não negativo (infinito vale).", nome);
            }
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
