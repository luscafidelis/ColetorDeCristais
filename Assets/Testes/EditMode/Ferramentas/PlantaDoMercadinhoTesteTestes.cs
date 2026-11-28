using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes da <see cref="PlantaDoMercadinhoTeste"/>, a planta do mapa de teste do Mercadinho.</summary>
    public class PlantaDoMercadinhoTesteTestes
    {
        private const float Tolerancia = 0.001f;

        private static bool Sobrepoe(Retangulo a, Retangulo b) =>
            a.Minimo.x < b.Maximo.x - Tolerancia && b.Minimo.x < a.Maximo.x - Tolerancia &&
            a.Minimo.y < b.Maximo.y - Tolerancia && b.Minimo.y < a.Maximo.y - Tolerancia;

        private static bool DentroDasParedes(PlantaDoMercadinhoTeste planta, Retangulo retangulo) =>
            planta.DentroDasParedes(retangulo.Minimo) && planta.DentroDasParedes(retangulo.Maximo) &&
            planta.DentroDasParedes(new Vector2(retangulo.Minimo.x, retangulo.Maximo.y)) &&
            planta.DentroDasParedes(new Vector2(retangulo.Maximo.x, retangulo.Minimo.y));

        /// <summary>Trechos de <paramref name="inicio"/> a <paramref name="fim"/> (em x) que as peças não cobrem.</summary>
        private static List<Vector2> TrechosLivres(IEnumerable<Retangulo> pecas, float inicio, float fim)
        {
            var livres = new List<Vector2>();
            var x = inicio;
            foreach (var peca in pecas.OrderBy(peca => peca.Minimo.x))
            {
                if (peca.Minimo.x > x + Tolerancia) livres.Add(new Vector2(x, peca.Minimo.x));
                x = Mathf.Max(x, peca.Maximo.x);
            }

            if (x < fim - Tolerancia) livres.Add(new Vector2(x, fim));
            return livres;
        }

        [Test]
        public void Padrao_CorredoresDe2v1()
        {
            Assert.AreEqual(2.1f, new PlantaDoMercadinhoTeste().LarguraDoCorredor, Tolerancia);
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Gondolas_SeparadasPelaLarguraDoCorredor(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);
            var esquerda = planta.GondolasDaEsquerda;
            var direita = planta.GondolasDaDireita;

            Assert.AreEqual(largura, esquerda[0].Minimo.x - planta.Hortifruti.Maximo.x, Tolerancia);
            Assert.AreEqual(largura, esquerda[1].Minimo.x - esquerda[0].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, direita[1].Minimo.x - direita[0].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, direita[2].Minimo.x - direita[1].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, planta.PrateleiraDaParede.Minimo.x - direita[2].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, planta.BalcoesDeOfertas[0].Minimo.y - planta.BalcoesDeOfertas[1].Maximo.y, Tolerancia);
        }

        [Test]
        public void Gondolas_ProfundidadeEComprimentoDasPecas()
        {
            var planta = new PlantaDoMercadinhoTeste();
            foreach (var gondola in planta.GondolasDaEsquerda.Concat(planta.GondolasDaDireita))
            {
                Assert.AreEqual(1.12f, gondola.Tamanho.x, Tolerancia);
                Assert.AreEqual(4 * 1.28f, gondola.Tamanho.y, Tolerancia);
            }

            Assert.AreEqual(2, planta.GondolasDaEsquerda.Count);
            Assert.AreEqual(3, planta.GondolasDaDireita.Count);
        }

        [Test]
        public void CorredorCentral_FicaComOQueSobra()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.AreEqual(2.46f, planta.LarguraDoCorredorCentral, 0.01f);
            Assert.AreEqual(planta.GondolasDaDireita[0].Minimo.x - planta.GondolasDaEsquerda[1].Maximo.x,
                planta.LarguraDoCorredorCentral, Tolerancia);
        }

        [TestCase(1f)]
        [TestCase(2.4f)]
        [TestCase(3f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void LarguraInvalida_Excecao(float largura)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PlantaDoMercadinhoTeste(largura));
        }

        [Test]
        public void Vao_3mDaPortaFechadaAteAParedeLeste()
        {
            var vao = new PlantaDoMercadinhoTeste().Vao;

            Assert.AreEqual(3f, vao.Tamanho.y, Tolerancia);
            Assert.AreEqual(-8f, vao.Minimo.x, Tolerancia);
            Assert.AreEqual(11f, vao.Maximo.x, Tolerancia);
            Assert.AreEqual(2f, vao.Minimo.y, Tolerancia);
        }

        [Test]
        public void AreaBonus_DepoisDoVaoAteAParedeNorte()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.AreEqual(planta.Vao.Maximo.y, planta.AreaBonus.Minimo.y, Tolerancia);
            Assert.AreEqual(PlantaDoMercadinhoTeste.ZDaParedeNorte, planta.AreaBonus.Maximo.y, Tolerancia);
            foreach (var balcao in planta.BalcoesDoAcougue)
            {
                Assert.IsTrue(planta.AreaBonus.Contem(balcao.Minimo) && planta.AreaBonus.Contem(balcao.Maximo));
            }
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Pecas_DentroDasParedesSemSobreporNadaNemOVao(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);
            var pecas = planta.Obstaculos.ToList();

            for (var i = 0; i < pecas.Count; i++)
            {
                Assert.IsTrue(DentroDasParedes(planta, pecas[i]), $"peça {i} fora das paredes");
                Assert.IsFalse(Sobrepoe(pecas[i], planta.Vao), $"peça {i} sobre o vão");
                for (var j = i + 1; j < pecas.Count; j++)
                {
                    Assert.IsFalse(Sobrepoe(pecas[i], pecas[j]), $"peças {i} e {j} sobrepostas");
                }
            }
        }

        [Test]
        public void Encostados_NoVao_OfertasEBalcaoDoFundo()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.AreEqual(planta.Vao.Minimo.y, planta.BalcoesDeOfertas[0].Maximo.y, Tolerancia, "Ofertas, ao sul do vão");
            Assert.AreEqual(planta.Vao.Maximo.y, planta.BalcoesDoAcougue[0].Minimo.y, Tolerancia, "freezers a leste da entrada");
            Assert.AreEqual(planta.Vao.Maximo.y, planta.BalcoesDoAcougue[1].Minimo.y, Tolerancia, "freezers a oeste da entrada");
        }

        [Test]
        public void Fundo_MaisEstreitoQueOSalao()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.AreEqual(9f, PlantaDoMercadinhoTeste.ZDaParedeNorte, Tolerancia);
            Assert.AreEqual(-11f, planta.AreaBonus.Minimo.x, Tolerancia);
            Assert.AreEqual(PlantaDoMercadinhoTeste.XDaParedeLesteDoFundo, planta.AreaBonus.Maximo.x, Tolerancia);
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(3.9f, 8.9f)), "canto nordeste do fundo");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(8f, 7f)), "a leste do fundo");
            Assert.IsFalse(planta.TemPiso(new Vector2(8f, 5.1f)), "depois do vão, a leste do fundo");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Fundo_UmaEntradaPeloVao_EmFrenteAoCorredorCentral(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);

            // Trechos livres da borda norte do vão, do começo do vão até a parede leste do fundo.
            var naBorda = planta.Obstaculos
                .Where(peca => Mathf.Abs(peca.Minimo.y - PlantaDoMercadinhoTeste.ZDoFimDoVao) < Tolerancia);
            var livres = TrechosLivres(naBorda, planta.Vao.Minimo.x, PlantaDoMercadinhoTeste.XDaParedeLesteDoFundo);

            Assert.AreEqual(1, livres.Count, "uma só entrada");
            Assert.AreEqual(planta.EntradaDoFundo.x, livres[0].x, Tolerancia);
            Assert.AreEqual(planta.EntradaDoFundo.y, livres[0].y, Tolerancia);
            var central = planta.Corredores[2].X;
            var folga = PlantaDoMercadinhoTeste.FolgaDoPouso;
            Assert.That(central - folga, Is.GreaterThanOrEqualTo(planta.EntradaDoFundo.x), "Bote do corredor central");
            Assert.That(central + folga, Is.LessThanOrEqualTo(planta.EntradaDoFundo.y), "Bote do corredor central");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Salao_UmaAberturaParaOPulo_EmFrenteAEntradaDoFundo(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);

            // Trechos livres da borda sul do vão, de ponta a ponta.
            var naBorda = planta.Obstaculos
                .Where(peca => Mathf.Abs(peca.Maximo.y - PlantaDoMercadinhoTeste.ZDoInicioDoVao) < Tolerancia);
            var livres = TrechosLivres(naBorda, planta.Vao.Minimo.x, planta.Vao.Maximo.x);

            Assert.AreEqual(1, livres.Count, "uma só abertura");
            Assert.AreEqual(planta.AberturaDoSalao.x, livres[0].x, Tolerancia);
            Assert.AreEqual(planta.AberturaDoSalao.y, livres[0].y, Tolerancia);
            Assert.That(planta.AberturaDoSalao.x, Is.LessThanOrEqualTo(planta.EntradaDoFundo.x + Tolerancia), "oeste da entrada");
            Assert.That(planta.AberturaDoSalao.y, Is.GreaterThanOrEqualTo(planta.EntradaDoFundo.y - Tolerancia), "leste da entrada");
        }

        [Test]
        public void GeladeirasDaBordaDoVao_DeixamPassagemAteAAbertura()
        {
            var planta = new PlantaDoMercadinhoTeste();
            var borda = planta.Geladeiras[2];

            Assert.AreEqual(PlantaDoMercadinhoTeste.MetadeDaLargura, borda.Maximo.x, Tolerancia, "até a parede leste");
            Assert.AreEqual(PlantaDoMercadinhoTeste.TamanhoDaGeladeira.y, borda.Tamanho.y, Tolerancia);
            Assert.AreEqual(6, Mathf.FloorToInt(borda.Tamanho.x / PlantaDoMercadinhoTeste.TamanhoDaGeladeira.x), "6 geladeiras");
            Assert.That(borda.Minimo.y - planta.GondolasDaDireita[0].Maximo.y,
                Is.GreaterThanOrEqualTo(PlantaDoMercadinhoTeste.LarguraMinimaDoCorredor), "passagem entre as gôndolas e as geladeiras");
            Assert.Less(planta.Cafe.y, borda.Minimo.y, "o café fica do lado do salão");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void PrateleiraDaParede_NaParedeLesteAoLadoDasGondolas(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);
            var prateleira = planta.PrateleiraDaParede;
            var gondola = planta.GondolasDaDireita[2];

            Assert.AreEqual(PlantaDoMercadinhoTeste.MetadeDaLargura, prateleira.Maximo.x, Tolerancia, "encostada na parede leste");
            Assert.AreEqual(PlantaDoMercadinhoTeste.FundoDaPrateleiraDeParede, prateleira.Tamanho.x, Tolerancia);
            Assert.AreEqual(gondola.Minimo.y, prateleira.Minimo.y, Tolerancia);
            Assert.AreEqual(gondola.Maximo.y, prateleira.Maximo.y, Tolerancia);
        }

        [Test]
        public void Freezers_NumeroInteiroPorBalcao()
        {
            var planta = new PlantaDoMercadinhoTeste();
            var esperados = new[] { 4, 8, 4 };

            Assert.AreEqual(esperados.Length, planta.BalcoesDoAcougue.Count);
            for (var i = 0; i < esperados.Length; i++)
            {
                var balcao = planta.BalcoesDoAcougue[i];
                var comprimento = Mathf.Max(balcao.Tamanho.x, balcao.Tamanho.y);
                var profundidade = Mathf.Min(balcao.Tamanho.x, balcao.Tamanho.y);
                Assert.AreEqual(PlantaDoMercadinhoTeste.ProfundidadeDoFreezer, profundidade, Tolerancia, $"balcão {i}");
                // O da parede leste vai até a parede norte, atrás da ponta das geladeiras: 0,2 m a mais que 4 freezers.
                var freezers = Mathf.FloorToInt(comprimento / PlantaDoMercadinhoTeste.ComprimentoDoFreezer + 0.01f);
                Assert.AreEqual(esperados[i], freezers, $"balcão {i}");
            }
        }

        [Test]
        public void Geladeiras_NaParedeOesteDoSalaoENaNorteDoFundo()
        {
            var planta = new PlantaDoMercadinhoTeste();
            var oeste = planta.Geladeiras[0];
            var norte = planta.Geladeiras[1];
            var geladeira = PlantaDoMercadinhoTeste.TamanhoDaGeladeira;

            Assert.AreEqual(-PlantaDoMercadinhoTeste.MetadeDaLargura, oeste.Minimo.x, Tolerancia, "encostada na parede oeste");
            Assert.AreEqual(geladeira.y, oeste.Tamanho.x, Tolerancia);
            Assert.AreEqual(4f * geladeira.x, oeste.Tamanho.y, Tolerancia, "4 geladeiras");
            Assert.Greater(oeste.Minimo.y, planta.Hortifruti.Maximo.y, "ao norte do hortifrúti");
            Assert.LessOrEqual(oeste.Maximo.y, PlantaDoMercadinhoTeste.ZDoInicioDoVao, "ao sul da parede da porta fechada");

            Assert.AreEqual(PlantaDoMercadinhoTeste.ZDaParedeNorte, norte.Maximo.y, Tolerancia, "encostada na parede norte");
            Assert.AreEqual(geladeira.y, norte.Tamanho.y, Tolerancia);
            Assert.AreEqual(5f * geladeira.x, norte.Tamanho.x, Tolerancia, "5 geladeiras");
            Assert.AreEqual(planta.BalcoesDoAcougue[2].Minimo.x, norte.Maximo.x, Tolerancia, "até os freezers da parede leste");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void PontasDasGondolas_NaPontaSulComALarguraDaGondola(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);
            var gondolas = planta.GondolasDaEsquerda.Concat(planta.GondolasDaDireita).ToList();

            Assert.AreEqual(gondolas.Count, planta.PontasDasGondolas.Count);
            for (var i = 0; i < gondolas.Count; i++)
            {
                var ponta = planta.PontasDasGondolas[i];
                Assert.AreEqual(gondolas[i].Minimo.x, ponta.Minimo.x, Tolerancia);
                Assert.AreEqual(gondolas[i].Maximo.x, ponta.Maximo.x, Tolerancia);
                Assert.AreEqual(gondolas[i].Minimo.y, ponta.Maximo.y, Tolerancia, "encostada na ponta sul");
                Assert.AreEqual(PlantaDoMercadinhoTeste.FundoDaPontaDeGondola, ponta.Tamanho.y, Tolerancia);
            }
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Caixas_ChicleteEDisplayEmFrente_DentroDaLarguraDoCaixa(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);

            Assert.AreEqual(planta.Caixas.Count, planta.Chicletes.Count);
            Assert.AreEqual(planta.Caixas.Count, planta.DisplaysDosCaixas.Count);
            for (var i = 0; i < planta.Caixas.Count; i++)
            {
                var caixa = planta.Caixas[i];
                foreach (var peca in new[] { planta.Chicletes[i], planta.DisplaysDosCaixas[i] })
                {
                    Assert.That(peca.Minimo.x, Is.GreaterThanOrEqualTo(caixa.Minimo.x - Tolerancia), $"caixa {i}");
                    Assert.That(peca.Maximo.x, Is.LessThanOrEqualTo(caixa.Maximo.x + Tolerancia), $"caixa {i}");
                    Assert.Less(peca.Maximo.y, caixa.Minimo.y, $"caixa {i}: ao sul do caixa");
                }
            }
        }

        [Test]
        public void Paes_NaFrente_AEsquerdaDaEntrada()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.AreEqual(2, planta.BancadasDePaes.Count);
            foreach (var paes in planta.BancadasDePaes)
            {
                Assert.Less(paes.Maximo.x, planta.Corredores[2].X, "pães à esquerda da entrada");
                Assert.Less(paes.Maximo.y, planta.GondolasDaEsquerda[0].Minimo.y, "pães na frente");
            }
        }

        [Test]
        public void Inicio_NoCorredorEntreOsBalcoesDeOfertas()
        {
            var planta = new PlantaDoMercadinhoTeste();
            var norte = planta.BalcoesDeOfertas[0];
            var sul = planta.BalcoesDeOfertas[1];

            Assert.Less(planta.Inicio.y, norte.Minimo.y);
            Assert.Greater(planta.Inicio.y, sul.Maximo.y);
            Assert.That(planta.Inicio.x, Is.InRange(norte.Minimo.x, norte.Maximo.x));
            Assert.IsTrue(planta.TemPiso(planta.Inicio));
        }

        [Test]
        public void Cafe_NoFimDoCorredorDoMeioDaDireita_AntesDoVao()
        {
            var planta = new PlantaDoMercadinhoTeste();
            var direita = planta.GondolasDaDireita;

            Assert.AreEqual((direita[1].Maximo.x + direita[2].Minimo.x) * 0.5f, planta.Cafe.x, Tolerancia);
            Assert.Greater(planta.Cafe.y, direita[1].Maximo.y);
            Assert.Less(planta.Cafe.y, planta.Vao.Minimo.y);
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Carrinhos_PercorremOCorredorSemBaterEmPecasNemCairNoVao(float largura)
        {
            var planta = new PlantaDoMercadinhoTeste(largura);

            Assert.AreEqual(6, planta.Corredores.Count);
            foreach (var corredor in planta.Corredores)
            {
                Assert.Greater(corredor.ZDoFim, corredor.ZDoInicio, corredor.Nome);
                for (var z = corredor.ZDoInicio; z <= corredor.ZDoFim + Tolerancia; z += 0.25f)
                {
                    var baseDoCarrinho = corredor.BaseDoCarrinhoEm(z);
                    Assert.IsTrue(DentroDasParedes(planta, baseDoCarrinho), $"{corredor.Nome} fora das paredes em z = {z}");
                    Assert.IsFalse(Sobrepoe(baseDoCarrinho, planta.Vao), $"{corredor.Nome} sobre o vão em z = {z}");
                    foreach (var peca in planta.Obstaculos)
                    {
                        Assert.IsFalse(Sobrepoe(baseDoCarrinho, peca), $"{corredor.Nome} bate numa peça em z = {z}");
                    }
                }
            }
        }

        [Test]
        public void Carrinhos_NaoPassamPeloCafe()
        {
            var planta = new PlantaDoMercadinhoTeste();
            foreach (var corredor in planta.Corredores)
            {
                Assert.IsFalse(corredor.BaseDoCarrinhoEm(corredor.ZDoFim).DistanciaAte(planta.Cafe) < 0.5f, corredor.Nome);
            }
        }

        [Test]
        public void Paredes_CantosDaFrenteChanfrados()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.IsTrue(planta.DentroDasParedes(new Vector2(0f, -12.9f)), "entrada");
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(-10.9f, -10.9f)), "começo do chanfro");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(-10.5f, -12f)), "canto cortado a oeste");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(10.5f, -12f)), "canto cortado a leste");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(0f, 11.5f)), "além da parede norte");
        }

        [Test]
        public void DistanciaParaFora_PositivaForaENegativaDentro()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.AreEqual(0.5f, planta.DistanciaParaFora(new Vector2(0f, 9.5f)), Tolerancia, "além da parede norte");
            Assert.AreEqual(-1f, planta.DistanciaParaFora(new Vector2(10f, 0f)), Tolerancia, "1 m dentro da parede leste");
            Assert.AreEqual(-1f, planta.DistanciaParaFora(new Vector2(3f, 7f)), Tolerancia, "1 m dentro da parede leste do fundo");
            Assert.AreEqual(1f, planta.DistanciaParaFora(new Vector2(5f, 7f)), Tolerancia, "1 m a leste do fundo");
            Assert.AreEqual(0f, planta.DistanciaParaFora(new Vector2(0f, -13f)), Tolerancia, "na entrada");
            Assert.Greater(planta.DistanciaParaFora(new Vector2(-10.5f, -12f)), 0f, "canto cortado");
        }

        [Test]
        public void TemPiso_ForaDoVao()
        {
            var planta = new PlantaDoMercadinhoTeste();

            Assert.IsFalse(planta.TemPiso(new Vector2(0f, 3.5f)), "vão");
            Assert.IsTrue(planta.TemPiso(new Vector2(-9.5f, 3.5f)), "atrás da porta fechada");
            Assert.IsTrue(planta.TemPiso(new Vector2(0f, 8f)), "fundo");
        }
    }
}
