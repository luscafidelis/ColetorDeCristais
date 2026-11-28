using System;
using ColetorDeCristais.Ferramentas;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Ferramentas
{
    /// <summary>Testes da <see cref="PecaGirada"/> (base de uma peça girada no chão).</summary>
    public class PecaGiradaTestes
    {
        private const float Tolerancia = 0.0001f;

        private static void IguaisComTolerancia(Vector2 esperado, Vector2 obtido, string mensagem) =>
            Assert.Less(Vector2.Distance(esperado, obtido), Tolerancia, $"{mensagem}: esperado {esperado}, obtido {obtido}");

        [Test]
        public void SemGiro_FrenteParaONorte()
        {
            var peca = new PecaGirada(new Vector2(1f, 2f), new Vector2(2f, 1f), 0f);

            IguaisComTolerancia(Vector2.up, peca.Frente, "frente");
            IguaisComTolerancia(new Vector2(0f, 1.5f), peca.Cantos[0], "atrás à esquerda");
            IguaisComTolerancia(new Vector2(2f, 1.5f), peca.Cantos[1], "atrás à direita");
            IguaisComTolerancia(new Vector2(2f, 2.5f), peca.Cantos[2], "na frente à direita");
            IguaisComTolerancia(new Vector2(0f, 2.5f), peca.Cantos[3], "na frente à esquerda");
        }

        [Test]
        public void Giro90_FrenteParaOLeste_ComoNaUnity()
        {
            var peca = new PecaGirada(Vector2.zero, new Vector2(2f, 1f), 90f);
            var naUnity = Quaternion.Euler(0f, 90f, 0f) * Vector3.forward;

            IguaisComTolerancia(Vector2.right, peca.Frente, "frente");
            IguaisComTolerancia(new Vector2(naUnity.x, naUnity.z), peca.Frente, "igual à rotação da Unity");
            IguaisComTolerancia(new Vector2(1f, 2f), peca.Envolvente.Tamanho, "envolvente");
        }

        [Test]
        public void Envolvente_MaiorQueAPecaGirada_EContemOsCantos()
        {
            var peca = new PecaGirada(new Vector2(-5f, -12f), new Vector2(1.12f, 0.96f), 14.93f);
            var envolvente = peca.Envolvente;

            IguaisComTolerancia(peca.Centro, envolvente.Centro, "mesmo centro");
            Assert.Greater(envolvente.Tamanho.x, peca.Tamanho.x);
            Assert.Greater(envolvente.Tamanho.y, peca.Tamanho.y);
            foreach (var canto in peca.Cantos)
            {
                Assert.Less(envolvente.DistanciaAte(canto), Tolerancia);
            }
        }

        [Test]
        public void ValoresInvalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => new PecaGirada(Vector2.zero, Vector2.zero, 0f));
            Assert.Throws<ArgumentException>(() => new PecaGirada(new Vector2(float.NaN, 0f), Vector2.one, 0f));
            Assert.Throws<ArgumentException>(() => new PecaGirada(Vector2.zero, Vector2.one, float.PositiveInfinity));
        }
    }
}
