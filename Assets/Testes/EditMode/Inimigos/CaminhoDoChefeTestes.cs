using System;
using System.Collections.Generic;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes do <see cref="CaminhoDoChefe"/>: qual canto do caminho o chefe procura.</summary>
    public class CaminhoDoChefeTestes
    {
        private static readonly List<Vector2> TresTrechos = new List<Vector2>
        {
            new Vector2(0f, 0f), new Vector2(0f, 3f), new Vector2(4f, 3f), new Vector2(4f, 6f),
        };

        [Test]
        public void SemCaminho_VaiDireto()
        {
            Assert.IsNull(CaminhoDoChefe.ProximoCanto(new List<Vector2>(), Vector2.zero, 0.05f));
            Assert.IsNull(CaminhoDoChefe.ProximoCanto(new List<Vector2> { Vector2.zero }, Vector2.zero, 0.05f));
        }

        [Test]
        public void CaminhoReto_VaiDireto()
        {
            var cantos = new List<Vector2> { Vector2.zero, new Vector2(5f, 0f) };

            Assert.IsNull(CaminhoDoChefe.ProximoCanto(cantos, Vector2.zero, 0.05f));
        }

        [Test]
        public void NoComeco_VaiAoPrimeiroCanto()
        {
            Assert.AreEqual(new Vector2(0f, 3f), CaminhoDoChefe.ProximoCanto(TresTrechos, Vector2.zero, 0.05f));
        }

        [Test]
        public void NoCanto_VaiAoSeguinte()
        {
            Assert.AreEqual(new Vector2(4f, 3f), CaminhoDoChefe.ProximoCanto(TresTrechos, new Vector2(0f, 2.97f), 0.05f));
        }

        [Test]
        public void NoPenultimoCanto_VaiDireto()
        {
            Assert.IsNull(CaminhoDoChefe.ProximoCanto(TresTrechos, new Vector2(4f, 3f), 0.05f));
        }

        [Test]
        public void Invalidos_Lancam()
        {
            Assert.Throws<ArgumentNullException>(() => CaminhoDoChefe.ProximoCanto(null, Vector2.zero, 0.05f));
            Assert.Throws<ArgumentException>(() => CaminhoDoChefe.ProximoCanto(TresTrechos, Vector2.zero, -1f));
            Assert.Throws<ArgumentException>(() => CaminhoDoChefe.ProximoCanto(TresTrechos, Vector2.zero, float.NaN));
        }
    }
}
