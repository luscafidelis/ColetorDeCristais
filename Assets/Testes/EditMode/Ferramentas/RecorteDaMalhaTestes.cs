using System;
using System.Collections.Generic;
using ColetorDeCristais.Ferramentas;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes de <see cref="RecorteDaMalha"/>: os triângulos dos ossos escolhidos, com os vértices renumerados.</summary>
    public class RecorteDaMalhaTestes
    {
        // 6 vértices: 0, 1 e 2 no osso 5; 3 no osso 7; 4 e 5 no osso 9.
        private static readonly int[] Ossos = { 5, 5, 5, 7, 9, 9 };

        [Test]
        public void Recortar_SoOsTriangulosComOsTresVerticesNosOssos()
        {
            var triangulos = new[] { 0, 1, 2, 2, 1, 3, 3, 4, 5 };
            var mapa = new Dictionary<int, int>();
            var usados = new List<int>();

            var recorte = RecorteDaMalha.Recortar(triangulos, Ossos, new HashSet<int> { 5 }, mapa, usados);

            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, recorte);
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, usados);
        }

        [Test]
        public void Recortar_RenumeraOsVerticesSemRepetir()
        {
            var triangulos = new[] { 3, 4, 5, 5, 4, 3, 0, 1, 2 };
            var mapa = new Dictionary<int, int>();
            var usados = new List<int>();

            var recorte = RecorteDaMalha.Recortar(triangulos, Ossos, new HashSet<int> { 7, 9 }, mapa, usados);

            CollectionAssert.AreEqual(new[] { 0, 1, 2, 2, 1, 0 }, recorte);
            CollectionAssert.AreEqual(new[] { 3, 4, 5 }, usados);
            Assert.AreEqual(2, mapa[5]);
        }

        [Test]
        public void Recortar_OutraSubmalha_ReaproveitaOsVerticesDoMapa()
        {
            var mapa = new Dictionary<int, int>();
            var usados = new List<int>();
            RecorteDaMalha.Recortar(new[] { 4, 5, 3 }, Ossos, new HashSet<int> { 7, 9 }, mapa, usados);

            var segunda = RecorteDaMalha.Recortar(new[] { 3, 5, 4 }, Ossos, new HashSet<int> { 7, 9 }, mapa, usados);

            CollectionAssert.AreEqual(new[] { 2, 1, 0 }, segunda);
            Assert.AreEqual(3, usados.Count);
        }

        [Test]
        public void Recortar_SemOssos_FicaVazio()
        {
            var recorte = RecorteDaMalha.Recortar(new[] { 0, 1, 2 }, Ossos, new HashSet<int>(), new Dictionary<int, int>(), new List<int>());

            Assert.IsEmpty(recorte);
        }

        [Test]
        public void Recortar_ValoresInvalidos_LancamExcecao()
        {
            var ossos = new HashSet<int> { 5 };
            Assert.Throws<ArgumentException>(() => RecorteDaMalha.Recortar(new[] { 0, 1 }, Ossos, ossos, new Dictionary<int, int>(), new List<int>()));
            Assert.Throws<ArgumentException>(() => RecorteDaMalha.Recortar(new[] { 0, 1, 6 }, Ossos, ossos, new Dictionary<int, int>(), new List<int>()));
            Assert.Throws<ArgumentNullException>(() => RecorteDaMalha.Recortar(null, Ossos, ossos, new Dictionary<int, int>(), new List<int>()));
            Assert.Throws<ArgumentNullException>(() => RecorteDaMalha.Recortar(new[] { 0, 1, 2 }, Ossos, ossos, null, new List<int>()));
        }
    }
}
