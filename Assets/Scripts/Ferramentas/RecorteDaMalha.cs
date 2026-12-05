using System;
using System.Collections.Generic;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Recorta de uma malha com ossos a parte de alguns ossos (C# puro): os triângulos cujos três vértices têm um desses
    /// ossos como o de maior peso.
    /// </summary>
    /// <remarks>
    /// Usado pelo <see cref="CortadorDeMembros"/> para tirar do modelo do chefe da arena o pedaço de cada membro que cai.
    /// Os vértices são renumerados na ordem em que aparecem nos triângulos, sem repetir.
    /// </remarks>
    public static class RecorteDaMalha
    {
        /// <summary>
        /// Recorta os triângulos de uma submalha.
        /// </summary>
        /// <param name="triangulos">Os índices dos vértices, três por triângulo.</param>
        /// <param name="ossoDeMaiorPeso">Para cada vértice da malha, o índice do osso de maior peso.</param>
        /// <param name="ossos">Os índices dos ossos que ficam no recorte.</param>
        /// <param name="mapa">O mapa dos vértices: recebe, para cada vértice original usado, o índice novo dele. Pode vir
        /// com vértices de outras submalhas, que são reaproveitados.</param>
        /// <param name="usados">Recebe, na ordem dos índices novos, os vértices originais acrescentados ao mapa.</param>
        /// <returns>Os triângulos do recorte, com os índices novos.</returns>
        /// <exception cref="ArgumentNullException">Se alguma lista for nula.</exception>
        /// <exception cref="ArgumentException">Se os triângulos não vierem de três em três ou apontarem para um vértice
        /// que não existe.</exception>
        public static List<int> Recortar(IReadOnlyList<int> triangulos, IReadOnlyList<int> ossoDeMaiorPeso,
            ICollection<int> ossos, Dictionary<int, int> mapa, List<int> usados)
        {
            if (triangulos == null) throw new ArgumentNullException(nameof(triangulos));
            if (ossoDeMaiorPeso == null) throw new ArgumentNullException(nameof(ossoDeMaiorPeso));
            if (ossos == null) throw new ArgumentNullException(nameof(ossos));
            if (mapa == null) throw new ArgumentNullException(nameof(mapa));
            if (usados == null) throw new ArgumentNullException(nameof(usados));
            if (triangulos.Count % 3 != 0)
            {
                throw new ArgumentException("Os triângulos precisam vir de três em três índices.", nameof(triangulos));
            }

            var recorte = new List<int>();
            for (var i = 0; i < triangulos.Count; i += 3)
            {
                var dentro = true;
                for (var j = 0; j < 3; j++)
                {
                    var vertice = triangulos[i + j];
                    if (vertice < 0 || vertice >= ossoDeMaiorPeso.Count)
                    {
                        throw new ArgumentException($"O triângulo {i / 3} aponta para o vértice {vertice}, que não existe.",
                            nameof(triangulos));
                    }

                    dentro &= ossos.Contains(ossoDeMaiorPeso[vertice]);
                }

                if (!dentro)
                {
                    continue;
                }

                for (var j = 0; j < 3; j++)
                {
                    var vertice = triangulos[i + j];
                    if (!mapa.TryGetValue(vertice, out var novo))
                    {
                        novo = mapa.Count;
                        mapa.Add(vertice, novo);
                        usados.Add(vertice);
                    }

                    recorte.Add(novo);
                }
            }

            return recorte;
        }
    }
}
