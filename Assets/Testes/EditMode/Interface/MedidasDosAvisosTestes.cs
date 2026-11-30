using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Interface;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Interface
{
    /// <summary>
    /// Testes das medidas do cartaz lateral (<see cref="MedidasDoAviso"/>), da tela de pausa
    /// (<see cref="MedidasDaPausa"/>) e dos cartazes das paredes (<see cref="MedidasDoCartazDeParede"/>).
    /// </summary>
    public class MedidasDosAvisosTestes
    {
        private const float Tolerancia = 0.001f;

        // Larguras de tela com 1080 de altura: 16:9, 16:10 e 4:3.
        private static readonly float[] Larguras = { 1920f, 1728f, 1440f };

        // --- Cartaz lateral ---

        [Test]
        public void Aviso_40PorCentoDeUmCartaz()
        {
            Assert.AreEqual(MedidasDosCartazes.Largura * 0.4f, MedidasDoAviso.Largura, Tolerancia);
            Assert.AreEqual(282f, MedidasDoAviso.Altura, Tolerancia);
        }

        [TestCase(1920f)]
        [TestCase(1728f)]
        [TestCase(1440f)]
        [TestCase(3440f)]
        public void Aviso_NoCantoLongeDoMeioDaTelaEDaHudDeBaixo(float largura)
        {
            // O contador e o cronômetro da HUD ficam no meio, no topo, até uns 170 para cada lado.
            Assert.Greater(largura * 0.5f - MedidasDoAviso.Margem - MedidasDoAviso.Largura, 500f);
            Assert.LessOrEqual(MedidasDoAviso.Topo + MedidasDoAviso.Altura,
                MedidasDosCartazes.AlturaDaTela - MedidasDosCartazes.AlturaDaHud);
        }

        [Test]
        public void Aviso_LetrasMinimas()
        {
            Assert.GreaterOrEqual(MedidasDoAviso.LetraMinimaDaDica, 18);
            Assert.GreaterOrEqual(MedidasDoAviso.LetraDoLembrete, 15);
        }

        [Test]
        public void Aviso_EntraDeslizandoDeForaDaTela()
        {
            var fora = MedidasDoAviso.Largura + MedidasDoAviso.Margem;
            Assert.AreEqual(fora, MedidasDoAviso.Deslocamento(0f), Tolerancia);
            Assert.AreEqual(fora, MedidasDoAviso.Deslocamento(-1f), Tolerancia);
            var meio = MedidasDoAviso.Deslocamento(MedidasDoAviso.DuracaoDaEntrada * 0.5f);
            Assert.Greater(meio, 0f);
            Assert.Less(meio, fora);
            Assert.AreEqual(0f, MedidasDoAviso.Deslocamento(MedidasDoAviso.DuracaoDaEntrada), Tolerancia);
            Assert.AreEqual(0f, MedidasDoAviso.Deslocamento(5f), Tolerancia);
        }

        // --- Tela de pausa ---

        [Test]
        public void Pausa_CabeEntreOsLadosOTituloEAHud()
        {
            foreach (var largura in Larguras)
            {
                var escala = MedidasDaPausa.Escala(largura);
                Assert.Greater(escala, 0.9f, $"{largura}");
                Assert.LessOrEqual(MedidasDaPausa.Largura * escala, largura - 2f * MedidasDaPausa.Margem * escala + Tolerancia);
                var metade = MedidasDaPausa.Altura * 0.5f * escala;
                Assert.LessOrEqual(MedidasDosCartazes.PosicaoY + metade,
                    540f - MedidasDosCartazes.AlturaDoTitulo - MedidasDosCartazes.Folga + Tolerancia);
                Assert.GreaterOrEqual(MedidasDosCartazes.PosicaoY - metade,
                    -540f + MedidasDosCartazes.AlturaDaHud + MedidasDosCartazes.Folga - Tolerancia);
            }
        }

        [Test]
        public void Pausa_OCartazCabeNaAlturaEAoLadoDaGrade()
        {
            Assert.LessOrEqual(MedidasDosCartazes.AlturaDosDetalhes, MedidasDaPausa.Altura);
            var fimDaGrade = MedidasDaPausa.Celula(MedidasDaPausa.Colunas - 1).x + MedidasDaPausa.LarguraDaCelula * 0.5f;
            var inicioDoCartaz = MedidasDaPausa.Largura * 0.5f - MedidasDosCartazes.Largura;
            Assert.AreEqual(MedidasDaPausa.EspacoDoCartaz, inicioDoCartaz - fimDaGrade, Tolerancia);
        }

        [Test]
        public void Pausa_CelulasAcimaDoLembreteESemSobrepor()
        {
            var celulas = Enumerable.Range(0, MedidasDaPausa.Capacidade).Select(MedidasDaPausa.Celula).ToList();
            var fimDaGrade = -MedidasDaPausa.Altura * 0.5f + MedidasDaPausa.AlturaDoLembrete + MedidasDaPausa.Espaco;
            for (var i = 0; i < celulas.Count; i++)
            {
                Assert.GreaterOrEqual(celulas[i].x - MedidasDaPausa.LarguraDaCelula * 0.5f, -MedidasDaPausa.Largura * 0.5f - Tolerancia);
                Assert.GreaterOrEqual(celulas[i].y - MedidasDaPausa.AlturaDaCelula * 0.5f, fimDaGrade - Tolerancia, $"célula {i}");
                for (var j = 0; j < i; j++)
                {
                    var distancia = celulas[i] - celulas[j];
                    Assert.IsTrue(Mathf.Abs(distancia.x) >= MedidasDaPausa.LarguraDaCelula
                        || Mathf.Abs(distancia.y) >= MedidasDaPausa.AlturaDaCelula, $"células {i} e {j}");
                }
            }

            Assert.Throws<ArgumentException>(() => MedidasDaPausa.Celula(-1));
            Assert.Throws<ArgumentException>(() => MedidasDaPausa.Celula(MedidasDaPausa.Capacidade));
        }

        // Com 19 itens, a última linha tem 4.
        [TestCase(0, 1, 0, 1)]
        [TestCase(0, -1, 0, -1)]
        [TestCase(0, 0, 1, -1)]
        [TestCase(0, 0, -1, 5)]
        [TestCase(4, 1, 0, -1)]
        [TestCase(5, -1, 0, -1)]
        [TestCase(17, 0, 1, 12)]
        [TestCase(18, 1, 0, -1)]
        [TestCase(18, 0, -1, -1)]
        [TestCase(14, 0, -1, 18)]
        [TestCase(19, 0, 1, -1)]
        public void Pausa_Vizinho_19Itens(int indice, int x, int y, int esperado) =>
            Assert.AreEqual(esperado, MedidasDaPausa.Vizinho(indice, new Vector2Int(x, y), 19));

        [Test]
        public void Pausa_DeQualquerItemDaParaChegarATodosOsOutros()
        {
            var direcoes = new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };
            for (var quantidade = 1; quantidade <= MedidasDaPausa.Capacidade; quantidade++)
            {
                for (var inicio = 0; inicio < quantidade; inicio++)
                {
                    var vistos = new HashSet<int> { inicio };
                    var fila = new Queue<int>(vistos);
                    while (fila.Count > 0)
                    {
                        var atual = fila.Dequeue();
                        foreach (var direcao in direcoes)
                        {
                            var vizinho = MedidasDaPausa.Vizinho(atual, direcao, quantidade);
                            Assert.Less(vizinho, quantidade);
                            if (vizinho >= 0 && vistos.Add(vizinho))
                            {
                                fila.Enqueue(vizinho);
                            }
                        }
                    }

                    Assert.AreEqual(quantidade, vistos.Count, $"{quantidade} itens, a partir do {inicio}");
                }
            }
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void Escalas_LarguraInvalida_Excecao(float largura)
        {
            Assert.Throws<ArgumentException>(() => MedidasDaPausa.Escala(largura));
        }

        // --- Paredes ---

        [Test]
        public void Parede_TamanhoNaProporcaoDoDesenho()
        {
            Assert.AreEqual(0.45f, MedidasDoCartazDeParede.Largura, Tolerancia);
            Assert.AreEqual(0.831f, MedidasDoCartazDeParede.Altura, Tolerancia);
            Assert.AreEqual(MedidasDoCartazDeParede.LarguraDoDesenho / MedidasDoCartazDeParede.AlturaDoDesenho,
                MedidasDoCartazDeParede.Largura / MedidasDoCartazDeParede.Altura, Tolerancia);
        }

        [Test]
        public void Parede_Camadas_NaFrenteDasColunas_ELongeDosItens()
        {
            var avancoDaColuna = (PlantaDoMercadinho.LarguraDaColuna - PlantaDoMercadinho.EspessuraDaParede) * 0.5f;
            Assert.AreEqual(0.08f, MedidasDoCartazDeParede.DistanciaDaCamada(0), Tolerancia);
            Assert.AreEqual(0.1f, MedidasDoCartazDeParede.DistanciaDaCamada(1), Tolerancia);
            Assert.Greater(MedidasDoCartazDeParede.DistanciaDaCamada(0), avancoDaColuna + 0.01f);
            Assert.Less(MedidasDoCartazDeParede.DistanciaDaCamada(1), PlantaDoMercadinho.FolgaDosItensNovos);
            Assert.Throws<ArgumentOutOfRangeException>(() => MedidasDoCartazDeParede.DistanciaDaCamada(-1));
        }

        [TestCase(0f, 1f, 0.1f)]
        [TestCase(90f - 1e-3f, 1f, 0.325f)]
        [TestCase(30f, 1f, 0.2125f)]
        [TestCase(-30f, 1f, 0.2125f)]
        [TestCase(30f, 0.5f, 0.15625f)]
        public void Parede_AlturaDaBase_SobeOQueOCantoDesce(float inclinacao, float escala, float esperada) =>
            Assert.AreEqual(esperada, MedidasDoCartazDeParede.AlturaDaBase(0.1f, inclinacao, escala), Tolerancia);

        [Test]
        public void Parede_DeslocamentoDoMeio_ParaOLadoDaInclinacao()
        {
            Assert.AreEqual(0f, MedidasDoCartazDeParede.DeslocamentoDoMeio(0f, 1f), Tolerancia);
            var direita = MedidasDoCartazDeParede.DeslocamentoDoMeio(30f, 1f);
            Assert.AreEqual(MedidasDoCartazDeParede.Altura * 0.25f, direita, Tolerancia);
            Assert.AreEqual(-direita, MedidasDoCartazDeParede.DeslocamentoDoMeio(-30f, 1f), Tolerancia);
            Assert.AreEqual(direita * 0.5f, MedidasDoCartazDeParede.DeslocamentoDoMeio(30f, 0.5f), Tolerancia);
        }

        [Test]
        public void Parede_EscalaEntre_SoDiminui()
        {
            Assert.AreEqual(1f, MedidasDoCartazDeParede.EscalaEntre(0f, 5f), Tolerancia);
            Assert.AreEqual(0.5f, MedidasDoCartazDeParede.EscalaEntre(1f, 1f + MedidasDoCartazDeParede.Altura * 0.5f), Tolerancia);

            // Torto, ele ocupa mais altura.
            var escala = MedidasDoCartazDeParede.EscalaEntre(0.4f, 1f, -20f);
            Assert.AreEqual(escala, MedidasDoCartazDeParede.EscalaEntre(0.4f, 1f, 20f), Tolerancia);
            Assert.Less(escala, MedidasDoCartazDeParede.EscalaEntre(0.4f, 1f));
            Assert.AreEqual(0.6f, MedidasDoCartazDeParede.AlturaOcupada(20f, escala), Tolerancia);
            var lugar = new LugarDoCartaz(Vector2.zero, Vector2.down, 0.4f, 20f, escala);
            Assert.AreEqual(1f, lugar.Cantos().Max(canto => canto.y), Tolerancia);

            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.EscalaEntre(0f, 1f, 90f));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.EscalaEntre(1f, 1f));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.EscalaEntre(1f, 0f));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.EscalaEntre(0f, float.NaN));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.EscalaEntre(0f, float.PositiveInfinity));
        }

        [TestCase(90f, 1f)]
        [TestCase(-90f, 1f)]
        [TestCase(float.NaN, 1f)]
        [TestCase(0f, 0f)]
        [TestCase(0f, -1f)]
        [TestCase(0f, float.NaN)]
        [TestCase(0f, float.PositiveInfinity)]
        public void Parede_InclinacaoOuEscalaInvalida_Excecao(float inclinacao, float escala)
        {
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.AlturaDaBase(0f, inclinacao, escala));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.DeslocamentoDoMeio(inclinacao, escala));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.AlturaOcupada(inclinacao, escala));
        }

        [Test]
        public void Parede_AlturaInvalida_Excecao()
        {
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.AlturaDaBase(float.NaN, 0f, 1f));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.AlturaDaBase(float.PositiveInfinity, 0f, 1f));
        }

        [Test]
        public void Parede_Espalhar_PontasEncostadasEEspacosIguais()
        {
            var metade = MedidasDoCartazDeParede.Largura * 0.5f;
            var centros = MedidasDoCartazDeParede.Espalhar(0f, 6f, 4);
            Assert.AreEqual(metade, centros[0], Tolerancia);
            Assert.AreEqual(6f - metade, centros[3], Tolerancia);
            Assert.AreEqual(centros[1] - centros[0], centros[2] - centros[1], Tolerancia);
            Assert.AreEqual(centros[2] - centros[1], centros[3] - centros[2], Tolerancia);
            Assert.AreEqual(3f, MedidasDoCartazDeParede.Espalhar(0f, 6f, 1)[0], Tolerancia);
        }

        [Test]
        public void Parede_Espalhar_ValoresInvalidos_Excecao()
        {
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(0f, 6f, 0));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(0f, 1.7f, 4));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(6f, 0f, 1));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(0f, float.NaN, 1));
        }
    }
}
