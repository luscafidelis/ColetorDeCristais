using System;
using ColetorDeCristais.Combate;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Combate
{
    /// <summary>Testes da <see cref="Vida"/>: dano, morte, arredondamento e valores inválidos.</summary>
    public class VidaTestes
    {
        [Test]
        public void ComecaCheia()
        {
            var vida = new Vida(3f);

            Assert.AreEqual(3f, vida.Maxima);
            Assert.AreEqual(3f, vida.Atual);
            Assert.IsFalse(vida.Acabou);
        }

        [Test]
        public void DanoMenorQueAVida_SoTiraVida()
        {
            var vida = new Vida(3f);

            Assert.AreEqual(ResultadoDoDano.Dano, vida.ReceberDano(1.25f));

            Assert.AreEqual(1.75f, vida.Atual);
            Assert.AreEqual(3f, vida.Maxima);
            Assert.IsFalse(vida.Acabou);
        }

        [TestCase(1f, 1)]
        [TestCase(3f, 3)]
        public void ComDanoUm_MorreNoAcertoIgualAVida(float maxima, int acertos)
        {
            var vida = new Vida(maxima);
            for (var acerto = 1; acerto < acertos; acerto++)
            {
                Assert.AreEqual(ResultadoDoDano.Dano, vida.ReceberDano(1f), $"acerto {acerto}");
            }

            Assert.AreEqual(ResultadoDoDano.Morte, vida.ReceberDano(1f));

            Assert.AreEqual(0f, vida.Atual);
            Assert.IsTrue(vida.Acabou);
        }

        [Test]
        public void DanoMaiorQueAVida_MataENaoDeixaVidaNegativa()
        {
            var vida = new Vida(1f);

            Assert.AreEqual(ResultadoDoDano.Morte, vida.ReceberDano(float.MaxValue));

            Assert.AreEqual(0f, vida.Atual);
        }

        [Test]
        public void DepoisDaMorte_IgnoraODano()
        {
            var vida = new Vida(1f);
            vida.ReceberDano(1f);

            Assert.AreEqual(ResultadoDoDano.Ignorado, vida.ReceberDano(1f));

            Assert.AreEqual(0f, vida.Atual);
            Assert.IsTrue(vida.Acabou);
        }

        [Test]
        public void DanoZero_EIgnorado()
        {
            var vida = new Vida(1f);

            Assert.AreEqual(ResultadoDoDano.Ignorado, vida.ReceberDano(0f));

            Assert.AreEqual(1f, vida.Atual);
        }

        // Os três danos em float somam um pouco menos que a vida: sem a tolerância, sobraria um resto minúsculo.
        [TestCase(1f, 0.3333333f, 3)]
        [TestCase(3000f, 999.9999f, 3)]
        [TestCase(0.001f, 0.0003333333f, 3)]
        public void RestoDeArredondamento_NaoPedeUmAcertoAMais(float maxima, float dano, int acertos)
        {
            Assert.Less((double)dano * acertos, maxima, "o caso precisa deixar um resto");
            var vida = new Vida(maxima);
            for (var acerto = 1; acerto < acertos; acerto++)
            {
                Assert.AreEqual(ResultadoDoDano.Dano, vida.ReceberDano(dano), $"acerto {acerto}");
            }

            Assert.AreEqual(ResultadoDoDano.Morte, vida.ReceberDano(dano));

            Assert.AreEqual(0f, vida.Atual);
        }

        [TestCase(1f)]
        [TestCase(1000f)]
        public void RestoMaiorQueATolerancia_ContinuaVivo(float maxima)
        {
            var vida = new Vida(maxima);

            Assert.AreEqual(ResultadoDoDano.Dano, vida.ReceberDano(maxima * 0.999f));

            Assert.IsFalse(vida.Acabou);
            Assert.AreEqual(ResultadoDoDano.Morte, vida.ReceberDano(maxima * 0.001f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void VidaMaximaInvalida_GeraErro(float maxima)
        {
            Assert.Throws<ArgumentException>(() => new Vida(maxima));
        }

        [TestCase(-0.01f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void DanoInvalido_GeraErroENaoMudaAVida(float dano)
        {
            var vida = new Vida(2f);

            Assert.Throws<ArgumentException>(() => vida.ReceberDano(dano));

            Assert.AreEqual(2f, vida.Atual);
        }

        [Test]
        public void Curar_DevolveVida_SemPassarDaMaxima()
        {
            var vida = new Vida(3f);
            vida.ReceberDano(2f);

            Assert.AreEqual(1f, vida.Curar(1f));
            Assert.AreEqual(2f, vida.Atual);
            Assert.AreEqual(1f, vida.Curar(5f), "só o que falta");
            Assert.AreEqual(3f, vida.Atual);
            Assert.AreEqual(0f, vida.Curar(1f), "cheia");
        }

        [Test]
        public void Curar_DepoisDeAcabar_NaoCura()
        {
            var vida = new Vida(1f);
            vida.ReceberDano(1f);

            Assert.AreEqual(0f, vida.Curar(1f));
            Assert.IsTrue(vida.Acabou);
            Assert.AreEqual(0f, vida.Atual);
        }

        [Test]
        public void Curar_Zero_NaoMudaNada()
        {
            var vida = new Vida(2f);
            vida.ReceberDano(1f);

            Assert.AreEqual(0f, vida.Curar(0f));
            Assert.AreEqual(1f, vida.Atual);
        }

        [TestCase(-0.01f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void CuraInvalida_GeraErroENaoMudaAVida(float valor)
        {
            var vida = new Vida(2f);
            vida.ReceberDano(1f);

            Assert.Throws<ArgumentException>(() => vida.Curar(valor));

            Assert.AreEqual(1f, vida.Atual);
        }
    }
}
