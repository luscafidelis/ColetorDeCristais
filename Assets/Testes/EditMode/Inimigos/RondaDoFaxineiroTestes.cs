using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes da <see cref="RondaDoFaxineiro"/>: andar de leste a oeste e virar antes de bater.</summary>
    public class RondaDoFaxineiroTestes
    {
        private const float Tolerancia = 0.0001f;
        private const float Folga = 0.1f;

        [TestCase(1f, 1)]
        [TestCase(0.01f, 1)]
        [TestCase(-3f, -1)]
        public void Sentido_VemDoSinal(float sentido, int esperado)
        {
            Assert.AreEqual(esperado, new RondaDoFaxineiro(sentido).Sentido);
        }

        [TestCase(0f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void Sentido_ZeroOuNaoFinito_LancaErro(float sentido)
        {
            Assert.Throws<ArgumentException>(() => new RondaDoFaxineiro(sentido));
        }

        [Test]
        public void ComEspaco_AndaOPassoNoSentido()
        {
            var leste = new RondaDoFaxineiro(1f);
            var oeste = new RondaDoFaxineiro(-1f);

            Assert.AreEqual(0.025f, leste.Passo(0.025f, 5f, 5f, Folga), Tolerancia);
            Assert.AreEqual(-0.025f, oeste.Passo(0.025f, 5f, 5f, Folga), Tolerancia);
            Assert.IsFalse(leste.Parado);
        }

        [Test]
        public void SemNadaAFrente_AndaOPassoInteiro()
        {
            var ronda = new RondaDoFaxineiro(1f);

            Assert.AreEqual(0.5f, ronda.Passo(0.5f, float.PositiveInfinity, float.PositiveInfinity, Folga), Tolerancia);
            Assert.AreEqual(1, ronda.Sentido);
        }

        [Test]
        public void PassoQueDeixariaMenosQueAFolga_ViraEAndaParaOOutroLado()
        {
            var ronda = new RondaDoFaxineiro(1f);

            var passo = ronda.Passo(0.05f, 0.12f, 3f, Folga);

            Assert.AreEqual(-1, ronda.Sentido);
            Assert.AreEqual(-0.05f, passo, Tolerancia);
        }

        [Test]
        public void PassoQueDeixaExatamenteAFolga_NaoVira()
        {
            var ronda = new RondaDoFaxineiro(-1f);

            var passo = ronda.Passo(0.05f, 0.15f, 3f, Folga);

            Assert.AreEqual(-1, ronda.Sentido);
            Assert.AreEqual(-0.05f, passo, Tolerancia);
        }

        [Test]
        public void DepoisDeVirar_NaoAndaMaisQueOEspacoMenosAFolga()
        {
            var ronda = new RondaDoFaxineiro(1f);

            var passo = ronda.Passo(0.5f, 0.2f, 0.3f, Folga);

            Assert.AreEqual(-1, ronda.Sentido);
            Assert.AreEqual(-0.2f, passo, Tolerancia);
        }

        [Test]
        public void PresoNosDoisLados_FicaParadoVirado()
        {
            var ronda = new RondaDoFaxineiro(1f);

            var passo = ronda.Passo(0.05f, 0.08f, 0.05f, Folga);

            Assert.AreEqual(0f, passo);
            Assert.IsTrue(ronda.Parado);
            Assert.AreEqual(-1, ronda.Sentido);
        }

        [Test]
        public void PresoNosDoisLados_ViraUmaVezPorPasso()
        {
            var ronda = new RondaDoFaxineiro(1f);

            ronda.Passo(0.05f, 0f, 0f, Folga);
            Assert.AreEqual(-1, ronda.Sentido);
            ronda.Passo(0.05f, 0f, 0f, Folga);
            Assert.AreEqual(1, ronda.Sentido);
        }

        [Test]
        public void PassoZero_NaoAndaNemViraComEspaco()
        {
            var ronda = new RondaDoFaxineiro(1f);

            Assert.AreEqual(0f, ronda.Passo(0f, 5f, 5f, Folga));
            Assert.AreEqual(1, ronda.Sentido);
            Assert.IsTrue(ronda.Parado);
        }

        [Test]
        public void IdaEVolta_NumCorredor_NuncaPassaDaFolga()
        {
            // Corredor de 4 m, começando no meio, a 1,5 m/s e 60 quadros por segundo, durante 20 s.
            var ronda = new RondaDoFaxineiro(1f);
            var x = 2f;
            var viradas = 0;
            var sentido = ronda.Sentido;
            for (var i = 0; i < 1200; i++)
            {
                var aLeste = 4f - x;
                var aOeste = x;
                x += ronda.Passo(1.5f / 60f, ronda.Sentido > 0 ? aLeste : aOeste, ronda.Sentido > 0 ? aOeste : aLeste, Folga);
                Assert.That(x, Is.InRange(Folga - Tolerancia, 4f - Folga + Tolerancia));
                if (ronda.Sentido != sentido)
                {
                    viradas++;
                    sentido = ronda.Sentido;
                }
            }

            // 30 m percorridos: a primeira volta depois de 1,9 m e as outras a cada 3,8 m.
            Assert.AreEqual(8, viradas);
        }

        [TestCase(-0.1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void DistanciaInvalida_LancaErro(float distancia)
        {
            Assert.Throws<ArgumentException>(() => new RondaDoFaxineiro(1f).Passo(distancia, 1f, 1f, Folga));
        }

        [TestCase(-0.1f)]
        [TestCase(float.NaN)]
        public void EspacoInvalido_LancaErro(float livre)
        {
            var ronda = new RondaDoFaxineiro(1f);

            Assert.Throws<ArgumentException>(() => ronda.Passo(0.1f, livre, 1f, Folga));
            Assert.Throws<ArgumentException>(() => ronda.Passo(0.1f, 1f, livre, Folga));
        }

        [TestCase(-0.1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void FolgaInvalida_LancaErro(float folga)
        {
            Assert.Throws<ArgumentException>(() => new RondaDoFaxineiro(1f).Passo(0.1f, 1f, 1f, folga));
        }
    }
}
