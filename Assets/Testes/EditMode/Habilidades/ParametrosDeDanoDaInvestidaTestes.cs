using System;
using System.Linq;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ColetorDeCristais.Testes.Habilidades
{
    /// <summary>
    /// Testes dos <see cref="ParametrosDeDanoDaInvestida"/>: a conta do dano, quantos acertos derrubam um alvo, os
    /// valores do asset e os valores inválidos.
    /// </summary>
    public class ParametrosDeDanoDaInvestidaTestes
    {
        private const float Tolerancia = 0.0001f;

        private static DefinicaoInvestida Definicao =>
            MontagemDeTeste.Asset<DefinicaoInvestida>("Assets/Dados/Habilidades/Investida.asset");

        private static ParametrosDeDanoDaInvestida Jogo => Definicao.ParametrosDeDano;

        private static int AcertosParaMatar(float vidaMaxima, float dano)
        {
            var vida = new Vida(vidaMaxima);
            var acertos = 0;
            while (!vida.Acabou && acertos < 1000)
            {
                vida.ReceberDano(dano);
                acertos++;
            }

            return acertos;
        }

        [Test]
        public void Asset_DanoUmNoTamanhoInicialDoCarnica()
        {
            var corpo = MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset");

            Assert.AreEqual(1f, Jogo.DanoDeReferencia);
            Assert.AreEqual(corpo.TamanhoInicial, Jogo.TamanhoDeReferencia, Tolerancia);
            Assert.AreEqual(1f, Jogo.Calcular(corpo.TamanhoInicial, Jogo.VelocidadeDeReferencia, 0f), Tolerancia);
        }

        [TestCase("Assets/Scenes/Mercadinho.unity")]
        [TestCase("Assets/Scenes/Arena.unity")]
        public void Asset_AVelocidadeDeReferenciaEABaseDoJogadorNaCena(string caminho)
        {
            var cena = EditorSceneManager.OpenPreviewScene(caminho);
            try
            {
                var movimento = cena.GetRootGameObjects()
                    .SelectMany(raiz => raiz.GetComponentsInChildren<MovimentoDoJogador>(true)).Single();

                Assert.AreEqual(new SerializedObject(movimento).FindProperty("velocidadeBase").floatValue,
                    Jogo.VelocidadeDeReferencia);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        // 4,55 m/s é a velocidade base com a coxa ativa (+30%); 7 m/s é o dobro da base.
        [TestCase(1f / 16f, 3.5f, 0.4330f)]
        [TestCase(1f / 12f, 3.5f, 0.5f)]
        [TestCase(1f / 12f, 4.55f, 0.65f)]
        [TestCase(1f / 12f, 7f, 1f)]
        [TestCase(1f / 3f, 3.5f, 1f)]
        [TestCase(1f / 3f, 4.55f, 1.3f)]
        [TestCase(1f / 3f, 7f, 2f)]
        [TestCase(1f, 3.5f, 1.7321f)]
        [TestCase(1f, 4.55f, 2.2517f)]
        [TestCase(1f, 7f, 3.4641f)]
        [TestCase(2f, 3.5f, 2.4495f)]
        [TestCase(3f, 3.5f, 3f)]
        public void SemCarga_RaizDoTamanhoVezesVelocidade(float tamanho, float velocidade, float esperado) =>
            Assert.AreEqual(esperado, Jogo.Calcular(tamanho, velocidade, 0f), Tolerancia);

        [TestCase(1f, 1f, 1.5f)]
        [TestCase(1f, 2f, 1.66667f)]
        [TestCase(1f, 3f, 1.75f)]
        [TestCase(0.5f, 1f, 1.25f)]
        [TestCase(1f, 0f, 1f)]
        [TestCase(0f, 3f, 1f)]
        public void Carga_MultiplicaODanoPeloMesmoBonusDaDistancia(float carga, float refrigerantes, float esperado)
        {
            var bonus = GatilhoDaInvestida.Bonus(carga, refrigerantes);

            Assert.AreEqual(esperado, Jogo.Calcular(1f / 3f, 3.5f, bonus), Tolerancia);
            Assert.AreEqual(2f * esperado, Jogo.Calcular(1f / 3f, 7f, bonus), Tolerancia, "multiplica a conta toda");
        }

        // Sem carga: quantos acertos derrubam um alvo com vida 1 e com vida 3.
        [TestCase(1f / 16f, 3.5f, 3, 7)]
        [TestCase(1f / 12f, 3.5f, 2, 6)]
        [TestCase(1f / 12f, 7f, 1, 3)]
        [TestCase(1f / 6f, 3.5f, 2, 5)]
        [TestCase(1f / 3f, 3.5f, 1, 3)]
        [TestCase(1f / 3f, 7f, 1, 2)]
        [TestCase(0.5f, 3.5f, 1, 3)]
        [TestCase(0.5f, 4.55f, 1, 2)]
        [TestCase(1f, 3.5f, 1, 2)]
        [TestCase(1f, 7f, 1, 1)]
        [TestCase(2f, 3.5f, 1, 2)]
        [TestCase(2f, 4.55f, 1, 1)]
        [TestCase(2.99f, 3.5f, 1, 2)]
        [TestCase(3f, 3.5f, 1, 1)]
        public void SemCarga_AcertosParaDerrubar(float tamanho, float velocidade, int comVidaUm, int comVidaTres)
        {
            var dano = Jogo.Calcular(tamanho, velocidade, 0f);

            Assert.AreEqual(comVidaUm, AcertosParaMatar(1f, dano), "vida 1");
            Assert.AreEqual(comVidaTres, AcertosParaMatar(3f, dano), "vida 3");
        }

        [Test]
        public void CargaCheiaComUmRefrigerante_VidaTresCaiComDoisAcertos()
        {
            var dano = Jogo.Calcular(1f / 3f, 3.5f, GatilhoDaInvestida.Bonus(1f, 1f));

            Assert.AreEqual(2, AcertosParaMatar(3f, dano));
        }

        [Test]
        public void PerderERecuperarTamanho_VoltaAoNumeroDeAcertosDeReferencia()
        {
            // As contas em float podem deixar o tamanho um pouco abaixo de 1/3.
            var tamanho = 1f / 3f - 1f / 6f + 1f / 12f + 1f / 12f;

            Assert.AreEqual(1, AcertosParaMatar(1f, Jogo.Calcular(tamanho, 3.5f, 0f)));
            Assert.AreEqual(1, AcertosParaMatar(1f, Jogo.Calcular(1f / 3f - 1e-6f, 3.5f, 0f)));
            Assert.AreEqual(3, AcertosParaMatar(3f, Jogo.Calcular(1f / 3f - 1e-6f, 3.5f, 0f)));
        }

        [Test]
        public void SemLimite_ContinuaCrescendo()
        {
            Assert.AreEqual(10f, Jogo.Calcular(100f / 3f, 3.5f, 0f), Tolerancia);
            Assert.AreEqual(100f, Jogo.Calcular(1f / 3f, 350f, 0f), Tolerancia);
        }

        [Test]
        public void ValoresEnormes_ODanoContinuaFinito() =>
            Assert.AreEqual(float.MaxValue, Jogo.Calcular(float.MaxValue, float.MaxValue, float.MaxValue));

        [TestCase(0f, 3.5f)]
        [TestCase(-1f, 3.5f)]
        [TestCase(1f, 0f)]
        [TestCase(1f, -3.5f)]
        [TestCase(-1f, -3.5f)]
        public void TamanhoOuVelocidadeZeroOuNegativos_DanoZero(float tamanho, float velocidade) =>
            Assert.AreEqual(0f, Jogo.Calcular(tamanho, velocidade, 0.5f));

        [Test]
        public void BonusNegativo_ContaComoZero() => Assert.AreEqual(1f, Jogo.Calcular(1f / 3f, 3.5f, -0.5f), Tolerancia);

        [Test]
        public void OutrosValoresDeReferencia_MudamAConta()
        {
            var parametros = new ParametrosDeDanoDaInvestida(2f, 1f, 5f);

            Assert.AreEqual(2f, parametros.Calcular(1f, 5f, 0f), Tolerancia);
            Assert.AreEqual(8f, parametros.Calcular(4f, 10f, 0f), Tolerancia);
        }

        [Test]
        public void Calcular_ValorNaoFinito_GeraErro(
            [Values(float.NaN, float.PositiveInfinity, float.NegativeInfinity)] float invalido, [Values(0, 1, 2)] int posicao)
        {
            var valores = new[] { 1f, 3.5f, 0f };
            valores[posicao] = invalido;

            Assert.Throws<ArgumentException>(() => Jogo.Calcular(valores[0], valores[1], valores[2]));
        }

        [Test]
        public void Construtor_ValorInvalido_GeraErro(
            [Values(0f, -1f, float.NaN, float.PositiveInfinity)] float invalido, [Values(0, 1, 2)] int posicao)
        {
            var valores = new[] { 1f, 1f / 3f, 3.5f };
            valores[posicao] = invalido;

            Assert.Throws<ArgumentException>(() => new ParametrosDeDanoDaInvestida(valores[0], valores[1], valores[2]));
        }

        [TestCase("danoDeReferencia")]
        [TestCase("tamanhoDeReferencia")]
        [TestCase("velocidadeDeReferencia")]
        public void Definicao_UsaCadaCampo_EGeraErroComZero(string campo)
        {
            var definicao = ScriptableObject.CreateInstance<DefinicaoInvestida>();
            try
            {
                MontagemDeTeste.Definir(definicao, campo, 7f);
                var parametros = definicao.ParametrosDeDano;
                Assert.AreEqual(campo == "danoDeReferencia" ? 7f : 1f, parametros.DanoDeReferencia);
                Assert.AreEqual(campo == "tamanhoDeReferencia" ? 7f : 1f / 3f, parametros.TamanhoDeReferencia);
                Assert.AreEqual(campo == "velocidadeDeReferencia" ? 7f : 3.5f, parametros.VelocidadeDeReferencia);

                MontagemDeTeste.Definir(definicao, campo, 0f);
                Assert.Throws<ArgumentException>(() => _ = definicao.ParametrosDeDano);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(definicao);
            }
        }
    }
}
