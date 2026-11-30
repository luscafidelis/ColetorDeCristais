using System;
using System.Linq;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Interface;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes do lugar de um cartaz de parede (<see cref="LugarDoCartaz"/>).</summary>
    public class LugarDoCartazTestes
    {
        private const float Tolerancia = 0.001f;

        // A frente do cartaz sem rotação é -Z.
        private static Vector3 Frente(LugarDoCartaz lugar) => lugar.Rotacao * Vector3.back;

        private static Vector3 Meio(LugarDoCartaz lugar) =>
            lugar.Cantos().Aggregate(Vector3.zero, (soma, canto) => soma + canto) / 4f;

        [TestCase(0f, -1f)]
        [TestCase(-1f, 0f)]
        [TestCase(1f, 0f)]
        [TestCase(0f, 1f)]
        [TestCase(0f, -5f)]
        public void Reto_ViradoParaDentro_NaFrenteDaParede(float x, float z)
        {
            var frente = new Vector2(x, z);
            var lugar = new LugarDoCartaz(new Vector2(3f, 4f), frente, 0.1f);

            var paraDentro = frente.normalized;
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(paraDentro.x, 0f, paraDentro.y), Frente(lugar)), Tolerancia);
            var esperado = new Vector2(3f, 4f) + paraDentro * MedidasDoCartazDeParede.DistanciaDaParede;
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(esperado.x, 0.1f, esperado.y), lugar.Posicao), Tolerancia);
            Assert.AreEqual(1f, lugar.Escala, Tolerancia);
            Assert.AreEqual(0f, lugar.Inclinacao, Tolerancia);
        }

        [TestCase(20f, 1f)]
        [TestCase(-20f, 1f)]
        [TestCase(0f, 1f)]
        [TestCase(45f, 0.5f)]
        public void Torto_MeioNoLugarPedido_EPontoMaisBaixoNaAlturaMinima(float inclinacao, float escala)
        {
            foreach (var frente in new[] { Vector2.down, Vector2.left })
            {
                var naParede = new Vector2(2f, -3f);
                var lugar = new LugarDoCartaz(naParede, frente, 0.02f, inclinacao, escala);
                var meio = Meio(lugar);
                var esperado = naParede + frente * MedidasDoCartazDeParede.DistanciaDaParede;
                Assert.AreEqual(0f, Vector2.Distance(esperado, new Vector2(meio.x, meio.z)), Tolerancia, $"meio, {frente}");
                Assert.AreEqual(0.02f, lugar.Cantos().Min(canto => canto.y), Tolerancia, $"ponto mais baixo, {frente}");
            }
        }

        [Test]
        public void InclinacaoPositiva_TopoParaADireitaDeQuemOlha()
        {
            // Virado para o sul, quem olha vê o leste à direita. Virado para o oeste, vê o sul à direita.
            var sul = new LugarDoCartaz(Vector2.zero, Vector2.down, 0f, 20f);
            Assert.Greater((sul.Cantos()[2] - sul.Cantos()[1]).x, 0f);
            var oeste = new LugarDoCartaz(Vector2.zero, Vector2.left, 0f, 20f);
            Assert.Less((oeste.Cantos()[2] - oeste.Cantos()[1]).z, 0f);
        }

        [Test]
        public void Escala_MudaOTamanhoNosDoisEixos()
        {
            var cantos = new LugarDoCartaz(Vector2.zero, Vector2.down, 0f, 10f, 0.5f).Cantos();
            Assert.AreEqual(MedidasDoCartazDeParede.Largura * 0.5f, Vector3.Distance(cantos[0], cantos[1]), Tolerancia);
            Assert.AreEqual(MedidasDoCartazDeParede.Altura * 0.5f, Vector3.Distance(cantos[1], cantos[2]), Tolerancia);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void Camada_SoMudaADistanciaDaParede(int camada)
        {
            foreach (var frente in new[] { Vector2.down, Vector2.left })
            {
                var naParede = new Vector2(2f, -3f);
                var lugar = new LugarDoCartaz(naParede, frente, 0.1f, 12f, 0.9f, camada);
                var semCamada = new LugarDoCartaz(naParede, frente, 0.1f, 12f, 0.9f);
                Assert.AreEqual(camada, lugar.Camada);
                var avanco = new Vector3(frente.x, 0f, frente.y) * (MedidasDoCartazDeParede.DistanciaEntreCamadas * camada);
                Assert.AreEqual(0f, Vector3.Distance(semCamada.Posicao + avanco, lugar.Posicao), Tolerancia, $"{frente}");
                Assert.AreEqual(semCamada.Rotacao, lugar.Rotacao);
            }
        }

        [Test]
        public void ValoresInvalidos_Excecao()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new LugarDoCartaz(Vector2.zero, Vector2.down, 0f, 0f, 1f, -1));
            Assert.Throws<ArgumentException>(() => new LugarDoCartaz(Vector2.zero, Vector2.zero, 0f));
            Assert.Throws<ArgumentException>(() => new LugarDoCartaz(Vector2.zero, new Vector2(float.NaN, 1f), 0f));
            Assert.Throws<ArgumentException>(() => new LugarDoCartaz(Vector2.zero, Vector2.down, float.NaN));
            Assert.Throws<ArgumentException>(() => new LugarDoCartaz(Vector2.zero, Vector2.down, 0f, 90f));
            Assert.Throws<ArgumentException>(() => new LugarDoCartaz(Vector2.zero, Vector2.down, 0f, 0f, 0f));
        }
    }
}
