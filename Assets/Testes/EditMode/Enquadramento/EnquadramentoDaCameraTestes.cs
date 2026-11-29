using System;
using System.Collections.Generic;
using ColetorDeCristais.Enquadramento;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ColetorDeCristais.Testes.Enquadramento
{
    /// <summary>
    /// Testes do <see cref="EnquadramentoDaCamera"/>: o chão visível, conferido com a projeção de uma câmera da Unity, e
    /// as três prioridades da mira.
    /// </summary>
    public class EnquadramentoDaCameraTestes
    {
        private const float Tolerancia = 0.001f;
        private const float Inclinacao = 60f;
        private const float Lente = 60f;

        private static readonly MargensDaTela Margens = new MargensDaTela(0.08f, 0.2f, 0.2f);
        private static readonly float[] Proporcoes = { 16f / 9f, 16f / 10f, 4f / 3f };

        // As distâncias inicial e máxima das opções de zoom: perto, média e longe.
        private static readonly float[] Distancias = { 7.8f, 9.7f, 9.3f, 11.2f, 10.7f, 12.7f };

        private Camera _camera;

        [SetUp]
        public void Preparar() => _camera = new GameObject("CameraDeTeste") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Camera>();

        [TearDown]
        public void Limpar() => Object.DestroyImmediate(_camera.gameObject);

        private static EnquadramentoDaCamera Criar(float proporcao = 16f / 9f, float distancia = 10f) =>
            new EnquadramentoDaCamera(Inclinacao, Lente, proporcao, distancia, Margens);

        // Onde a câmera da Unity mostra um ponto do chão: de (0, 0), embaixo à esquerda, a (1, 1).
        private Vector2 NaTela(EnquadramentoDaCamera enquadramento, float inclinacao, float lente, float proporcao, Vector2 mira, Vector2 ponto)
        {
            _camera.enabled = false;
            _camera.fieldOfView = lente;
            _camera.aspect = proporcao;
            _camera.transform.SetPositionAndRotation(enquadramento.Posicao(mira), Quaternion.Euler(inclinacao, 0f, 0f));
            return _camera.WorldToViewportPoint(new Vector3(ponto.x, 0f, ponto.y));
        }

        private static IEnumerable<Vector2> Piso(PlantaDoMercadinho planta)
        {
            for (var x = -10.9f; x < 11f; x += 0.7f)
            {
                for (var z = -12.9f; z < 9f; z += 0.7f)
                {
                    if (planta.DentroDasParedes(new Vector2(x, z)))
                    {
                        yield return new Vector2(x, z);
                    }
                }
            }
        }

        // --- O chão visível ---

        [TestCase(60f, 60f, 16f / 9f, 10f)]
        [TestCase(60f, 60f, 4f / 3f, 7.8f)]
        [TestCase(45f, 30f, 1.6f, 23f)]
        [TestCase(80f, 90f, 1f, 5f)]
        public void ChaoVisivel_IgualAoDeUmaCameraDaUnity(float inclinacao, float lente, float proporcao, float distancia)
        {
            var enquadramento = new EnquadramentoDaCamera(inclinacao, lente, proporcao, distancia, Margens);
            var mira = new Vector2(3f, -7f);
            foreach (var linha in new[] { -1f, -0.5f, 0f, 0.6f, 1f })
            {
                var avanco = enquadramento.Avanco(linha);
                var meiaLargura = enquadramento.MeiaLargura(avanco);
                var direita = NaTela(enquadramento, inclinacao, lente, proporcao, mira, mira + new Vector2(meiaLargura, avanco));
                var esquerda = NaTela(enquadramento, inclinacao, lente, proporcao, mira, mira + new Vector2(-meiaLargura, avanco));

                Assert.AreEqual((linha + 1f) * 0.5f, direita.y, Tolerancia, $"linha {linha}");
                Assert.AreEqual(1f, direita.x, Tolerancia, $"linha {linha}");
                Assert.AreEqual(0f, esquerda.x, Tolerancia, $"linha {linha}");
            }
        }

        [Test]
        public void Posicao_NaDistanciaDaMira()
        {
            var enquadramento = Criar(distancia: 12f);

            var posicao = enquadramento.Posicao(new Vector2(2f, 5f));

            Assert.AreEqual(12f, Vector3.Distance(posicao, new Vector3(2f, 0f, 5f)), Tolerancia);
            Assert.AreEqual(2f, posicao.x, Tolerancia);
            Assert.Less(posicao.z, 5f, "ao sul da mira");
        }

        [Test]
        public void MaisAoNorte_MostraMaisChao()
        {
            var enquadramento = Criar();

            Assert.Less(enquadramento.MeiaLargura(enquadramento.Avanco(-1f)), enquadramento.MeiaLargura(0f));
            Assert.Less(enquadramento.MeiaLargura(0f), enquadramento.MeiaLargura(enquadramento.Avanco(1f)));
            Assert.AreEqual(0f, enquadramento.Avanco(0f), Tolerancia);
        }

        // --- A mira ---

        [Test]
        public void MapaGrande_LongeDosLimites_PontoNoMeio()
        {
            var mapa = new Retangulo(Vector2.zero, new Vector2(200f, 200f));
            var ponto = new Vector2(12f, -20f);

            Assert.AreEqual(0f, Vector2.Distance(ponto, Criar().Mirar(ponto, mapa)), Tolerancia);
        }

        [Test]
        public void PertoDosLimites_ATelaParaNeles()
        {
            var mapa = new Retangulo(Vector2.zero, new Vector2(200f, 200f));
            var enquadramento = Criar();

            // Perto o bastante para a câmera parar, mas não tanto que o ponto chegue à margem da área segura.
            var norte = enquadramento.Mirar(new Vector2(0f, 94f), mapa);
            var sul = enquadramento.Mirar(new Vector2(0f, -96f), mapa);
            var leste = enquadramento.Mirar(new Vector2(95f, 0f), mapa);
            var oeste = enquadramento.Mirar(new Vector2(-95f, 0f), mapa);

            Assert.AreEqual(100f, norte.y + enquadramento.Avanco(1f), Tolerancia);
            Assert.AreEqual(-100f, sul.y + enquadramento.Avanco(-1f), Tolerancia);
            Assert.AreEqual(100f, leste.x + enquadramento.MeiaLargura(0f), Tolerancia);
            Assert.AreEqual(-100f, oeste.x - enquadramento.MeiaLargura(0f), Tolerancia);
        }

        [Test]
        public void NoCanto_OLimiteDosLadosUsaALinhaDoPonto()
        {
            var mapa = new Retangulo(Vector2.zero, new Vector2(200f, 200f));
            var enquadramento = Criar();
            var ponto = new Vector2(96f, -97f);

            var mira = enquadramento.Mirar(ponto, mapa);

            Assert.Less(ponto.y, mira.y, "o ponto fica abaixo do meio da tela");
            Assert.AreEqual(100f, mira.x + enquadramento.MeiaLargura(ponto.y - mira.y), Tolerancia);
        }

        [Test]
        public void EncostadoNoLimite_AAreaSeguraVemAntes()
        {
            var mapa = new Retangulo(Vector2.zero, new Vector2(200f, 200f));
            var enquadramento = Criar();

            var mira = enquadramento.Mirar(new Vector2(0f, 99.9f), mapa);

            Assert.AreEqual(1f - Margens.Cima, NaTela(enquadramento, Inclinacao, Lente, 16f / 9f, mira, new Vector2(0f, 99.9f)).y, Tolerancia);
            Assert.Greater(mira.y + enquadramento.Avanco(1f), 100f, "passa do limite");
        }

        [Test]
        public void MapaMenorQueATela_NoMeio_SemTirarOPontoDaAreaSegura()
        {
            var pequeno = new Retangulo(new Vector2(4f, 7f), new Vector2(2f, 2f));
            var enquadramento = Criar();

            var mira = enquadramento.Mirar(new Vector2(4.5f, 7.5f), pequeno);
            Assert.AreEqual(4f, mira.x, Tolerancia);
            Assert.AreEqual(7f, mira.y + (enquadramento.Avanco(1f) + enquadramento.Avanco(-1f)) * 0.5f, Tolerancia);

            var longe = new Vector2(40f, 7f);
            NaAreaSegura(enquadramento, 16f / 9f, enquadramento.Mirar(longe, pequeno), longe);
        }

        [Test]
        public void Segurar_SoMudaAMiraSeOPontoSairDaAreaSegura()
        {
            var enquadramento = Criar();
            var mira = new Vector2(3f, 4f);

            Assert.AreEqual(mira, enquadramento.Segurar(mira, new Vector2(4f, 5f)));

            foreach (var ponto in new[] { new Vector2(30f, 4f), new Vector2(-30f, 4f), new Vector2(3f, 30f), new Vector2(-25f, -30f) })
            {
                NaAreaSegura(enquadramento, 16f / 9f, enquadramento.Segurar(mira, ponto), ponto);
            }
        }

        [Test]
        public void Mercadinho_OPontoFicaNaAreaSegura_NoPisoInteiro()
        {
            var planta = new PlantaDoMercadinho();
            foreach (var proporcao in Proporcoes)
            {
                foreach (var distancia in Distancias)
                {
                    var enquadramento = Criar(proporcao, distancia);
                    foreach (var ponto in Piso(planta))
                    {
                        NaAreaSegura(enquadramento, proporcao, enquadramento.Mirar(ponto, planta.LimitesDaCamera), ponto);
                    }
                }
            }
        }

        [Test]
        public void Mercadinho_AMiraNaoDaSaltos()
        {
            var planta = new PlantaDoMercadinho();
            const float passo = 0.01f;
            foreach (var proporcao in Proporcoes)
            {
                foreach (var distancia in Distancias)
                {
                    var enquadramento = Criar(proporcao, distancia);
                    foreach (var ponto in Piso(planta))
                    {
                        var mira = enquadramento.Mirar(ponto, planta.LimitesDaCamera);
                        foreach (var direcao in new[] { Vector2.right, Vector2.up })
                        {
                            var vizinha = enquadramento.Mirar(ponto + direcao * passo, planta.LimitesDaCamera);
                            Assert.Less(Vector2.Distance(mira, vizinha), passo * 3f, $"{ponto}, {proporcao}, {distancia}");
                        }
                    }
                }
            }
        }

        [Test]
        public void Planta_LimitesComOMercadinhoInteiroEAsParedes()
        {
            var limites = new PlantaDoMercadinho().LimitesDaCamera;

            Assert.AreEqual(0f, Vector2.Distance(new Vector2(-11.6f, -13.6f), limites.Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(11.6f, 9.6f), limites.Maximo), Tolerancia);
        }

        // --- Valores inválidos ---

        [TestCase(60f, 0f, 1f, 1f)]
        [TestCase(60f, 180f, 1f, 1f)]
        [TestCase(60f, float.NaN, 1f, 1f)]
        [TestCase(30f, 60f, 1f, 1f, Description = "A borda de cima da tela não chega ao chão")]
        [TestCase(90f, 60f, 1f, 1f)]
        [TestCase(float.NaN, 60f, 1f, 1f)]
        [TestCase(60f, 60f, 0f, 1f)]
        [TestCase(60f, 60f, float.PositiveInfinity, 1f)]
        [TestCase(60f, 60f, 1f, 0f)]
        [TestCase(60f, 60f, 1f, float.NaN)]
        public void ValoresInvalidos_Excecao(float inclinacao, float lente, float proporcao, float distancia) =>
            Assert.Throws<ArgumentException>(() =>
                _ = new EnquadramentoDaCamera(inclinacao, lente, proporcao, distancia, Margens));

        [TestCase(-0.01f, 0f, 0f)]
        [TestCase(0f, 0.5f, 0f)]
        [TestCase(0f, 0f, float.NaN)]
        public void MargensInvalidas_Excecao(float laterais, float cima, float baixo) =>
            Assert.Throws<ArgumentException>(() => _ = new MargensDaTela(laterais, cima, baixo));

        private void NaAreaSegura(EnquadramentoDaCamera enquadramento, float proporcao, Vector2 mira, Vector2 ponto)
        {
            var tela = NaTela(enquadramento, Inclinacao, Lente, proporcao, mira, ponto);
            if (tela.x < Margens.Laterais - Tolerancia || tela.x > 1f - Margens.Laterais + Tolerancia
                || tela.y < Margens.Baixo - Tolerancia || tela.y > 1f - Margens.Cima + Tolerancia)
            {
                Assert.Fail($"{ponto} aparece em {tela} (proporção {proporcao}, distância {enquadramento.Distancia})");
            }
        }
    }
}
