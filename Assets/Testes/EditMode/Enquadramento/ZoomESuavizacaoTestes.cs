using System;
using ColetorDeCristais.Enquadramento;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Enquadramento
{
    /// <summary>Testes do <see cref="ZoomDaCamera"/>, da <see cref="Suavizacao"/> e dos <see cref="ParametrosDaCamera"/>.</summary>
    public class ZoomESuavizacaoTestes
    {
        private const float Tolerancia = 0.0001f;

        private static readonly ZoomDaCamera Zoom = new ZoomDaCamera(9f, 12f, 0.4f, 1f);

        [TestCase(0f, 9f)]
        [TestCase(0.0625f, 9f, Description = "Encolhido: nunca mais perto que no início")]
        [TestCase(0.4f, 9f)]
        [TestCase(0.7f, 10.5f)]
        [TestCase(1f, 12f)]
        [TestCase(5f, 12f)]
        public void Distancia_CresceDoTamanhoInicialAoFinal(float tamanho, float esperada) =>
            Assert.AreEqual(esperada, Zoom.Distancia(tamanho), Tolerancia);

        [Test]
        public void Distancia_IniciaisIguais_NaoMuda() =>
            Assert.AreEqual(9f, new ZoomDaCamera(9f, 9f, 0f, 1f).Distancia(0.5f), Tolerancia);

        [TestCase(0f, 12f, 0.4f, 1f)]
        [TestCase(9f, 8f, 0.4f, 1f)]
        [TestCase(9f, float.PositiveInfinity, 0.4f, 1f)]
        [TestCase(float.NaN, 12f, 0.4f, 1f)]
        [TestCase(9f, 12f, -0.1f, 1f)]
        [TestCase(9f, 12f, 1f, 1f)]
        [TestCase(9f, 12f, 0.4f, float.NaN)]
        public void ZoomInvalido_Excecao(float inicial, float maxima, float tamanhoInicial, float tamanhoFinal) =>
            Assert.Throws<ArgumentException>(() => _ = new ZoomDaCamera(inicial, maxima, tamanhoInicial, tamanhoFinal));

        [TestCase(1)]
        [TestCase(30)]
        [TestCase(144)]
        public void Fracao_AlvoParado_MesmoResultadoEmQualquerTaxaDeQuadros(int quadros)
        {
            var falta = 1f;
            for (var i = 0; i < quadros; i++)
            {
                falta *= 1f - Suavizacao.Fracao(0.5f, 1f / quadros);
            }

            Assert.AreEqual((float)Math.Exp(-2.0), falta, Tolerancia);
        }

        [Test]
        public void Fracao_TempoParado_NaoAnda_ESemSuavidade_ChegaNaHora()
        {
            Assert.AreEqual(0f, Suavizacao.Fracao(0.5f, 0f));
            Assert.AreEqual(0f, Suavizacao.Fracao(0f, 0f));
            Assert.AreEqual(1f, Suavizacao.Fracao(0f, 0.01f));
        }

        [Test]
        public void Andar_VaiEVoltaNaDuracao_SemPassarDasPontas()
        {
            Assert.AreEqual(0.25f, Suavizacao.Andar(0f, true, 0.6f, 0.15f), Tolerancia);
            Assert.AreEqual(1f, Suavizacao.Andar(0.9f, true, 0.6f, 0.15f));
            Assert.AreEqual(0.75f, Suavizacao.Andar(1f, false, 0.6f, 0.15f), Tolerancia);
            Assert.AreEqual(0f, Suavizacao.Andar(0.1f, false, 0.6f, 0.15f));
        }

        [Test]
        public void Andar_TempoParado_NaoAnda_ESemDuracao_MudaNaHora()
        {
            Assert.AreEqual(0.3f, Suavizacao.Andar(0.3f, true, 0f, 0f));
            Assert.AreEqual(1f, Suavizacao.Andar(0.3f, true, 0f, 0.01f));
            Assert.AreEqual(0f, Suavizacao.Andar(0.3f, false, 0f, 0.01f));
        }

        [TestCase(-1f, 0f)]
        [TestCase(0f, 0f)]
        [TestCase(0.25f, 0.15625f)]
        [TestCase(0.5f, 0.5f)]
        [TestCase(1f, 1f)]
        [TestCase(2f, 1f)]
        public void Curva_ComecaETerminaDevagar(float progresso, float esperado) =>
            Assert.AreEqual(esperado, Suavizacao.Curva(progresso), Tolerancia);

        [TestCase(30f, 60f, 0f, 0f, 0f)]
        [TestCase(60f, 180f, 0f, 0f, 0f)]
        [TestCase(60f, 60f, -0.1f, 0f, 0f)]
        [TestCase(60f, 60f, 0f, float.NaN, 0f)]
        [TestCase(60f, 60f, 0f, 0f, float.PositiveInfinity)]
        public void ParametrosInvalidos_Excecao(float inclinacao, float lente, float seguir, float zoom, float chefe) =>
            Assert.Throws<ArgumentException>(() =>
                _ = new ParametrosDaCamera(inclinacao, lente, default, Zoom, seguir, zoom, chefe));

        [Test]
        public void Parametros_SemZoom_Excecao() =>
            Assert.Throws<ArgumentException>(() => _ = new ParametrosDaCamera(60f, 60f, default, default, 0f, 0f, 0f));
    }
}
