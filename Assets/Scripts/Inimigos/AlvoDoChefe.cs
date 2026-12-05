using System;
using System.Collections.Generic;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Para onde o chefe da arena vai (C# puro): a carne mais perto dele, até um alcance; sem carne perto, o Carniça.
    /// </summary>
    public static class AlvoDoChefe
    {
        /// <summary>Índice devolvido quando não há carne ao alcance: ele persegue o Carniça.</summary>
        public const int Carnica = -1;

        /// <summary>
        /// Escolhe a carne mais perto do chefe, até o alcance.
        /// </summary>
        /// <param name="chefe">Onde o chefe está, no chão (x = X, y = Z do mundo).</param>
        /// <param name="carnes">Onde estão as carnes, no chão.</param>
        /// <param name="alcance">A maior distância, do centro do chefe ao centro da carne, que ainda conta (zero ou
        /// mais).</param>
        /// <returns>O índice da carne mais perto ao alcance (na distância igual, a primeira da lista), ou
        /// <see cref="Carnica"/>.</returns>
        /// <exception cref="ArgumentNullException">Se a lista for nula.</exception>
        /// <exception cref="ArgumentException">Se o alcance for negativo ou não for um número.</exception>
        public static int Escolher(Vector2 chefe, IReadOnlyList<Vector2> carnes, float alcance)
        {
            if (carnes == null)
            {
                throw new ArgumentNullException(nameof(carnes));
            }

            if (float.IsNaN(alcance) || alcance < 0f)
            {
                throw new ArgumentException("O alcance precisa ser zero ou mais.", nameof(alcance));
            }

            var escolhida = Carnica;
            var menor = alcance * alcance;
            for (var i = 0; i < carnes.Count; i++)
            {
                var distancia = (carnes[i] - chefe).sqrMagnitude;
                if (distancia <= menor && (escolhida == Carnica || distancia < menor))
                {
                    escolhida = i;
                    menor = distancia;
                }
            }

            return escolhida;
        }
    }
}
