using System;
using System.Collections.Generic;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Corta as placas do piso junto das paredes, em C# puro. O piso termina numa linha paralela a cada parede, uma folga
    /// além dela (no Mercadinho, o meio da parede). Uma placa toda dentro dessa linha fica inteira; uma que passa dela é
    /// cortada, com o mesmo desenho.
    /// </summary>
    /// <remarks>
    /// <para>O contorno precisa ser convexo: assim, a área do piso é a interseção dos semiplanos de cada parede, e cortar
    /// por cada um deles, um depois do outro, dá o mesmo que cortar pela área toda.</para>
    /// <para>Coordenadas no chão, como na <see cref="PlantaDoMercadinho"/>: <c>x</c> = X do mundo, <c>y</c> = Z do mundo.</para>
    /// </remarks>
    public static class CorteDoPiso
    {
        /// <summary>Tolerância das comparações, em metros.</summary>
        public const float Tolerancia = 1e-4f;

        // O dobro da menor área de um triângulo cortado, em metros quadrados: abaixo disso, ele é descartado.
        private const float AreaMinima = 1e-8f;

        /// <summary>Como uma placa fica em relação ao contorno.</summary>
        public enum Situacao
        {
            /// <summary>Não entra no contorno: a placa não é colocada.</summary>
            Fora,

            /// <summary>Entra no contorno e não passa da folga: a placa fica inteira.</summary>
            Inteira,

            /// <summary>Entra no contorno e passa da folga: a placa é cortada.</summary>
            Cortada,
        }

        /// <summary>O lado de dentro de uma parede: os pontos até <see cref="Folga"/> além da reta dela.</summary>
        public readonly struct Semiplano
        {
            /// <summary>Cria o semiplano.</summary>
            /// <param name="ponto">Um ponto da reta da parede.</param>
            /// <param name="paraFora">Direção para fora do contorno, com comprimento 1.</param>
            /// <param name="folga">Quanto o piso passa da reta, para fora.</param>
            public Semiplano(Vector2 ponto, Vector2 paraFora, float folga)
            {
                Ponto = ponto;
                ParaFora = paraFora;
                Folga = folga;
            }

            /// <summary>Um ponto da reta da parede.</summary>
            public Vector2 Ponto { get; }

            /// <summary>Direção para fora do contorno, com comprimento 1.</summary>
            public Vector2 ParaFora { get; }

            /// <summary>Quanto o piso passa da reta, para fora.</summary>
            public float Folga { get; }

            /// <summary>Quanto o ponto está além da reta da parede: positivo fora, negativo dentro.</summary>
            public float AlemDaParede(Vector2 ponto) => Vector2.Dot(ponto - Ponto, ParaFora);

            /// <summary>Quanto o ponto está além do fim do piso: positivo fora, zero ou negativo onde há piso.</summary>
            public float AlemDoPiso(Vector2 ponto) => AlemDaParede(ponto) - Folga;
        }

        /// <summary>
        /// Uma malha de uma submalha só, com os canais que o corte mantém. As listas de normais, tangentes e UVs têm um
        /// item por vértice; a de tangentes pode ficar vazia.
        /// </summary>
        public sealed class Malha
        {
            /// <summary>Cria a malha.</summary>
            /// <exception cref="ArgumentException">
            /// Se faltar uma lista, se os canais não tiverem um item por vértice, se os triângulos não vierem de três em
            /// três ou se algum índice não existir.
            /// </exception>
            public Malha(IReadOnlyList<Vector3> posicoes, IReadOnlyList<Vector3> normais, IReadOnlyList<Vector4> tangentes,
                IReadOnlyList<Vector2> uvs, IReadOnlyList<int> triangulos)
            {
                if (posicoes == null || normais == null || tangentes == null || uvs == null || triangulos == null)
                {
                    throw new ArgumentException("A malha precisa de posições, normais, tangentes, UVs e triângulos.");
                }

                var vertices = posicoes.Count;
                if (normais.Count != vertices || uvs.Count != vertices || (tangentes.Count != 0 && tangentes.Count != vertices))
                {
                    throw new ArgumentException("Cada canal precisa de um item por vértice (as tangentes podem faltar).");
                }

                if (triangulos.Count % 3 != 0)
                {
                    throw new ArgumentException("Os triângulos vêm de três em três índices.", nameof(triangulos));
                }

                foreach (var indice in triangulos)
                {
                    if (indice < 0 || indice >= vertices)
                    {
                        throw new ArgumentException($"O índice {indice} não existe na malha.", nameof(triangulos));
                    }
                }

                Posicoes = posicoes;
                Normais = normais;
                Tangentes = tangentes;
                Uvs = uvs;
                Triangulos = triangulos;
            }

            /// <summary>Posição de cada vértice.</summary>
            public IReadOnlyList<Vector3> Posicoes { get; }

            /// <summary>Normal de cada vértice.</summary>
            public IReadOnlyList<Vector3> Normais { get; }

            /// <summary>Tangente de cada vértice, ou nenhuma.</summary>
            public IReadOnlyList<Vector4> Tangentes { get; }

            /// <summary>UV (canal 0) de cada vértice.</summary>
            public IReadOnlyList<Vector2> Uvs { get; }

            /// <summary>Índices dos vértices, de três em três.</summary>
            public IReadOnlyList<int> Triangulos { get; }
        }

        /// <summary>Os semiplanos das paredes de um contorno convexo, com o piso indo até <paramref name="folga"/> além delas.</summary>
        /// <param name="contorno">Cantos do contorno, em ordem (horária ou anti-horária).</param>
        /// <param name="folga">Quanto o piso passa de cada parede, para fora, em metros.</param>
        /// <exception cref="ArgumentException">
        /// Se o contorno tiver menos de 3 cantos, cantos repetidos ou não finitos, se não for convexo ou se a folga não for
        /// finita e maior ou igual a zero.
        /// </exception>
        public static IReadOnlyList<Semiplano> Semiplanos(IReadOnlyList<Vector2> contorno, float folga)
        {
            if (float.IsNaN(folga) || float.IsInfinity(folga) || folga < 0f)
            {
                throw new ArgumentException("A folga precisa ser finita e maior ou igual a zero.", nameof(folga));
            }

            if (contorno == null || contorno.Count < 3)
            {
                throw new ArgumentException("O contorno precisa de pelo menos 3 cantos.", nameof(contorno));
            }

            var meio = Vector2.zero;
            foreach (var canto in contorno)
            {
                if (float.IsNaN(canto.x) || float.IsInfinity(canto.x) || float.IsNaN(canto.y) || float.IsInfinity(canto.y))
                {
                    throw new ArgumentException("Os cantos do contorno precisam ser finitos.", nameof(contorno));
                }

                meio += canto;
            }

            meio /= contorno.Count;
            var sentido = 0f;
            var semiplanos = new Semiplano[contorno.Count];
            for (var i = 0; i < contorno.Count; i++)
            {
                var a = contorno[i];
                var b = contorno[(i + 1) % contorno.Count];
                var c = contorno[(i + 2) % contorno.Count];
                var lado = b - a;
                if (lado.magnitude <= Tolerancia)
                {
                    throw new ArgumentException("O contorno tem cantos repetidos.", nameof(contorno));
                }

                // Num contorno convexo, todas as curvas vão para o mesmo lado.
                var curva = lado.x * (c.y - b.y) - lado.y * (c.x - b.x);
                if (Mathf.Abs(curva) <= Tolerancia || (sentido != 0f && Mathf.Sign(curva) != sentido))
                {
                    throw new ArgumentException("O contorno precisa ser convexo, sem cantos alinhados.", nameof(contorno));
                }

                sentido = Mathf.Sign(curva);
                var paraFora = new Vector2(lado.y, -lado.x).normalized;
                if (Vector2.Dot(meio - a, paraFora) > 0f)
                {
                    paraFora = -paraFora;
                }

                semiplanos[i] = new Semiplano(a, paraFora, folga);
            }

            return semiplanos;
        }

        /// <summary>Diz se a placa fica fora, inteira ou cortada.</summary>
        /// <param name="placa">A placa, vista de cima.</param>
        /// <param name="semiplanos">Os semiplanos do contorno, de <see cref="Semiplanos"/>.</param>
        /// <exception cref="ArgumentException">Se a placa não for válida ou se faltarem os semiplanos.</exception>
        public static Situacao Classificar(Retangulo placa, IReadOnlyList<Semiplano> semiplanos)
        {
            if (!placa.Valido)
            {
                throw new ArgumentException("A placa precisa ser válida.", nameof(placa));
            }

            if (semiplanos == null || semiplanos.Count < 3)
            {
                throw new ArgumentException("Faltam os semiplanos do contorno.", nameof(semiplanos));
            }

            var cantos = new[]
            {
                placa.Minimo, new Vector2(placa.Maximo.x, placa.Minimo.y), placa.Maximo, new Vector2(placa.Minimo.x, placa.Maximo.y),
            };

            // A placa e o contorno são convexos: só se separam por um eixo dos lados de um deles.
            var minimoDoContorno = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            var maximoDoContorno = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            foreach (var semiplano in semiplanos)
            {
                minimoDoContorno = Vector2.Min(minimoDoContorno, semiplano.Ponto);
                maximoDoContorno = Vector2.Max(maximoDoContorno, semiplano.Ponto);
                var maisPerto = float.PositiveInfinity;
                foreach (var canto in cantos)
                {
                    maisPerto = Mathf.Min(maisPerto, semiplano.AlemDaParede(canto));
                }

                if (maisPerto >= -Tolerancia)
                {
                    return Situacao.Fora;
                }
            }

            if (placa.Minimo.x >= maximoDoContorno.x - Tolerancia || placa.Maximo.x <= minimoDoContorno.x + Tolerancia
                || placa.Minimo.y >= maximoDoContorno.y - Tolerancia || placa.Maximo.y <= minimoDoContorno.y + Tolerancia)
            {
                return Situacao.Fora;
            }

            foreach (var semiplano in semiplanos)
            {
                foreach (var canto in cantos)
                {
                    if (semiplano.AlemDoPiso(canto) > Tolerancia)
                    {
                        return Situacao.Cortada;
                    }
                }
            }

            return Situacao.Inteira;
        }

        /// <summary>
        /// Corta a malha no fim do piso. Cada triângulo é cortado por cada semiplano; os vértices novos ficam na linha do
        /// corte, com a posição, a normal, a tangente e o UV interpolados entre os dois vértices do lado cortado. Assim, o
        /// desenho continua no mesmo lugar, e a ordem dos vértices (o lado da frente) não muda.
        /// </summary>
        /// <param name="malha">A malha, nas coordenadas dela.</param>
        /// <param name="naPlanta">Leva uma posição da malha para o chão da planta. Precisa ser afim (giro, escala, deslocamento).</param>
        /// <param name="semiplanos">Os semiplanos do contorno, de <see cref="Semiplanos"/>.</param>
        /// <returns>A malha cortada, nas coordenadas da original; sem triângulos se nada ficar dentro.</returns>
        /// <exception cref="ArgumentException">Se faltar a malha, a função ou os semiplanos.</exception>
        public static Malha Cortar(Malha malha, Func<Vector3, Vector2> naPlanta, IReadOnlyList<Semiplano> semiplanos)
        {
            if (malha == null || naPlanta == null || semiplanos == null)
            {
                throw new ArgumentException("O corte precisa da malha, da função para a planta e dos semiplanos.");
            }

            var comTangentes = malha.Tangentes.Count > 0;
            var posicoes = new List<Vector3>();
            var normais = new List<Vector3>();
            var tangentes = new List<Vector4>();
            var uvs = new List<Vector2>();
            var triangulos = new List<int>();
            for (var t = 0; t < malha.Triangulos.Count; t += 3)
            {
                var poligono = new List<Vertice>(3);
                for (var k = 0; k < 3; k++)
                {
                    var i = malha.Triangulos[t + k];
                    poligono.Add(new Vertice(malha.Posicoes[i], malha.Normais[i], comTangentes ? malha.Tangentes[i] : Vector4.zero,
                        malha.Uvs[i]));
                }

                foreach (var semiplano in semiplanos)
                {
                    poligono = CortarPoligono(poligono, semiplano, naPlanta);
                    if (poligono.Count < 3)
                    {
                        break;
                    }
                }

                // O polígono que sobra é convexo: vira um leque de triângulos a partir do primeiro vértice, sem os que
                // ficam sem área (três vértices alinhados).
                for (var k = 1; k + 1 < poligono.Count; k++)
                {
                    var a = naPlanta(poligono[0].Posicao);
                    var b = naPlanta(poligono[k].Posicao);
                    var c = naPlanta(poligono[k + 1].Posicao);
                    if (Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) <= AreaMinima)
                    {
                        continue;
                    }

                    foreach (var vertice in new[] { poligono[0], poligono[k], poligono[k + 1] })
                    {
                        triangulos.Add(posicoes.Count);
                        posicoes.Add(vertice.Posicao);
                        normais.Add(vertice.Normal);
                        tangentes.Add(vertice.Tangente);
                        uvs.Add(vertice.Uv);
                    }
                }
            }

            return new Malha(posicoes, normais, comTangentes ? tangentes : new List<Vector4>(), uvs, triangulos);
        }

        private readonly struct Vertice
        {
            public Vertice(Vector3 posicao, Vector3 normal, Vector4 tangente, Vector2 uv)
            {
                Posicao = posicao;
                Normal = normal;
                Tangente = tangente;
                Uv = uv;
            }

            public Vector3 Posicao { get; }
            public Vector3 Normal { get; }
            public Vector4 Tangente { get; }
            public Vector2 Uv { get; }

            public static Vertice Entre(Vertice a, Vertice b, float t)
            {
                var direcao = Vector3.Lerp(a.Tangente, b.Tangente, t).normalized;
                return new Vertice(Vector3.Lerp(a.Posicao, b.Posicao, t), Vector3.Lerp(a.Normal, b.Normal, t).normalized,
                    new Vector4(direcao.x, direcao.y, direcao.z, a.Tangente.w), Vector2.Lerp(a.Uv, b.Uv, t));
            }
        }

        // Corte de Sutherland-Hodgman por um semiplano: fica o que está até o fim do piso. Um vértice em cima da linha
        // fica, e o corte só cria um vértice novo quando o lado passa de um lado da linha para o outro; assim, não há
        // vértices repetidos.
        private static List<Vertice> CortarPoligono(List<Vertice> poligono, Semiplano semiplano, Func<Vector3, Vector2> naPlanta)
        {
            var resultado = new List<Vertice>(poligono.Count + 1);
            for (var i = 0; i < poligono.Count; i++)
            {
                var atual = poligono[i];
                var proximo = poligono[(i + 1) % poligono.Count];
                var alemDoAtual = semiplano.AlemDoPiso(naPlanta(atual.Posicao));
                var alemDoProximo = semiplano.AlemDoPiso(naPlanta(proximo.Posicao));
                if (alemDoAtual <= 0f)
                {
                    resultado.Add(atual);
                }

                if ((alemDoAtual < 0f && alemDoProximo > 0f) || (alemDoAtual > 0f && alemDoProximo < 0f))
                {
                    resultado.Add(Vertice.Entre(atual, proximo, alemDoAtual / (alemDoAtual - alemDoProximo)));
                }
            }

            return resultado;
        }
    }
}
