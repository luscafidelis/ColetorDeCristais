using System;
using ColetorDeCristais.Habilidades;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Habilidades
{
    /// <summary>Testes do <see cref="GatilhoDaInvestida"/> (botão e carga), com 1 s até a carga cheia.</summary>
    public class GatilhoDaInvestidaTestes
    {
        private const float Tolerancia = 0.0001f;

        private static bool Apertar(GatilhoDaInvestida gatilho, bool podeCarregar) =>
            gatilho.Atualizar(true, true, false, podeCarregar, 0.1f, 1f);

        private static bool Segurar(GatilhoDaInvestida gatilho, float tempo, bool bloqueado = false) =>
            gatilho.Atualizar(false, true, bloqueado, true, tempo, 1f);

        private static bool Soltar(GatilhoDaInvestida gatilho, bool bloqueado = false) =>
            gatilho.Atualizar(false, false, bloqueado, true, 0.1f, 1f);

        [TestCase(0f, 0f)]
        [TestCase(-1f, 0f)]
        [TestCase(1f, 0.5f)]
        [TestCase(2f, 0.66667f)]
        [TestCase(3f, 0.75f)]
        public void BonusMaximo_FormulaDosItens(float quantidade, float esperado) =>
            Assert.AreEqual(esperado, GatilhoDaInvestida.BonusMaximo(quantidade), Tolerancia);

        [TestCase(0f, 1f, 0f)]
        [TestCase(0.5f, 1f, 0.25f)]
        [TestCase(1f, 1f, 0.5f)]
        [TestCase(0.5f, 3f, 0.375f)]
        [TestCase(1f, 3f, 0.75f)]
        [TestCase(-1f, 1f, 0f)]
        [TestCase(9f, 1f, 0.5f)]
        [TestCase(1f, 0f, 0f)]
        [TestCase(1f, -1f, 0f)]
        public void Bonus_ParteCarregadaDoMaximo(float carga, float quantidade, float esperado) =>
            Assert.AreEqual(esperado, GatilhoDaInvestida.Bonus(carga, quantidade), Tolerancia);

        [Test]
        public void SemItens_DisparaAoApertar()
        {
            var gatilho = new GatilhoDaInvestida();
            Assert.IsFalse(Soltar(gatilho));
            Assert.IsTrue(Apertar(gatilho, false));
            Assert.IsFalse(gatilho.Carregando);
            Assert.AreEqual(0f, gatilho.Carga);
            Assert.IsFalse(Segurar(gatilho, 1f), "segurar não repete");
        }

        [Test]
        public void ComItens_CarregaEDisparaAoSoltar()
        {
            var gatilho = new GatilhoDaInvestida();
            Assert.IsFalse(Apertar(gatilho, true));
            Assert.IsTrue(gatilho.Carregando);
            Assert.AreEqual(0f, gatilho.Carga);
            Assert.IsFalse(Segurar(gatilho, 0.25f));
            Assert.AreEqual(0.25f, gatilho.Carga, Tolerancia);
            Assert.IsTrue(Soltar(gatilho));
            Assert.AreEqual(0.25f, gatilho.Carga, Tolerancia);
            Assert.IsFalse(gatilho.Carregando);
            Assert.IsFalse(Soltar(gatilho), "soltar só vale uma vez");
        }

        [Test]
        public void CargaCheia_EsperaSoltar()
        {
            var gatilho = new GatilhoDaInvestida();
            Apertar(gatilho, true);
            for (var i = 0; i < 10; i++)
            {
                Assert.IsFalse(Segurar(gatilho, 0.5f));
            }

            Assert.AreEqual(1f, gatilho.Carga);
            Assert.IsTrue(Soltar(gatilho));
        }

        [Test]
        public void Cancelar_SoltarNaoDispara_EPrecisaApertarDeNovo()
        {
            var gatilho = new GatilhoDaInvestida();
            Apertar(gatilho, true);
            Segurar(gatilho, 0.5f);
            gatilho.Cancelar();
            Assert.AreEqual(0f, gatilho.Carga);
            Assert.IsFalse(Segurar(gatilho, 0.5f));
            Assert.AreEqual(0f, gatilho.Carga);
            Assert.IsFalse(Soltar(gatilho));
        }

        [Test]
        public void Bloqueado_IgnoraOBotao()
        {
            var gatilho = new GatilhoDaInvestida();
            Assert.IsFalse(gatilho.Atualizar(true, true, true, false, 0f, 1f));
            Assert.IsFalse(gatilho.Atualizar(false, true, false, false, 0.1f, 1f), "apertar durante o bloqueio não fica guardado");
        }

        [Test]
        public void Bloqueado_AindaSegurando_ContinuaACarga()
        {
            var gatilho = new GatilhoDaInvestida();
            Apertar(gatilho, true);
            Segurar(gatilho, 0.4f);
            Assert.IsFalse(Segurar(gatilho, 0.4f, bloqueado: true));
            Assert.AreEqual(0.4f, gatilho.Carga, Tolerancia);
            Segurar(gatilho, 0.4f);
            Assert.AreEqual(0.8f, gatilho.Carga, Tolerancia);
            Assert.IsTrue(Soltar(gatilho));
        }

        [Test]
        public void Bloqueado_SoltouDurante_DescartaSemDisparar()
        {
            var gatilho = new GatilhoDaInvestida();
            Apertar(gatilho, true);
            Segurar(gatilho, 0.4f);
            Assert.IsFalse(Soltar(gatilho, bloqueado: true));
            Assert.IsFalse(Soltar(gatilho));
            Assert.IsFalse(gatilho.Carregando);
            Assert.AreEqual(0f, gatilho.Carga);
        }

        [Test]
        public void TempoDeCargaZero_CarregaNaHora()
        {
            var gatilho = new GatilhoDaInvestida();
            Apertar(gatilho, true);
            gatilho.Atualizar(false, true, false, true, 0.01f, 0f);
            Assert.AreEqual(1f, gatilho.Carga);
        }

        [Test]
        public void ValoresInvalidos_Erro()
        {
            var gatilho = new GatilhoDaInvestida();
            Assert.Throws<ArgumentException>(() => gatilho.Atualizar(false, false, false, false, -1f, 1f));
            Assert.Throws<ArgumentException>(() => gatilho.Atualizar(false, false, false, false, float.NaN, 1f));
            Assert.Throws<ArgumentException>(() => gatilho.Atualizar(false, false, false, false, 0f, float.NaN));
        }
    }
}
