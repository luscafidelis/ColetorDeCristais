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
            MontadorDoMercadinho.CartazesDasParedes(new PlantaDoMercadinho()).Select(cartaz => cartaz.Oferta).Distinct();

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
        public void Planta_NaFrenteDaParedeCerta_SemSobreporPecasColunasNemOutrosCartazes(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            void Conferir(IReadOnlyList<LugarDoCartaz> lugares, Vector2 frente, float daParede, float inicio, float fim)
            {
                // Ao longo da parede: x nas viradas para o sul e z nas viradas para o oeste.
                var paraOSul = frente == Vector2.down;
                var anterior = float.NegativeInfinity;
                foreach (var lugar in lugares)
                {
                    var olhando = lugar.Rotacao * Vector3.back;
                    Assert.AreEqual(0f, Vector3.Distance(new Vector3(frente.x, 0f, frente.y), olhando), Tolerancia);
                    var cantos = lugar.Cantos();
                    foreach (var canto in cantos)
                    {
                        Assert.AreEqual(MedidasDoCartazDeParede.DistanciaDaParede,
                            daParede - (paraOSul ? canto.z : canto.x), Tolerancia, "distância da parede");
                    }

                    var minimo = cantos.Min(canto => paraOSul ? canto.x : canto.z);
                    var maximo = cantos.Max(canto => paraOSul ? canto.x : canto.z);
                    Assert.GreaterOrEqual(minimo, inicio);
                    Assert.LessOrEqual(maximo, fim);
                    Assert.Greater(minimo, anterior, "espaço entre eles");
                    anterior = maximo;

                    // Só as peças mais altas que a base escondem o cartaz ou entram nele.
                    var maisBaixo = cantos.Min(canto => canto.y);
                    var espaco = new Retangulo(new Vector2(cantos.Average(canto => canto.x), cantos.Average(canto => canto.z)),
                        paraOSul ? new Vector2(maximo - minimo, 0.02f) : new Vector2(0.02f, maximo - minimo));
                    var freezers = planta.BalcoesDoAcougue;
                    foreach (var peca in planta.Obstaculos.Where(peca =>
                                 !freezers.Contains(peca) || maisBaixo < PlantaDoMercadinho.AlturaDoFreezer))
                    {
                        Assert.IsFalse(Sobrepoe(espaco, peca), $"{espaco.Centro} e {peca.Centro}");
                    }

                    foreach (var coluna in planta.ColunasDoVao)
                    {
                        Assert.IsFalse(Sobrepoe(espaco, new Retangulo(coluna, Vector2.one * PlantaDoMercadinho.LarguraDaColuna)),
                            $"{espaco.Centro} e a coluna {coluna}");
                    }
                }
            }

            Conferir(planta.CartazesDaParedeNordeste, Vector2.down, PlantaDoMercadinho.ZDoFimDoVao,
                PlantaDoMercadinho.XDaParedeLesteDoFundo, PlantaDoMercadinho.MetadeDaLargura);
            Conferir(planta.CartazesDaParedeNorte, Vector2.down, PlantaDoMercadinho.ZDaParedeNorte,
                -PlantaDoMercadinho.MetadeDaLargura, planta.Geladeiras[1].Minimo.x);
            Conferir(planta.CartazesDaParedeLeste, Vector2.left, PlantaDoMercadinho.XDaParedeLesteDoFundo,
                PlantaDoMercadinho.ZDoFimDoVao, PlantaDoMercadinho.ZDaParedeNorte);
        }

        private static bool Sobrepoe(Retangulo a, Retangulo b) =>
            a.Minimo.x < b.Maximo.x && b.Minimo.x < a.Maximo.x && a.Minimo.y < b.Maximo.y && b.Minimo.y < a.Maximo.y;

        [Test]
        public void Planta_LugaresDeCadaParede()
        {
            var planta = new PlantaDoMercadinho();
            float Meio(LugarDoCartaz lugar) => lugar.Cantos().Average(canto => canto.x);
            void Iguais(float[] esperados, IEnumerable<LugarDoCartaz> lugares)
            {
                var meios = lugares.Select(Meio).ToArray();
                Assert.AreEqual(esperados.Length, meios.Length);
                for (var i = 0; i < esperados.Length; i++)
                {
                    Assert.AreEqual(esperados[i], meios[i], 0.01f, $"cartaz {i}");
                }
            }

            Iguais(new[] { -9.94f, -8.57f, -7.81f, -7.01f, -6.1f }, planta.CartazesDaParedeNorte);
            Iguais(new[] { 5.15f, 6.717f, 8.283f, 9.85f }, planta.CartazesDaParedeNordeste);
            Assert.AreEqual(7.6f, planta.CartazesDaParedeLeste.Single().Posicao.z, Tolerancia);
        }

        [Test]
        public void Planta_SoOPrimeiroDaParedeNorteETorto_EODaLesteEMenor()
        {
            var planta = new PlantaDoMercadinho();
            var torto = planta.CartazesDaParedeNorte[0];
            var daLeste = planta.CartazesDaParedeLeste.Single();
            Assert.AreEqual(20f, torto.Inclinacao, Tolerancia);
            foreach (var (nome, lugar, _) in MontadorDoMercadinho.CartazesDasParedes(planta))
            {
                var maisBaixo = lugar.Cantos().Min(canto => canto.y);
                if (lugar.Equals(daLeste))
                {
                    Assert.Greater(maisBaixo, PlantaDoMercadinho.AlturaDoFreezer, "acima dos freezers");
                    Assert.AreEqual(MedidasDoCartazDeParede.AlturaDaParede, lugar.Cantos().Max(canto => canto.y), Tolerancia);
                    Assert.That(lugar.Escala, Is.InRange(0.6f, 0.65f));
                    continue;
                }

                Assert.AreEqual(MedidasDoCartazDeParede.FolgaEmbaixo, maisBaixo, Tolerancia, $"{nome}: acima do chão");
                Assert.AreEqual(1f, lugar.Escala, Tolerancia, nome);
                Assert.AreEqual(lugar.Equals(torto) ? 20f : 0f, lugar.Inclinacao, Tolerancia, nome);
            }
        }

        [Test]
        public void Cartazes_NenhumNasParedesDoVao_ComUmaOfertaParaCadaLugar_ENomesDeObjetoDiferentes()
        {
            var planta = new PlantaDoMercadinho();
            var cartazes = MontadorDoMercadinho.CartazesDasParedes(planta);
            CollectionAssert.AreEqual(
                planta.CartazesDaParedeNordeste.Concat(planta.CartazesDaParedeNorte).Concat(planta.CartazesDaParedeLeste),
                cartazes.Select(cartaz => cartaz.Lugar));
            Assert.AreEqual(10, cartazes.Count);
            Assert.AreEqual(10, cartazes.Select(cartaz => cartaz.Nome).Distinct().Count());
            foreach (var (nome, lugar, _) in cartazes)
            {
                // Com uma folga maior que a distância entre um cartaz e a parede dele.
                Assert.IsFalse(planta.ParedesDoVao.Any(parede =>
                    parede.DistanciaAte(new Vector2(lugar.Posicao.x, lugar.Posicao.z)) < 0.2f), $"{nome} numa parede do vão");
            }

            foreach (var (_, _, oferta) in cartazes)
            {
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<OpcaoDeEvolucao>($"Assets/Dados/Evolucao/{oferta}.asset"), oferta);
            }
        }

        // --- Cenas ---

        [Test]
        public void Mercadinho_CartazesNosLugaresDaPlanta_EAvisosEPausaLigados()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var planta = new PlantaDoMercadinho();
                var fonte = MontagemDeTeste.Asset<Font>(CaminhoDaFonte);
                var cartazes = NaCena<CartazDeParede>(cena);
                var daPlanta = MontadorDoMercadinho.CartazesDasParedes(planta);
                Assert.AreEqual(daPlanta.Count, cartazes.Length);
                foreach (var (nome, lugar, oferta) in daPlanta)
                {
                    var cartaz = cartazes.Single(c => c.name == nome);
                    Assert.AreEqual(oferta, cartaz.Oferta.name, nome);
                    Assert.AreEqual(0f, Vector3.Distance(lugar.Posicao, cartaz.transform.position), Tolerancia, nome);
                    Assert.AreEqual(0f, Quaternion.Angle(lugar.Rotacao, cartaz.transform.rotation), 0.05f, nome);
                    Assert.AreEqual(0f, Vector3.Distance(Vector3.one * lugar.Escala, cartaz.transform.lossyScale), Tolerancia, nome);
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
