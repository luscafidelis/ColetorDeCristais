using System;
using System.Collections.Generic;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Base de uma peça girada no chão (plano x, z), em C# puro. Serve para peças encostadas numa parede diagonal, que o
    /// <see cref="Retangulo"/>, alinhado aos eixos, não descreve.
    /// </summary>
    /// <remarks>
    /// O giro é em torno do Y, em graus, como na Unity: com 0, a frente da peça olha para o norte (+z); com 90, para o
    /// leste (+x).
    /// </remarks>
    public readonly struct PecaGirada
    {
        /// <summary>Cria a peça.</summary>
        /// <param name="centro">Centro no chão.</param>
        /// <param name="tamanho">Largura e fundo, nos eixos da peça.</param>
        /// <param name="giro">Giro em torno do Y, em graus.</param>
        /// <exception cref="ArgumentException">
        /// Se algum valor não for finito ou se o tamanho não for maior que zero.
        /// </exception>
        public PecaGirada(Vector2 centro, Vector2 tamanho, float giro)
        {
            if (float.IsNaN(giro) || float.IsInfinity(giro))
            {
                throw new ArgumentException("O giro precisa ser finito.", nameof(giro));
            }

            var semGiro = new Retangulo(centro, tamanho); // confere o centro e o tamanho
            Centro = semGiro.Centro;
            Tamanho = semGiro.Tamanho;
            Giro = giro;
            var radianos = giro * Mathf.Deg2Rad;
            Frente = new Vector2(Mathf.Sin(radianos), Mathf.Cos(radianos));
            Direita = new Vector2(Frente.y, -Frente.x);
        }

        /// <summary>Centro no chão.</summary>
        public Vector2 Centro { get; }

        /// <summary>Largura e fundo, nos eixos da peça.</summary>
        public Vector2 Tamanho { get; }

        /// <summary>Giro em torno do Y, em graus.</summary>
        public float Giro { get; }

        /// <summary>Direção para onde a frente olha.</summary>
        public Vector2 Frente { get; }

        /// <summary>Direção do lado direito de quem olha na direção da frente.</summary>
        public Vector2 Direita { get; }

        /// <summary>Os cantos: atrás à esquerda, atrás à direita, na frente à direita e na frente à esquerda.</summary>
        public IReadOnlyList<Vector2> Cantos
        {
            get
            {
                var lado = Direita * (Tamanho.x * 0.5f);
                var fundo = Frente * (Tamanho.y * 0.5f);
                return new[]
                {
                    Centro - lado - fundo,
                    Centro + lado - fundo,
                    Centro + lado + fundo,
                    Centro - lado + fundo,
                };
            }
        }

        /// <summary>O menor retângulo alinhado aos eixos que envolve a peça.</summary>
        public Retangulo Envolvente
        {
            get
            {
                var minimo = Cantos[0];
                var maximo = minimo;
                foreach (var canto in Cantos)
                {
                    minimo = Vector2.Min(minimo, canto);
                    maximo = Vector2.Max(maximo, canto);
                }

                return Retangulo.PelosCantos(minimo, maximo);
            }
        }
    }
}
