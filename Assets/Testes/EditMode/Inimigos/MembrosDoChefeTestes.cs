using System;
using System.Collections.Generic;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes de <see cref="MembrosDoChefe"/>: quantos membros faltam pela vida e quais caem e voltam.</summary>
    public class MembrosDoChefeTestes
    {
        private readonly List<int> _caidos = new List<int>();
        private readonly List<int> _voltaram = new List<int>();

        [TestCase(3f, 0)]
        [TestCase(2.5f, 0)]
        [TestCase(2f, 1)]
        [TestCase(1.5f, 1)]
        [TestCase(1f, 2)]
        [TestCase(0.24f, 2)]
        [TestCase(0f, 3)]
        public void FaltandoPelaVida_UmMembroPorPontoDeVidaPerdido(float atual, int esperado)
        {
            Assert.AreEqual(esperado, MembrosDoChefe.FaltandoPelaVida(3f, atual, 3));
        }

        [Test]
        public void FaltandoPelaVida_TresDanosDeUmTerco_DerrubamOMembroDeUmPonto()
        {
            var atual = 3f - 1f / 3f - 1f / 3f - 1f / 3f;

            Assert.AreEqual(1, MembrosDoChefe.FaltandoPelaVida(3f, atual, 3));
        }

        [Test]
        public void FaltandoPelaVida_CadaMembroValeVidaMaximaPeloTotal()
        {
            Assert.AreEqual(1, MembrosDoChefe.FaltandoPelaVida(4f, 1.5f, 2), "2 pontos por membro");
            Assert.AreEqual(2, MembrosDoChefe.FaltandoPelaVida(4f, 2f, 4), "1 ponto por membro");
        }

        [Test]
        public void FaltandoPelaVida_ForaDosLimites_FicaEntreZeroEOTotal()
        {
            Assert.AreEqual(0, MembrosDoChefe.FaltandoPelaVida(3f, 5f, 3));
            Assert.AreEqual(3, MembrosDoChefe.FaltandoPelaVida(3f, -2f, 3));
            Assert.AreEqual(0, MembrosDoChefe.FaltandoPelaVida(3f, 0f, 0));
        }

        [Test]
        public void FaltandoPelaVida_ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => MembrosDoChefe.FaltandoPelaVida(0f, 0f, 3));
            Assert.Throws<ArgumentException>(() => MembrosDoChefe.FaltandoPelaVida(float.NaN, 0f, 3));
            Assert.Throws<ArgumentException>(() => MembrosDoChefe.FaltandoPelaVida(3f, float.PositiveInfinity, 3));
            Assert.Throws<ArgumentException>(() => MembrosDoChefe.FaltandoPelaVida(3f, 1f, -1));
            Assert.Throws<ArgumentException>(() => new MembrosDoChefe(-1));
        }

        [Test]
        public void Atualizar_UmAcertoGrande_DerrubaOsMembrosNaOrdem()
        {
            var membros = new MembrosDoChefe(3);

            membros.Atualizar(3f, 0.24f, _caidos, _voltaram);

            CollectionAssert.AreEqual(new[] { 0, 1 }, _caidos);
            Assert.IsEmpty(_voltaram);
            Assert.AreEqual(2, membros.Faltando);
            Assert.IsTrue(membros.Falta(0));
            Assert.IsTrue(membros.Falta(1));
            Assert.IsFalse(membros.Falta(2));
            Assert.IsFalse(membros.Falta(-1));
            Assert.IsFalse(membros.Falta(3));
        }

        [Test]
        public void Atualizar_SemMudanca_NaoDerrubaNemDevolve()
        {
            var membros = new MembrosDoChefe(3);
            membros.Atualizar(3f, 1.5f, _caidos, _voltaram);

            membros.Atualizar(3f, 1.2f, _caidos, _voltaram);

            Assert.IsEmpty(_caidos);
            Assert.IsEmpty(_voltaram);
        }

        [Test]
        public void Atualizar_RecuperandoVida_VoltaOUltimoQueCaiu()
        {
            var membros = new MembrosDoChefe(3);
            membros.Atualizar(3f, 1f, _caidos, _voltaram);

            membros.Atualizar(3f, 2f, _caidos, _voltaram);

            Assert.IsEmpty(_caidos);
            CollectionAssert.AreEqual(new[] { 1 }, _voltaram);
            Assert.AreEqual(1, membros.Faltando);

            membros.Atualizar(3f, 3f, _caidos, _voltaram);
            CollectionAssert.AreEqual(new[] { 0 }, _voltaram);
        }

        [Test]
        public void Atualizar_NaMorte_OUltimoCai()
        {
            var membros = new MembrosDoChefe(3);
            membros.Atualizar(3f, 1f, _caidos, _voltaram);

            membros.Atualizar(3f, 0f, _caidos, _voltaram);

            CollectionAssert.AreEqual(new[] { 2 }, _caidos);
        }

        [Test]
        public void Atualizar_ListasNulas_LancamExcecao()
        {
            var membros = new MembrosDoChefe(3);

            Assert.Throws<ArgumentNullException>(() => membros.Atualizar(3f, 1f, null, _voltaram));
            Assert.Throws<ArgumentNullException>(() => membros.Atualizar(3f, 1f, _caidos, null));
        }
    }
}
