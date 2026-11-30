using System;
using System.Collections.Generic;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>Testes de <see cref="EstadoDaPrateleira"/> (o segredo das prateleiras).</summary>
    public class EstadoDaPrateleiraTestes
    {
        [TestCase(0f, 6f, 1.42f, 1.42f)]
        [TestCase(0.5f, 6f, 1f, 1.5f)]
        [TestCase(0f, 2f, 0f, 2f)]
        [TestCase(0f, 2f, -1f, 2f)]
        [TestCase(0f, 2f, 3f, 2f)]
        [TestCase(0f, 2f, float.NaN, 2f)]
        public void AlturaDaSaida_AltoDaPeca_OuTopoDaColisao(float baseDaColisao, float topo, float alturaDaPeca, float esperada) =>
            Assert.AreEqual(esperada, EstadoDaPrateleira.AlturaDaSaida(baseDaColisao, topo, alturaDaPeca), 0.0001f);

        private const float Tolerancia = 0.0001f;

        // Prateleira de 1 m de largura (x) e 2 m de comprimento (z), no lado oeste de um corredor.
        private static readonly Retangulo Prateleira = new Retangulo(new Vector2(-3f, 0f), new Vector2(1f, 2f));

        [Test]
        public void SoAInvestidaDerruba()
        {
            var estado = new EstadoDaPrateleira();

            Assert.IsFalse(estado.TentarDerrubar(false), "andando");
            Assert.IsFalse(estado.Derrubou);
            Assert.IsTrue(estado.TentarDerrubar(true), "na investida");
            Assert.IsTrue(estado.Derrubou);
        }

        [Test]
        public void DerrubaUmaVezSo()
        {
            var estado = new EstadoDaPrateleira();
            estado.TentarDerrubar(true);

            Assert.IsFalse(estado.TentarDerrubar(true));
        }

        [Test]
        public void PodeDerrubar_SoConsulta_NaoGastaAPeca()
        {
            var estado = new EstadoDaPrateleira();

            Assert.IsFalse(estado.PodeDerrubar(false), "andando");
            Assert.IsTrue(estado.PodeDerrubar(true));
            Assert.IsTrue(estado.PodeDerrubar(true), "a consulta não gasta a peça");
            Assert.IsFalse(estado.Derrubou);
            Assert.IsTrue(estado.TentarDerrubar(true));
            Assert.IsFalse(estado.PodeDerrubar(true), "já derrubou");
        }

        [Test]
        public void ListaDeProdutos_ADaPecaOu_SeVazia_ADoNivel()
        {
            var daPeca = new[] { "picole" };
            var doNivel = new[] { "lata", "biscoito" };

            Assert.AreSame(daPeca, EstadoDaPrateleira.ListaDeProdutos<string>(daPeca, doNivel));
            Assert.AreSame(doNivel, EstadoDaPrateleira.ListaDeProdutos<string>(new string[0], doNivel));
            Assert.AreSame(doNivel, EstadoDaPrateleira.ListaDeProdutos<string>(null, doNivel));
        }

        [Test]
        public void SortearProduto_FicaNaFaixa_EUsaTodas()
        {
            var sorteio = new Random(5);
            var vistos = new HashSet<int>();
            for (var i = 0; i < 200; i++)
            {
                var indice = EstadoDaPrateleira.SortearProduto(4, sorteio);
                Assert.That(indice, Is.InRange(0, 3));
                vistos.Add(indice);
            }

            Assert.AreEqual(4, vistos.Count);
            Assert.AreEqual(-1, EstadoDaPrateleira.SortearProduto(0, sorteio));
            Assert.Throws<ArgumentNullException>(() => EstadoDaPrateleira.SortearProduto(2, null));
        }

        [Test]
        public void Produto_CaiNaFrenteDaFaceBatida_ParaOLado()
        {
            // Personagem no corredor, a leste da prateleira (face em x = -2,5), encostado: centro em x = -1,92.
            var personagem = new Vector2(-1.92f, 0.3f);

            var produto = EstadoDaPrateleira.PosicaoDoProduto(Prateleira, personagem, 0.8f, 1.5f);

            Assert.AreEqual(-1.7f, produto.x, Tolerancia, "0,8 m para fora da face");
            Assert.AreEqual(1.8f, produto.y, Tolerancia, "1,5 m ao longo da face");
            Assert.That(Vector2.Distance(produto, personagem), Is.GreaterThan(1.2f), "longe o bastante para não ser coletado na hora");
        }

        [Test]
        public void Produto_LadoNegativo_VaiParaOOutroLado()
        {
            var produto = EstadoDaPrateleira.PosicaoDoProduto(Prateleira, new Vector2(-1.92f, 0.3f), 0.8f, -1.5f);

            Assert.AreEqual(-1.2f, produto.y, Tolerancia);
        }

        [TestCase(-1f, 0f, 1f, 0f)] // leste
        [TestCase(-5f, 0.5f, -1f, 0f)] // oeste
        [TestCase(-3f, 2f, 0f, 1f)] // norte (na ponta da prateleira)
        [TestCase(-3.2f, -1.6f, 0f, -1f)] // sul
        public void NormalDaFace_VoltadaParaOPersonagem(float x, float z, float nx, float nz)
        {
            Assert.AreEqual(new Vector2(nx, nz), EstadoDaPrateleira.NormalDaFace(Prateleira, new Vector2(x, z)));
        }

        [Test]
        public void ProdutoComGiro0_IgualAoSemGiro()
        {
            foreach (var personagem in new[] { new Vector2(-1.92f, 0.3f), new Vector2(-5f, 0.5f), new Vector2(-3.2f, -1.6f) })
            {
                Assert.AreEqual(
                    EstadoDaPrateleira.PosicaoDoProduto(Prateleira, personagem, 0.8f, 1.5f),
                    EstadoDaPrateleira.PosicaoDoProduto(Prateleira, 0f, personagem, 0.8f, 1.5f));
            }
        }

        [Test]
        public void ProdutoComGiro90_UsaAsFacesGiradas()
        {
            // Girada 90°, a peça de 1 × 2 m passa a ocupar 2 m em x e 1 m em z.
            var produto = EstadoDaPrateleira.PosicaoDoProduto(Prateleira, 90f, new Vector2(-3f, 1.2f), 0.8f, 0f);

            Assert.AreEqual(-3f, produto.x, Tolerancia);
            Assert.AreEqual(1.3f, produto.y, Tolerancia, "0,8 m para fora da face norte (z = 0,5)");
        }

        [TestCase(1.5f)]
        [TestCase(-1.5f)]
        public void ProdutoComGiroDosPaes_CaiNaFrenteDaFaceGirada(float lateral)
        {
            const float giro = 14.93f;
            var peca = new Retangulo(new Vector2(-5.84f, -11.88f), new Vector2(1.12f, 0.96f));
            var radianos = giro * Mathf.Deg2Rad;
            var frente = new Vector2(Mathf.Sin(radianos), Mathf.Cos(radianos));
            var lado = new Vector2(frente.y, -frente.x);

            var produto = EstadoDaPrateleira.PosicaoDoProduto(peca, giro, peca.Centro + frente * 0.8f, 0.8f, lateral);

            Assert.AreEqual(0.48f + 0.8f, Vector2.Dot(produto - peca.Centro, frente), Tolerancia, "0,8 m para fora da frente");
            Assert.AreEqual(1.5f, Mathf.Abs(Vector2.Dot(produto - peca.Centro, lado)), Tolerancia, "ao longo da frente");
        }

        private static List<Vector2> LugaresTentados(float lateral)
        {
            var tentados = new List<Vector2>();
            var achou = EstadoDaPrateleira.TentarEscolherLugar(Prateleira, 0f, new Vector2(-1.92f, 0f), 0.8f, lateral,
                lugar =>
                {
                    tentados.Add(lugar);
                    return false;
                }, out _);
            Assert.IsFalse(achou, "sem lugar livre, não escolhe nenhum");
            return tentados;
        }

        [Test]
        public void EscolherLugar_LadoSorteado_OutroLado_EDepoisMaisPerto()
        {
            // A face leste: o lado positivo fica ao norte.
            var esperados = new[] { 1.5f, -1.5f, 1.2f, -1.2f, 0.9f, -0.9f };

            var tentados = LugaresTentados(1.5f);
            Assert.AreEqual(esperados.Length, tentados.Count);
            for (var i = 0; i < esperados.Length; i++)
            {
                Assert.AreEqual(esperados[i], tentados[i].y, Tolerancia, $"tentativa {i + 1}");
                Assert.AreEqual(-1.7f, tentados[i].x, Tolerancia, "sempre a 0,8 m da face");
            }

            Assert.AreEqual(-1.5f, LugaresTentados(-1.5f)[0].y, Tolerancia, "o lado sorteado vem primeiro");
        }

        [Test]
        public void EscolherLugar_FicaComOPrimeiroLivre()
        {
            var personagem = new Vector2(-1.92f, 0f);

            Assert.IsTrue(EstadoDaPrateleira.TentarEscolherLugar(Prateleira, 0f, personagem, 0.8f, 1.5f, _ => true, out var lugar));
            Assert.AreEqual(1.5f, lugar.y, Tolerancia, "tudo livre: o lado sorteado, como sem a conferência");

            Assert.IsTrue(EstadoDaPrateleira.TentarEscolherLugar(Prateleira, 0f, personagem, 0.8f, 1.5f,
                candidato => candidato.y < 0f && candidato.y > -1.3f, out lugar));
            Assert.AreEqual(-1.2f, lugar.y, Tolerancia);
        }

        [Test]
        public void ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => EstadoDaPrateleira.PosicaoDoProduto(Prateleira, float.NaN, Vector2.zero, 1f, 0f));
            Assert.Throws<ArgumentException>(
                () => EstadoDaPrateleira.PosicaoDoProduto(Prateleira, 30f, new Vector2(float.NaN, 0f), 1f, 0f));
            Assert.Throws<ArgumentException>(() => EstadoDaPrateleira.PosicaoDoProduto(Prateleira, 30f, Vector2.zero, -1f, 0f));
            Assert.Throws<ArgumentNullException>(
                () => EstadoDaPrateleira.TentarEscolherLugar(Prateleira, 0f, Vector2.zero, 1f, 0f, null, out _));

            Assert.Throws<ArgumentException>(() => EstadoDaPrateleira.PosicaoDoProduto(Prateleira, Vector2.zero, -1f, 0f));
            Assert.Throws<ArgumentException>(() => EstadoDaPrateleira.PosicaoDoProduto(Prateleira, Vector2.zero, 1f, float.NaN));
        }
    }
}
