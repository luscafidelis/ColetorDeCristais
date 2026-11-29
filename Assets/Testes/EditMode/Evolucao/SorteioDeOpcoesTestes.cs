using System;
using System.Linq;
using ColetorDeCristais.Evolucao;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>Testes do <see cref="SorteioDeOpcoes"/>.</summary>
    public class SorteioDeOpcoesTestes
    {
        [TestCase(5, 3, 3)]
        [TestCase(3, 3, 3)]
        [TestCase(2, 3, 2)]
        [TestCase(1, 3, 1)]
        [TestCase(0, 3, 0)]
        [TestCase(5, 0, 0)]
        public void Quantidade_IndicesDiferentesEValidos(int disponiveis, int quantidade, int esperado)
        {
            var sorteio = new Random(7);
            for (var i = 0; i < 200; i++)
            {
                var indices = SorteioDeOpcoes.Sortear(disponiveis, quantidade, sorteio);
                Assert.AreEqual(esperado, indices.Length);
                Assert.AreEqual(esperado, indices.Distinct().Count());
                Assert.IsTrue(indices.All(indice => indice >= 0 && indice < disponiveis));
            }
        }

        [Test]
        public void TodasAsOpcoes_MesmaChance()
        {
            const int Sorteios = 20000;
            var vezes = new int[10];
            var sorteio = new Random(11);
            for (var i = 0; i < Sorteios; i++)
            {
                foreach (var indice in SorteioDeOpcoes.Sortear(vezes.Length, 3, sorteio))
                {
                    vezes[indice]++;
                }
            }

            // 3 de 10: cada opção aparece em 30% dos sorteios.
            foreach (var vez in vezes)
            {
                Assert.AreEqual(0.3, vez / (double)Sorteios, 0.02);
            }
        }

        [Test]
        public void ValoresInvalidos_Erro()
        {
            Assert.Throws<ArgumentNullException>(() => SorteioDeOpcoes.Sortear(3, 3, null));
            Assert.Throws<ArgumentException>(() => SorteioDeOpcoes.Sortear(-1, 3, new Random()));
            Assert.Throws<ArgumentException>(() => SorteioDeOpcoes.Sortear(3, -1, new Random()));
        }
    }
}
