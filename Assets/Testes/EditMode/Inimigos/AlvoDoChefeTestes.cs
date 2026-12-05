using System;
using ColetorDeCristais.Inimigos;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>Testes de <see cref="AlvoDoChefe"/>: a carne mais perto até o alcance, senão o Carniça.</summary>
    public class AlvoDoChefeTestes
    {
        [Test]
        public void SemCarnes_OCarnica()
        {
            Assert.AreEqual(AlvoDoChefe.Carnica, AlvoDoChefe.Escolher(Vector2.zero, new Vector2[0], 6f));
        }

        [Test]
        public void CarneForaDoAlcance_OCarnica()
        {
            Assert.AreEqual(AlvoDoChefe.Carnica, AlvoDoChefe.Escolher(Vector2.zero, new[] { new Vector2(6.01f, 0f) }, 6f));
        }

        [Test]
        public void CarneNoLimite_Conta()
        {
            Assert.AreEqual(0, AlvoDoChefe.Escolher(Vector2.zero, new[] { new Vector2(0f, 6f) }, 6f));
        }

        [Test]
        public void VariasCarnes_AMaisPerto()
        {
            var carnes = new[] { new Vector2(5f, 0f), new Vector2(-2f, 2f), new Vector2(9f, 0f), new Vector2(0f, -3f) };

            Assert.AreEqual(1, AlvoDoChefe.Escolher(new Vector2(0f, 0f), carnes, 6f));
        }

        [Test]
        public void DistanciaIgual_APrimeira()
        {
            var carnes = new[] { new Vector2(3f, 0f), new Vector2(-3f, 0f) };

            Assert.AreEqual(0, AlvoDoChefe.Escolher(Vector2.zero, carnes, 6f));
        }

        [Test]
        public void ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentNullException>(() => AlvoDoChefe.Escolher(Vector2.zero, null, 6f));
            Assert.Throws<ArgumentException>(() => AlvoDoChefe.Escolher(Vector2.zero, new Vector2[0], -1f));
            Assert.Throws<ArgumentException>(() => AlvoDoChefe.Escolher(Vector2.zero, new Vector2[0], float.NaN));
        }
    }
}
