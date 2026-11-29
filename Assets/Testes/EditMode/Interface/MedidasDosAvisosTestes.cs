using System;
using System.Collections.Generic;
using System.Linq;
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

        private static float BordaEsquerdaDoAviso(float largura) =>
            largura * 0.5f - MedidasDoAviso.Margem - MedidasDosCartazes.Largura * MedidasDoAviso.Escala(largura);

        // --- Cartaz lateral ---

        [TestCase(1920f, 0.85f)]
        [TestCase(1728f, 0.7f)]
        [TestCase(1440f, 0.7f)]
        [TestCase(3440f, 0.85f)]
        public void Aviso_Escala(float largura, float esperada) =>
            Assert.AreEqual(esperada, MedidasDoAviso.Escala(largura), Tolerancia);

        [TestCase(1920f)]
        [TestCase(1728f)]
        public void Aviso_16x9E16x10_ForaDoMapa(float largura) =>
            Assert.GreaterOrEqual(BordaEsquerdaDoAviso(largura), MedidasDoAviso.MetadeDoMapa);

        [Test]
        public void Aviso_4x3_CobreParteDoMapa_MasNaoOMeioDaTela()
        {
            Assert.Less(BordaEsquerdaDoAviso(1440f), MedidasDoAviso.MetadeDoMapa);
            // O contador e o cronômetro da HUD ficam no meio, no topo.
            Assert.Greater(BordaEsquerdaDoAviso(1440f), 400f);
        }

        [Test]
        public void Aviso_AcimaDaHudDeBaixo()
        {
            foreach (var largura in Larguras)
            {
                var fim = MedidasDoAviso.Topo + MedidasDosCartazes.AlturaDoAviso * MedidasDoAviso.Escala(largura);
                Assert.LessOrEqual(fim, MedidasDosCartazes.AlturaDaTela - MedidasDosCartazes.AlturaDaHud, $"{largura}");
            }
        }

        [Test]
        public void Aviso_EntraDeslizandoDeForaDaTela()
        {
            var fora = MedidasDosCartazes.Largura * 0.85f + MedidasDoAviso.Margem;
            Assert.AreEqual(fora, MedidasDoAviso.Deslocamento(0f, 0.85f), Tolerancia);
            Assert.AreEqual(fora, MedidasDoAviso.Deslocamento(-1f, 0.85f), Tolerancia);
            var meio = MedidasDoAviso.Deslocamento(MedidasDoAviso.DuracaoDaEntrada * 0.5f, 0.85f);
            Assert.Greater(meio, 0f);
            Assert.Less(meio, fora);
            Assert.AreEqual(0f, MedidasDoAviso.Deslocamento(MedidasDoAviso.DuracaoDaEntrada, 0.85f), Tolerancia);
            Assert.AreEqual(0f, MedidasDoAviso.Deslocamento(5f, 0.85f), Tolerancia);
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
            Assert.Throws<ArgumentException>(() => MedidasDoAviso.Escala(largura));
            Assert.Throws<ArgumentException>(() => MedidasDaPausa.Escala(largura));
        }

        // --- Paredes ---

        [Test]
        public void Parede_OCartazPassaPelaFrenteDaQuinaEDoTopoDaParede()
        {
            // Na altura da quina, o avanço menos o que o cartaz já inclinou precisa ser a folga.
            var angulo = MedidasDoCartazDeParede.Inclinacao * Mathf.Deg2Rad;
            var acimaDaBase = MedidasDoCartazDeParede.AlturaDaParede - MedidasDoCartazDeParede.AlturaDaBase;
            Assert.AreEqual(MedidasDoCartazDeParede.Folga,
                MedidasDoCartazDeParede.Avanco - acimaDaBase * Mathf.Tan(angulo), Tolerancia);
            Assert.Greater(MedidasDoCartazDeParede.Altura * Mathf.Cos(angulo), acimaDaBase);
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
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(0f, 6f, 5));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(6f, 0f, 1));
            Assert.Throws<ArgumentException>(() => MedidasDoCartazDeParede.Espalhar(0f, float.NaN, 1));
        }
    }
}
