using System;
using ColetorDeCristais.Sangue;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Sangue
{
    /// <summary>
    /// Testes do <see cref="ManchasDeSangue"/>: o espaço mínimo por superfície, o limite com a saída da mais antiga, a
    /// pergunta se um ponto está numa mancha (com a borda irregular) e os valores inválidos.
    /// </summary>
    public class ManchasDeSangueTestes
    {
        private const float Tolerancia = 0.0001f;

        private readonly object _parede = new object();
        private readonly object _outra = new object();

        // Uma parede virada para o leste (+x), com o ponto em x = 2.
        private static readonly Vector3 Leste = Vector3.right;

        [Test]
        public void Adicionar_GuardaOsValores_EANormalDeComprimento1()
        {
            var manchas = new ManchasDeSangue(150, 0.15f);

            var mancha = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 1f), Leste * 3f, 0.3f, 7, 0f, out var removida);

            Assert.IsNull(removida);
            Assert.AreSame(_parede, mancha.Superficie);
            Assert.AreEqual(new Vector3(2f, 0.4f, 1f), mancha.Ponto);
            Assert.AreEqual(Leste, mancha.Normal);
            Assert.AreEqual(0.3f, mancha.Raio);
            Assert.AreEqual(CampoDeSangue.SortearFases(7), mancha.Fases, "o mesmo sorteio das poças");
            CollectionAssert.AreEqual(new[] { mancha }, manchas.Manchas);
        }

        [Test]
        public void Base_TangenteHorizontal_BitangenteParaCima()
        {
            var (tangente, bitangente) = ManchasDeSangue.Base(Leste);

            Assert.AreEqual(0f, tangente.y, Tolerancia);
            Assert.AreEqual(1f, tangente.magnitude, Tolerancia);
            Assert.AreEqual(0f, Vector3.Dot(tangente, Leste), Tolerancia);
            Assert.AreEqual(Vector3.up.x, bitangente.x, Tolerancia);
            Assert.AreEqual(1f, bitangente.y, Tolerancia);

            var (deChao, bitDeChao) = ManchasDeSangue.Base(Vector3.up);
            Assert.AreEqual(Vector3.right, deChao, "com a normal vertical, a tangente é o x do mundo");
            Assert.AreEqual(0f, Vector3.Dot(bitDeChao, Vector3.up), Tolerancia);
        }

        [Test]
        public void EspacoMinimo_NaMesmaSuperficie_NaoPoeOutra()
        {
            var manchas = new ManchasDeSangue(150, 0.15f);
            manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.2f, 1, 0.4f, out _);

            Assert.IsNull(manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0.39f), Leste, 0.2f, 2, 0.4f, out _));
            Assert.IsNotNull(manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0.41f), Leste, 0.2f, 3, 0.4f, out _));
            Assert.IsNotNull(manchas.Adicionar(_outra, new Vector3(2f, 0.4f, 0.1f), Leste, 0.2f, 4, 0.4f, out _),
                "outra superfície não conta");
            Assert.IsNotNull(manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.2f, 5, 0f, out _),
                "sem espaço mínimo, sempre põe");
            Assert.AreEqual(4, manchas.Manchas.Count);
        }

        [Test]
        public void Cheia_AMaisAntigaSai()
        {
            var manchas = new ManchasDeSangue(3, 0.15f);
            var primeira = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.2f, 1, 0f, out _);
            var segunda = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 1f), Leste, 0.2f, 2, 0f, out _);
            var terceira = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 2f), Leste, 0.2f, 3, 0f, out _);

            var quarta = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 3f), Leste, 0.2f, 4, 0f, out var removida);

            Assert.AreSame(primeira, removida);
            CollectionAssert.AreEqual(new[] { segunda, terceira, quarta }, manchas.Manchas);
            Assert.IsFalse(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 0f)));
        }

        [Test]
        public void PertoDemais_NaoTiraAMaisAntiga()
        {
            var manchas = new ManchasDeSangue(1, 0.15f);
            var primeira = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.2f, 1, 0.4f, out _);

            Assert.IsNull(manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0.1f), Leste, 0.2f, 2, 0.4f, out var removida));

            Assert.IsNull(removida);
            CollectionAssert.AreEqual(new[] { primeira }, manchas.Manchas);
        }

        [Test]
        public void TemManchaEm_NoCentroENoRaio_SoNaMesmaSuperficie()
        {
            var manchas = new ManchasDeSangue(150, 0f);
            manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.3f, 1, 0f, out _);

            Assert.IsTrue(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 0f)));
            Assert.IsTrue(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 0.29f)));
            Assert.IsTrue(manchas.TemManchaEm(_parede, new Vector3(2f, 0.69f, 0f)), "para cima, no plano da parede");
            Assert.IsFalse(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 0.31f)));
            Assert.IsFalse(manchas.TemManchaEm(_outra, new Vector3(2f, 0.4f, 0f)), "outra superfície");
            Assert.IsFalse(manchas.TemManchaEm(null, new Vector3(2f, 0.4f, 0f)));
        }

        [Test]
        public void TemManchaEm_ForaDoPlano_NaoConta()
        {
            var manchas = new ManchasDeSangue(150, 0f);
            manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.3f, 1, 0f, out _);

            Assert.IsTrue(manchas.TemManchaEm(_parede, new Vector3(2.09f, 0.4f, 0f)), "a batida fica no colisor");
            Assert.IsFalse(manchas.TemManchaEm(_parede, new Vector3(2.11f, 0.4f, 0f)));
        }

        [Test]
        public void TemManchaEm_UsaABordaIrregular()
        {
            var manchas = new ManchasDeSangue(150, 0.15f);
            var mancha = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.3f, 11, 0f, out _);

            // Em cada direção, a borda fica em raio × (1 + 0,15 × ruído), a mesma conta do shader.
            for (var i = 0; i < 16; i++)
            {
                var angulo = i * Mathf.PI / 8f;
                var borda = 0.3f * (1f + 0.15f * CampoDeSangue.Ruido(angulo, mancha.Fases));
                var direcao = Mathf.Cos(angulo) * mancha.Tangente + Mathf.Sin(angulo) * mancha.Bitangente;
                Assert.IsTrue(manchas.TemManchaEm(_parede, mancha.Ponto + direcao * (borda - 0.005f)), $"dentro em {i}");
                Assert.IsFalse(manchas.TemManchaEm(_parede, mancha.Ponto + direcao * (borda + 0.005f)), $"fora em {i}");
            }
        }

        [Test]
        public void Valores_Invalidos_LancamExcecao()
        {
            Assert.Throws<ArgumentException>(() => new ManchasDeSangue(0, 0.15f));
            Assert.Throws<ArgumentException>(() => new ManchasDeSangue(10, 0.5f));
            Assert.Throws<ArgumentException>(() => new ManchasDeSangue(10, -0.1f));
            Assert.Throws<ArgumentException>(() => new ManchasDeSangue(10, float.NaN));

            var manchas = new ManchasDeSangue(10, 0.15f);
            Assert.Throws<ArgumentNullException>(() => manchas.Adicionar(null, Vector3.zero, Leste, 0.2f, 1, 0f, out _));
            Assert.Throws<ArgumentException>(() =>
                manchas.Adicionar(_parede, new Vector3(float.NaN, 0f, 0f), Leste, 0.2f, 1, 0f, out _));
            Assert.Throws<ArgumentException>(() => manchas.Adicionar(_parede, Vector3.zero, Vector3.zero, 0.2f, 1, 0f, out _));
            Assert.Throws<ArgumentException>(() => manchas.Adicionar(_parede, Vector3.zero, Leste, 0f, 1, 0f, out _));
            Assert.Throws<ArgumentException>(() =>
                manchas.Adicionar(_parede, Vector3.zero, Leste, float.PositiveInfinity, 1, 0f, out _));
            Assert.Throws<ArgumentException>(() => manchas.Adicionar(_parede, Vector3.zero, Leste, 0.2f, 1, -0.1f, out _));
            Assert.IsEmpty(manchas.Manchas);
        }

        [Test]
        public void Ordem_ContaAsCriadas_EFiltraAsDeDepois()
        {
            var manchas = new ManchasDeSangue(2, 0.15f);
            var primeira = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, -1f), Leste, 0.2f, 1, 0.4f, out _);
            manchas.Adicionar(_parede, new Vector3(2f, 0.4f, -0.9f), Leste, 0.2f, 2, 0.4f, out _);
            var segunda = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 0f), Leste, 0.2f, 3, 0.4f, out _);
            var terceira = manchas.Adicionar(_parede, new Vector3(2f, 0.4f, 1f), Leste, 0.2f, 4, 0.4f, out _);

            Assert.AreEqual(0, primeira.Ordem);
            Assert.AreEqual(1, segunda.Ordem, "a recusada por estar perto não conta");
            Assert.AreEqual(2, terceira.Ordem, "a ordem segue depois que a mais antiga sai");
            Assert.AreEqual(3, manchas.Criadas);
            Assert.IsTrue(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 1f)));
            Assert.IsFalse(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 1f), 2), "criada depois do limite");
            Assert.IsTrue(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 0f), 2));
            Assert.IsFalse(manchas.TemManchaEm(_parede, new Vector3(2f, 0.4f, 0f), 0));
        }
    }
}
