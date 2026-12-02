using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes de <see cref="ToqueDoFaxineiro"/>: folga, toque, direção do tranco e o que o toque faz.</summary>
    public class ToqueDoFaxineiroTestes
    {
        private const float Tolerancia = 0.0001f;

        [Test]
        public void Folga_EntreAsBordasDasCapsulas()
        {
            var folga = ToqueDoFaxineiro.Folga(new Vector2(0f, 0f), 0.22f, new Vector2(1f, 0f), 1f / 6f);

            Assert.AreEqual(1f - 0.22f - 1f / 6f, folga, Tolerancia);
        }

        [Test]
        public void Folga_NegativaQuandoUmaEntraNaOutra()
        {
            Assert.Less(ToqueDoFaxineiro.Folga(Vector2.zero, 0.22f, new Vector2(0.3f, 0f), 0.5f), 0f);
        }

        [Test]
        public void Folga_ContaAsDuasDirecoesNoChao()
        {
            Assert.AreEqual(5f - 1f, ToqueDoFaxineiro.Folga(Vector2.zero, 0.5f, new Vector2(3f, 4f), 0.5f), Tolerancia);
        }

        [TestCase(0.14f, true)]
        [TestCase(0.15f, true)]
        [TestCase(-0.05f, true)]
        [TestCase(0.16f, false)]
        public void Encostou_AteOAlcance(float folga, bool esperado)
        {
            Assert.AreEqual(esperado, ToqueDoFaxineiro.Encostou(folga, 0.15f));
        }

        [Test]
        public void DirecaoDoTranco_ParaLongeDoFaxineiro()
        {
            var direcao = ToqueDoFaxineiro.DirecaoDoTranco(new Vector2(1f, 1f), new Vector2(1f, 3f), 1);

            Assert.AreEqual(0f, direcao.x, Tolerancia);
            Assert.AreEqual(1f, direcao.y, Tolerancia);
        }

        [Test]
        public void DirecaoDoTranco_ComprimentoUm()
        {
            Assert.AreEqual(1f, ToqueDoFaxineiro.DirecaoDoTranco(Vector2.zero, new Vector2(-0.3f, 0.4f), 1).magnitude, Tolerancia);
        }

        [TestCase(1, 1f)]
        [TestCase(-1, -1f)]
        public void DirecaoDoTranco_NoMesmoPonto_SentidoDaRonda(int sentido, float x)
        {
            var direcao = ToqueDoFaxineiro.DirecaoDoTranco(new Vector2(2f, 2f), new Vector2(2f, 2f), sentido);

            Assert.AreEqual(x, direcao.x, Tolerancia);
            Assert.AreEqual(0f, direcao.y, Tolerancia);
        }

        [TestCase(0.025f, 0f, 1f, 0.2f, true)]
        [TestCase(-0.025f, 0f, 1f, 0.2f, false)]
        [TestCase(-0.025f, 0f, -1f, 0.2f, true)]
        [TestCase(0f, 0f, 1f, 0.2f, false)]
        [TestCase(0f, 0.025f, 0.1f, 1f, true)]
        [TestCase(0f, 0.025f, 1f, -0.2f, false)]
        [TestCase(0.02f, 0.015f, 1f, 1f, true)]
        public void AndaParaOJogador_PelaDirecaoDoPasso(float x, float z, float xDoJogador, float zDoJogador, bool esperado)
        {
            Assert.AreEqual(esperado,
                ToqueDoFaxineiro.AndaParaOJogador(new Vector2(x, z), Vector2.zero, new Vector2(xDoJogador, zDoJogador)));
        }

        [Test]
        public void SemEncostar_Nada()
        {
            Assert.AreEqual(ReacaoAoToque.Nenhuma, ToqueDoFaxineiro.Escolher(false, false, false, 3f, 1.5f));
        }

        [Test]
        public void PequenoForaDoBote_LevaABatida()
        {
            Assert.AreEqual(ReacaoAoToque.Bater, ToqueDoFaxineiro.Escolher(true, false, false, 1f / 3f, 1.5f));
            Assert.AreEqual(ReacaoAoToque.Bater, ToqueDoFaxineiro.Escolher(true, false, false, 1.46f, 1.5f));
        }

        [Test]
        public void APartirDoTamanhoParaComer_Come()
        {
            Assert.AreEqual(ReacaoAoToque.Comer, ToqueDoFaxineiro.Escolher(true, false, false, 1.5f, 1.5f));
            Assert.AreEqual(ReacaoAoToque.Comer, ToqueDoFaxineiro.Escolher(true, false, false, 2.5f, 1.5f));
        }

        [Test]
        public void TamanhoFeitoDeFracoes_ComeNoLimite()
        {
            // 1/3 inicial e 7 carnes de 1/6, somados como no jogo.
            var tamanho = 1f / 3f;
            for (var i = 0; i < 7; i++)
            {
                tamanho += 1f / 6f;
            }

            Assert.AreEqual(ReacaoAoToque.Comer, ToqueDoFaxineiro.Escolher(true, false, false, tamanho, 1.5f));
        }

        [Test]
        public void NoBote_NaoLevaABatida_MasComeSeForGrande()
        {
            Assert.AreEqual(ReacaoAoToque.Nenhuma, ToqueDoFaxineiro.Escolher(true, true, false, 1f / 3f, 1.5f));
            Assert.AreEqual(ReacaoAoToque.Comer, ToqueDoFaxineiro.Escolher(true, true, false, 2f, 1.5f));
        }

        [Test]
        public void TratadoPeloBote_Nada()
        {
            Assert.AreEqual(ReacaoAoToque.Nenhuma, ToqueDoFaxineiro.Escolher(true, true, true, 1f / 3f, 1.5f));
            Assert.AreEqual(ReacaoAoToque.Nenhuma, ToqueDoFaxineiro.Escolher(true, true, true, 2f, 1.5f));
        }

        [Test]
        public void TamanhoParaComerInfinito_NuncaCome()
        {
            Assert.AreEqual(ReacaoAoToque.Bater, ToqueDoFaxineiro.Escolher(true, false, false, 100f, float.PositiveInfinity));
        }

        [TestCase(-1f, 1.5f)]
        [TestCase(float.NaN, 1.5f)]
        [TestCase(float.PositiveInfinity, 1.5f)]
        [TestCase(1f, 0f)]
        [TestCase(1f, float.NaN)]
        public void TamanhosInvalidos_LancamErro(float tamanho, float paraComer)
        {
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.Escolher(true, false, false, tamanho, paraComer));
        }

        [Test]
        public void ValoresInvalidos_LancamErro()
        {
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.Folga(Vector2.zero, -0.1f, Vector2.one, 0.2f));
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.Folga(Vector2.zero, 0.1f, Vector2.one, float.NaN));
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.Folga(new Vector2(float.NaN, 0f), 0.1f, Vector2.one, 0.2f));
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.Encostou(float.NaN, 0.15f));
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.Encostou(0.1f, -0.15f));
            Assert.Throws<ArgumentException>(() => ToqueDoFaxineiro.DirecaoDoTranco(Vector2.zero, new Vector2(float.PositiveInfinity, 0f), 1));
        }
    }
}
