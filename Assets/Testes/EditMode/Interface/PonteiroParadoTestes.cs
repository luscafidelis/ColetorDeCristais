using ColetorDeCristais.Interface;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Interface
{
    /// <summary>Testes do <see cref="PonteiroParado"/>.</summary>
    public class PonteiroParadoTestes
    {
        private static readonly Vector2 Inicio = new Vector2(300f, 200f);

        [Test]
        public void NaMesmaPosicao_ContinuaParado()
        {
            var ponteiro = new PonteiroParado();
            ponteiro.Comecar(Inicio);
            Assert.IsFalse(ponteiro.ComecouAMover(Inicio));
            Assert.IsFalse(ponteiro.ComecouAMover(Inicio));
            Assert.IsTrue(ponteiro.Parado);
        }

        [TestCase(1f, 0f)]
        [TestCase(0f, -1f)]
        public void UmPixel_JaEOPrimeiroMovimento(float x, float y)
        {
            var ponteiro = new PonteiroParado();
            ponteiro.Comecar(Inicio);
            Assert.IsTrue(ponteiro.ComecouAMover(Inicio + new Vector2(x, y)));
            Assert.IsFalse(ponteiro.Parado);
        }

        [Test]
        public void DepoisDoPrimeiroMovimento_NaoVoltaAFicarParado()
        {
            var ponteiro = new PonteiroParado();
            ponteiro.Comecar(Inicio);
            ponteiro.ComecouAMover(Inicio + Vector2.one);
            Assert.IsFalse(ponteiro.ComecouAMover(Inicio + (Vector2.one * 2f)), "só o primeiro");
            Assert.IsFalse(ponteiro.ComecouAMover(Inicio));
            Assert.IsFalse(ponteiro.Parado);
        }

        [Test]
        public void Comecar_ValeDeNovoACadaAbertura()
        {
            var ponteiro = new PonteiroParado();
            ponteiro.Comecar(Inicio);
            ponteiro.ComecouAMover(Vector2.zero);
            ponteiro.Comecar(Vector2.zero);
            Assert.IsTrue(ponteiro.Parado);
            Assert.IsFalse(ponteiro.ComecouAMover(Vector2.zero));
            Assert.IsTrue(ponteiro.ComecouAMover(Inicio));
        }

        [Test]
        public void SemPonteiroOuAntesDeComecar_NaoEstaParado()
        {
            var ponteiro = new PonteiroParado();
            Assert.IsFalse(ponteiro.Parado);
            ponteiro.Comecar(Inicio);
            ponteiro.Comecar(null);
            Assert.IsFalse(ponteiro.Parado);
            Assert.IsFalse(ponteiro.ComecouAMover(Inicio));
        }
    }
}
