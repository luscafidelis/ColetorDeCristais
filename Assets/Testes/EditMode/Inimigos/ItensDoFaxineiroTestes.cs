using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes de <see cref="ItensDoFaxineiro"/>: o sorteio dos itens e onde cada um cai.</summary>
    public class ItensDoFaxineiroTestes
    {
        private const float Tolerancia = 0.0001f;

        [Test]
        public void SemDropAleatorio_SoAsCarnes()
        {
            var itens = ItensDoFaxineiro.Sortear(4, false, 0.5f, 2, 7, 0.1, 0.1);

            Assert.AreEqual(4, itens.Carnes);
            Assert.IsFalse(itens.TemProduto);
            Assert.AreEqual(0, itens.Cristais);
            Assert.AreEqual(4, itens.Total);
        }

        [Test]
        public void AbaixoDaChance_UmaCarneEUmProduto()
        {
            var itens = ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, 0.49, 0.0);

            Assert.AreEqual(1, itens.Carnes);
            Assert.AreEqual(0, itens.Produto);
            Assert.AreEqual(0, itens.Cristais);
            Assert.AreEqual(2, itens.Total);
        }

        [Test]
        public void NaChanceOuAcima_UmaCarneEDoisCristais()
        {
            var itens = ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, 0.5, 0.0);

            Assert.AreEqual(1, itens.Carnes);
            Assert.IsFalse(itens.TemProduto);
            Assert.AreEqual(2, itens.Cristais);
            Assert.AreEqual(3, itens.Total);
        }

        [TestCase(0.0, 0)]
        [TestCase(0.142, 0)]
        [TestCase(0.143, 1)]
        [TestCase(0.5, 3)]
        [TestCase(0.9999, 6)]
        [TestCase(1.0, 6)]
        public void Produto_CadaUmComAMesmaFaixa(double sorteio, int esperado)
        {
            Assert.AreEqual(esperado, ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, 0.0, sorteio).Produto);
        }

        [Test]
        public void SemProdutosNaLista_SempreCristais()
        {
            var itens = ItensDoFaxineiro.Sortear(1, true, 1f, 2, 0, 0.0, 0.0);

            Assert.IsFalse(itens.TemProduto);
            Assert.AreEqual(2, itens.Cristais);
        }

        [TestCase(-1f, false)]
        [TestCase(2f, true)]
        public void ChanceForaDaFaixa_UsaOLimite(float chance, bool produto)
        {
            Assert.AreEqual(produto, ItensDoFaxineiro.Sortear(1, true, chance, 2, 7, 0.9999, 0.0).TemProduto);
        }

        [Test]
        public void ComGerador_MetadeDeCadaTipoETodosOsProdutos()
        {
            var sorteio = new Random(17);
            var produtos = 0;
            var vistos = new int[7];
            const int Vezes = 10000;
            for (var i = 0; i < Vezes; i++)
            {
                var itens = ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, sorteio);
                Assert.AreEqual(1, itens.Carnes);
                if (itens.TemProduto)
                {
                    produtos++;
                    vistos[itens.Produto]++;
                }
                else
                {
                    Assert.AreEqual(2, itens.Cristais);
                }
            }

            Assert.AreEqual(0.5, (double)produtos / Vezes, 0.02);
            foreach (var vezes in vistos)
            {
                Assert.AreEqual(1.0 / 7.0, (double)vezes / produtos, 0.02);
            }
        }

        [Test]
        public void ValoresInvalidos_LancamErro()
        {
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Sortear(-1, true, 0.5f, 2, 7, 0.1, 0.1));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Sortear(1, true, 0.5f, -2, 7, 0.1, 0.1));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, -7, 0.1, 0.1));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Sortear(1, true, float.NaN, 2, 7, 0.1, 0.1));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, double.NaN, 0.1));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, 0.1, double.NaN));
            Assert.Throws<ArgumentNullException>(() => ItensDoFaxineiro.Sortear(1, true, 0.5f, 2, 7, null));
        }

        [Test]
        public void Posicao_UmItem_NoCentro()
        {
            var lugar = ItensDoFaxineiro.Posicao(new Vector2(3f, -2f), 0, 1, 0.5f, 1f);

            Assert.AreEqual(3f, lugar.x, Tolerancia);
            Assert.AreEqual(-2f, lugar.y, Tolerancia);
        }

        [Test]
        public void Posicao_VariosItens_NumaRodaIgualmenteEspacada()
        {
            var centro = new Vector2(3f, -2f);
            var soma = Vector2.zero;
            for (var i = 0; i < 4; i++)
            {
                var lugar = ItensDoFaxineiro.Posicao(centro, i, 4, 0.5f, 0f);
                Assert.AreEqual(0.5f, Vector2.Distance(centro, lugar), Tolerancia, $"item {i}");
                var proximo = ItensDoFaxineiro.Posicao(centro, (i + 1) % 4, 4, 0.5f, 0f);
                Assert.AreEqual(0.5f * Mathf.Sqrt(2f), Vector2.Distance(lugar, proximo), Tolerancia, $"entre {i} e o próximo");
                soma += lugar - centro;
            }

            Assert.AreEqual(0f, soma.magnitude, Tolerancia);
        }

        [Test]
        public void Posicao_OGiroMudaOPrimeiro()
        {
            var lugar = ItensDoFaxineiro.Posicao(Vector2.zero, 0, 2, 1f, Mathf.PI / 2f);

            Assert.AreEqual(0f, lugar.x, Tolerancia);
            Assert.AreEqual(1f, lugar.y, Tolerancia);
        }

        [Test]
        public void Posicao_ValoresInvalidos_LancamErro()
        {
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Posicao(Vector2.zero, 0, 0, 0.5f, 0f));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Posicao(Vector2.zero, 3, 3, 0.5f, 0f));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Posicao(Vector2.zero, -1, 3, 0.5f, 0f));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Posicao(Vector2.zero, 0, 3, -0.5f, 0f));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Posicao(Vector2.zero, 0, 3, 0.5f, float.NaN));
            Assert.Throws<ArgumentException>(() => ItensDoFaxineiro.Posicao(new Vector2(float.PositiveInfinity, 0f), 0, 3, 0.5f, 0f));
        }
    }
}
