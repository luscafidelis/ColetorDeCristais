using System;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// A perseguição do faxineiro, em C# puro: quando ele começa e quando desiste de seguir o Carniça, e o passo até ele.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>As distâncias são o espaço entre as bordas do faxineiro e do Carniça, no chão.</item>
    /// <item>Ele começa a perseguir a até <see cref="DistanciaParaComecar"/>, com o caminho livre, e continua até a
    /// distância passar de <see cref="DistanciaParaDesistir"/> ou o caminho ficar fechado.</item>
    /// <item>O passo vai em linha reta até o Carniça e para antes do que estiver à frente, deixando a folga.</item>
    /// </list>
    /// </remarks>
    public sealed class PerseguicaoDoFaxineiro
    {
        /// <summary>Cria a perseguição, sem perseguir.</summary>
        /// <param name="distanciaParaComecar">Distância em que ele começa a perseguir (finita, zero ou mais).</param>
        /// <param name="distanciaParaDesistir">Distância a partir da qual ele desiste (finita e não menor que a de
        /// começar).</param>
        /// <exception cref="ArgumentException">Se alguma distância estiver fora da faixa.</exception>
        public PerseguicaoDoFaxineiro(float distanciaParaComecar, float distanciaParaDesistir)
        {
            if (!Finito(distanciaParaComecar) || distanciaParaComecar < 0f)
            {
                throw new ArgumentException("A distância para começar precisa ser finita e não negativa.",
                    nameof(distanciaParaComecar));
            }

            if (!Finito(distanciaParaDesistir) || distanciaParaDesistir < distanciaParaComecar)
            {
                throw new ArgumentException("A distância para desistir precisa ser finita e não menor que a de começar.",
                    nameof(distanciaParaDesistir));
            }

            DistanciaParaComecar = distanciaParaComecar;
            DistanciaParaDesistir = distanciaParaDesistir;
        }

        /// <summary>Distância em que ele começa a perseguir.</summary>
        public float DistanciaParaComecar { get; }

        /// <summary>Distância a partir da qual ele desiste.</summary>
        public float DistanciaParaDesistir { get; }

        /// <summary>Indica se ele está perseguindo o Carniça.</summary>
        public bool Perseguindo { get; private set; }

        /// <summary>Atualiza a perseguição com a distância e o caminho de agora.</summary>
        /// <param name="distancia">Espaço entre as bordas (negativo se uma entrou na outra; infinito: longe).</param>
        /// <param name="caminhoLivre">Se nada além do Carniça está no caminho reto até ele.</param>
        /// <returns>Se ele persegue depois da atualização.</returns>
        /// <exception cref="ArgumentException">Se a distância for NaN.</exception>
        public bool Atualizar(float distancia, bool caminhoLivre)
        {
            if (float.IsNaN(distancia))
            {
                throw new ArgumentException("A distância não pode ser NaN.", nameof(distancia));
            }

            if (!caminhoLivre || distancia > DistanciaParaDesistir)
            {
                Perseguindo = false;
            }
            else if (distancia <= DistanciaParaComecar)
            {
                Perseguindo = true;
            }

            return Perseguindo;
        }

        /// <summary>Para de perseguir (ex.: o Carniça sumiu).</summary>
        public void Parar() => Perseguindo = false;

        /// <summary>
        /// O passo da perseguição, no chão: em linha reta até o Carniça, sem passar do espaço livre menos a folga.
        /// </summary>
        /// <param name="ateOJogador">Do faxineiro até o Carniça (o comprimento não importa; zero: não anda).</param>
        /// <param name="distancia">Quanto ele anda neste passo (finita, zero ou mais).</param>
        /// <param name="livreAFrente">Espaço livre na direção do Carniça (zero ou mais; infinito vale).</param>
        /// <param name="folga">O que ele deixa até o que está à frente (finita, zero ou mais).</param>
        /// <returns>O deslocamento no chão (x = X, y = Z do mundo).</returns>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static Vector2 Passo(Vector2 ateOJogador, float distancia, float livreAFrente, float folga)
        {
            if (!Finito(ateOJogador.x) || !Finito(ateOJogador.y))
            {
                throw new ArgumentException("A direção precisa ser finita.", nameof(ateOJogador));
            }

            if (!Finito(distancia) || distancia < 0f)
            {
                throw new ArgumentException("A distância precisa ser finita e não negativa.", nameof(distancia));
            }

            if (float.IsNaN(livreAFrente) || livreAFrente < 0f)
            {
                throw new ArgumentException("O espaço livre precisa ser não negativo (infinito vale).", nameof(livreAFrente));
            }

            if (!Finito(folga) || folga < 0f)
            {
                throw new ArgumentException("A folga precisa ser finita e não negativa.", nameof(folga));
            }

            if (ateOJogador.sqrMagnitude < 1e-8f)
            {
                return Vector2.zero;
            }

            var andou = Mathf.Min(distancia, Mathf.Max(livreAFrente - folga, 0f));
            return ateOJogador.normalized * andou;
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
