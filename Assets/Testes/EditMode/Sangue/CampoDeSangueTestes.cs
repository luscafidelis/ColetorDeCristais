using System;
using ColetorDeCristais.Sangue;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Sangue
{
    /// <summary>
    /// Testes do <see cref="CampoDeSangue"/> e dos <see cref="ParametrosDoSangue"/>: a borda de uma poça, a união das
    /// próximas, o espalhar, o formato da borda e os valores inválidos.
    /// </summary>
    public class CampoDeSangueTestes
    {
        private const float Tolerancia = 0.0001f;

        // Os valores do jogo, sem a borda irregular, para medir as distâncias exatas.
        private static readonly ParametrosDoSangue Redonda = new ParametrosDoSangue(1.2f, 0f, 0.5f, 0.5f);
        private static readonly ParametrosDoSangue Pronta = new ParametrosDoSangue(1.2f, 0f, 0.5f, 0f);

        // --- Parâmetros ---

        [Test]
        public void Parametros_GuardamOsValores_EOSuporteEhMaiorQueUm()
        {
            var parametros = new ParametrosDoSangue(1.2f, 0.15f, 0.5f, 0.5f);

            Assert.AreEqual(1.2f, parametros.LarguraDaPoca);
            Assert.AreEqual(0.15f, parametros.VariacaoDaBorda);
            Assert.AreEqual(0.5f, parametros.FolgaDaUniao);
            Assert.AreEqual(0.5f, parametros.TempoParaEspalhar);
            Assert.AreEqual(0f, parametros.LimpezaPorSegundo, "sem limpeza, se não for dada");
            Assert.AreEqual(0.5f, new ParametrosDoSangue(1.2f, 0.15f, 0.5f, 0.5f, 0.5f).LimpezaPorSegundo);
            Assert.Greater(parametros.Suporte, 1f);
            Assert.IsTrue(parametros.Valido);
            Assert.IsFalse(default(ParametrosDoSangue).Valido);
        }

        [Test]
        public void Parametros_FolgaMaior_AlcanceMaior()
        {
            Assert.Greater(new ParametrosDoSangue(1.2f, 0f, 1f, 0f).Suporte, new ParametrosDoSangue(1.2f, 0f, 0.5f, 0f).Suporte);
        }

        [TestCase(0f, 0.15f, 0.5f, 0.5f)]
        [TestCase(-1f, 0.15f, 0.5f, 0.5f)]
        [TestCase(float.NaN, 0.15f, 0.5f, 0.5f)]
        [TestCase(1.2f, -0.1f, 0.5f, 0.5f)]
        [TestCase(1.2f, 0.5f, 0.5f, 0.5f)]
        [TestCase(1.2f, float.PositiveInfinity, 0.5f, 0.5f)]
        [TestCase(1.2f, 0.15f, 0f, 0.5f)]
        [TestCase(1.2f, 0.15f, float.NaN, 0.5f)]
        [TestCase(1.2f, 0.15f, 0.5f, -0.1f)]
        [TestCase(1.2f, 0.15f, 0.5f, float.PositiveInfinity)]
        public void Parametros_Invalidos_LancamExcecao(float largura, float variacao, float folga, float tempo)
        {
            Assert.Throws<ArgumentException>(() => new ParametrosDoSangue(largura, variacao, folga, tempo));
        }

        [TestCase(-0.1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void Parametros_LimpezaInvalida_LancaExcecao(float limpeza)
        {
            Assert.Throws<ArgumentException>(() => new ParametrosDoSangue(1.2f, 0.15f, 0.5f, 0.5f, limpeza));
        }

        [Test]
        public void Campo_SemParametrosValidados_LancaExcecao()
        {
            Assert.Throws<ArgumentException>(() => new CampoDeSangue(default));
        }

        // --- Uma poça ---

        [Test]
        public void Poca_DaLarguraPadrao_TemORaioDaMetade_EAEscalaMultiplica()
        {
            var campo = new CampoDeSangue(Pronta);

            Assert.AreEqual(0.6f, campo.Criar(Vector2.zero, 1f, 1).RaioAlvo, Tolerancia);
            Assert.AreEqual(1.2f, campo.Criar(new Vector2(10f, 0f), 2f, 2).RaioAlvo, Tolerancia, "a do chefe, com escala 2");
        }

        [Test]
        public void Poca_Sozinha_OCampoValeUmNaBorda()
        {
            var campo = new CampoDeSangue(Pronta);
            var centro = new Vector2(3f, -2f);
            campo.Criar(centro, 1f, 7);

            Assert.AreEqual(1f, campo.Campo(centro + new Vector2(0.6f, 0f)), Tolerancia);
            Assert.IsTrue(campo.Contem(centro));
            Assert.IsTrue(campo.Contem(centro + new Vector2(0f, 0.59f)));
            Assert.IsFalse(campo.Contem(centro + new Vector2(-0.61f, 0f)));
            Assert.AreEqual(0f, campo.Campo(centro + new Vector2(0.6f * Pronta.Suporte + 0.01f, 0f)), "fora do alcance");
        }

        [Test]
        public void Poca_BordaIrregular_FicaDentroDaVariacao()
        {
            var parametros = new ParametrosDoSangue(1.2f, 0.15f, 0.5f, 0f);
            var campo = new CampoDeSangue(parametros);
            campo.Criar(Vector2.zero, 1f, 42);

            var maisDentro = float.MaxValue;
            var maisFora = 0f;
            for (var i = 0; i < 360; i++)
            {
                var direcao = new Vector2(Mathf.Cos(i * Mathf.Deg2Rad), Mathf.Sin(i * Mathf.Deg2Rad));
                Assert.IsTrue(campo.Contem(direcao * 0.6f * 0.849f), $"{i}°");
                Assert.IsFalse(campo.Contem(direcao * 0.6f * 1.151f), $"{i}°");
                var borda = Borda(campo, direcao);
                maisDentro = Mathf.Min(maisDentro, borda);
                maisFora = Mathf.Max(maisFora, borda);
            }

            Assert.Greater(maisFora - maisDentro, 0.05f, "a borda não é um círculo");
        }

        [Test]
        public void Poca_MesmaSemente_MesmoFormato_OutraSemente_Outro()
        {
            var campo = new CampoDeSangue(Pronta);

            var a = campo.Criar(Vector2.zero, 1f, 5);
            var b = campo.Criar(Vector2.zero, 1f, 5);
            var c = campo.Criar(Vector2.zero, 1f, 6);

            Assert.AreEqual(a.Fases, b.Fases);
            Assert.AreNotEqual(a.Fases, c.Fases);
        }

        [Test]
        public void Ruido_FicaEntreMenosUmEUm()
        {
            var fases = new Vector3(0.3f, 1.7f, 4.2f);
            for (var i = 0; i < 720; i++)
            {
                Assert.That(CampoDeSangue.Ruido(i * 0.5f * Mathf.Deg2Rad, fases), Is.InRange(-1f, 1f));
            }
        }

        // --- União ---

        [Test]
        public void DuasPocas_ComAFolgaDaUniao_SeLigamNoMeio_MaisLonge_Nao()
        {
            Assert.IsTrue(Ligadas(0.49f));
            Assert.IsFalse(Ligadas(0.51f));
        }

        [Test]
        public void DuasPocas_Sobrepostas_ContamComoUma()
        {
            var campo = new CampoDeSangue(Pronta);
            campo.Criar(Vector2.zero, 1f, 1);
            campo.Criar(new Vector2(0.5f, 0f), 1f, 2);

            for (var x = -0.55f; x <= 1.05f; x += 0.05f)
            {
                Assert.IsTrue(campo.Contem(new Vector2(x, 0f)), $"x = {x}");
            }
        }

        [Test]
        public void DuasPocas_UmaPertoDaOutra_ABordaCresceParaOLadoDaVizinha()
        {
            var campo = new CampoDeSangue(Pronta);
            campo.Criar(Vector2.zero, 1f, 1);
            campo.Criar(new Vector2(1.75f, 0f), 1f, 2);

            Assert.IsFalse(campo.Contem(new Vector2(0.875f, 0f)), "longe demais para a ponte");
            Assert.IsTrue(campo.Contem(new Vector2(0.605f, 0f)), "puxada pela vizinha");
            Assert.IsFalse(campo.Contem(new Vector2(-0.605f, 0f)), "do outro lado, a borda de sempre");
        }

        // --- Espalhar ---

        [Test]
        public void Espalhar_ComecaEmZero_TerminaNoRaioAlvo_EFreiaNoFim()
        {
            var campo = new CampoDeSangue(Redonda);
            var poca = campo.Criar(Vector2.zero, 1f, 1);
            Assert.AreEqual(0f, poca.Raio);
            Assert.IsTrue(campo.Espalhando);
            Assert.IsFalse(campo.Contem(new Vector2(0.01f, 0f)), "ainda sem tamanho");

            Assert.IsTrue(campo.Atualizar(0.25f));
            Assert.AreEqual(0.6f * 0.75f, poca.Raio, Tolerancia, "metade do tempo, três quartos do raio");

            Assert.IsTrue(campo.Atualizar(0.25f));
            Assert.AreEqual(0.6f, poca.Raio, Tolerancia);
            Assert.IsFalse(campo.Espalhando);
            Assert.IsFalse(campo.Atualizar(1f), "pronta, não muda mais");
            Assert.AreEqual(1.5f, poca.Idade, Tolerancia);
        }

        [Test]
        public void Espalhar_SemTempo_AparecePronta()
        {
            var campo = new CampoDeSangue(Pronta);

            var poca = campo.Criar(Vector2.zero, 1f, 1);

            Assert.AreEqual(0.6f, poca.Raio);
            Assert.IsFalse(campo.Espalhando);
        }

        [Test]
        public void Espalhar_Fracoes()
        {
            Assert.AreEqual(0f, CampoDeSangue.Espalhar(0f));
            Assert.AreEqual(0.75f, CampoDeSangue.Espalhar(0.5f), Tolerancia);
            Assert.AreEqual(1f, CampoDeSangue.Espalhar(1f));
            Assert.AreEqual(0f, CampoDeSangue.Espalhar(-1f));
            Assert.AreEqual(1f, CampoDeSangue.Espalhar(3f));
        }

        [Test]
        public void Atualizar_SemTempo_NaoMuda()
        {
            var campo = new CampoDeSangue(Redonda);
            var poca = campo.Criar(Vector2.zero, 1f, 1);

            Assert.IsFalse(campo.Atualizar(0f), "pausa");
            Assert.AreEqual(0f, poca.Raio);
        }

        // --- Limite e valores inválidos ---

        [Test]
        public void Limite_ComOCampoCheio_AMaisAntigaSai()
        {
            var campo = new CampoDeSangue(Pronta);
            var primeira = campo.Criar(Vector2.zero, 1f, 0);
            for (var i = 1; i < CampoDeSangue.MaximoDePocas; i++)
            {
                campo.Criar(new Vector2(i * 10f, 0f), 1f, i);
            }

            Assert.AreEqual(CampoDeSangue.MaximoDePocas, campo.Pocas.Count);
            var nova = campo.Criar(new Vector2(-10f, 0f), 1f, 99);

            Assert.AreEqual(CampoDeSangue.MaximoDePocas, campo.Pocas.Count);
            CollectionAssert.DoesNotContain(campo.Pocas, primeira);
            Assert.AreSame(nova, campo.Pocas[campo.Pocas.Count - 1]);
            Assert.IsFalse(campo.Contem(Vector2.zero));
        }

        [Test]
        public void SortearFases_MesmaSementeMesmasFases_EntreZeroE2Pi()
        {
            Assert.AreEqual(CampoDeSangue.SortearFases(5), CampoDeSangue.SortearFases(5));
            Assert.AreNotEqual(CampoDeSangue.SortearFases(5), CampoDeSangue.SortearFases(6));
            for (var semente = 0; semente < 20; semente++)
            {
                var fases = CampoDeSangue.SortearFases(semente);
                foreach (var fase in new[] { fases.x, fases.y, fases.z })
                {
                    Assert.GreaterOrEqual(fase, 0f);
                    Assert.Less(fase, 2f * Mathf.PI + 0.0001f);
                }
            }

            var campo = new CampoDeSangue(Pronta);
            Assert.AreEqual(CampoDeSangue.SortearFases(9), campo.Criar(Vector2.zero, 1f, 9).Fases, "a poça usa o mesmo sorteio");
        }

        // --- Limpeza ---

        [Test]
        public void Limpar_PontoNaPoca_TiraAArea()
        {
            var campo = new CampoDeSangue(Pronta);
            var poca = campo.Criar(Vector2.zero, 1f, 1);
            var areaAntes = Mathf.PI * 0.6f * 0.6f;

            Assert.IsTrue(campo.Limpar(new Vector2(0.3f, 0f), 0.5f));

            Assert.AreEqual(areaAntes - 0.5f, Mathf.PI * poca.Raio * poca.Raio, Tolerancia);
            Assert.AreEqual(poca.Raio, poca.RaioAlvo, Tolerancia);
            Assert.AreEqual(Vector2.zero, poca.Centro, "encolhe em volta do próprio centro");
        }

        [Test]
        public void Limpar_PontoForaDoCirculo_NaoMuda()
        {
            var campo = new CampoDeSangue(Pronta);
            var poca = campo.Criar(Vector2.zero, 1f, 1);

            Assert.IsFalse(campo.Limpar(new Vector2(0.61f, 0f), 0.5f));

            Assert.AreEqual(0.6f, poca.Raio, Tolerancia);
        }

        [Test]
        public void Limpar_ComAlcance_LimpaAPocaQueTocaOCirculoEmVolta()
        {
            var campo = new CampoDeSangue(Pronta);
            var poca = campo.Criar(Vector2.zero, 1f, 1);

            Assert.IsTrue(campo.Limpar(new Vector2(0.8f, 0f), 0.5f, 0.22f), "0,8 m fica a menos de 0,6 + 0,22");

            Assert.AreEqual(Mathf.PI * 0.36f - 0.5f, Mathf.PI * poca.Raio * poca.Raio, Tolerancia);
            Assert.IsFalse(campo.Limpar(new Vector2(0.9f, 0f), 0.1f, 0.22f), "longe do raio que sobrou mais o alcance");
        }

        [Test]
        public void Limpar_ParadoForaDoCentro_SemAlcanceSobraUmResto_ComAlcanceSome()
        {
            var semAlcance = new CampoDeSangue(Pronta);
            semAlcance.Criar(Vector2.zero, 1f, 1);
            var comAlcance = new CampoDeSangue(Pronta);
            comAlcance.Criar(Vector2.zero, 1f, 1);
            var ponto = new Vector2(0.18f, 0f);

            for (var i = 0; i < 300; i++)
            {
                semAlcance.Limpar(ponto, 0.5f * 0.02f);
                comAlcance.Limpar(ponto, 0.5f * 0.02f, 0.22f);
            }

            Assert.AreEqual(1, semAlcance.Pocas.Count, "a poça encolhe até o ponto sair do círculo");
            Assert.AreEqual(0.18f, semAlcance.Pocas[0].Raio, 0.02f);
            Assert.IsEmpty(comAlcance.Pocas);
        }

        [Test]
        public void Limpar_AteZero_APocaSai()
        {
            var campo = new CampoDeSangue(Pronta);
            campo.Criar(Vector2.zero, 1f, 1);
            var outra = campo.Criar(new Vector2(5f, 0f), 1f, 2);

            // 0,5 m²/s: a poça comum, de cerca de 1,13 m², some em cerca de 2,3 s.
            var tempo = 0f;
            while (campo.Pocas.Count > 1 && tempo < 5f)
            {
                campo.Limpar(Vector2.zero, 0.5f * 0.02f);
                tempo += 0.02f;
            }

            CollectionAssert.AreEqual(new[] { outra }, campo.Pocas);
            Assert.AreEqual(Mathf.PI * 0.36f / 0.5f, tempo, 0.021f);
            Assert.IsFalse(campo.Contem(Vector2.zero));
        }

        [Test]
        public void Limpar_PocaDoChefe_LevaCercaDe9s()
        {
            var campo = new CampoDeSangue(Pronta);
            campo.Criar(Vector2.zero, 2f, 1);

            var tempo = 0f;
            while (campo.Pocas.Count > 0 && tempo < 20f)
            {
                campo.Limpar(Vector2.zero, 0.5f * 0.02f);
                tempo += 0.02f;
            }

            Assert.AreEqual(Mathf.PI * 1.44f / 0.5f, tempo, 0.021f);
        }

        [Test]
        public void Limpar_DuasPocasSobOPonto_AsDuasEncolhem()
        {
            var campo = new CampoDeSangue(Pronta);
            var a = campo.Criar(Vector2.zero, 1f, 1);
            var b = campo.Criar(new Vector2(0.5f, 0f), 1f, 2);

            campo.Limpar(new Vector2(0.25f, 0f), 0.2f);

            Assert.Less(a.Raio, 0.6f);
            Assert.AreEqual(a.Raio, b.Raio, Tolerancia);
        }

        [Test]
        public void Limpar_PocaEspalhando_DiminuiOTamanhoFinal()
        {
            var campo = new CampoDeSangue(Redonda);
            var poca = campo.Criar(Vector2.zero, 1f, 1);
            campo.Atualizar(0.1f);
            var raio = poca.Raio;

            campo.Limpar(Vector2.zero, 0.5f);

            var alvo = Mathf.Sqrt(0.36f - 0.5f / Mathf.PI);
            Assert.AreEqual(alvo, poca.RaioAlvo, Tolerancia);
            Assert.AreEqual(Mathf.Min(raio, alvo), poca.Raio, Tolerancia);
            campo.Atualizar(1f);
            Assert.AreEqual(alvo, poca.Raio, Tolerancia, "termina de espalhar no tamanho que sobrou");
        }

        [Test]
        public void Limpar_PocaQueAindaNaoApareceu_NaoMuda()
        {
            var campo = new CampoDeSangue(Redonda);
            var poca = campo.Criar(Vector2.zero, 1f, 1);

            Assert.IsFalse(campo.Limpar(Vector2.zero, 0.5f), "com raio zero, nenhum ponto está no círculo");
            Assert.AreEqual(0.6f, poca.RaioAlvo, Tolerancia);
        }

        [Test]
        public void Limpar_AreaZero_NaoMuda()
        {
            var campo = new CampoDeSangue(Pronta);
            campo.Criar(Vector2.zero, 1f, 1);

            Assert.IsFalse(campo.Limpar(Vector2.zero, 0f));
            Assert.AreEqual(0.6f, campo.Pocas[0].Raio, Tolerancia);
        }

        [Test]
        public void Valores_Invalidos_LancamExcecao()
        {
            var campo = new CampoDeSangue(Pronta);
            Assert.Throws<ArgumentException>(() => campo.Limpar(new Vector2(float.NaN, 0f), 0.1f));
            Assert.Throws<ArgumentException>(() => campo.Limpar(Vector2.zero, -0.1f));
            Assert.Throws<ArgumentException>(() => campo.Limpar(Vector2.zero, float.PositiveInfinity));
            Assert.Throws<ArgumentException>(() => campo.Limpar(Vector2.zero, 0.1f, -0.1f));
            Assert.Throws<ArgumentException>(() => campo.Limpar(Vector2.zero, 0.1f, float.NaN));

            Assert.Throws<ArgumentException>(() => campo.Criar(new Vector2(float.NaN, 0f), 1f, 1));
            Assert.Throws<ArgumentException>(() => campo.Criar(Vector2.zero, 0f, 1));
            Assert.Throws<ArgumentException>(() => campo.Criar(Vector2.zero, float.PositiveInfinity, 1));
            Assert.Throws<ArgumentException>(() => campo.Atualizar(-0.1f));
            Assert.Throws<ArgumentException>(() => campo.Atualizar(float.NaN));
            Assert.IsEmpty(campo.Pocas);
        }

        // Duas poças da largura padrão com uma folga entre as bordas: há sangue no meio?
        private static bool Ligadas(float folga)
        {
            var campo = new CampoDeSangue(Pronta);
            campo.Criar(Vector2.zero, 1f, 1);
            campo.Criar(new Vector2(1.2f + folga, 0f), 1f, 2);
            return campo.Contem(new Vector2((1.2f + folga) * 0.5f, 0f));
        }

        // A distância da borda numa direção, procurando de dentro para fora.
        private static float Borda(CampoDeSangue campo, Vector2 direcao)
        {
            var distancia = 0f;
            while (campo.Contem(direcao * (distancia + 0.001f)) && distancia < 10f)
            {
                distancia += 0.001f;
            }

            return distancia;
        }
    }
}
