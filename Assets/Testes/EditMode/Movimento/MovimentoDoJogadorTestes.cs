using System;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Movimento
{
    /// <summary>
    /// Testes do <see cref="MovimentoDoJogador"/>: o andar normal, o chão escorregadio, o <c>SoGirar</c>, a suspensão e os
    /// valores inválidos. Com a velocidade base do jogo (3,5 m/s) e a aceleração de 6 m/s²; as batidas em paredes
    /// dependem da física em jogo e não são testadas aqui.
    /// </summary>
    public class MovimentoDoJogadorTestes
    {
        private const float Tolerancia = 0.001f;

        private GameObject _jogador;
        private MovimentoDoJogador _movimento;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _movimento = _jogador.GetComponent<MovimentoDoJogador>();
        }

        [TearDown]
        public void Limpar() => UnityEngine.Object.DestroyImmediate(_jogador);

        private void Mover(Vector2 entrada, float deltaTempo) =>
            MontagemDeTeste.Chamar(_movimento, "Mover", entrada, deltaTempo);

        private float AndarAte(Vector2 entrada, float segundos)
        {
            var inicio = _jogador.transform.position;
            for (var tempo = 0f; tempo < segundos - 1e-5f; tempo += 0.02f)
            {
                Mover(entrada, 0.02f);
            }

            return Vector3.Distance(inicio, _jogador.transform.position);
        }

        [Test]
        public void ChaoNormal_ControleImediato()
        {
            var inicio = _jogador.transform.position;

            Mover(Vector2.up, 0.1f);

            Assert.IsFalse(_movimento.Escorregando);
            Assert.AreEqual(3.5f, _movimento.VelocidadeDoAndar.z, Tolerancia);
            Assert.AreEqual(0.35f, _jogador.transform.position.z - inicio.z, Tolerancia);
            Mover(Vector2.zero, 0.1f);
            Assert.AreEqual(Vector3.zero, _movimento.VelocidadeDoAndar, "solto, para na hora");
        }

        [Test]
        public void Escorregando_AceleraAosPoucos()
        {
            _movimento.Escorregar(6f);
            var inicio = _jogador.transform.position;

            Mover(Vector2.up, 0.1f);

            Assert.IsTrue(_movimento.Escorregando);
            Assert.AreEqual(0.6f, _movimento.VelocidadeDoAndar.z, Tolerancia);
            Assert.AreEqual(0.06f, _jogador.transform.position.z - inicio.z, Tolerancia);
        }

        [Test]
        public void Escorregando_QuadrosCurtos_AceleraMesmoComPassosMenoresQueOMinimoDoControlador()
        {
            _movimento.Escorregar(6f);

            for (var i = 0; i < 100; i++)
            {
                Mover(Vector2.up, 0.001f);
            }

            Assert.Less(0.6f * 0.001f, _jogador.GetComponent<CharacterController>().minMoveDistance,
                "os passos deste teste ficam abaixo do mínimo");
            Assert.AreEqual(0.6f, _movimento.VelocidadeDoAndar.z, Tolerancia);
        }

        [Test]
        public void Escorregando_SoltarDesliza_EParaEmCercaDe0_6s()
        {
            Mover(Vector2.up, 0.1f);
            _movimento.Escorregar(6f);

            var distancia = AndarAte(Vector2.zero, 0.5f);
            Assert.Greater(_movimento.VelocidadeDoAndar.z, 0f, "ainda deslizando aos 0,5 s");
            distancia += AndarAte(Vector2.zero, 0.2f);

            Assert.AreEqual(Vector3.zero, _movimento.VelocidadeDoAndar);
            Assert.AreEqual(1f, distancia, 0.08f, "cerca de 1 m até parar");
        }

        [Test]
        public void SoGirarEscorregando_DeslizaAteParar()
        {
            Mover(Vector2.up, 0.1f);
            _movimento.Escorregar(6f);
            _movimento.SoGirar = true;

            Mover(Vector2.up, 0.1f);

            Assert.AreEqual(2.9f, _movimento.VelocidadeDoAndar.z, Tolerancia, "a entrada não empurra, só freia");
        }

        [Test]
        public void SoGirarNoChaoNormal_FicaParado()
        {
            _movimento.SoGirar = true;
            var inicio = _jogador.transform.position;

            Mover(Vector2.up, 0.1f);

            Assert.AreEqual(inicio, _jogador.transform.position);
            Assert.AreEqual(Vector3.zero, _movimento.VelocidadeDoAndar);
        }

        [Test]
        public void PararDeEscorregar_ControleVoltaAoImediato()
        {
            _movimento.Escorregar(6f);
            Mover(Vector2.up, 0.1f);

            _movimento.PararDeEscorregar();
            Mover(Vector2.right, 0.1f);

            Assert.IsFalse(_movimento.Escorregando);
            Assert.AreEqual(3.5f, _movimento.VelocidadeDoAndar.x, Tolerancia);
            Assert.AreEqual(0f, _movimento.VelocidadeDoAndar.z, Tolerancia);
        }

        [Test]
        public void Suspenso_ZeraAVelocidade_EORecomecoEParado()
        {
            _movimento.Escorregar(6f);
            AndarAte(Vector2.up, 0.6f);
            Assert.Greater(_movimento.VelocidadeDoAndar.z, 3f);

            _movimento.Suspenso = true;
            MontagemDeTeste.Chamar(_movimento, "Update");
            Assert.AreEqual(Vector3.zero, _movimento.VelocidadeDoAndar);
            _movimento.Suspenso = false;
            Mover(Vector2.up, 0.1f);

            Assert.AreEqual(0.6f, _movimento.VelocidadeDoAndar.z, Tolerancia);
        }

        [Test]
        public void ZerarVelocidade_ProximoQuadroComecaParado()
        {
            _movimento.Escorregar(6f);
            AndarAte(Vector2.up, 0.6f);

            _movimento.ZerarVelocidade();
            Mover(Vector2.zero, 0.1f);

            Assert.AreEqual(Vector3.zero, _movimento.VelocidadeDoAndar);
        }

        [Test]
        public void Escorregando_TempoZero_NaoMove()
        {
            _movimento.Escorregar(6f);
            var inicio = _jogador.transform.position;

            Mover(Vector2.up, 0f);

            Assert.AreEqual(inicio, _jogador.transform.position);
        }

        [TestCase(0f)]
        [TestCase(-6f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void AceleracaoInvalida_LancaExcecao(float aceleracao)
        {
            Assert.Throws<ArgumentException>(() => _movimento.Escorregar(aceleracao));
            Assert.IsFalse(_movimento.Escorregando);
        }
    }
}
