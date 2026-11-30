using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes da <see cref="PlantaDoMercadinho"/>, a planta do Mercadinho.</summary>
    public class PlantaDoMercadinhoTestes
    {
        private const float Tolerancia = 0.001f;

        private static bool Sobrepoe(Retangulo a, Retangulo b) =>
            a.Minimo.x < b.Maximo.x - Tolerancia && b.Minimo.x < a.Maximo.x - Tolerancia &&
            a.Minimo.y < b.Maximo.y - Tolerancia && b.Minimo.y < a.Maximo.y - Tolerancia;

        private static bool DentroDasParedes(PlantaDoMercadinho planta, Retangulo retangulo) =>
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
            Assert.AreEqual(2.1f, new PlantaDoMercadinho().LarguraDoCorredor, Tolerancia);
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Gondolas_SeparadasPelaLarguraDoCorredor(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var esquerda = planta.GondolasDaEsquerda;
            var direita = planta.GondolasDaDireita;

            Assert.AreEqual(-8.2f + largura, esquerda[0].Minimo.x, Tolerancia, "a primeira gôndola não depende do hortifrúti");
            Assert.AreEqual(largura, esquerda[1].Minimo.x - esquerda[0].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, direita[1].Minimo.x - direita[0].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, direita[2].Minimo.x - direita[1].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, planta.PrateleiraDaParede.Minimo.x - direita[2].Maximo.x, Tolerancia);
            Assert.AreEqual(largura, planta.BalcoesDeOfertas[0].Minimo.y - planta.BalcoesDeOfertas[1].Maximo.y, Tolerancia);
        }

        [Test]
        public void Gondolas_ProfundidadeEComprimentoDasPecas()
        {
            var planta = new PlantaDoMercadinho();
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
            var planta = new PlantaDoMercadinho();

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
            Assert.Throws<ArgumentOutOfRangeException>(() => new PlantaDoMercadinho(largura));
        }

        [Test]
        public void Vao_3mDaPortaFechadaAteAParedeLeste()
        {
            var vao = new PlantaDoMercadinho().Vao;

            Assert.AreEqual(3f, vao.Tamanho.y, Tolerancia);
            Assert.AreEqual(-8f, vao.Minimo.x, Tolerancia);
            Assert.AreEqual(11f, vao.Maximo.x, Tolerancia);
            Assert.AreEqual(2f, vao.Minimo.y, Tolerancia);
        }

        [Test]
        public void AreaBonus_DepoisDoVaoAteAParedeNorte()
        {
            var planta = new PlantaDoMercadinho();

            Assert.AreEqual(planta.Vao.Maximo.y, planta.AreaBonus.Minimo.y, Tolerancia);
            Assert.AreEqual(PlantaDoMercadinho.ZDaParedeNorte, planta.AreaBonus.Maximo.y, Tolerancia);
            foreach (var balcao in planta.BalcoesDoAcougue)
            {
                Assert.IsTrue(planta.AreaBonus.Contem(balcao.Minimo) && planta.AreaBonus.Contem(balcao.Maximo));
            }
        }

        [Test]
        public void ForaDoFimAntecipado_TodoOPisoDoOutroLadoDoVao()
        {
            // Um item derrubado de um freezer pode cair atrás da porta fechada: do salão, só dá para pegá-lo
            // atravessando o vão.
            var planta = new PlantaDoMercadinho();
            for (var x = -10.95f; x < 11f; x += 0.1f)
            {
                for (var z = -12.95f; z < 9f; z += 0.1f)
                {
                    var ponto = new Vector2(x, z);
                    if (planta.TemPiso(ponto))
                    {
                        Assert.AreEqual(z > PlantaDoMercadinho.ZDoInicioDoVao,
                            planta.AreasForaDoFimAntecipado.Any(area => area.Contem(ponto)), $"{ponto}");
                    }
                }
            }
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Pecas_DentroDasParedesSemSobreporNadaNemOVao(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var pecas = planta.Obstaculos.ToList();

            for (var i = 0; i < pecas.Count; i++)
            {
                // Só o hortifrúti entra na parede (o canto sudoeste dele); tem um teste próprio.
                if (!pecas[i].Equals(planta.Hortifruti))
                {
                    Assert.IsTrue(DentroDasParedes(planta, pecas[i]), $"peça {i} fora das paredes");
                }

                Assert.IsFalse(Sobrepoe(pecas[i], planta.Vao), $"peça {i} sobre o vão");
                for (var j = i + 1; j < pecas.Count; j++)
                {
                    Assert.IsFalse(Sobrepoe(pecas[i], pecas[j]), $"peças {i} e {j} sobrepostas");
                }
            }
        }

        [Test]
        public void Encostados_NasParedesDoVao_OfertasGeladeirasEFreezers()
        {
            var planta = new PlantaDoMercadinho();
            var paredes = planta.ParedesDoVao;

            Assert.AreEqual(paredes[0].Minimo.y, planta.BalcoesDeOfertas[0].Maximo.y, Tolerancia, "Ofertas, ao sul do vão");
            Assert.AreEqual(paredes[1].Minimo.y, planta.Geladeiras[2].Maximo.y, Tolerancia, "geladeiras, ao sul do vão");
            Assert.AreEqual(paredes[3].Maximo.y, planta.BalcoesDoAcougue[0].Minimo.y, Tolerancia, "freezers a leste da entrada");
            Assert.AreEqual(paredes[2].Maximo.y, planta.BalcoesDoAcougue[1].Minimo.y, Tolerancia, "freezers a oeste da entrada");
        }

        [Test]
        public void ParedesDoVao_PosicoesEAlinhamentos()
        {
            var paredes = new PlantaDoMercadinho().ParedesDoVao;
            void Igual(int indice, float xMin, float xMax, float zMin)
            {
                Assert.AreEqual(0f, Vector2.Distance(new Vector2(xMin, zMin), paredes[indice].Minimo), Tolerancia, $"parede {indice}");
                Assert.AreEqual(0f, Vector2.Distance(new Vector2(xMax, zMin + PlantaDoMercadinho.EspessuraDaParede),
                    paredes[indice].Maximo), Tolerancia, $"parede {indice}");
            }

            // As do sul ficam alinhadas com a parede da porta fechada (z de 2 a 2,6), e as do norte, com a nordeste (5 a 5,6).
            Assert.AreEqual(4, paredes.Count);
            Igual(0, -8f, -2f, 2f);
            Igual(1, 0.8f, 11f, 2f);
            Igual(2, -8f, -1.6f, 5f);
            Igual(3, 0.8f, 4f, 5f);
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void ParedesDoVao_NaoSobrepoemPecas_EDeixamSoAAberturaEAEntrada(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            foreach (var parede in planta.ParedesDoVao)
            {
                foreach (var peca in planta.Obstaculos)
                {
                    Assert.IsFalse(Sobrepoe(parede, peca), $"{parede.Centro} e {peca.Centro}");
                }
            }

            var sul = TrechosLivres(planta.ParedesDoVao.Take(2), planta.Vao.Minimo.x, planta.Vao.Maximo.x);
            Assert.AreEqual(1, sul.Count, "uma só abertura");
            Assert.AreEqual(0f, Vector2.Distance(planta.AberturaDoSalao, sul[0]), Tolerancia);
            Assert.AreEqual(2.8f, sul[0].y - sul[0].x, Tolerancia);

            var norte = TrechosLivres(planta.ParedesDoVao.Skip(2), planta.Vao.Minimo.x, PlantaDoMercadinho.XDaParedeLesteDoFundo);
            Assert.AreEqual(1, norte.Count, "uma só entrada");
            Assert.AreEqual(0f, Vector2.Distance(planta.EntradaDoFundo, norte[0]), Tolerancia);
            Assert.AreEqual(2.4f, norte[0].y - norte[0].x, Tolerancia);
        }

        [Test]
        public void ColunasDoVao_DentroDoComprimentoDasParedes_NasPontasLivres()
        {
            var planta = new PlantaDoMercadinho();
            var metade = PlantaDoMercadinho.LarguraDaColuna * 0.5f;
            var pontas = new List<float>();
            foreach (var coluna in planta.ColunasDoVao)
            {
                var parede = planta.ParedesDoVao.Single(p => p.Contem(coluna));
                Assert.AreEqual(parede.Centro.y, coluna.y, Tolerancia);
                Assert.GreaterOrEqual(coluna.x - metade, parede.Minimo.x - Tolerancia);
                Assert.LessOrEqual(coluna.x + metade, parede.Maximo.x + Tolerancia);
                pontas.Add(coluna.x < parede.Centro.x ? coluna.x - metade : coluna.x + metade);
            }

            var esperadas = new[] { planta.AberturaDoSalao.x, planta.AberturaDoSalao.y, planta.Vao.Minimo.x, planta.EntradaDoFundo.x, planta.EntradaDoFundo.y };
            Assert.AreEqual(esperadas.Length, pontas.Count);
            for (var i = 0; i < esperadas.Length; i++)
            {
                Assert.AreEqual(esperadas[i], pontas[i], Tolerancia, $"coluna {i}");
            }
        }

        [Test]
        public void Fundo_PassagemEntreOsFreezersEAsGeladeiras()
        {
            var planta = new PlantaDoMercadinho();
            Assert.AreEqual(2.032f, planta.Geladeiras[1].Minimo.y - planta.BalcoesDoAcougue[1].Maximo.y, Tolerancia);
        }

        [Test]
        public void Fundo_MaisEstreitoQueOSalao()
        {
            var planta = new PlantaDoMercadinho();

            Assert.AreEqual(9f, PlantaDoMercadinho.ZDaParedeNorte, Tolerancia);
            Assert.AreEqual(-11f, planta.AreaBonus.Minimo.x, Tolerancia);
            Assert.AreEqual(PlantaDoMercadinho.XDaParedeLesteDoFundo, planta.AreaBonus.Maximo.x, Tolerancia);
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(3.9f, 8.9f)), "canto nordeste do fundo");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(8f, 7f)), "a leste do fundo");
            Assert.IsFalse(planta.TemPiso(new Vector2(8f, 5.1f)), "depois do vão, a leste do fundo");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Fundo_UmaEntradaPeloVao_EmFrenteAoCorredorCentral(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);

            // Trechos livres dos freezers atrás das paredes da borda norte, do começo do vão até a parede leste do fundo.
            var naBorda = planta.Obstaculos.Where(peca => Mathf.Abs(
                peca.Minimo.y - PlantaDoMercadinho.ZDoFimDoVao - PlantaDoMercadinho.EspessuraDaParede) < Tolerancia);
            var livres = TrechosLivres(naBorda, planta.Vao.Minimo.x, PlantaDoMercadinho.XDaParedeLesteDoFundo);

            Assert.AreEqual(1, livres.Count, "uma só entrada");
            Assert.AreEqual(planta.EntradaDoFundo.x, livres[0].x, Tolerancia);
            Assert.AreEqual(planta.EntradaDoFundo.y, livres[0].y, Tolerancia);
            var central = planta.Corredores[2].X;
            var folga = PlantaDoMercadinho.FolgaDoPouso;
            Assert.That(central - folga, Is.GreaterThanOrEqualTo(planta.EntradaDoFundo.x), "Bote do corredor central");
            Assert.That(central + folga, Is.LessThanOrEqualTo(planta.EntradaDoFundo.y), "Bote do corredor central");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Salao_UmaAberturaParaOPulo_EmFrenteAEntradaDoFundo(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);

            // Trechos livres da borda sul do vão, de ponta a ponta.
            var naBorda = planta.Obstaculos
                .Where(peca => Mathf.Abs(peca.Maximo.y - PlantaDoMercadinho.ZDoInicioDoVao) < Tolerancia);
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
            var planta = new PlantaDoMercadinho();
            var borda = planta.Geladeiras[2];

            Assert.AreEqual(PlantaDoMercadinho.MetadeDaLargura, borda.Maximo.x, Tolerancia, "até a parede leste");
            Assert.AreEqual(PlantaDoMercadinho.TamanhoDaGeladeira.y, borda.Tamanho.y, Tolerancia);
            Assert.AreEqual(6, Mathf.FloorToInt(borda.Tamanho.x / PlantaDoMercadinho.TamanhoDaGeladeira.x), "6 geladeiras");
            Assert.That(borda.Minimo.y - planta.GondolasDaDireita[0].Maximo.y,
                Is.GreaterThanOrEqualTo(PlantaDoMercadinho.LarguraMinimaDoCorredor), "passagem entre as gôndolas e as geladeiras");
            Assert.Less(planta.Cafe.y, borda.Minimo.y, "o café fica do lado do salão");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void PrateleiraDaParede_NaParedeLesteAoLadoDasGondolas(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var prateleira = planta.PrateleiraDaParede;
            var gondola = planta.GondolasDaDireita[2];

            Assert.AreEqual(PlantaDoMercadinho.MetadeDaLargura, prateleira.Maximo.x, Tolerancia, "encostada na parede leste");
            Assert.AreEqual(PlantaDoMercadinho.FundoDaPrateleiraDeParede, prateleira.Tamanho.x, Tolerancia);
            Assert.AreEqual(gondola.Minimo.y, prateleira.Minimo.y, Tolerancia);
            Assert.AreEqual(gondola.Maximo.y, prateleira.Maximo.y, Tolerancia);
        }

        [Test]
        public void Freezers_NumeroInteiroPorBalcao()
        {
            var planta = new PlantaDoMercadinho();
            var esperados = new[] { 3, 8, 4 };

            Assert.AreEqual(esperados.Length, planta.BalcoesDoAcougue.Count);
            for (var i = 0; i < esperados.Length; i++)
            {
                var balcao = planta.BalcoesDoAcougue[i];
                var comprimento = Mathf.Max(balcao.Tamanho.x, balcao.Tamanho.y);
                var profundidade = Mathf.Min(balcao.Tamanho.x, balcao.Tamanho.y);
                Assert.AreEqual(PlantaDoMercadinho.ProfundidadeDoFreezer, profundidade, Tolerancia, $"balcão {i}");
                // O primeiro vai até os freezers da parede leste, e os da parede leste, até a parede norte, atrás da ponta
                // das geladeiras: os dois têm 0,2 m a mais que os freezers deles.
                var freezers = Mathf.FloorToInt(comprimento / PlantaDoMercadinho.ComprimentoDoFreezer + 0.01f);
                Assert.AreEqual(esperados[i], freezers, $"balcão {i}");
            }
        }

        [Test]
        public void Geladeiras_NaParedeOesteDoSalaoENaNorteDoFundo()
        {
            var planta = new PlantaDoMercadinho();
            var oeste = planta.Geladeiras[0];
            var norte = planta.Geladeiras[1];
            var geladeira = PlantaDoMercadinho.TamanhoDaGeladeira;

            Assert.AreEqual(-PlantaDoMercadinho.MetadeDaLargura, oeste.Minimo.x, Tolerancia, "encostada na parede oeste");
            Assert.AreEqual(geladeira.y, oeste.Tamanho.x, Tolerancia);
            Assert.AreEqual(4f * geladeira.x, oeste.Tamanho.y, Tolerancia, "4 geladeiras");
            Assert.AreEqual(planta.Hortifruti.Maximo.y, oeste.Minimo.y, Tolerancia, "encostada no hortifrúti");
            Assert.LessOrEqual(oeste.Maximo.y, PlantaDoMercadinho.ZDoInicioDoVao, "ao sul da parede da porta fechada");

            Assert.AreEqual(PlantaDoMercadinho.ZDaParedeNorte, norte.Maximo.y, Tolerancia, "encostada na parede norte");
            Assert.AreEqual(geladeira.y, norte.Tamanho.y, Tolerancia);
            Assert.AreEqual(5f * geladeira.x, norte.Tamanho.x, Tolerancia, "5 geladeiras");
            Assert.AreEqual(planta.BalcoesDoAcougue[2].Minimo.x, norte.Maximo.x, Tolerancia, "até os freezers da parede leste");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void PontasDasGondolas_NaPontaSulComALarguraDaGondola(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var gondolas = planta.GondolasDaEsquerda.Concat(planta.GondolasDaDireita).ToList();

            Assert.AreEqual(gondolas.Count, planta.PontasDasGondolas.Count);
            for (var i = 0; i < gondolas.Count; i++)
            {
                var ponta = planta.PontasDasGondolas[i];
                Assert.AreEqual(gondolas[i].Minimo.x, ponta.Minimo.x, Tolerancia);
                Assert.AreEqual(gondolas[i].Maximo.x, ponta.Maximo.x, Tolerancia);
                Assert.AreEqual(gondolas[i].Minimo.y, ponta.Maximo.y, Tolerancia, "encostada na ponta sul");
                Assert.AreEqual(PlantaDoMercadinho.FundoDaPontaDeGondola, ponta.Tamanho.y, Tolerancia);
            }
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Caixas_ChicleteEDisplayEmFrente_DentroDaLarguraDoCaixa(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);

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

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Hortifruti_UmaFileiraDasGeladeirasAteAParedeDaFrente(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var hortifruti = planta.Hortifruti;

            Assert.AreEqual(PlantaDoMercadinho.TamanhoDaBancadaDeVerduras.x, hortifruti.Tamanho.x, Tolerancia, "uma fileira");
            Assert.AreEqual(-PlantaDoMercadinho.MetadeDaLargura, hortifruti.Minimo.x, Tolerancia, "encostada na parede oeste");
            Assert.AreEqual(planta.Geladeiras[0].Minimo.y, hortifruti.Maximo.y, Tolerancia, "encostada nas geladeiras");
            Assert.AreEqual(0f, planta.DistanciaParaFora(new Vector2(hortifruti.Maximo.x, hortifruti.Minimo.y)), Tolerancia,
                "o canto sudeste encosta na parede diagonal: não sobra espaço ao sul");

            // O canto sudoeste entra na parede, sem passar da espessura dela (0,6 m).
            Assert.That(planta.DistanciaParaFora(hortifruti.Minimo), Is.GreaterThan(0f).And.LessThan(0.6f), "canto sudoeste");
            Assert.IsTrue(planta.DentroDasParedes(hortifruti.Maximo), "canto nordeste");
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(hortifruti.Minimo.x, hortifruti.Maximo.y)), "canto noroeste");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void CorredorDoHortifruti_MaisLargo_ComOCarrinhoNoCentro(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var corredor = planta.Corredores[0];
            var gondola = planta.GondolasDaEsquerda[0];

            Assert.AreEqual(largura + 1.6f, corredor.Largura, Tolerancia);
            Assert.AreEqual(gondola.Minimo.x - planta.Hortifruti.Maximo.x, corredor.Largura, Tolerancia);
            Assert.AreEqual(corredor.X - planta.Hortifruti.Maximo.x, gondola.Minimo.x - corredor.X, Tolerancia, "no centro");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Paes_DeCostasParaAParedeDiagonal_EncostadosNelaEUmNoOutro(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var paes = planta.BancadasDePaes;

            Assert.AreEqual(2, paes.Count);
            foreach (var bancada in paes)
            {
                Assert.AreEqual(PlantaDoMercadinho.TamanhoDaBancadaDePaes, bancada.Tamanho);
                Assert.AreEqual(14.93f, bancada.Giro, 0.01f);
                Assert.Greater(bancada.Frente.y, 0f, "virada para o salão");

                // Atrás: os dois cantos ficam na parede, então não sobra passagem. Na frente: dentro do salão.
                Assert.AreEqual(0f, planta.DistanciaParaFora(bancada.Cantos[0]), Tolerancia, "canto de trás, à esquerda");
                Assert.AreEqual(0f, planta.DistanciaParaFora(bancada.Cantos[1]), Tolerancia, "canto de trás, à direita");
                Assert.Less(planta.DistanciaParaFora(bancada.Cantos[2]), 0f, "canto da frente, à direita");
                Assert.Less(planta.DistanciaParaFora(bancada.Cantos[3]), 0f, "canto da frente, à esquerda");

                Assert.Less(bancada.Envolvente.Maximo.x, planta.Corredores[2].X, "à esquerda da entrada");
            }

            Assert.Less(Vector2.Distance(paes[0].Cantos[1], paes[1].Cantos[0]), Tolerancia, "encostadas, atrás");
            Assert.Less(Vector2.Distance(paes[0].Cantos[2], paes[1].Cantos[3]), Tolerancia, "encostadas, na frente");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Paes_LongeDasPecasEDosCarrinhos(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);

            // O retângulo que envolve a bancada é maior que ela: se ele não toca em nada, ela também não toca.
            foreach (var bancada in planta.BancadasDePaes)
            {
                foreach (var peca in planta.Obstaculos)
                {
                    Assert.IsFalse(Sobrepoe(bancada.Envolvente, peca));
                }

                foreach (var corredor in planta.Corredores)
                {
                    for (var z = corredor.ZDoInicio; z <= corredor.ZDoFim + Tolerancia; z += 0.25f)
                    {
                        Assert.IsFalse(Sobrepoe(bancada.Envolvente, corredor.BaseDoCarrinhoEm(z)), $"{corredor.Nome} em z = {z}");
                    }
                }
            }
        }

        private static Vector2 DeLado(Vector2 tamanho) => new Vector2(tamanho.y, tamanho.x);

        /// <summary>As fileiras que derrubam itens, divididas em peças como no montador.</summary>
        private static Dictionary<string, List<(Retangulo Area, IReadOnlyList<Retangulo> Pecas)>> FileirasQueDerrubam(
            PlantaDoMercadinho planta)
        {
            var freezer = new Vector2(PlantaDoMercadinho.ComprimentoDoFreezer, PlantaDoMercadinho.ProfundidadeDoFreezer);
            var geladeira = PlantaDoMercadinho.TamanhoDaGeladeira;
            var ponta = new Vector2(PlantaDoMercadinho.ProfundidadeDaGondola, PlantaDoMercadinho.FundoDaPontaDeGondola);
            var daParede = new Vector2(PlantaDoMercadinho.FundoDaPrateleiraDeParede, PlantaDoMercadinho.ComprimentoDaPeca);
            (Retangulo, IReadOnlyList<Retangulo>) Fileira(Retangulo area, Vector2 tamanho) =>
                (area, PlantaDoMercadinho.Dividir(area, tamanho));
            bool Deitada(Retangulo area) => area.Tamanho.x >= area.Tamanho.y;

            return new Dictionary<string, List<(Retangulo, IReadOnlyList<Retangulo>)>>
            {
                ["verduras"] = new List<(Retangulo, IReadOnlyList<Retangulo>)>
                {
                    Fileira(planta.Hortifruti, PlantaDoMercadinho.TamanhoDaBancadaDeVerduras),
                },
                ["latas"] = planta.BalcoesDeOfertas
                    .Select(area => Fileira(area, PlantaDoMercadinho.TamanhoDaPilhaDeLatas)).ToList(),
                ["bebidas"] = planta.PontasDasGondolas.Select(area => Fileira(area, ponta))
                    .Append(Fileira(planta.PrateleiraDaParede, daParede)).ToList(),
                ["freezers"] = planta.BalcoesDoAcougue
                    .Select(area => Fileira(area, Deitada(area) ? freezer : DeLado(freezer))).ToList(),
                ["geladeiras"] = planta.Geladeiras
                    .Select(area => Fileira(area, Deitada(area) ? geladeira : DeLado(geladeira))).ToList(),
            };
        }

        [TestCase("verduras", 5)]
        [TestCase("latas", 12)]
        [TestCase("bebidas", 9)]
        [TestCase("freezers", 15)]
        [TestCase("geladeiras", 15)]
        public void FileirasQueDerrubam_QuantidadeDePecas(string tipo, int esperado)
        {
            var fileiras = FileirasQueDerrubam(new PlantaDoMercadinho());

            Assert.AreEqual(5, fileiras.Count);
            Assert.AreEqual(esperado, fileiras[tipo].Sum(fileira => fileira.Pecas.Count));
        }

        [Test]
        public void FileirasQueDerrubam_PecasCobremAAreaSemSobrepor()
        {
            foreach (var fileira in FileirasQueDerrubam(new PlantaDoMercadinho()).Values.SelectMany(fileiras => fileiras))
            {
                var soma = 0f;
                for (var i = 0; i < fileira.Pecas.Count; i++)
                {
                    var peca = fileira.Pecas[i];
                    soma += peca.Tamanho.x * peca.Tamanho.y;
                    Assert.That(peca.Minimo.x, Is.GreaterThanOrEqualTo(fileira.Area.Minimo.x - Tolerancia));
                    Assert.That(peca.Minimo.y, Is.GreaterThanOrEqualTo(fileira.Area.Minimo.y - Tolerancia));
                    Assert.That(peca.Maximo.x, Is.LessThanOrEqualTo(fileira.Area.Maximo.x + Tolerancia));
                    Assert.That(peca.Maximo.y, Is.LessThanOrEqualTo(fileira.Area.Maximo.y + Tolerancia));
                    for (var j = i + 1; j < fileira.Pecas.Count; j++)
                    {
                        Assert.IsFalse(Sobrepoe(peca, fileira.Pecas[j]));
                    }
                }

                Assert.AreEqual(fileira.Area.Tamanho.x * fileira.Area.Tamanho.y, soma, 0.01f, "sem vão entre as peças");
            }
        }

        [Test]
        public void Dividir_AreaMenorQueAPeca_UmaPecaDoTamanhoDaArea()
        {
            var area = new Retangulo(new Vector2(2f, 3f), new Vector2(0.5f, 0.4f));

            var pecas = PlantaDoMercadinho.Dividir(area, new Vector2(1f, 1f));

            Assert.AreEqual(1, pecas.Count);
            Assert.AreEqual(area.Centro, pecas[0].Centro);
            Assert.AreEqual(area.Tamanho, pecas[0].Tamanho);
        }

        [Test]
        public void Dividir_ValoresInvalidos_Excecao()
        {
            var area = new Retangulo(Vector2.zero, Vector2.one);

            Assert.Throws<ArgumentException>(() => PlantaDoMercadinho.Dividir(default, Vector2.one));
            Assert.Throws<ArgumentException>(() => PlantaDoMercadinho.Dividir(area, new Vector2(0f, 1f)));
            Assert.Throws<ArgumentException>(() => PlantaDoMercadinho.Dividir(area, new Vector2(1f, float.NaN)));
        }

        [Test]
        public void Inicio_NoCorredorEntreOsBalcoesDeOfertas()
        {
            var planta = new PlantaDoMercadinho();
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
            var planta = new PlantaDoMercadinho();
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
            var planta = new PlantaDoMercadinho(largura);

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
            var planta = new PlantaDoMercadinho();
            foreach (var corredor in planta.Corredores)
            {
                Assert.IsFalse(corredor.BaseDoCarrinhoEm(corredor.ZDoFim).DistanciaAte(planta.Cafe) < 0.5f, corredor.Nome);
            }
        }

        [Test]
        public void Paredes_CantosDaFrenteChanfrados()
        {
            var planta = new PlantaDoMercadinho();

            Assert.IsTrue(planta.DentroDasParedes(new Vector2(0f, -12.9f)), "entrada");
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(-10.9f, -10.9f)), "começo do chanfro");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(-10.5f, -12f)), "canto cortado a oeste");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(10.5f, -12f)), "canto cortado a leste");
            Assert.IsFalse(planta.DentroDasParedes(new Vector2(0f, 11.5f)), "além da parede norte");
        }

        [Test]
        public void DistanciaParaFora_PositivaForaENegativaDentro()
        {
            var planta = new PlantaDoMercadinho();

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
            var planta = new PlantaDoMercadinho();

            Assert.IsFalse(planta.TemPiso(new Vector2(0f, 3.5f)), "vão");
            Assert.IsTrue(planta.TemPiso(new Vector2(-9.5f, 3.5f)), "atrás da porta fechada");
            Assert.IsTrue(planta.TemPiso(new Vector2(0f, 8f)), "fundo");
        }

        [TestCase(1.2f)]
        [TestCase(2.1f)]
        public void AreaDosItensNovos_FicaNoSalao_ComAFolgaDasParedesEDoVao(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var area = planta.AreaDosItensNovos;
            var folga = PlantaDoMercadinho.FolgaDosItensNovos;
            var cantos = new[]
            {
                area.Minimo, area.Maximo, new Vector2(area.Minimo.x, area.Maximo.y), new Vector2(area.Maximo.x, area.Minimo.y),
            };

            foreach (var canto in cantos)
            {
                Assert.That(planta.DistanciaParaFora(canto), Is.LessThanOrEqualTo(-folga + Tolerancia), $"{canto} longe das paredes");
            }

            Assert.AreEqual(PlantaDoMercadinho.ZDoInicioDoVao - folga, area.Maximo.y, Tolerancia);
            Assert.IsFalse(Sobrepoe(area, planta.Vao));
            Assert.IsFalse(Sobrepoe(area, planta.AreaBonus));
            Assert.IsFalse(Sobrepoe(area, planta.AtrasDaPorta));
        }

        [Test]
        public void AreasSemItensNovos_TemTodasAsPecasEAAreaBonus()
        {
            var planta = new PlantaDoMercadinho();
            var areas = planta.AreasSemItensNovos;

            Assert.AreEqual(planta.Obstaculos.Count() + planta.BancadasDePaes.Count + 1, areas.Count);
            CollectionAssert.IsSubsetOf(planta.Obstaculos.ToList(), areas.ToList());
            CollectionAssert.IsSubsetOf(planta.BancadasDePaes.Select(paes => paes.Envolvente).ToList(), areas.ToList());
            CollectionAssert.Contains(areas.ToList(), planta.AreaBonus);
        }
    }
}
