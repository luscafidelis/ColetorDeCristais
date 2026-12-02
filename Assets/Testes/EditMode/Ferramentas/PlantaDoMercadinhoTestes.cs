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
        public void Contorno_UmRetanguloComAFrenteChanfrada_AteOCantoNordeste()
        {
            var planta = new PlantaDoMercadinho();

            Assert.AreEqual(6, planta.Contorno.Count);
            CollectionAssert.Contains(planta.Contorno.ToList(), new Vector2(11f, 9f));
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(10.9f, 8.9f)), "canto nordeste");
            Assert.IsTrue(planta.DentroDasParedes(new Vector2(0f, 3.5f)), "entre o salão e o fundo");
        }

        [Test]
        public void Areas_PosicoesETamanhos()
        {
            var planta = new PlantaDoMercadinho();
            void Igual(Retangulo area, float xMin, float zMin, float xMax, float zMax, string nome)
            {
                Assert.AreEqual(0f, Vector2.Distance(new Vector2(xMin, zMin), area.Minimo), Tolerancia, nome);
                Assert.AreEqual(0f, Vector2.Distance(new Vector2(xMax, zMax), area.Maximo), Tolerancia, nome);
            }

            Igual(planta.Fundo, -11f, 5f, 4f, 9f, "fundo");
            Igual(planta.ParedeDaPorta, -11f, 2f, -8f, 2.6f, "parede da porta fechada");
            Igual(planta.AreaDosFuncionarios, -11f, 2.6f, -8f, 5f, "funcionários");
            Igual(planta.Banheiro, 4.6f, 5.6f, 7.5f, 9f, "banheiro");
            Igual(planta.Limpeza, 8.1f, 5.6f, 11f, 9f, "limpeza");
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(5.4f, 7.5f), planta.PortaDoBanheiro), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(8.1f, 10.2f), planta.PortaDaLimpeza), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(-1.6f, 0.8f), planta.EntradaDoFundo), Tolerancia);
            foreach (var balcao in planta.BalcoesDoAcougue)
            {
                Assert.IsTrue(planta.Fundo.Contem(balcao.Minimo) && planta.Fundo.Contem(balcao.Maximo));
            }
        }

        [Test]
        public void ForaDoFimAntecipado_NenhumaArea()
        {
            Assert.IsEmpty(new PlantaDoMercadinho().AreasForaDoFimAntecipado);
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void PecasEParedesDeDentro_DentroDoContorno_SemSobrepor(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var pecas = planta.Obstaculos.Concat(ParedesDeDentro(planta)).ToList();

            for (var i = 0; i < pecas.Count; i++)
            {
                // Só o hortifrúti entra na parede (o canto sudoeste dele); tem um teste próprio.
                if (!pecas[i].Equals(planta.Hortifruti))
                {
                    Assert.IsTrue(DentroDasParedes(planta, pecas[i]), $"peça {i} fora das paredes");
                }

                for (var j = i + 1; j < pecas.Count; j++)
                {
                    Assert.IsFalse(Sobrepoe(pecas[i], pecas[j]), $"{pecas[i].Centro} e {pecas[j].Centro} sobrepostas");
                }
            }
        }

        private static IEnumerable<Retangulo> ParedesDeDentro(PlantaDoMercadinho planta) =>
            planta.ParedesInternas.Append(planta.ParedeDaPorta);

        [Test]
        public void Encostados_NasParedesInternas_GeladeirasEFreezers()
        {
            var planta = new PlantaDoMercadinho();
            var paredes = planta.ParedesInternas;

            Assert.AreEqual(paredes[1].Minimo.y, planta.Geladeiras[3].Maximo.y, Tolerancia, "geladeiras, ao sul da parede");
            Assert.AreEqual(paredes[1].Maximo.y, planta.BalcoesDoAcougue[0].Minimo.y, Tolerancia, "freezers a leste da entrada");
            Assert.AreEqual(paredes[0].Maximo.y, planta.BalcoesDoAcougue[1].Minimo.y, Tolerancia, "freezers a oeste da entrada");
            Assert.AreEqual(paredes[4].Minimo.x, planta.BalcoesDoAcougue[2].Maximo.x, Tolerancia, "freezers da parede leste do fundo");
        }

        [Test]
        public void ParedesInternas_PosicoesEAlinhamentos()
        {
            var paredes = new PlantaDoMercadinho().ParedesInternas;
            void Igual(int indice, float xMin, float zMin, float xMax, float zMax)
            {
                Assert.AreEqual(0f, Vector2.Distance(new Vector2(xMin, zMin), paredes[indice].Minimo), Tolerancia, $"parede {indice}");
                Assert.AreEqual(0f, Vector2.Distance(new Vector2(xMax, zMax), paredes[indice].Maximo), Tolerancia, $"parede {indice}");
            }

            Assert.AreEqual(6, paredes.Count);
            Igual(0, -8f, 5f, -1.6f, 5.6f);
            Igual(1, 0.8f, 5f, 4f, 5.6f);
            Igual(2, 4f, 5f, 5.4f, 5.6f);
            Igual(3, 10.2f, 5f, 11f, 5.6f);
            Igual(4, 4f, 5.6f, 4.6f, 9f);
            Igual(5, 7.5f, 5f, 8.1f, 9f);
        }

        [Test]
        public void ParedesInternas_AoSulDoFundoEDasSalas_DeixamSoAsTresPassagens()
        {
            var planta = new PlantaDoMercadinho();
            var livres = TrechosLivres(planta.ParedesInternas.Where(parede => parede.Minimo.y < PlantaDoMercadinho.ZDoFundo + Tolerancia),
                PlantaDoMercadinho.XDaAreaDosFuncionarios, PlantaDoMercadinho.MetadeDaLargura);

            var esperados = new[] { planta.EntradaDoFundo, planta.PortaDoBanheiro, planta.PortaDaLimpeza };
            var larguras = new[] { 2.4f, 2.1f, 2.1f };
            Assert.AreEqual(esperados.Length, livres.Count);
            for (var i = 0; i < esperados.Length; i++)
            {
                Assert.AreEqual(0f, Vector2.Distance(esperados[i], livres[i]), Tolerancia, $"passagem {i}");
                Assert.AreEqual(larguras[i], livres[i].y - livres[i].x, Tolerancia, $"passagem {i}");
            }
        }

        [Test]
        public void AreaDosFuncionarios_AbertaALesteEAoNorte_FechadaAoSul()
        {
            var planta = new PlantaDoMercadinho();
            var area = planta.AreaDosFuncionarios;

            Assert.AreEqual(area.Minimo.y, planta.ParedeDaPorta.Maximo.y, Tolerancia, "a parede da porta fechada, ao sul");
            Assert.AreEqual(area.Maximo.x, planta.ParedeDaPorta.Maximo.x, Tolerancia);
            Assert.AreEqual(2.4f, area.Tamanho.y, Tolerancia, "abertura a leste");
            Assert.AreEqual(3f, area.Tamanho.x, Tolerancia, "abertura ao norte");
            var soLadoDeFora = planta.Obstaculos.Except(planta.MoveisDosFuncionarios).Concat(ParedesDeDentro(planta)).ToList();
            for (var t = 0.01f; t < 1f; t += 0.01f)
            {
                var aLeste = new Vector2(area.Maximo.x + 0.1f, Mathf.Lerp(area.Minimo.y, area.Maximo.y, t));
                var aoNorte = new Vector2(Mathf.Lerp(area.Minimo.x, area.Maximo.x, t), area.Maximo.y + 0.1f);
                Assert.IsFalse(soLadoDeFora.Any(peca => peca.Contem(aLeste)), $"a leste: {aLeste}");
                Assert.IsFalse(soLadoDeFora.Any(peca => peca.Contem(aoNorte)), $"ao norte: {aoNorte}");
            }
        }

        [Test]
        public void ColunasInternas_NasPontasLivres_DentroDoComprimentoDasParedes()
        {
            var planta = new PlantaDoMercadinho();
            var metade = PlantaDoMercadinho.LarguraDaColuna * 0.5f;
            var paredes = planta.ParedesInternas;
            void NaPonta(int indice, Retangulo parede, Vector2 ponta)
            {
                var coluna = planta.ColunasInternas[indice];
                Assert.IsTrue(parede.Contem(coluna), $"coluna {indice} na parede");
                Assert.AreEqual(metade, Vector2.Distance(coluna, ponta), Tolerancia, $"coluna {indice} na ponta, sem passar dela");
            }

            Vector2 Oeste(Retangulo parede) => new Vector2(parede.Minimo.x, parede.Centro.y);
            Vector2 Leste(Retangulo parede) => new Vector2(parede.Maximo.x, parede.Centro.y);
            Assert.AreEqual(8, planta.ColunasInternas.Count);
            NaPonta(0, planta.ParedeDaPorta, Leste(planta.ParedeDaPorta));
            NaPonta(1, paredes[0], Oeste(paredes[0]));
            NaPonta(2, paredes[0], Leste(paredes[0]));
            NaPonta(3, paredes[1], Oeste(paredes[1]));
            NaPonta(4, paredes[2], Leste(paredes[2]));
            NaPonta(5, paredes[3], Oeste(paredes[3]));
            NaPonta(6, paredes[5], new Vector2(paredes[5].Centro.x, paredes[5].Minimo.y));
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(4.3f, 5.3f), planta.ColunasInternas[7]), Tolerancia,
                "encontro com a parede leste do fundo");
        }

        // --- Móveis ---

        [Test]
        public void Moveis_EncostadosNaParede_EDeixamPassagem()
        {
            var planta = new PlantaDoMercadinho();
            var funcionarios = planta.AreaDosFuncionarios;
            Assert.AreEqual(3, planta.MoveisDosFuncionarios.Count);
            foreach (var movel in planta.MoveisDosFuncionarios)
            {
                Assert.IsTrue(funcionarios.Contem(movel.Minimo) && funcionarios.Contem(movel.Maximo), $"{movel.Centro}");
                Assert.AreEqual(funcionarios.Minimo.x, movel.Minimo.x, Tolerancia, "encostado na parede oeste");
                Assert.LessOrEqual(movel.Tamanho.x, PlantaDoMercadinho.ProfundidadeMaximaDoMovel + Tolerancia);
                Assert.GreaterOrEqual(funcionarios.Maximo.x - movel.Maximo.x, 2.1f - Tolerancia, "livre na frente");
            }

            foreach (var (sala, moveis) in new[] { (planta.Banheiro, planta.MoveisDoBanheiro), (planta.Limpeza, planta.MoveisDaLimpeza) })
            {
                Assert.AreEqual(4, moveis.Count);
                foreach (var movel in moveis)
                {
                    Assert.IsTrue(sala.Contem(movel.Minimo) && sala.Contem(movel.Maximo), $"{movel.Centro}");
                    Assert.AreEqual(sala.Maximo.y, movel.Maximo.y, Tolerancia, "encostado na parede norte");
                    Assert.LessOrEqual(movel.Tamanho.y, PlantaDoMercadinho.ProfundidadeMaximaDoMovel + Tolerancia);
                    Assert.GreaterOrEqual(movel.Minimo.y - sala.Minimo.y, 2.1f - Tolerancia, "livre até a parede da porta");
                }
            }
        }

        [Test]
        public void Enfileirar_MesmoEspacoEntreOsMoveisEAteAsPontas()
        {
            var norte = PlantaDoMercadinho.Enfileirar(new Vector2(1f, 9f), new Vector2(5f, 9f), Vector2.down,
                new Vector2(1f, 0.5f), new Vector2(2f, 0.8f));
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(1.333f, 8.5f), norte[0].Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(2.333f, 9f), norte[0].Maximo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(2.667f, 8.2f), norte[1].Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(4.667f, 9f), norte[1].Maximo), Tolerancia);

            var oeste = PlantaDoMercadinho.Enfileirar(new Vector2(-2f, 0f), new Vector2(-2f, 3f), Vector2.right, new Vector2(1f, 0.4f));
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(-2f, 1f), oeste[0].Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(-1.6f, 2f), oeste[0].Maximo), Tolerancia);
        }

        [Test]
        public void Enfileirar_SemMoveisOuSemEspaco_Excecao()
        {
            var fim = new Vector2(2f, 0f);

            Assert.Throws<ArgumentException>(() => PlantaDoMercadinho.Enfileirar(Vector2.zero, fim, Vector2.down));
            Assert.Throws<ArgumentException>(() => PlantaDoMercadinho.Enfileirar(Vector2.zero, fim, Vector2.down, new Vector2(2.1f, 1f)));
            Assert.Throws<ArgumentException>(() => PlantaDoMercadinho.Enfileirar(Vector2.zero, fim, Vector2.down, new Vector2(float.NaN, 1f)));
        }

        // --- Caminhos ---

        /// <summary>
        /// Os pontos, de 0,1 em 0,1 m, até onde um personagem redondo consegue andar a partir do início. As bancadas de
        /// pães entram pelo retângulo que as envolve.
        /// </summary>
        private static HashSet<Vector2Int> Alcance(PlantaDoMercadinho planta, float raio, params Retangulo[] fechados)
        {
            var solidos = planta.Obstaculos.Concat(ParedesDeDentro(planta))
                .Concat(planta.BancadasDePaes.Select(paes => paes.Envolvente)).Concat(fechados).ToList();
            bool Livre(Vector2Int celula)
            {
                var ponto = (Vector2)celula * 0.1f;
                return planta.DistanciaParaFora(ponto) <= -raio && solidos.All(solido => solido.DistanciaAte(ponto) >= raio);
            }

            var inicio = Vector2Int.RoundToInt(planta.Inicio * 10f);
            Assert.IsTrue(Livre(inicio), "o início fica livre");
            var visitados = new HashSet<Vector2Int> { inicio };
            var fila = new Queue<Vector2Int>(visitados);
            while (fila.Count > 0)
            {
                var atual = fila.Dequeue();
                foreach (var passo in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    if (!visitados.Contains(atual + passo) && Livre(atual + passo))
                    {
                        visitados.Add(atual + passo);
                        fila.Enqueue(atual + passo);
                    }
                }
            }

            return visitados;
        }

        private static bool Chega(HashSet<Vector2Int> alcance, Vector2 ponto) => alcance.Contains(Vector2Int.RoundToInt(ponto * 10f));

        [TestCase(1.8f, 0.5f)]
        [TestCase(2.1f, 0.5f)]
        [TestCase(2.3f, 0.5f)]
        [TestCase(2.1f, 0.8f)]
        public void Caminho_DoInicioATodasAsAreas(float largura, float raio)
        {
            var planta = new PlantaDoMercadinho(largura);
            var alcance = Alcance(planta, raio);

            Assert.IsTrue(Chega(alcance, planta.Cafe), "café, na área dos funcionários");
            Assert.IsTrue(Chega(alcance, new Vector2(-3f, 7.2f)), "fundo");
            Assert.IsTrue(Chega(alcance, new Vector2(planta.Banheiro.Centro.x, 6.7f)), "banheiro");
            Assert.IsTrue(Chega(alcance, new Vector2(planta.Limpeza.Centro.x, 6.7f)), "limpeza");
            Assert.IsTrue(Chega(alcance, new Vector2(5.5f, 3f)), "ao norte da ilha de geladeiras");
            Assert.IsTrue(Chega(alcance, new Vector2(0f, -11.5f)), "frente");
        }

        [Test]
        public void Caminho_AsDuasEntradasDoFundoFormamUmaVolta()
        {
            var planta = new PlantaDoMercadinho();
            var noFundo = new Vector2(-3f, 7.2f);
            var meio = Retangulo.PelosCantos(new Vector2(planta.EntradaDoFundo.x, 5f), new Vector2(planta.EntradaDoFundo.y, 5.6f));
            var funcionarios = Retangulo.PelosCantos(new Vector2(-11f, 5f), new Vector2(-8f, 5.6f));

            Assert.IsTrue(Chega(Alcance(planta, 0.5f, meio), noFundo), "pela área dos funcionários");
            Assert.IsTrue(Chega(Alcance(planta, 0.5f, funcionarios), noFundo), "pelo meio");
            Assert.IsFalse(Chega(Alcance(planta, 0.5f, meio, funcionarios), noFundo), "não há uma terceira entrada");
        }

        [Test]
        public void Caminho_DaParaDarAVoltaNaIlhaDeGeladeiras()
        {
            var planta = new PlantaDoMercadinho();
            var ilha = planta.Geladeiras[2];
            var aoNorte = new Vector2(ilha.Centro.x, 3f);
            var aOeste = Retangulo.PelosCantos(new Vector2(-2f, ilha.Minimo.y), new Vector2(ilha.Minimo.x, ilha.Maximo.y));
            var aLeste = Retangulo.PelosCantos(new Vector2(ilha.Maximo.x, ilha.Minimo.y), new Vector2(11f, ilha.Maximo.y));

            Assert.IsTrue(Chega(Alcance(planta, 0.5f, aOeste), aoNorte), "pelo leste");
            Assert.IsTrue(Chega(Alcance(planta, 0.5f, aLeste), aoNorte), "pelo oeste");
            Assert.IsFalse(Chega(Alcance(planta, 0.5f, aOeste, aLeste), aoNorte), "só pelos dois lados");
        }

        [Test]
        public void Fundo_PassagemEntreOsFreezersEAsGeladeiras()
        {
            var planta = new PlantaDoMercadinho();
            Assert.AreEqual(2.032f, planta.Geladeiras[1].Minimo.y - planta.BalcoesDoAcougue[1].Maximo.y, Tolerancia);
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void EntradaDoFundo_EmFrenteAoCorredorCentral_SemFreezers(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var entrada = planta.EntradaDoFundo;

            var atrasDasParedes = planta.BalcoesDoAcougue.Where(balcao => balcao.Tamanho.x > balcao.Tamanho.y)
                .Append(planta.BalcoesDoAcougue[2]);
            var livres = TrechosLivres(atrasDasParedes, PlantaDoMercadinho.XDaAreaDosFuncionarios, PlantaDoMercadinho.XDaParedeLesteDoFundo);
            Assert.AreEqual(1, livres.Count, "os freezers deixam só a entrada livre");
            Assert.AreEqual(0f, Vector2.Distance(entrada, livres[0]), Tolerancia);
            Assert.That(planta.Corredores[2].X, Is.InRange(entrada.x + 0.5f, entrada.y - 0.5f));
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void IlhaDeGeladeiras_4GeladeirasComPassagemEmVolta(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var ilha = planta.Geladeiras[2];
            var daParede = planta.Geladeiras[3];

            Assert.AreEqual(4, planta.Geladeiras.Count);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(2.1f, 1.412f), ilha.Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(8.9f, 2.18f), ilha.Maximo), Tolerancia);
            Assert.AreEqual(4, PlantaDoMercadinho.Dividir(ilha, PlantaDoMercadinho.TamanhoDaGeladeira).Count);
            Assert.AreEqual(4.1f, ilha.Minimo.x - planta.BalcoesDeOfertas[0].Maximo.x, Tolerancia, "até as Ofertas");
            Assert.AreEqual(2.1f, PlantaDoMercadinho.MetadeDaLargura - ilha.Maximo.x, Tolerancia, "até a parede leste");
            foreach (var gondola in planta.GondolasDaDireita)
            {
                Assert.AreEqual(2.052f, ilha.Minimo.y - gondola.Maximo.y, Tolerancia, "até as gôndolas");
            }

            Assert.AreEqual(0f, Vector2.Distance(new Vector2(0.8f, 4.232f), daParede.Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(new Vector2(4f, 5f), daParede.Maximo), Tolerancia);
            Assert.AreEqual(2, PlantaDoMercadinho.Dividir(daParede, PlantaDoMercadinho.TamanhoDaGeladeira).Count);
            Assert.AreEqual(2.052f, daParede.Minimo.y - ilha.Maximo.y, Tolerancia, "entre a ilha e as da parede");
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void GondolasDaDireita_BebidasPrateleiraCaixasECarrinhosAcompanham(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);

            Assert.AreEqual(3, planta.GondolasDaDireita.Count);
            for (var i = 0; i < planta.GondolasDaDireita.Count; i++)
            {
                var gondola = planta.GondolasDaDireita[i];
                var bebidas = planta.PontasDasGondolas[planta.GondolasDaEsquerda.Count + i];
                Assert.AreEqual(-0.64f, gondola.Maximo.y, Tolerancia);
                Assert.AreEqual(-5.76f, gondola.Minimo.y, Tolerancia);
                Assert.AreEqual(gondola.Minimo.y, bebidas.Maximo.y, Tolerancia, "bebidas encostadas na gôndola");
                Assert.AreEqual(2.15f, bebidas.Minimo.y - planta.Caixas[i].Maximo.y, Tolerancia, "até o caixa");
            }

            Assert.AreEqual(-0.64f, planta.PrateleiraDaParede.Maximo.y, Tolerancia);
            foreach (var corredor in planta.Corredores.Skip(3))
            {
                var frente = corredor.BaseDoCarrinhoEm(corredor.ZDoFim).Maximo.y;
                Assert.AreEqual(0.6f, planta.GondolasDaDireita[0].Maximo.y - frente, Tolerancia, corredor.Nome);
            }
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
            Assert.LessOrEqual(oeste.Maximo.y, PlantaDoMercadinho.ZDaParedeDaPorta, "ao sul da parede da porta fechada");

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
            Assert.IsTrue(planta.DentroDasParedes(planta.Inicio));
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Cafe_NaAreaDosFuncionarios_LongeDosMoveisEDasParedes(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);

            Assert.AreEqual(0f, Vector2.Distance(new Vector2(-9.05f, 3.8f), planta.Cafe), Tolerancia);
            Assert.IsTrue(planta.AreaDosFuncionarios.Contem(planta.Cafe));
            foreach (var solido in planta.Obstaculos.Concat(ParedesDeDentro(planta)))
            {
                Assert.GreaterOrEqual(solido.DistanciaAte(planta.Cafe), PlantaDoMercadinho.FolgaDosItensNovos, $"{solido.Centro}");
            }
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Carrinhos_PercorremOCorredorSemBaterEmPecasNemParedes(float largura)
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
                    foreach (var peca in planta.Obstaculos.Concat(ParedesDeDentro(planta)))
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
            Assert.AreEqual(-1f, planta.DistanciaParaFora(new Vector2(10f, 7f)), Tolerancia, "na limpeza, 1 m dentro da parede leste");
            Assert.AreEqual(-2f, planta.DistanciaParaFora(new Vector2(5f, 7f)), Tolerancia, "no banheiro, 2 m dentro da parede norte");
            Assert.AreEqual(1f, planta.DistanciaParaFora(new Vector2(12f, 7f)), Tolerancia, "além da parede leste");
            Assert.AreEqual(0f, planta.DistanciaParaFora(new Vector2(0f, -13f)), Tolerancia, "na entrada");
            Assert.Greater(planta.DistanciaParaFora(new Vector2(-10.5f, -12f)), 0f, "canto cortado");
        }

        [TestCase(0f, 3.5f, false, "entre o salão e o fundo")]
        [TestCase(-7.5f, 2.5f, false, "ao norte das Ofertas")]
        [TestCase(10.5f, 4.5f, false, "ao lado da porta da limpeza")]
        [TestCase(0f, -5f, false, "salão")]
        [TestCase(-9.5f, 1.5f, false, "ao sul da porta fechada")]
        [TestCase(-9.5f, 3.5f, true, "funcionários")]
        [TestCase(0f, 5.5f, true, "entrada do fundo")]
        [TestCase(0f, 8f, true, "fundo")]
        [TestCase(6f, 7f, true, "banheiro")]
        [TestCase(9.5f, 7f, true, "limpeza")]
        public void PisoBranco_NoFundoENasTresAreas(float x, float z, bool esperado, string onde)
        {
            Assert.AreEqual(esperado, PlantaDoMercadinho.PisoBranco(new Vector2(x, z)), onde);
        }

        [Test]
        public void PlacasDoPiso_SemBuracos_AteOMeioDaParede_CortadasSoNasParedesChanfradas()
        {
            var planta = new PlantaDoMercadinho();
            var placas = planta.PlacasDoPiso();
            var semiplanos = planta.SemiplanosDoPiso;
            var porCelula = placas.ToDictionary(placa => Vector2Int.FloorToInt(placa.Centro));

            Assert.AreEqual(PlantaDoMercadinho.EspessuraDaParede * 0.5f, PlantaDoMercadinho.PisoEmbaixoDaParede, Tolerancia);
            Assert.AreEqual(placas.Count, porCelula.Count, "uma placa por célula");

            // Toda a parte de dentro das paredes tem piso, inclusive junto das paredes chanfradas.
            for (var x = -10.99f; x < 11f; x += 0.04f)
            {
                for (var z = -12.99f; z < 9f; z += 0.04f)
                {
                    var ponto = new Vector2(x, z);
                    if (planta.DistanciaParaFora(ponto) < 0f)
                    {
                        Assert.IsTrue(porCelula.ContainsKey(Vector2Int.FloorToInt(ponto)), $"falta piso em {ponto}");
                    }
                }
            }

            // Ao norte dos chanfros, as placas cobrem o retângulo do salão, inteiras e sem passar das paredes.
            var aoNorte = placas.Where(placa => placa.Centro.y > PlantaDoMercadinho.ZDaFrenteNasLaterais).ToList();
            Assert.AreEqual(22 * 20, aoNorte.Count);
            Assert.IsTrue(aoNorte.All(placa => placa.Situacao == CorteDoPiso.Situacao.Inteira));
            Assert.IsTrue(aoNorte.All(placa => planta.DistanciaParaFora(placa.Centro) < 0f));

            var cortadas = placas.Where(placa => placa.Situacao == CorteDoPiso.Situacao.Cortada).ToList();
            Assert.That(cortadas, Is.Not.Empty);
            foreach (var placa in placas)
            {
                var cantos = new[]
                {
                    placa.Area.Minimo, placa.Area.Maximo,
                    new Vector2(placa.Area.Minimo.x, placa.Area.Maximo.y), new Vector2(placa.Area.Maximo.x, placa.Area.Minimo.y),
                };
                var alemDoPiso = cantos.Max(canto => semiplanos.Max(semiplano => semiplano.AlemDoPiso(canto)));
                if (placa.Situacao == CorteDoPiso.Situacao.Inteira)
                {
                    Assert.That(alemDoPiso, Is.LessThanOrEqualTo(Tolerancia), $"{placa.Centro} inteira até o meio da parede");
                }
                else
                {
                    Assert.That(placa.Centro.y, Is.LessThan(PlantaDoMercadinho.ZDaFrenteNasLaterais), $"{placa.Centro} na frente");
                    Assert.That(alemDoPiso, Is.GreaterThan(Tolerancia), $"{placa.Centro} passa do meio da parede");
                    Assert.IsFalse(placa.Branca, $"{placa.Centro} de madeira");
                }
            }

            // As placas cortadas são simétricas, como a frente do mercado.
            CollectionAssert.AreEquivalent(cortadas.Select(placa => Vector2Int.RoundToInt(placa.Centro * 2f)),
                cortadas.Select(placa => Vector2Int.RoundToInt(new Vector2(-placa.Centro.x, placa.Centro.y) * 2f)));
        }

        [TestCase(1.2f)]
        [TestCase(2.1f)]
        public void AreaDosItensNovos_AteAParedeNorte_ComAFolgaDasParedes(float largura)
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

            Assert.AreEqual(-10.5f, area.Minimo.y, Tolerancia, "sem a faixa estreita em frente à entrada");
            Assert.AreEqual(8.5f, area.Maximo.y, Tolerancia);
            foreach (var menor in new[] { planta.AreaDosFuncionarios, planta.Banheiro, planta.Limpeza })
            {
                Assert.IsTrue(area.Contem(menor.Centro), $"{menor.Centro}");
            }
        }

        [Test]
        public void AreasSemItensNovos_PecasMoveisParedesFundoEPortasDasSalas()
        {
            var planta = new PlantaDoMercadinho();
            var areas = planta.AreasSemItensNovos.ToList();
            var esperadas = planta.Obstaculos.Concat(planta.BancadasDePaes.Select(paes => paes.Envolvente))
                .Concat(ParedesDeDentro(planta))
                .Concat(new[] { planta.Fundo }).Concat(PassagensDasSalas(planta)).ToList();

            CollectionAssert.AreEquivalent(esperadas, areas);
            foreach (var porta in PassagensDasSalas(planta))
            {
                Assert.AreEqual(5.6f, porta.Maximo.y, Tolerancia, "só a espessura da parede");
                Assert.AreEqual(PlantaDoMercadinho.LarguraDaPortaDaSala, porta.Tamanho.x, Tolerancia);
            }
            foreach (var movel in planta.MoveisDosFuncionarios.Concat(planta.MoveisDoBanheiro).Concat(planta.MoveisDaLimpeza))
            {
                CollectionAssert.Contains(areas, movel);
            }

            var noPisoNovo = new Vector2(0f, 3.5f);
            Assert.IsTrue(planta.AreaDosItensNovos.Contem(noPisoNovo));
            Assert.IsTrue(areas.All(area => area.DistanciaAte(noPisoNovo) >= PlantaDoMercadinho.FolgaDosItensNovos));
        }

        private static IEnumerable<Retangulo> PassagensDasSalas(PlantaDoMercadinho planta)
        {
            // Na espessura da parede ao sul das salas, de z = 5 a 5,6.
            var sul = PlantaDoMercadinho.ZDoFundo;
            yield return Retangulo.PelosCantos(new Vector2(planta.PortaDoBanheiro.x, sul),
                new Vector2(planta.PortaDoBanheiro.y, planta.Banheiro.Minimo.y));
            yield return Retangulo.PelosCantos(new Vector2(planta.PortaDaLimpeza.x, sul),
                new Vector2(planta.PortaDaLimpeza.y, planta.Limpeza.Minimo.y));
        }

        /// <summary>Os pontos, de 0,1 em 0,1 m, onde um item novo pode aparecer.</summary>
        private static List<Vector2> PontosDosItensNovos(PlantaDoMercadinho planta)
        {
            var area = planta.AreaDosItensNovos;
            var proibidas = planta.AreasSemItensNovos;
            var minimo = Vector2Int.RoundToInt(area.Minimo * 10f);
            var maximo = Vector2Int.RoundToInt(area.Maximo * 10f);
            var pontos = new List<Vector2>();
            for (var x = minimo.x; x <= maximo.x; x++)
            {
                for (var z = minimo.y; z <= maximo.y; z++)
                {
                    var ponto = new Vector2(x, z) * 0.1f;
                    if (proibidas.All(zona => zona.DistanciaAte(ponto) >= PlantaDoMercadinho.FolgaDosItensNovos))
                    {
                        pontos.Add(ponto);
                    }
                }
            }

            return pontos;
        }

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void ItensNovos_SoNoSalaoENasTresAreas(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            var menores = new[] { planta.AreaDosFuncionarios, planta.Banheiro, planta.Limpeza };
            var pontos = PontosDosItensNovos(planta);

            foreach (var menor in menores)
            {
                Assert.Greater(pontos.Count(menor.Contem), 50, $"mais de 0,5 m² em {menor.Centro}");
            }

            Assert.IsTrue(pontos.Any(ponto => ponto.y < PlantaDoMercadinho.ZDaParedeDaPorta), "salão");
            foreach (var ponto in pontos)
            {
                var noSalao = ponto.y <= PlantaDoMercadinho.ZDoFundo - PlantaDoMercadinho.FolgaDosItensNovos + Tolerancia;
                Assert.IsTrue(noSalao || planta.Banheiro.Contem(ponto) || planta.Limpeza.Contem(ponto), $"{ponto}");
            }
        }

        [TestCase(8, 0f)]
        [TestCase(24, 0f)]
        [TestCase(46, PlantaDoMercadinho.FolgaDosItensNovos)]
        public void ItensNovos_NasTresAreas_DaParaColetarTodos(int tamanhoEm24Avos, float alcanceDaColeta)
        {
            // Até o tamanho 1, o personagem chega ao próprio ponto do item. Maior, ele encosta na área da coleta.
            var planta = new PlantaDoMercadinho();
            var raio = tamanhoEm24Avos / 48f;
            var alcance = Alcance(planta, raio);
            var distancia = alcanceDaColeta > 0f ? raio + alcanceDaColeta : 0f;
            var celulas = Mathf.CeilToInt(distancia * 10f);

            foreach (var ponto in PontosDosItensNovos(planta))
            {
                if (!planta.AreaDosFuncionarios.Contem(ponto) && !planta.Banheiro.Contem(ponto) && !planta.Limpeza.Contem(ponto))
                {
                    continue;
                }

                var centro = Vector2Int.RoundToInt(ponto * 10f);
                var alcancado = false;
                for (var x = -celulas; x <= celulas && !alcancado; x++)
                {
                    for (var z = -celulas; z <= celulas && !alcancado; z++)
                    {
                        var passo = new Vector2Int(x, z);
                        alcancado = passo.magnitude * 0.1f <= distancia && alcance.Contains(centro + passo);
                    }
                }

                Assert.IsTrue(alcancado, $"{ponto}");
            }
        }
    }
}
