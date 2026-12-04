using System;
using ColetorDeCristais.Habilidades;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Habilidades
{
    /// <summary>
    /// Testes dos ricochetes da <see cref="Investida"/>, com os valores do jogo (4,375 m por trecho na velocidade base).
    /// </summary>
    public class RicocheteTestes
    {
        private const float Tolerancia = 0.0001f;
        private const float Trecho = 4.375f;
        private static readonly ParametrosDeInvestida DoJogo = new ParametrosDeInvestida(5f, 0.25f, 5f);

        private static Investida Iniciada(Vector3 direcao, int ricochetes)
        {
            var investida = new Investida();
            investida.Liberar();
            Assert.IsTrue(investida.TentarIniciar(direcao, 3.5f, DoJogo, ricochetes));
            return investida;
        }

        private static void AssertVetor(Vector3 esperado, Vector3 obtido)
        {
            Assert.AreEqual(esperado.x, obtido.x, Tolerancia, "x");
            Assert.AreEqual(esperado.y, obtido.y, Tolerancia, "y");
            Assert.AreEqual(esperado.z, obtido.z, Tolerancia, "z");
        }

        [Test]
        public void DeFrente_VoltaEPercorreADistanciaInteira()
        {
            var investida = Iniciada(Vector3.forward, 1);
            investida.Atualizar(0.1f);
            Assert.IsTrue(investida.TentarRicochetear(Vector3.back));
            AssertVetor(Vector3.back * Trecho, investida.Atualizar(1f));
            Assert.AreEqual(0, investida.RicochetesRestantes);
        }

        [Test]
        public void NaDiagonal_RefleteComoUmEspelho()
        {
            var investida = Iniciada(new Vector3(1f, 0f, 1f), 1);
            Assert.IsTrue(investida.TentarRicochetear(Vector3.back));
            AssertVetor(new Vector3(1f, 0f, -1f).normalized * 17.5f, investida.Velocidade);
        }

        [Test]
        public void NormalInclinada_ContinuaNaHorizontal()
        {
            var investida = Iniciada(Vector3.forward, 1);
            Assert.IsTrue(investida.TentarRicochetear(new Vector3(0f, 0.5f, -1f).normalized));
            AssertVetor(Vector3.back * 17.5f, investida.Velocidade);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(4)]
        [TestCase(8)]
        public void Quantidade_UmTrechoInteiroPorRicochete(int ricochetes)
        {
            var investida = Iniciada(Vector3.forward, ricochetes);
            var percorrido = 0f;
            for (var trecho = 0; trecho <= ricochetes; trecho++)
            {
                // Cada trecho acaba batendo numa parede de frente.
                percorrido += investida.Atualizar(1f).magnitude;
                Assert.AreEqual(trecho < ricochetes, investida.TentarRicochetear(trecho % 2 == 0 ? Vector3.back : Vector3.forward));
            }

            Assert.AreEqual(Trecho * (ricochetes + 1), percorrido, 0.001f);
            Assert.IsFalse(investida.EmAndamento);
        }

        [Test]
        public void BatidaNoUltimoTrecho_Vale_DepoisDela_Nao()
        {
            var investida = Iniciada(Vector3.forward, 2);
            investida.Atualizar(0.25f);
            Assert.IsFalse(investida.EmAndamento);
            Assert.IsTrue(investida.TentarRicochetear(Vector3.back));
            Assert.IsTrue(investida.EmAndamento);

            investida.Atualizar(0.25f);
            investida.Atualizar(0.02f);
            Assert.IsFalse(investida.TentarRicochetear(Vector3.forward));
        }

        [Test]
        public void NaoRicocheteia_ChaoSeAfastandoRaspandoOuSemRicochetes()
        {
            var investida = Iniciada(Vector3.forward, 1);
            Assert.IsFalse(investida.TentarRicochetear(Vector3.up), "chão");
            Assert.IsFalse(investida.TentarRicochetear(Vector3.forward), "se afastando");
            Assert.IsFalse(investida.TentarRicochetear(Vector3.right), "paralela");
            var raspando = Quaternion.Euler(0f, 5f, 0f) * Vector3.right;
            Assert.IsFalse(investida.TentarRicochetear(raspando), "raspando");
            Assert.AreEqual(1, investida.RicochetesRestantes);

            Assert.IsFalse(Iniciada(Vector3.forward, 0).TentarRicochetear(Vector3.back), "sem ricochetes");
            Assert.IsFalse(new Investida().TentarRicochetear(Vector3.back), "parada");
        }

        [Test]
        public void Ricochete_NaoMexeNaRecarga()
        {
            var investida = Iniciada(Vector3.forward, 1);
            investida.Atualizar(0.2f);
            investida.TentarRicochetear(Vector3.back);
            Assert.AreEqual(4.8f, investida.RecargaRestante, Tolerancia);
        }

        [Test]
        public void Cancelar_TiraOsRicochetes()
        {
            var investida = Iniciada(Vector3.forward, 4);
            investida.Atualizar(0.1f);
            investida.Cancelar();
            Assert.AreEqual(0, investida.RicochetesRestantes);
            Assert.IsFalse(investida.TentarRicochetear(Vector3.back));
        }

        [Test]
        public void RicochetesUsados_ContaOsQueAconteceram_EZeraNaProxima()
        {
            var investida = Iniciada(Vector3.forward, 2);
            Assert.AreEqual(0, investida.RicochetesUsados);
            investida.TentarRicochetear(Vector3.back);
            Assert.AreEqual(1, investida.RicochetesUsados);
            investida.TentarRicochetear(Vector3.back);
            Assert.AreEqual(1, investida.RicochetesUsados, "recusado: estava se afastando");
            investida.TentarRicochetearNoAcerto(Vector3.forward);
            Assert.AreEqual(2, investida.RicochetesUsados);
            investida.TentarRicochetearNoAcerto(Vector3.back);
            Assert.AreEqual(2, investida.RicochetesUsados, "recusado: sem ricochetes");

            investida.Cancelar();
            Assert.AreEqual(2, investida.RicochetesUsados);
            investida.Atualizar(5f);
            Assert.IsTrue(investida.TentarIniciar(Vector3.forward, 3.5f, DoJogo, 1));
            Assert.AreEqual(0, investida.RicochetesUsados);
        }

        [Test]
        public void PodeBater_DuranteEAteOUltimoTrecho()
        {
            Assert.IsFalse(new Investida().PodeBater);
            var investida = Iniciada(Vector3.forward, 0);
            Assert.IsTrue(investida.PodeBater);
            investida.Atualizar(0.25f);
            Assert.IsFalse(investida.EmAndamento);
            Assert.IsTrue(investida.PodeBater, "último trecho");
            investida.Atualizar(0.02f);
            Assert.IsFalse(investida.PodeBater);

            var cancelada = Iniciada(Vector3.forward, 0);
            cancelada.Atualizar(0.1f);
            cancelada.Cancelar();
            Assert.IsFalse(cancelada.PodeBater);
        }

        [TestCase(90f, true)]
        [TestCase(5f, true)]
        [TestCase(1f, true)]
        [TestCase(0f, false)]
        [TestCase(-5f, false)]
        [TestCase(-90f, false)]
        public void VaiContra_EmQualquerAngulo_MesmoSemRicochetes(float graus, bool esperado)
        {
            var normal = Quaternion.Euler(0f, graus, 0f) * Vector3.right;
            Assert.AreEqual(esperado, Iniciada(Vector3.forward, 0).VaiContra(normal));
            Assert.IsFalse(new Investida().VaiContra(normal), "parada");
        }

        [Test]
        public void NoAcerto_RicocheteiaDeRaspaoENaNormalInclinada()
        {
            var raspando = Quaternion.Euler(0f, 5f, 0f) * Vector3.right;
            var investida = Iniciada(Vector3.forward, 1);
            investida.Atualizar(0.2f);
            Assert.IsTrue(investida.TentarRicochetearNoAcerto(raspando));
            AssertVetor(Vector3.Reflect(Vector3.forward, raspando) * Trecho, investida.Atualizar(1f));

            var inclinada = new Vector3(0f, 0.9f, -0.4f).normalized;
            Assert.IsTrue(Iniciada(Vector3.forward, 1).TentarRicochetearNoAcerto(inclinada));
        }

        [Test]
        public void NoAcerto_NaoRicocheteia_SemIrContraOuSemRicochetes()
        {
            var investida = Iniciada(Vector3.forward, 1);
            Assert.IsFalse(investida.TentarRicochetearNoAcerto(Vector3.up), "sem parte horizontal");
            Assert.IsFalse(investida.TentarRicochetearNoAcerto(Vector3.forward), "se afastando");
            Assert.IsFalse(investida.TentarRicochetearNoAcerto(Vector3.right), "paralela");
            Assert.AreEqual(1, investida.RicochetesRestantes);
            Assert.AreEqual(0, investida.RicochetesUsados);

            Assert.IsFalse(Iniciada(Vector3.forward, 0).TentarRicochetearNoAcerto(Vector3.back), "sem ricochetes");
            Assert.IsFalse(new Investida().TentarRicochetearNoAcerto(Vector3.back), "parada");
        }

        [Test]
        public void NormalInvalida_ErroMesmoParada(
            [Values(float.NaN, float.PositiveInfinity, float.NegativeInfinity)] float valor)
        {
            var normal = new Vector3(0f, valor, -1f);
            Assert.Throws<ArgumentException>(() => new Investida().VaiContra(normal));
            Assert.Throws<ArgumentException>(() => new Investida().TentarRicochetear(normal));
            Assert.Throws<ArgumentException>(() => new Investida().TentarRicochetearNoAcerto(normal));
        }

        [Test]
        public void ValoresInvalidos_Erro()
        {
            var investida = new Investida();
            Assert.Throws<ArgumentException>(() => investida.TentarIniciar(Vector3.forward, 3.5f, DoJogo, -1));
            Assert.Throws<ArgumentException>(() => investida.TentarRicochetear(new Vector3(float.NaN, 0f, 0f)));
        }

        [Test]
        public void Gratis_SemRicochetes_RefleteSemGastarNemRecomecarADistancia()
        {
            var investida = Iniciada(Vector3.forward, 0);
            var ida = investida.Atualizar(0.1f).magnitude;

            Assert.IsTrue(investida.TentarRicochetear(Vector3.back, true));

            Assert.AreEqual(0, investida.RicochetesRestantes);
            Assert.AreEqual(0, investida.RicochetesUsados, "não conta para os acertos por inimigo");
            AssertVetor(Vector3.back * (Trecho - ida), investida.Atualizar(1f));
            Assert.IsFalse(investida.EmAndamento, "a distância total continua a de um trecho");
        }

        [Test]
        public void Gratis_ComRicochetes_NaoGasta()
        {
            var investida = Iniciada(Vector3.forward, 1);

            Assert.IsTrue(investida.TentarRicochetear(Vector3.back, true));
            Assert.IsTrue(investida.TentarRicochetear(Vector3.forward, true));

            Assert.AreEqual(1, investida.RicochetesRestantes);
            Assert.AreEqual(0, investida.RicochetesUsados);
            AssertVetor(Vector3.forward * 17.5f, investida.Velocidade);
        }

        [Test]
        public void Gratis_EntreDuasParedes_TerminaNaDistanciaDeUmTrecho()
        {
            var investida = Iniciada(Vector3.forward, 0);
            var percorrido = 0f;
            var batidas = 0;
            while (investida.EmAndamento && batidas < 100)
            {
                // Paredes a 1 m uma da outra: cada passo de 1 m acaba numa delas.
                percorrido += investida.Atualizar(1f / 17.5f).magnitude;
                investida.TentarRicochetear(batidas++ % 2 == 0 ? Vector3.back : Vector3.forward, true);
            }

            Assert.IsFalse(investida.EmAndamento);
            Assert.AreEqual(Trecho, percorrido, 0.001f);
        }

        [Test]
        public void Gratis_RaspandoNoChaoOuParada_NaoVale()
        {
            var investida = Iniciada(Vector3.forward, 0);
            Assert.IsFalse(investida.TentarRicochetear(Vector3.left, true), "raspando");
            Assert.IsFalse(investida.TentarRicochetear(Vector3.up, true), "no chão");
            Assert.IsFalse(investida.TentarRicochetear(Vector3.forward, true), "se afastando");

            investida.Atualizar(1f);
            Assert.IsTrue(investida.TentarRicochetear(Vector3.back, true), "a batida do último trecho vale");
            Assert.IsFalse(investida.EmAndamento, "mas não dá mais distância");
            investida.Atualizar(0.02f);
            Assert.IsFalse(investida.TentarRicochetear(Vector3.forward, true), "depois dela, não");
            Assert.IsFalse(new Investida().TentarRicochetear(Vector3.back, true), "sem investida");
        }
    }
}
