using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ColetorDeCristais.Testes.Interface
{
    /// <summary>
    /// Testes da tela de ofertas: medidas, faixa, espera dos comandos, seleção, caracteres da fonte e se os textos de
    /// todas as ofertas cabem nos cartazes.
    /// </summary>
    public class TelaDeOfertasTestes
    {
        private const float Tolerancia = 0.001f;
        private const string CaminhoDaFonte = "Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf";

        private GameObject _pai;

        [SetUp]
        public void Preparar() => _pai = new GameObject("TelaDeTeste");

        [TearDown]
        public void Limpar() => Object.DestroyImmediate(_pai);

        private static IReadOnlyList<OpcaoDeEvolucao> Opcoes() =>
            MontagemDeTeste.Asset<DefinicaoEvolucao>("Assets/Dados/Evolucao/Evolucao.asset").Opcoes;

        private PainelDeEscolha CriarPainel() =>
            PainelDeEscolha.Criar(_pai.transform, MontagemDeTeste.Asset<Font>(CaminhoDaFonte));

        // --- Medidas ---

        [TestCase(1, 0, 0f)]
        [TestCase(2, 0, -227.5f)]
        [TestCase(2, 1, 227.5f)]
        [TestCase(3, 0, -455f)]
        [TestCase(3, 1, 0f)]
        [TestCase(3, 2, 455f)]
        public void PosicaoX_FileiraCentrada(int quantidade, int indice, float esperado) =>
            Assert.AreEqual(esperado, MedidasDosCartazes.PosicaoX(indice, quantidade), Tolerancia);

        [TestCase(1920f)]
        [TestCase(1728f)]
        [TestCase(1440f)]
        [TestCase(1350f)]
        public void Fileira_CabeEntreOsLadosOTituloEAHud_16x9_16x10_4x3_5x4(float largura)
        {
            var escala = MedidasDosCartazes.Escala(largura, 3);
            Assert.Greater(escala, 0.9f);
            Assert.LessOrEqual(escala, 1f);
            var metade = (MedidasDosCartazes.PosicaoX(2, 3) + MedidasDosCartazes.MeiaLarguraSelecionado()) * escala;
            Assert.LessOrEqual(metade, largura / 2f - MedidasDosCartazes.Margem * escala + Tolerancia);

            var topo = MedidasDosCartazes.PosicaoY + MedidasDosCartazes.MeiaAlturaSelecionado() * escala;
            var fundo = MedidasDosCartazes.PosicaoY - MedidasDosCartazes.MeiaAlturaSelecionado() * escala;
            Assert.LessOrEqual(topo, 540f - MedidasDosCartazes.AlturaDoTitulo - MedidasDosCartazes.Folga + Tolerancia);
            Assert.GreaterOrEqual(fundo, -540f + MedidasDosCartazes.AlturaDaHud + MedidasDosCartazes.Folga - Tolerancia);
        }

        [Test]
        public void Fileira_TelaEstreita_DiminuiPelaLargura() =>
            Assert.Less(MedidasDosCartazes.Escala(1080f, 3), MedidasDosCartazes.Escala(1350f, 3));

        [Test]
        public void EspacoDaHud_CobreONivelEABarraDeExperiencia()
        {
            var objeto = new GameObject("HudDeTeste");
            var barra = new UnityEditor.SerializedObject(objeto.AddComponent<HudDaPartida>()).FindProperty("tamanhoDaBarra").vector2Value;
            Object.DestroyImmediate(objeto);
            // Da base da tela: 40 até a barra, a barra, 6 de espaço e o texto do nível (1,2 vez a altura da barra).
            Assert.LessOrEqual(40f + barra.y + 6f + barra.y * 1.2f, MedidasDosCartazes.AlturaDaHud);
        }

        [Test]
        public void CartazSelecionado_NaoEncostaNoVizinho()
        {
            var espaco = MedidasDosCartazes.PosicaoX(1, 2) - MedidasDosCartazes.PosicaoX(0, 2);
            Assert.Less(MedidasDosCartazes.MeiaLarguraSelecionado() + MedidasDosCartazes.Largura / 2f, espaco);
        }

        [Test]
        public void Medidas_ValoresInvalidos_Erro()
        {
            Assert.Throws<ArgumentException>(() => MedidasDosCartazes.PosicaoX(3, 3));
            Assert.Throws<ArgumentException>(() => MedidasDosCartazes.PosicaoX(-1, 3));
            Assert.Throws<ArgumentException>(() => MedidasDosCartazes.Escala(0f, 3));
            Assert.Throws<ArgumentException>(() => MedidasDosCartazes.Escala(1920f, 0));
        }

        [TestCase(0f, false)]
        [TestCase(0.39f, false)]
        [TestCase(0.41f, true)]
        public void Espera_QuatroDecimosDeSegundo(float passado, bool aceita) =>
            Assert.AreEqual(aceita, MedidasDosCartazes.AceitaComandos(1f, 1f + passado));

        [Test]
        public void Faixa_PontaNoMeioEmbaixo()
        {
            var pontos = FaixaDoCartaz.Pontos(new Rect(-50f, -20f, 100f, 40f), 0.25f);
            CollectionAssert.AreEqual(new[]
            {
                new Vector2(-50f, 20f), new Vector2(50f, 20f), new Vector2(50f, -10f), new Vector2(0f, -20f), new Vector2(-50f, -10f),
            }, pontos);
            Assert.Throws<ArgumentException>(() => FaixaDoCartaz.Pontos(new Rect(0f, 0f, 1f, 1f), 1.1f));
            Assert.Throws<ArgumentException>(() => FaixaDoCartaz.Pontos(new Rect(0f, 0f, 1f, 1f), float.NaN));
        }

        // --- Painel ---

        [Test]
        public void Painel_ComecaEscondido_EMostraComOPrimeiroSelecionado()
        {
            var painel = CriarPainel();
            Assert.IsFalse(painel.Visivel);
            painel.Mostrar(2, Opcoes().Take(3).ToArray());
            Assert.IsTrue(painel.Visivel);
            Assert.AreEqual(0, painel.Selecionado);
            painel.Esconder();
            Assert.IsFalse(painel.Visivel);
            Assert.Throws<ArgumentException>(() => painel.Mostrar(2, new OpcaoDeEvolucao[0]));
        }

        [Test]
        public void Painel_IgnoraComandosNaEspera_DepoisSelecionaEConfirma()
        {
            var painel = CriarPainel();
            var escolhidas = new List<int>();
            painel.Escolhida += escolhidas.Add;
            painel.Mostrar(2, Opcoes().Take(3).ToArray());
            painel.Selecionar(1);
            Assert.AreEqual(0, painel.Selecionado);
            Assert.IsFalse(painel.Confirmar(1));

            MontagemDeTeste.Definir(painel, "_mostradoEm", Time.unscaledTime - 1f);
            painel.Selecionar(2);
            Assert.AreEqual(2, painel.Selecionado);
            painel.Selecionar(3);
            Assert.AreEqual(2, painel.Selecionado);
            Assert.IsFalse(painel.Confirmar(3));
            Assert.IsTrue(painel.Confirmar(1));
            CollectionAssert.AreEqual(new[] { 1 }, escolhidas);
        }

        [Test]
        public void Painel_SelecionadoMaiorInclinadoComBorda_OutrosEscuros()
        {
            var painel = CriarPainel();
            painel.Mostrar(2, Opcoes().Take(3).ToArray());
            foreach (var cartaz in painel.GetComponentsInChildren<CartazDeOferta>())
            {
                var selecionado = cartaz.name == "Cartaz_1";
                Assert.AreEqual(selecionado ? 1.06f : 1f, cartaz.transform.localScale.x, Tolerancia);
                Assert.AreEqual(selecionado ? 2f : 0f, cartaz.transform.localEulerAngles.z, Tolerancia);
                Assert.AreEqual(selecionado, cartaz.transform.Find("Borda").gameObject.activeSelf);
                Assert.AreEqual(!selecionado, cartaz.transform.Find("Veu").gameObject.activeSelf);
            }
        }

        [Test]
        public void Painel_MenosOpcoes_EscondeOsCartazesQueSobram()
        {
            var painel = CriarPainel();
            painel.Mostrar(2, Opcoes().Take(3).ToArray());
            painel.Mostrar(3, Opcoes().Take(2).ToArray());
            Assert.AreEqual(2, painel.GetComponentsInChildren<CartazDeOferta>().Length);
        }

        [Test]
        public void Painel_NavegacaoParaNasPontas()
        {
            var painel = CriarPainel();
            painel.Mostrar(2, Opcoes().Take(3).ToArray());
            var botoes = painel.GetComponentsInChildren<CartazDeOferta>().OrderBy(cartaz => cartaz.name)
                .Select(cartaz => cartaz.Botao).ToArray();
            Assert.IsNull(botoes[0].navigation.selectOnLeft);
            Assert.AreSame(botoes[1], botoes[0].navigation.selectOnRight);
            Assert.AreSame(botoes[1], botoes[2].navigation.selectOnLeft);
            Assert.IsNull(botoes[2].navigation.selectOnRight);
        }

        // --- Fonte e textos ---

        [Test]
        public void Fonte_TemTodosOsCaracteresDaTela()
        {
            var caracteres = CaracteresDaFonte.Ler(File.ReadAllBytes(CaminhoDaFonte));
            var textos = new List<string> { CartazDeOferta.TextoDaFaixa, CartazDeOferta.TextoDaMoeda, PainelDeEscolha.TextoDoTitulo(1234567890) };
            textos.AddRange(Enumerable.Range(0, 5).Select(CartazDeOferta.TextoDaTecla));
            foreach (var opcao in Opcoes())
            {
                textos.AddRange(new[] { opcao.Nome, opcao.Preco, opcao.Unidade, opcao.Explicacao, opcao.Observacao });
            }

            foreach (var texto in textos)
            {
                var faltam = texto.Where(letra => letra != '\n' && !caracteres.Contains(letra)).ToArray();
                Assert.IsEmpty(faltam, $"\"{texto}\" usa caracteres que a fonte não tem: {string.Join(" ", faltam)}");
            }
        }

        [Test]
        public void Fonte_LeituraDiretaAchaOsCaracteresQueFaltam()
        {
            var caracteres = CaracteresDaFonte.Ler(File.ReadAllBytes(CaminhoDaFonte));
            Assert.IsTrue("AZazçãõáéíóúâêôÇ0123456789%+-,./!?()".All(caracteres.Contains));
            foreach (var letra in "[]−–—×ªº•")
            {
                Assert.IsFalse(caracteres.Contains(letra), $"U+{(int)letra:X4}");
            }
        }

        [Test]
        public void Textos_TodosCabemNosCartazes()
        {
            var painel = CriarPainel();
            var naoCabem = new List<string>();
            foreach (var opcao in Opcoes())
            {
                painel.Mostrar(99, new[] { opcao });
                foreach (var texto in painel.GetComponentInChildren<CartazDeOferta>().GetComponentsInChildren<UnityEngine.UI.Text>())
                {
                    if (!Cabe(texto))
                    {
                        naoCabem.Add($"{opcao.Nome}/{texto.name}: \"{texto.text}\"");
                    }
                }
            }

            Assert.IsEmpty(naoCabem, string.Join("\n", naoCabem));
        }

        [Test]
        public void Titulo_ComFundoOpacoDaAlturaReservada()
        {
            var painel = CriarPainel();
            var fundo = (RectTransform)painel.transform.Find("FundoDoTitulo");
            Assert.AreEqual(1f, fundo.GetComponent<UnityEngine.UI.Image>().color.a);
            Assert.Less(fundo.GetSiblingIndex(), painel.transform.Find("Titulo").GetSiblingIndex(), "atrás do título");
            Assert.AreEqual(MedidasDosCartazes.AlturaDoTitulo, -fundo.offsetMin.y, Tolerancia);
        }

        [Test]
        public void Nome_AbaixoDaPontaDaFaixa()
        {
            var cartaz = CartazDeOferta.Criar(_pai.transform, MontagemDeTeste.Asset<Font>(CaminhoDaFonte), 0);
            var faixa = (RectTransform)cartaz.transform.Find("Faixa");
            var nome = (RectTransform)cartaz.transform.Find("Nome");
            Assert.GreaterOrEqual(-nome.offsetMax.y, -faixa.offsetMin.y + 10f, "espaço para o acento");
        }

        [Test]
        public void Preco_ComAMoedaAoLadoSemSobreposicao()
        {
            var painel = CriarPainel();
            foreach (var opcao in Opcoes())
            {
                painel.Mostrar(2, new[] { opcao });
                var cartaz = (RectTransform)painel.GetComponentInChildren<CartazDeOferta>().transform;
                var moeda = cartaz.Find("Moeda").GetComponent<UnityEngine.UI.Text>();
                var preco = cartaz.Find("Preco").GetComponent<UnityEngine.UI.Text>();
                var unidade = (RectTransform)cartaz.Find("Unidade");
                Assert.AreEqual("R$", moeda.text);
                Assert.AreEqual(opcao.Preco, preco.text);
                Assert.IsTrue(opcao.Preco.All(letra => char.IsDigit(letra) || letra == ','), $"só o número: {opcao.Preco}");

                var largura = cartaz.rect.width;
                Assert.Greater(moeda.rectTransform.rect.width, 0f);
                Assert.LessOrEqual(largura + moeda.rectTransform.offsetMax.x, preco.rectTransform.offsetMin.x, "moeda e preço");
                Assert.LessOrEqual(largura + preco.rectTransform.offsetMax.x, unidade.offsetMin.x, "preço e unidade");
            }
        }

        // Cabe se, no menor tamanho permitido, a altura com as quebras de linha e a palavra mais larga couberem na área.
        private static bool Cabe(UnityEngine.UI.Text texto)
        {
            var area = ((RectTransform)texto.transform).rect.size;
            var ajuste = texto.GetGenerationSettings(area);
            ajuste.scaleFactor = 1f;
            ajuste.resizeTextForBestFit = false;
            ajuste.fontSize = texto.resizeTextMinSize;
            ajuste.verticalOverflow = VerticalWrapMode.Overflow;
            var gerador = new TextGenerator();
            var altura = gerador.GetPreferredHeight(texto.text, ajuste);
            ajuste.horizontalOverflow = HorizontalWrapMode.Overflow;
            var palavra = texto.text.Split(' ', '\n').Max(parte => gerador.GetPreferredWidth(parte, ajuste));
            return altura <= area.y && palavra <= area.x;
        }

        [Test]
        public void Textos_PrecoEOMaiorTextoDoCartaz()
        {
            var painel = CriarPainel();
            painel.Mostrar(2, new[] { Opcoes()[0] });
            var textos = painel.GetComponentInChildren<CartazDeOferta>().GetComponentsInChildren<UnityEngine.UI.Text>();
            var preco = textos.Single(texto => texto.name == "Preco");
            foreach (var texto in textos)
            {
                Assert.AreEqual(FontStyle.Normal, texto.fontStyle, texto.name);
                Assert.GreaterOrEqual(texto.resizeTextMinSize, CartazDeOferta.TamanhoMinimoDoTexto, texto.name);
                Assert.IsTrue(texto == preco || texto.resizeTextMaxSize < preco.resizeTextMinSize, texto.name);
            }
        }
    }
}
