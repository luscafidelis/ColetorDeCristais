using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes do <see cref="CorteDoPiso"/> (placas do piso cortadas no meio das paredes).</summary>
    public class CorteDoPisoTestes
    {
        private const float Tolerancia = 0.0001f;

        // Um quadrado de 4 m, com cantos de (0; 0) a (4; 4), e um triângulo com um lado na diagonal.
        private static readonly Vector2[] Quadrado =
            { new Vector2(0f, 0f), new Vector2(0f, 4f), new Vector2(4f, 4f), new Vector2(4f, 0f) };

        private static readonly Vector2[] Triangulo = { new Vector2(0f, 0f), new Vector2(0f, 4f), new Vector2(4f, 0f) };

        /// <summary>Uma placa de 1 m deitada no chão (y = 0), em dois triângulos virados para cima, como a da Kenney.</summary>
        private static CorteDoPiso.Malha Placa(Vector2 centro, float escala = 1f)
        {
            var posicoes = new[] { new Vector2(-0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, -0.5f) }
                .Select(p => new Vector3(centro.x + p.x, 0f, centro.y + p.y) * escala).ToArray();
            var uvs = posicoes.Select(p => Uv(p / escala)).ToArray();
            return new CorteDoPiso.Malha(posicoes, Enumerable.Repeat(Vector3.up, 4).ToArray(),
                Enumerable.Repeat(new Vector4(1f, 0f, 0f, -1f), 4).ToArray(), uvs, new[] { 0, 1, 2, 0, 2, 3 });
        }

        // O desenho da placa: o UV é uma função afim da posição no chão.
        private static Vector2 Uv(Vector3 posicao) => new Vector2(0.1f + posicao.x * 0.25f, 0.6f - posicao.z * 0.125f);

        private static Vector2 NoChao(Vector3 posicao) => new Vector2(posicao.x, posicao.z);

        /// <summary>Área vista de cima, somando os triângulos.</summary>
        private static float Area(CorteDoPiso.Malha malha, Func<Vector3, Vector2> naPlanta)
        {
            var area = 0f;
            for (var t = 0; t < malha.Triangulos.Count; t += 3)
            {
                var a = naPlanta(malha.Posicoes[malha.Triangulos[t]]);
                var b = naPlanta(malha.Posicoes[malha.Triangulos[t + 1]]);
                var c = naPlanta(malha.Posicoes[malha.Triangulos[t + 2]]);
                area += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) * 0.5f;
            }

            return area;
        }

        [Test]
        public void Semiplanos_ParaForaDoContorno_NosDoisSentidos()
        {
            foreach (var contorno in new[] { Quadrado, Quadrado.Reverse().ToArray() })
            {
                var semiplanos = CorteDoPiso.Semiplanos(contorno, 0.3f);

                Assert.AreEqual(4, semiplanos.Count);
                foreach (var semiplano in semiplanos)
                {
                    Assert.AreEqual(1f, semiplano.ParaFora.magnitude, Tolerancia);
                    Assert.AreEqual(0.3f, semiplano.Folga, Tolerancia);
                    Assert.Less(semiplano.AlemDaParede(new Vector2(2f, 2f)), 0f, "o meio fica dentro");
                }

                Assert.AreEqual(4, semiplanos.Count(s => s.AlemDoPiso(new Vector2(2f, 2f)) < 0f));
                Assert.That(semiplanos.Max(s => s.AlemDoPiso(new Vector2(4.3f, 2f))), Is.EqualTo(0f).Within(Tolerancia), "fim do piso a leste");
                Assert.That(semiplanos.Max(s => s.AlemDaParede(new Vector2(4.3f, 2f))), Is.EqualTo(0.3f).Within(Tolerancia), "meio da parede");
            }
        }

        [Test]
        public void Semiplanos_ValoresInvalidos_Excecao()
        {
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(null, 0.3f), "sem contorno");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(Quadrado.Take(2).ToArray(), 0.3f), "2 cantos");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(Quadrado, -0.1f), "folga negativa");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(Quadrado, float.NaN), "folga NaN");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(Quadrado, float.PositiveInfinity), "folga infinita");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(
                new[] { Quadrado[0], Quadrado[1], new Vector2(float.NaN, 4f), Quadrado[3] }, 0.3f), "canto NaN");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(
                new[] { Quadrado[0], Quadrado[0], Quadrado[2], Quadrado[3] }, 0.3f), "canto repetido");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(
                new[] { Quadrado[0], new Vector2(0f, 2f), Quadrado[1], Quadrado[2], Quadrado[3] }, 0.3f), "cantos alinhados");
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Semiplanos(
                new[] { Quadrado[0], Quadrado[1], new Vector2(2f, 2f), Quadrado[2], Quadrado[3] }, 0.3f), "não convexo");
        }

        [TestCase(2f, 2f, CorteDoPiso.Situacao.Inteira, TestName = "Classificar_NoMeio_Inteira")]
        [TestCase(3.5f, 2f, CorteDoPiso.Situacao.Inteira, TestName = "Classificar_EncostadaNaParede_Inteira")]
        [TestCase(3.7f, 2f, CorteDoPiso.Situacao.Inteira, TestName = "Classificar_AteOFimDoPiso_Inteira")]
        [TestCase(3.9f, 2f, CorteDoPiso.Situacao.Cortada, TestName = "Classificar_PassaDoFimDoPiso_Cortada")]
        [TestCase(3.9f, 3.9f, CorteDoPiso.Situacao.Cortada, TestName = "Classificar_NoCanto_Cortada")]
        [TestCase(4.5f, 2f, CorteDoPiso.Situacao.Fora, TestName = "Classificar_EncostadaPorFora_Fora")]
        [TestCase(4.6f, 2f, CorteDoPiso.Situacao.Fora, TestName = "Classificar_EmbaixoDaParede_Fora")]
        [TestCase(-3f, 9f, CorteDoPiso.Situacao.Fora, TestName = "Classificar_Longe_Fora")]
        public void Classificar_NoQuadrado(float x, float y, CorteDoPiso.Situacao esperada)
        {
            var semiplanos = CorteDoPiso.Semiplanos(Quadrado, 0.3f);

            Assert.AreEqual(esperada, CorteDoPiso.Classificar(new Retangulo(new Vector2(x, y), Vector2.one), semiplanos));
        }

        [Test]
        public void Classificar_NaDiagonal_CortadaQuandoEntra_ForaQuandoSoEncosta()
        {
            // A diagonal é a reta x + y = 4, e o fim do piso, x + y = 4 + 0,3·√2.
            var semiplanos = CorteDoPiso.Semiplanos(Triangulo, 0.3f);

            Assert.AreEqual(CorteDoPiso.Situacao.Inteira, CorteDoPiso.Classificar(new Retangulo(new Vector2(0.5f, 0.5f), Vector2.one), semiplanos));
            Assert.AreEqual(CorteDoPiso.Situacao.Inteira, CorteDoPiso.Classificar(new Retangulo(new Vector2(1.5f, 1.5f), Vector2.one), semiplanos),
                "o canto encosta na diagonal");
            Assert.AreEqual(CorteDoPiso.Situacao.Cortada, CorteDoPiso.Classificar(new Retangulo(new Vector2(2.5f, 1.5f), Vector2.one), semiplanos),
                "a diagonal passa pela placa");
            Assert.AreEqual(CorteDoPiso.Situacao.Fora, CorteDoPiso.Classificar(new Retangulo(new Vector2(2.5f, 2.5f), Vector2.one), semiplanos),
                "o canto encosta na diagonal por fora");
            Assert.AreEqual(CorteDoPiso.Situacao.Fora, CorteDoPiso.Classificar(new Retangulo(new Vector2(3.5f, 3.5f), Vector2.one), semiplanos),
                "além da diagonal, dentro da caixa do contorno");
            Assert.AreEqual(CorteDoPiso.Situacao.Fora, CorteDoPiso.Classificar(new Retangulo(new Vector2(-0.5f, 2f), Vector2.one), semiplanos),
                "do outro lado da parede oeste");
        }

        [Test]
        public void Classificar_ValoresInvalidos_Excecao()
        {
            var semiplanos = CorteDoPiso.Semiplanos(Quadrado, 0.3f);

            Assert.Throws<ArgumentException>(() => CorteDoPiso.Classificar(new Retangulo(new Vector2(float.NaN, 2f), Vector2.one), semiplanos));
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Classificar(new Retangulo(new Vector2(2f, 2f), Vector2.zero), semiplanos));
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Classificar(new Retangulo(new Vector2(2f, 2f), Vector2.one), null));
            Assert.Throws<ArgumentException>(() =>
                CorteDoPiso.Classificar(new Retangulo(new Vector2(2f, 2f), Vector2.one), semiplanos.Take(2).ToArray()));
        }

        [Test]
        public void Cortar_PlacaToda_Dentro_MesmaArea()
        {
            var cortada = CorteDoPiso.Cortar(Placa(new Vector2(2f, 2f)), NoChao, CorteDoPiso.Semiplanos(Quadrado, 0.3f));

            Assert.AreEqual(6, cortada.Triangulos.Count);
            Assert.AreEqual(1f, Area(cortada, NoChao), Tolerancia);
        }

        [Test]
        public void Cortar_PlacaToda_Fora_SemTriangulos()
        {
            var cortada = CorteDoPiso.Cortar(Placa(new Vector2(6f, 2f)), NoChao, CorteDoPiso.Semiplanos(Quadrado, 0.3f));

            Assert.IsEmpty(cortada.Triangulos);
            Assert.IsEmpty(cortada.Posicoes);
        }

        [Test]
        public void Cortar_NoMeioDaParede_MesmoDesenhoENormaisETangentes()
        {
            var semiplanos = CorteDoPiso.Semiplanos(Quadrado, 0.3f);
            var cortada = CorteDoPiso.Cortar(Placa(new Vector2(3.9f, 3.9f)), NoChao, semiplanos);

            // Sobra de 3,4 a 4,3 nos dois eixos.
            Assert.AreEqual(0.81f, Area(cortada, NoChao), Tolerancia);
            Assert.AreEqual(cortada.Posicoes.Count, cortada.Tangentes.Count);
            for (var i = 0; i < cortada.Posicoes.Count; i++)
            {
                var posicao = cortada.Posicoes[i];
                Assert.That(semiplanos.Max(s => s.AlemDoPiso(NoChao(posicao))), Is.LessThanOrEqualTo(Tolerancia), $"{posicao}");
                Assert.That(Vector2.Distance(Uv(posicao), cortada.Uvs[i]), Is.LessThan(Tolerancia), "o desenho não se mexe");
                Assert.That(Vector3.Distance(Vector3.up, cortada.Normais[i]), Is.LessThan(Tolerancia), "normal");
                Assert.That(Vector4.Distance(new Vector4(1f, 0f, 0f, -1f), cortada.Tangentes[i]), Is.LessThan(Tolerancia), "tangente");
            }

            // Os triângulos continuam com a mesma frente da placa original.
            var frente = Vector3.Cross(Vector3.forward, Vector3.right);
            for (var t = 0; t < cortada.Triangulos.Count; t += 3)
            {
                var a = cortada.Posicoes[cortada.Triangulos[t]];
                var b = cortada.Posicoes[cortada.Triangulos[t + 1]];
                var c = cortada.Posicoes[cortada.Triangulos[t + 2]];
                Assert.Greater(Vector3.Dot(Vector3.Cross(b - a, c - a), frente), 0f, $"triângulo {t / 3}");
            }
        }

        [Test]
        public void Cortar_NaDiagonal_FicaAteOFimDoPiso_ComOMesmoDesenho()
        {
            var semiplanos = CorteDoPiso.Semiplanos(Triangulo, 0.3f);
            var limite = 4f + 0.3f * Mathf.Sqrt(2f);

            var cortada = CorteDoPiso.Cortar(Placa(new Vector2(2.5f, 1.5f)), NoChao, semiplanos);

            // Da placa de (2; 1) a (3; 2), sai o triângulo com x + y além do limite, de catetos 5 - limite.
            var catetos = 5f - limite;
            Assert.AreEqual(1f - catetos * catetos * 0.5f, Area(cortada, NoChao), Tolerancia);
            for (var i = 0; i < cortada.Posicoes.Count; i++)
            {
                var posicao = cortada.Posicoes[i];
                Assert.That(posicao.x + posicao.z, Is.LessThanOrEqualTo(limite + Tolerancia), $"{posicao}");
                Assert.That(Vector2.Distance(Uv(posicao), cortada.Uvs[i]), Is.LessThan(Tolerancia), "o desenho não se mexe");
            }
        }

        [Test]
        public void Cortar_UsaAPosicaoNaPlanta_EDevolveNasCoordenadasDaMalha()
        {
            // A malha em centímetros, como num modelo sem a escala aplicada.
            var semiplanos = CorteDoPiso.Semiplanos(Quadrado, 0.3f);
            Func<Vector3, Vector2> naPlanta = p => NoChao(p * 0.01f);
            var cortada = CorteDoPiso.Cortar(Placa(new Vector2(3.9f, 2f), 100f), naPlanta, semiplanos);

            Assert.AreEqual(0.9f, Area(cortada, naPlanta), Tolerancia, "de 3,4 a 4,3 em x");
            Assert.AreEqual(430f, cortada.Posicoes.Max(p => p.x), 0.01f, "em centímetros");
            for (var i = 0; i < cortada.Posicoes.Count; i++)
            {
                Assert.That(Vector2.Distance(Uv(cortada.Posicoes[i] * 0.01f), cortada.Uvs[i]), Is.LessThan(Tolerancia));
            }
        }

        [Test]
        public void Cortar_SemTangentes_DevolveSemTangentes()
        {
            var placa = Placa(new Vector2(3.9f, 2f));
            var semTangentes = new CorteDoPiso.Malha(placa.Posicoes, placa.Normais, new Vector4[0], placa.Uvs, placa.Triangulos);

            var cortada = CorteDoPiso.Cortar(semTangentes, NoChao, CorteDoPiso.Semiplanos(Quadrado, 0.3f));

            Assert.IsNotEmpty(cortada.Posicoes);
            Assert.IsEmpty(cortada.Tangentes);
        }

        [Test]
        public void Malha_E_Cortar_ValoresInvalidos_Excecao()
        {
            var placa = Placa(new Vector2(2f, 2f));
            var semiplanos = CorteDoPiso.Semiplanos(Quadrado, 0.3f);
            IReadOnlyList<Vector3> tresNormais = placa.Normais.Take(3).ToArray();

            Assert.Throws<ArgumentException>(() => new CorteDoPiso.Malha(null, placa.Normais, placa.Tangentes, placa.Uvs, placa.Triangulos));
            Assert.Throws<ArgumentException>(() => new CorteDoPiso.Malha(placa.Posicoes, tresNormais, placa.Tangentes, placa.Uvs, placa.Triangulos));
            Assert.Throws<ArgumentException>(() => new CorteDoPiso.Malha(placa.Posicoes, placa.Normais, new Vector4[2], placa.Uvs, placa.Triangulos));
            Assert.Throws<ArgumentException>(() => new CorteDoPiso.Malha(placa.Posicoes, placa.Normais, placa.Tangentes, placa.Uvs, new[] { 0, 1 }));
            Assert.Throws<ArgumentException>(() => new CorteDoPiso.Malha(placa.Posicoes, placa.Normais, placa.Tangentes, placa.Uvs, new[] { 0, 1, 4 }));
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Cortar(null, NoChao, semiplanos));
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Cortar(placa, null, semiplanos));
            Assert.Throws<ArgumentException>(() => CorteDoPiso.Cortar(placa, NoChao, null));
        }
    }
}
