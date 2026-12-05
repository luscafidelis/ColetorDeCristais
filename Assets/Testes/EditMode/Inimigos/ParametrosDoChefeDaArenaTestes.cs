using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes da validação dos <see cref="ParametrosDoChefeDaArena"/>.</summary>
    public class ParametrosDoChefeDaArenaTestes
    {
        [Test]
        public void Validos_GuardaOsValores()
        {
            var parametros = new ParametrosDoChefeDaArena(2f, 0.1f, 0.15f, 0.25f, 3f);

            Assert.AreEqual(2f, parametros.Velocidade);
            Assert.AreEqual(0.1f, parametros.Folga);
            Assert.AreEqual(0.15f, parametros.AlcanceDoToque);
            Assert.AreEqual(0.25f, parametros.DanoDoToque);
            Assert.AreEqual(3f, parametros.DistanciaDoTranco);
        }

        [Test]
        public void ZeroNaFolgaNoAlcanceENoTranco_Vale()
        {
            Assert.DoesNotThrow(() => new ParametrosDoChefeDaArena(1f, 0f, 0f, 0.1f, 0f));
        }

        [TestCase(0f, 0.1f, 0.15f, 0.25f, 3f)]
        [TestCase(-1f, 0.1f, 0.15f, 0.25f, 3f)]
        [TestCase(float.NaN, 0.1f, 0.15f, 0.25f, 3f)]
        [TestCase(2f, -0.1f, 0.15f, 0.25f, 3f)]
        [TestCase(2f, float.PositiveInfinity, 0.15f, 0.25f, 3f)]
        [TestCase(2f, 0.1f, -0.01f, 0.25f, 3f)]
        [TestCase(2f, 0.1f, 0.15f, 0f, 3f)]
        [TestCase(2f, 0.1f, 0.15f, float.NaN, 3f)]
        [TestCase(2f, 0.1f, 0.15f, 0.25f, -1f)]
        [TestCase(2f, 0.1f, 0.15f, 0.25f, float.NegativeInfinity)]
        public void Invalidos_Lancam(float velocidade, float folga, float alcance, float dano, float tranco)
        {
            Assert.Throws<ArgumentException>(() => new ParametrosDoChefeDaArena(velocidade, folga, alcance, dano, tranco));
        }
    }
}
