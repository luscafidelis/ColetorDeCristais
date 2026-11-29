using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Interface
{
    /// <summary>
    /// Testes dos cartazes das paredes: o desenho (<see cref="CartazDeParede"/>), os lugares na planta e as ligações dos
    /// cartazes, dos avisos e da pausa nas cenas.
    /// </summary>
    public class CartazDeParedeTestes
    {
        private const float Tolerancia = 0.001f;
        private const string CaminhoDaFonte = "Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf";

        private GameObject _objeto;

        [SetUp]
        public void Preparar() => _objeto = new GameObject("CartazDeTeste");

        [TearDown]
        public void Limpar() => Object.DestroyImmediate(_objeto);

        private static IEnumerable<string> Ofertas =>
            MontadorDoMercadinho.OfertasDaParedeNordeste.Concat(MontadorDoMercadinho.OfertasDaParedeNorte);

        private CartazDeParede Criar(OpcaoDeEvolucao oferta)
        {
            var cartaz = _objeto.AddComponent<CartazDeParede>();
            MontagemDeTeste.Ligar(cartaz, "oferta", oferta);
            MontagemDeTeste.Ligar(cartaz, "fonte", MontagemDeTeste.Asset<Font>(CaminhoDaFonte));
            MontagemDeTeste.Chamar(cartaz, "Awake");
            return cartaz;
        }

        // --- Desenho ---

        [TestCaseSource(nameof(Ofertas))]
        public void Desenho_FaixaImagemEPrecoDaOferta_ETudoCabe(string nome)
        {
            var oferta = MontagemDeTeste.Asset<OpcaoDeEvolucao>($"Assets/Dados/Evolucao/{nome}.asset");
            var textos = Criar(oferta).GetComponentsInChildren<UnityEngine.UI.Text>();
            CollectionAssert.AreEquivalent(new[] { CartazDeOferta.TextoDaFaixa, oferta.Preco }, textos.Select(texto => texto.text));
            Assert.AreSame(oferta.Imagem, _objeto.transform.Find("Cartaz/Imagem").GetComponent<UnityEngine.UI.Image>().sprite);
            foreach (var texto in textos)
            {
                Assert.AreEqual("Oferta-do-Dia", texto.font.name);
                Assert.IsTrue(AjusteDoTexto.Cabe(texto), $"{texto.name}: \"{texto.text}\"");
            }
        }

        [Test]
        public void Desenho_NoMundoComAsMedidas_SemColisaoNemCliques()
        {
            Criar(MontagemDeTeste.Opcao("Carne"));
            var canvas = _objeto.GetComponentInChildren<Canvas>();
            Assert.AreEqual(RenderMode.WorldSpace, canvas.renderMode);
            var cantos = new Vector3[4];
            ((RectTransform)canvas.transform).GetWorldCorners(cantos);
            Assert.AreEqual(MedidasDoCartazDeParede.Largura, Vector3.Distance(cantos[0], cantos[3]), Tolerancia);
            Assert.AreEqual(MedidasDoCartazDeParede.Altura, Vector3.Distance(cantos[0], cantos[1]), Tolerancia);
            Assert.AreEqual(0f, Vector3.Distance(_objeto.transform.position, (cantos[0] + cantos[3]) * 0.5f), Tolerancia, "meio da base");
            Assert.IsEmpty(_objeto.GetComponentsInChildren<Collider>(true));
            Assert.IsEmpty(_objeto.GetComponentsInChildren<UnityEngine.UI.GraphicRaycaster>(true));
            Assert.IsFalse(_objeto.GetComponentsInChildren<UnityEngine.UI.Graphic>(true).Any(desenho => desenho.raycastTarget));
        }

        [Test]
        public void SemOferta_ErroESemDesenho()
        {
            var cartaz = _objeto.AddComponent<CartazDeParede>();
            LogAssert.Expect(LogType.Error, new Regex("não tem oferta"));
            MontagemDeTeste.Chamar(cartaz, "Awake");
            Assert.AreEqual(0, _objeto.transform.childCount);
        }

        // --- Planta ---

        [TestCase(1.8f)]
        [TestCase(2.1f)]
        [TestCase(2.3f)]
        public void Planta_NosTrechosVazios_SemSobreporPecasNemUnsAosOutros(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            Assert.AreEqual(MontadorDoMercadinho.OfertasDaParedeNordeste.Count, planta.CartazesDaParedeNordeste.Count);
            Assert.AreEqual(MontadorDoMercadinho.OfertasDaParedeNorte.Count, planta.CartazesDaParedeNorte.Count);

            void Conferir(IReadOnlyList<Vector2> lugares, float zDaParede, float inicio, float fim)
            {
                var metade = MedidasDoCartazDeParede.Largura * 0.5f;
                for (var i = 0; i < lugares.Count; i++)
                {
                    Assert.AreEqual(MedidasDoCartazDeParede.Avanco, zDaParede - lugares[i].y, Tolerancia);
                    Assert.GreaterOrEqual(lugares[i].x - metade, inicio);
                    Assert.LessOrEqual(lugares[i].x + metade, fim);
                    if (i > 0)
                    {
                        Assert.Greater(lugares[i].x - lugares[i - 1].x, MedidasDoCartazDeParede.Largura, "espaço entre eles");
                    }

                    var espaco = Retangulo.PelosCantos(new Vector2(lugares[i].x - metade, lugares[i].y),
                        new Vector2(lugares[i].x + metade, zDaParede));
                    foreach (var peca in planta.Obstaculos)
                    {
                        Assert.IsTrue(espaco.Maximo.x <= peca.Minimo.x || espaco.Minimo.x >= peca.Maximo.x
                            || espaco.Maximo.y <= peca.Minimo.y || espaco.Minimo.y >= peca.Maximo.y, $"{espaco.Centro} e {peca.Centro}");
                    }
                }
            }

            Conferir(planta.CartazesDaParedeNordeste, PlantaDoMercadinho.ZDoFimDoVao,
                PlantaDoMercadinho.XDaParedeLesteDoFundo, PlantaDoMercadinho.MetadeDaLargura);
            Conferir(planta.CartazesDaParedeNorte, PlantaDoMercadinho.ZDaParedeNorte,
                -PlantaDoMercadinho.MetadeDaLargura, planta.Geladeiras[1].Minimo.x);
        }

        [Test]
        public void Planta_ForaDaFolgaDosItensNovos() =>
            Assert.Less(MedidasDoCartazDeParede.Avanco, PlantaDoMercadinho.FolgaDosItensNovos);

        // --- Cenas ---

        [Test]
        public void Mercadinho_CartazesNosLugaresDaPlanta_EAvisosEPausaLigados()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var planta = new PlantaDoMercadinho();
                var lugares = planta.CartazesDaParedeNordeste.Concat(planta.CartazesDaParedeNorte).ToList();
                var fonte = MontagemDeTeste.Asset<Font>(CaminhoDaFonte);
                var cartazes = NaCena<CartazDeParede>(cena);
                Assert.AreEqual(7, cartazes.Length);
                foreach (var (nome, lugar) in Ofertas.Zip(lugares, (nome, lugar) => (nome, lugar)))
                {
                    var cartaz = cartazes.Single(c => c.Oferta.name == nome);
                    var esperado = new Vector3(lugar.x, MedidasDoCartazDeParede.AlturaDaBase, lugar.y);
                    Assert.AreEqual(0f, Vector3.Distance(esperado, cartaz.transform.position), Tolerancia, nome);
                    Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(MedidasDoCartazDeParede.Inclinacao, 0f, 0f),
                        cartaz.transform.rotation), 0.05f, nome);
                    Assert.AreEqual(0f, Vector3.Distance(Vector3.one, cartaz.transform.lossyScale), Tolerancia, nome);
                    Assert.AreSame(fonte, Campo(cartaz, "fonte"), nome);
                    Assert.IsEmpty(cartaz.GetComponentsInChildren<Collider>(true), nome);
                }

                var partida = NaCena<ControladorDaPartida>(cena).Single().gameObject;
                var pausa = partida.GetComponent<PausaDaPartida>();
                Assert.AreSame(fonte, Campo(partida.GetComponent<AvisosDeItens>(), "fonte"));
                Assert.AreSame(fonte, Campo(pausa, "fonte"));
                var acao = (InputActionReference)Campo(pausa, "acaoPausar");
                Assert.AreEqual("Pausar", acao.action.name);
                Assert.AreEqual(HideFlags.None, acao.hideFlags & HideFlags.HideInHierarchy, "a referência que o Inspector mostra");
                Assert.AreEqual(1, partida.GetComponents<AvisosDeItens>().Length);
                Assert.AreEqual(1, partida.GetComponents<PausaDaPartida>().Length);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Arena_SemAvisosPausaNemCartazes()
        {
            var cena = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Arena.unity");
            try
            {
                Assert.IsEmpty(NaCena<CartazDeParede>(cena));
                Assert.IsEmpty(NaCena<AvisosDeItens>(cena));
                Assert.IsEmpty(NaCena<PausaDaPartida>(cena));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        private static T[] NaCena<T>(UnityEngine.SceneManagement.Scene cena) where T : Component =>
            cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<T>(true)).ToArray();

        private static Object Campo(Object componente, string nome)
        {
            using (var serializado = new SerializedObject(componente))
            {
                return serializado.FindProperty(nome).objectReferenceValue;
            }
        }
    }
}
