using System;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>Testes de <see cref="Empurrao"/> (o carrinho empurrando o personagem).</summary>
    public class EmpurraoTestes
    {
        private const float Tolerancia = 0.001f;
        private const float Raio = 0.5f;
        private const float Pele = 0.08f;

        // Carrinho de 1 × 1,4 m centrado na origem, depois de andar.
        private static readonly Retangulo Carrinho = new Retangulo(Vector2.zero, new Vector2(1f, 1.4f));

        [Test]
        public void NaFrente_EmpurraNaDirecaoDoMovimento_ComAFolga()
        {
            // A frente do carrinho está em z = 0,7; o personagem ficou com o centro em 1,0 (sobrepondo 0,2 m).
            var empurrao = Empurrao.Calcular(Carrinho, new Vector2(0f, 0.05f), new Vector2(0f, 1f), Raio, 0.01f);

            Assert.AreEqual(0f, empurrao.x, Tolerancia);
            Assert.AreEqual(0.21f, empurrao.y, Tolerancia, "sai até 0,7 + 0,5 + 0,01");
        }

        [Test]
        public void NaQuinaDaFrente_SaiPelaQuinaArredondada()
        {
            // Centro a 0,3 m para fora da lateral (x = 0,8): sai quando a distância até a quina (0,5; 0,7) chega a 0,51.
            var empurrao = Empurrao.Calcular(Carrinho, new Vector2(0f, 0.05f), new Vector2(0.8f, 0.9f), Raio, 0.01f);

            var zFinal = 0.9f + empurrao.y;
            Assert.AreEqual(0f, empurrao.x, Tolerancia);
            Assert.AreEqual(0.51f, Vector2.Distance(new Vector2(0.8f, zFinal), new Vector2(0.5f, 0.7f)), Tolerancia);
        }

        [Test]
        public void SoEncostadoNoLado_NaoEmpurra()
        {
            // Encostado na lateral (x = 0,5 + 0,5): distância igual ao raio, sem sobrepor.
            Assert.AreEqual(Vector2.zero, Empurrao.Calcular(Carrinho, new Vector2(0f, 0.05f), new Vector2(1f, 0f), Raio));
        }

        [Test]
        public void Longe_OuCarrinhoParado_NaoEmpurra()
        {
            Assert.AreEqual(Vector2.zero, Empurrao.Calcular(Carrinho, new Vector2(0f, 0.05f), new Vector2(0f, 3f), Raio), "longe");
            Assert.AreEqual(Vector2.zero, Empurrao.Calcular(Carrinho, Vector2.zero, new Vector2(0f, 1f), Raio), "parado");
        }

        [Test]
        public void CarrinhoVoltando_EmpurraParaTras()
        {
            var empurrao = Empurrao.Calcular(Carrinho, new Vector2(0f, -0.05f), new Vector2(0f, -1f), Raio, 0f);

            Assert.AreEqual(-0.2f, empurrao.y, Tolerancia);
        }

        // O carrinho tem 1 × 1,4 m e anda 0,05 m. Na posição nova, o limite do centro do personagem (raio 0,5) é z = 1,25.
        [TestCase(0f, 1.24f, 0.05f, true, TestName = "SemSaida_NaFrente")]
        [TestCase(0f, 1.25f, 0.05f, false, TestName = "SemSaida_NaFrenteMasForaDaPosicaoNova")]
        [TestCase(0f, -0.9f, 0.05f, false, TestName = "SemSaida_AtrasESobreposto_OCarrinhoSeAfasta")]
        [TestCase(0.9f, 0f, 0.05f, false, TestName = "SemSaida_AoLadoESobreposto_OCarrinhoPassa")]
        [TestCase(0f, 0f, 0.05f, false, TestName = "SemSaida_CentroDentro_OCarrinhoPodeSair")]
        [TestCase(0f, -1.24f, -0.05f, true, TestName = "SemSaida_CarrinhoVoltando")]
        public void SemSaida_SoQuandoOCarrinhoEntrariaMais(float x, float z, float movimento, bool esperado)
        {
            var depois = new Retangulo(Carrinho.Centro + new Vector2(0f, movimento), Carrinho.Tamanho);

            Assert.AreEqual(esperado, Empurrao.SemSaida(Carrinho, depois, new Vector2(x, z), Raio, Pele, float.PositiveInfinity));
        }

        // Mesmo carrinho. A pele é 0,08 m: entre o carrinho e a parede, precisam sobrar 0,17 m além do personagem.
        [TestCase(0f, 1.263f, 0.08f, true, TestName = "SemSaida_UmaPeleAteAParedeEQuaseEncostadoNoCarrinho")]
        [TestCase(0f, 1.33f, 0.08f, true, TestName = "SemSaida_UmaPeleDeCadaLadoSemAFolga")]
        [TestCase(0f, 1.35f, 0.08f, false, TestName = "SemSaida_CabemAsPelesEAFolga")]
        [TestCase(0f, 1.263f, 0.2f, false, TestName = "SemSaida_ParedeLonge")]
        [TestCase(1f, 0.8f, 0f, false, TestName = "SemSaida_AoLadoComUmaParedeNaFrente")]
        [TestCase(0f, -1.263f, 0f, false, TestName = "SemSaida_AtrasComUmaParede")]
        [TestCase(1.01f, 0.95f, 0f, false, TestName = "SemSaida_SoRaspandoNoCanto")]
        public void SemSaida_ContaUmaPeleDeCadaLado(float x, float z, float espacoLivre, bool esperado)
        {
            var depois = new Retangulo(Carrinho.Centro + new Vector2(0f, 0.05f), Carrinho.Tamanho);

            Assert.AreEqual(esperado, Empurrao.SemSaida(Carrinho, depois, new Vector2(x, z), Raio, Pele, espacoLivre));
        }

        [Test]
        public void SemSaida_DepoisDeUmEmpurraoLivre_EFalso()
        {
            var depois = new Retangulo(Carrinho.Centro + new Vector2(0f, 0.05f), Carrinho.Tamanho);
            var personagem = new Vector2(0.3f, 1.02f);
            personagem += Empurrao.Calcular(depois, new Vector2(0f, 0.05f), personagem, Raio);

            Assert.IsFalse(Empurrao.SemSaida(Carrinho, depois, personagem, Raio, Pele, float.PositiveInfinity));
        }

        [Test]
        public void SemSaida_ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => Empurrao.SemSaida(Carrinho, Carrinho, Vector2.zero, 0f, Pele, 1f));
            Assert.Throws<ArgumentException>(() => Empurrao.SemSaida(Carrinho, Carrinho, Vector2.zero, float.NaN, Pele, 1f));
            Assert.Throws<ArgumentException>(() => Empurrao.SemSaida(Carrinho, Carrinho, new Vector2(0f, float.NaN), Raio, Pele, 1f));
            Assert.Throws<ArgumentException>(() => Empurrao.SemSaida(Carrinho, Carrinho, Vector2.zero, Raio, -0.1f, 1f));
            Assert.Throws<ArgumentException>(() => Empurrao.SemSaida(Carrinho, Carrinho, Vector2.zero, Raio, Pele, -1f));
            Assert.Throws<ArgumentException>(() => Empurrao.SemSaida(Carrinho, Carrinho, Vector2.zero, Raio, Pele, float.NaN));
        }

        [Test]
        public void Limitar_ComEspaco_EmpurraoInteiro()
        {
            var passo = Empurrao.Limitar(new Vector2(0f, 0.05f), 1f, out var semSaida);

            Assert.AreEqual(0.05f, passo.y, Tolerancia);
            Assert.IsFalse(semSaida);
        }

        [Test]
        public void Limitar_SemEspacoSuficiente_ParaNoEspacoESemSaida()
        {
            var passo = Empurrao.Limitar(new Vector2(0.03f, 0.04f), 0.02f, out var semSaida);

            Assert.AreEqual(0.02f, passo.magnitude, Tolerancia);
            Assert.AreEqual(0.6f, passo.normalized.x, Tolerancia);
            Assert.IsTrue(semSaida);
        }

        [Test]
        public void Limitar_EncostadoNaParede_NaoAnda()
        {
            Assert.AreEqual(Vector2.zero, Empurrao.Limitar(Vector2.up * 0.05f, 0f, out var semSaida));
            Assert.IsTrue(semSaida);
        }

        [Test]
        public void Limitar_SemEmpurrao_NadaAcontece()
        {
            Assert.AreEqual(Vector2.zero, Empurrao.Limitar(Vector2.zero, 0f, out var semSaida));
            Assert.IsFalse(semSaida);
        }

        [Test]
        public void Limitar_ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => Empurrao.Limitar(new Vector2(float.NaN, 0f), 1f, out _));
            Assert.Throws<ArgumentException>(() => Empurrao.Limitar(Vector2.up, -1f, out _));
            Assert.Throws<ArgumentException>(() => Empurrao.Limitar(Vector2.up, float.NaN, out _));
        }

        [Test]
        public void ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => Empurrao.Calcular(Carrinho, Vector2.up, Vector2.zero, 0f));
            Assert.Throws<ArgumentException>(() => Empurrao.Calcular(Carrinho, Vector2.up, Vector2.zero, Raio, -1f));
            Assert.Throws<ArgumentException>(() => Empurrao.Calcular(Carrinho, new Vector2(float.NaN, 0f), Vector2.zero, Raio));
        }
    }
}
