using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes de <see cref="MorteDoChefe"/>: o tombo, o tempo no chão e quando ele some.</summary>
    public class MorteDoChefeTestes
    {
        [Test]
        public void Inclinacao_VaiDeZeroAUmNoTempoTombando()
        {
            var morte = new MorteDoChefe(0.5f, 1f);

            Assert.AreEqual(0f, morte.Inclinacao(0f));
            Assert.AreEqual(0.5f, morte.Inclinacao(0.25f), 0.0001f);
            Assert.AreEqual(1f, morte.Inclinacao(0.5f));
            Assert.AreEqual(1f, morte.Inclinacao(3f));
            Assert.AreEqual(0f, morte.Inclinacao(-1f));
        }

        [Test]
        public void Sumiu_DepoisDeTombarEFicarNoChao()
        {
            var morte = new MorteDoChefe(0.5f, 1f);

            Assert.AreEqual(1.5f, morte.Duracao);
            Assert.IsFalse(morte.Sumiu(1.4f));
            Assert.IsTrue(morte.Sumiu(1.5f));
        }

        [Test]
        public void TemposZero_JaDeitadoESome()
        {
            var morte = new MorteDoChefe(0f, 0f);

            Assert.AreEqual(1f, morte.Inclinacao(0f));
            Assert.IsTrue(morte.Sumiu(0f));
        }

        [Test]
        public void TemposInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => new MorteDoChefe(-0.1f, 1f));
            Assert.Throws<ArgumentException>(() => new MorteDoChefe(0.5f, float.NaN));
            Assert.Throws<ArgumentException>(() => new MorteDoChefe(float.PositiveInfinity, 1f));
        }
    }
}
