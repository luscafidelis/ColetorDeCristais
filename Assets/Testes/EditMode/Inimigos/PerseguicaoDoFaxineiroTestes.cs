using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes de <see cref="PerseguicaoDoFaxineiro"/>: quando começa, quando desiste e o passo.</summary>
    public class PerseguicaoDoFaxineiroTestes
    {
        private const float Tolerancia = 0.0001f;

        private static PerseguicaoDoFaxineiro Nova() => new PerseguicaoDoFaxineiro(3f, 5f);

        [Test]
        public void ComecaSemPerseguir()
        {
            Assert.IsFalse(Nova().Perseguindo);
        }

        [TestCase(3f, true)]
        [TestCase(0.5f, true)]
        [TestCase(-0.1f, true)]
        [TestCase(3.01f, false)]
        [TestCase(4f, false)]
        public void Comeca_AteTresMetros(float distancia, bool esperado)
        {
            Assert.AreEqual(esperado, Nova().Atualizar(distancia, true));
        }

        [Test]
        public void SemCaminhoLivre_NaoComeca()
        {
            Assert.IsFalse(Nova().Atualizar(1f, false));
        }

        [Test]
        public void Perseguindo_ContinuaAteCincoMetros()
        {
            var perseguicao = Nova();
            perseguicao.Atualizar(2f, true);

            Assert.IsTrue(perseguicao.Atualizar(4f, true));
            Assert.IsTrue(perseguicao.Atualizar(5f, true));
            Assert.IsFalse(perseguicao.Atualizar(5.01f, true));
        }

        [Test]
        public void DepoisDeDesistir_SoVoltaATresMetros()
        {
            var perseguicao = Nova();
            perseguicao.Atualizar(2f, true);
            perseguicao.Atualizar(6f, true);

            Assert.IsFalse(perseguicao.Atualizar(4f, true));
            Assert.IsTrue(perseguicao.Atualizar(3f, true));
        }

        [Test]
        public void CaminhoFechado_Desiste()
        {
            var perseguicao = Nova();
            perseguicao.Atualizar(2f, true);

            Assert.IsFalse(perseguicao.Atualizar(2f, false));
        }

        [Test]
        public void Longe_Infinito_NaoPersegue()
        {
            var perseguicao = Nova();
            perseguicao.Atualizar(2f, true);

            Assert.IsFalse(perseguicao.Atualizar(float.PositiveInfinity, true));
        }

        [Test]
        public void Parar_Desiste()
        {
            var perseguicao = Nova();
            perseguicao.Atualizar(2f, true);

            perseguicao.Parar();

            Assert.IsFalse(perseguicao.Perseguindo);
        }

        [Test]
        public void DistanciasIguais_ComecaEDesisteNoMesmoPonto()
        {
            var perseguicao = new PerseguicaoDoFaxineiro(3f, 3f);

            Assert.IsTrue(perseguicao.Atualizar(3f, true));
            Assert.IsFalse(perseguicao.Atualizar(3.01f, true));
        }

        [Test]
        public void Passo_EmLinhaRetaAteOJogador()
        {
            var passo = PerseguicaoDoFaxineiro.Passo(new Vector2(3f, 4f), 0.025f, float.PositiveInfinity, 0.1f);

            Assert.AreEqual(0.015f, passo.x, Tolerancia);
            Assert.AreEqual(0.02f, passo.y, Tolerancia);
        }

        [Test]
        public void Passo_ParaAntesDoQueEstaAFrente()
        {
            var passo = PerseguicaoDoFaxineiro.Passo(new Vector2(-2f, 0f), 0.5f, 0.3f, 0.1f);

            Assert.AreEqual(-0.2f, passo.x, Tolerancia);
            Assert.AreEqual(0f, passo.y, Tolerancia);
        }

        [Test]
        public void Passo_SemEspaco_NaoAnda()
        {
            Assert.AreEqual(Vector2.zero, PerseguicaoDoFaxineiro.Passo(Vector2.right, 0.5f, 0.05f, 0.1f));
        }

        [Test]
        public void Passo_NoMesmoPonto_NaoAnda()
        {
            Assert.AreEqual(Vector2.zero, PerseguicaoDoFaxineiro.Passo(Vector2.zero, 0.5f, 1f, 0.1f));
        }

        [Test]
        public void ValoresInvalidos_LancamErro()
        {
            Assert.Throws<ArgumentException>(() => new PerseguicaoDoFaxineiro(-1f, 5f));
            Assert.Throws<ArgumentException>(() => new PerseguicaoDoFaxineiro(3f, 2f));
            Assert.Throws<ArgumentException>(() => new PerseguicaoDoFaxineiro(float.NaN, 5f));
            Assert.Throws<ArgumentException>(() => new PerseguicaoDoFaxineiro(3f, float.PositiveInfinity));
            Assert.Throws<ArgumentException>(() => Nova().Atualizar(float.NaN, true));
            Assert.Throws<ArgumentException>(() => PerseguicaoDoFaxineiro.Passo(new Vector2(float.NaN, 0f), 0.5f, 1f, 0.1f));
            Assert.Throws<ArgumentException>(() => PerseguicaoDoFaxineiro.Passo(Vector2.right, -0.5f, 1f, 0.1f));
            Assert.Throws<ArgumentException>(() => PerseguicaoDoFaxineiro.Passo(Vector2.right, 0.5f, float.NaN, 0.1f));
            Assert.Throws<ArgumentException>(() => PerseguicaoDoFaxineiro.Passo(Vector2.right, 0.5f, 1f, -0.1f));
        }
    }
}
