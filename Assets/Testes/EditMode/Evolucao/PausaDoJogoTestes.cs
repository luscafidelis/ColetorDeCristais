using ColetorDeCristais.Evolucao;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>Testes da <see cref="PausaDoJogo"/>.</summary>
    public class PausaDoJogoTestes
    {
        private float _velocidade;

        [SetUp]
        public void Guardar() => _velocidade = Time.timeScale;

        [TearDown]
        public void Restaurar() => Time.timeScale = _velocidade;

        [Test]
        public void PausarERetomar_DevolveAVelocidadeAnterior()
        {
            Time.timeScale = 0.5f;
            var pausa = new PausaDoJogo();
            pausa.Pausar();
            Assert.IsTrue(pausa.Ativa);
            Assert.AreEqual(0f, Time.timeScale);
            pausa.Retomar();
            Assert.IsFalse(pausa.Ativa);
            Assert.AreEqual(0.5f, Time.timeScale);
        }

        [Test]
        public void PausarDuasVezes_NaoPerdeAVelocidade()
        {
            Time.timeScale = 1f;
            var pausa = new PausaDoJogo();
            pausa.Pausar();
            pausa.Pausar();
            pausa.Retomar();
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void RetomarSemPausa_NaoMuda()
        {
            Time.timeScale = 0.25f;
            new PausaDoJogo().Retomar();
            Assert.AreEqual(0.25f, Time.timeScale);
        }
    }
}
