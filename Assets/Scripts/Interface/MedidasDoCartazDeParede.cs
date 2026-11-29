using System;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Medidas dos cartazes das paredes, em C# puro, em metros e graus. O cartaz fica preso na frente da parede e inclina
    /// para trás, por cima dela, para ficar mais virado para a câmera, que olha de cima.
    /// </summary>
    public static class MedidasDoCartazDeParede
    {
        /// <summary>Largura do cartaz.</summary>
        public const float Largura = 1.3f;

        /// <summary>Altura do cartaz, medida nele mesmo (inclinado, ele fica mais baixo).</summary>
        public const float Altura = 2.4f;

        /// <summary>Quanto o cartaz inclina para trás, em graus (0 = em pé).</summary>
        public const float Inclinacao = 35f;

        /// <summary>Altura da base do cartaz em relação ao chão.</summary>
        public const float AlturaDaBase = 0.55f;

        /// <summary>Altura das paredes da Kenney.</summary>
        public const float AlturaDaParede = 1f;

        /// <summary>Espaço entre o cartaz e a quina de cima da parede, para um não atravessar o outro.</summary>
        public const float Folga = 0.03f;

        /// <summary>Unidades do Canvas por metro.</summary>
        public const float UnidadesPorMetro = 100f;

        /// <summary>
        /// Quanto a base fica à frente da parede, em metros: o necessário para o cartaz passar pela frente da quina de
        /// cima dela.
        /// </summary>
        public static float Avanco =>
            (float)((AlturaDaParede - AlturaDaBase) * Math.Tan(Inclinacao * Math.PI / 180.0)) + Folga;

        /// <summary>
        /// Centros, em x, de cartazes espalhados por igual num trecho de parede, com os das pontas encostados no começo e
        /// no fim dele. Um cartaz só fica no meio.
        /// </summary>
        /// <param name="inicio">Começo do trecho, em x.</param>
        /// <param name="fim">Fim do trecho, em x.</param>
        /// <param name="quantidade">Quantos cartazes (pelo menos 1).</param>
        /// <exception cref="ArgumentException">Se não houver cartazes ou se eles não couberem no trecho.</exception>
        public static float[] Espalhar(float inicio, float fim, int quantidade)
        {
            if (quantidade < 1)
            {
                throw new ArgumentException("O trecho precisa de pelo menos um cartaz.", nameof(quantidade));
            }

            var sobra = fim - inicio - quantidade * Largura;
            if (float.IsNaN(sobra) || float.IsInfinity(sobra) || sobra < 0f)
            {
                throw new ArgumentException($"{quantidade} cartazes não cabem de {inicio} a {fim}.", nameof(quantidade));
            }

            var centros = new float[quantidade];
            for (var i = 0; i < quantidade; i++)
            {
                centros[i] = quantidade == 1
                    ? (inicio + fim) * 0.5f
                    : Mathf.Lerp(inicio + Largura * 0.5f, fim - Largura * 0.5f, i / (quantidade - 1f));
            }

            return centros;
        }
    }
}
