using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Combate
{
    /// <summary>Testes do <see cref="VidaDoInimigo"/>: vida do Inspector, avisos e quando o dano é ignorado.</summary>
    public class VidaDoInimigoTestes
    {
        private readonly List<string> _avisos = new List<string>();
        private GameObject _objeto;
        private VidaDoInimigo _inimigo;

        [SetUp]
        public void Preparar()
        {
            _avisos.Clear();
            _objeto = new GameObject("InimigoDeTeste") { hideFlags = HideFlags.HideAndDontSave };
            _inimigo = _objeto.AddComponent<VidaDoInimigo>();
            _inimigo.LevouDano += dano => _avisos.Add($"dano {dano}");
            _inimigo.Morreu += () => _avisos.Add("morreu");
            _inimigo.Curou += valor => _avisos.Add($"curou {valor}");
        }

        [TearDown]
        public void Limpar() => UnityEngine.Object.DestroyImmediate(_objeto);

        private void Iniciar(float vidaMaxima)
        {
            MontagemDeTeste.Definir(_inimigo, "vidaMaxima", vidaMaxima);
            MontagemDeTeste.Chamar(_inimigo, "Awake");
        }

        [Test]
        public void SemMudarOInspector_AVidaEUm()
        {
            MontagemDeTeste.Chamar(_inimigo, "Awake");

            Assert.AreEqual(1f, _inimigo.Maxima);
        }

        [Test]
        public void ComecaComAVidaDoInspector()
        {
            Iniciar(3f);

            Assert.AreEqual(3f, _inimigo.Maxima);
            Assert.AreEqual(3f, _inimigo.Atual);
            Assert.IsFalse(_inimigo.Morto);
            Assert.IsTrue(_inimigo.PodeReceberDano);
            CollectionAssert.IsEmpty(_avisos);
        }

        [Test]
        public void AntesDoAwake_IgnoraODano()
        {
            Assert.AreEqual(ResultadoDoDano.Ignorado, _inimigo.ReceberDano(1f));

            Assert.IsFalse(_inimigo.PodeReceberDano);
            Assert.IsFalse(_inimigo.Morto);
            Assert.AreEqual(0f, _inimigo.Maxima);
            Assert.AreEqual(0f, _inimigo.Atual);
            CollectionAssert.IsEmpty(_avisos);
        }

        [Test]
        public void AvisaCadaDanoEUmaMorteNoFim()
        {
            Iniciar(2f);

            Assert.AreEqual(ResultadoDoDano.Dano, _inimigo.ReceberDano(1f));
            Assert.AreEqual(1f, _inimigo.Atual);
            Assert.AreEqual(ResultadoDoDano.Morte, _inimigo.ReceberDano(5f));
            Assert.AreEqual(ResultadoDoDano.Ignorado, _inimigo.ReceberDano(1f));

            Assert.AreEqual(0f, _inimigo.Atual);
            Assert.IsTrue(_inimigo.Morto);
            Assert.IsFalse(_inimigo.PodeReceberDano);
            CollectionAssert.AreEqual(new[] { "dano 1", "dano 5", "morreu" }, _avisos);
        }

        [Test]
        public void NosAvisos_AVidaJaEstaAtualizada()
        {
            Iniciar(2f);
            var vidaNosAvisos = new List<float>();
            var mortoNoAviso = false;
            _inimigo.LevouDano += _ => vidaNosAvisos.Add(_inimigo.Atual);
            _inimigo.Morreu += () => mortoNoAviso = _inimigo.Morto;

            _inimigo.ReceberDano(0.5f);
            _inimigo.ReceberDano(1.5f);

            CollectionAssert.AreEqual(new[] { 1.5f, 0f }, vidaNosAvisos);
            Assert.IsTrue(mortoNoAviso);
        }

        [Test]
        public void DanoDentroDeUmAviso_NaoRepeteAMorte()
        {
            Iniciar(2f);
            _inimigo.LevouDano += _ => _inimigo.ReceberDano(1f);

            _inimigo.ReceberDano(1f);

            Assert.IsTrue(_inimigo.Morto);
            Assert.AreEqual(1, _avisos.FindAll(aviso => aviso == "morreu").Count);
        }

        [Test]
        public void OutroInimigoSemNinguemEscutando_MorreSemMudarEste()
        {
            Iniciar(2f);
            var outro = new GameObject("OutroInimigoDeTeste") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var inimigo = outro.AddComponent<VidaDoInimigo>();
                MontagemDeTeste.Chamar(inimigo, "Awake");

                Assert.AreEqual(ResultadoDoDano.Morte, inimigo.ReceberDano(1f));

                Assert.IsTrue(inimigo.Morto);
                Assert.AreEqual(2f, _inimigo.Atual);
                Assert.IsFalse(_inimigo.Morto);
                CollectionAssert.IsEmpty(_avisos);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(outro);
            }
        }

        [Test]
        public void DanoZero_NaoAvisa()
        {
            Iniciar(1f);

            Assert.AreEqual(ResultadoDoDano.Ignorado, _inimigo.ReceberDano(0f));

            Assert.AreEqual(1f, _inimigo.Atual);
            CollectionAssert.IsEmpty(_avisos);
        }

        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void DanoInvalido_GeraErroSemAvisar(float dano)
        {
            Iniciar(1f);

            Assert.Throws<ArgumentException>(() => _inimigo.ReceberDano(dano));

            Assert.AreEqual(1f, _inimigo.Atual);
            CollectionAssert.IsEmpty(_avisos);
        }

        [Test]
        public void ComponenteDesligado_IgnoraODanoEVoltaAReceberAoLigar()
        {
            Iniciar(1f);
            _inimigo.enabled = false;

            Assert.IsFalse(_inimigo.PodeReceberDano);
            Assert.AreEqual(ResultadoDoDano.Ignorado, _inimigo.ReceberDano(1f));
            Assert.AreEqual(1f, _inimigo.Atual);
            CollectionAssert.IsEmpty(_avisos);

            _inimigo.enabled = true;
            Assert.AreEqual(ResultadoDoDano.Morte, _inimigo.ReceberDano(1f));
        }

        [Test]
        public void ObjetoDesligado_IgnoraODano()
        {
            Iniciar(1f);
            _objeto.SetActive(false);

            Assert.IsFalse(_inimigo.PodeReceberDano);
            Assert.AreEqual(ResultadoDoDano.Ignorado, _inimigo.ReceberDano(1f));
            Assert.AreEqual(1f, _inimigo.Atual);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void VidaInvalidaNoInspector_AvisaNoConsoleEIgnoraODano(float vidaMaxima)
        {
            LogAssert.Expect(LogType.Error, new Regex("InimigoDeTeste: valor inválido de vida"));

            Iniciar(vidaMaxima);

            Assert.IsFalse(_inimigo.PodeReceberDano);
            Assert.IsFalse(_inimigo.Morto);
            Assert.AreEqual(ResultadoDoDano.Ignorado, _inimigo.ReceberDano(1f));
            CollectionAssert.IsEmpty(_avisos);
        }

        [Test]
        public void Curar_DevolveVidaEAvisaQuantoSubiu()
        {
            Iniciar(3f);
            _inimigo.ReceberDano(2f);

            Assert.AreEqual(1f, _inimigo.Curar(1f));
            Assert.AreEqual(1f, _inimigo.Curar(5f), "só o que falta");
            Assert.AreEqual(0f, _inimigo.Curar(1f));

            Assert.AreEqual(3f, _inimigo.Atual);
            CollectionAssert.AreEqual(new[] { "dano 2", "curou 1", "curou 1" }, _avisos);
        }

        [Test]
        public void Curar_MortoOuDesligado_NaoCuraNemAvisa()
        {
            Iniciar(2f);
            _inimigo.ReceberDano(1f);
            _inimigo.enabled = false;
            Assert.AreEqual(0f, _inimigo.Curar(1f));
            _inimigo.enabled = true;
            _inimigo.ReceberDano(1f);

            Assert.AreEqual(0f, _inimigo.Curar(1f));
            Assert.IsTrue(_inimigo.Morto);
            CollectionAssert.DoesNotContain(_avisos, "curou 1");
        }
    }
}
