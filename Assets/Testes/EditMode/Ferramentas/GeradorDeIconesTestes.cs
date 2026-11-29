using ColetorDeCristais.Ferramentas;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes do recorte do <see cref="GeradorDeIcones"/>, que recupera a transparência de duas fotos.</summary>
    public class GeradorDeIconesTestes
    {
        private const float Tolerancia = 0.001f;

        private static void AssertCor(Color esperada, Color obtida)
        {
            Assert.AreEqual(esperada.r, obtida.r, Tolerancia, "r");
            Assert.AreEqual(esperada.g, obtida.g, Tolerancia, "g");
            Assert.AreEqual(esperada.b, obtida.b, Tolerancia, "b");
            Assert.AreEqual(esperada.a, obtida.a, Tolerancia, "a");
        }

        // A foto de uma cor com transparência sobre um fundo liso.
        private static Color Foto(Color cor, float fundo)
        {
            var resto = fundo * (1f - cor.a);
            return new Color(cor.r * cor.a + resto, cor.g * cor.a + resto, cor.b * cor.a + resto, 1f);
        }

        [TestCase(1f)]
        [TestCase(0.5f)]
        [TestCase(0.1f)]
        public void Recortar_RecuperaACorEATransparencia(float alfa)
        {
            var cor = new Color(0.9f, 0.4f, 0.1f, alfa);
            AssertCor(cor, GeradorDeIcones.Recortar(Foto(cor, 0f), Foto(cor, 1f)));
        }

        [Test]
        public void Recortar_SoOFundo_Transparente() =>
            AssertCor(Color.clear, GeradorDeIcones.Recortar(Color.black, Color.white));

        [Test]
        public void Recortar_PretoEBrancoOpacos_ContinuamOpacos()
        {
            AssertCor(Color.black, GeradorDeIcones.Recortar(Color.black, Color.black));
            AssertCor(Color.white, GeradorDeIcones.Recortar(Color.white, Color.white));
        }
    }
}
