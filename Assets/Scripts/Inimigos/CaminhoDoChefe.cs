using System;
using System.Collections.Generic;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Escolhe para onde o <see cref="ChefeDaArena"/> anda num caminho da malha de navegação: o fim do trecho em que ele
    /// está (o trecho mais perto dele), ou o próprio Carniça quando só falta o último trecho. Assim, um canto já passado
    /// não volta a ser o alvo, mesmo antes de o caminho ser calculado de novo.
    /// </summary>
    public static class CaminhoDoChefe
    {
        /// <summary>
        /// O próximo canto do caminho, no chão (x = X, y = Z do mundo), ou nulo quando ele deve ir direto ao Carniça: sem
        /// cantos no meio (menos de 3) ou já no último trecho.
        /// </summary>
        /// <param name="cantos">Os cantos do caminho, do começo (perto do chefe) ao fim (perto do Carniça).</param>
        /// <param name="posicao">Onde o chefe está.</param>
        /// <param name="tolerancia">A distância em que um canto já conta como alcançado (zero ou mais).</param>
        /// <exception cref="ArgumentNullException">Sem a lista de cantos.</exception>
        /// <exception cref="ArgumentException">Com a tolerância negativa ou não finita.</exception>
        public static Vector2? ProximoCanto(IReadOnlyList<Vector2> cantos, Vector2 posicao, float tolerancia)
        {
            if (cantos == null)
            {
                throw new ArgumentNullException(nameof(cantos));
            }

            if (float.IsNaN(tolerancia) || float.IsInfinity(tolerancia) || tolerancia < 0f)
            {
                throw new ArgumentException("A tolerância precisa ser finita e não negativa.", nameof(tolerancia));
            }

            if (cantos.Count < 3)
            {
                return null;
            }

            // O trecho mais perto do chefe diz onde ele está no caminho; o alvo é o fim desse trecho, ou o canto seguinte,
            // se já o alcançou.
            var trecho = 0;
            var menor = float.PositiveInfinity;
            for (var i = 0; i < cantos.Count - 1; i++)
            {
                var distancia = DistanciaAoTrecho(posicao, cantos[i], cantos[i + 1]);
                if (distancia < menor - 1e-5f)
                {
                    menor = distancia;
                    trecho = i;
                }
            }

            var alvo = trecho + 1;
            if (Vector2.Distance(cantos[alvo], posicao) <= tolerancia)
            {
                alvo++;
            }

            if (alvo < cantos.Count - 1)
            {
                return cantos[alvo];
            }

            return null;
        }

        private static float DistanciaAoTrecho(Vector2 ponto, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            var comprimento = ab.sqrMagnitude;
            var t = comprimento > 1e-8f ? Mathf.Clamp01(Vector2.Dot(ponto - a, ab) / comprimento) : 0f;
            return Vector2.Distance(ponto, a + ab * t);
        }
    }
}
