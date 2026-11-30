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
        public void Planta_NaFrenteDaParedeCerta_SemEntrarEmPecasNemColunas(float largura)
        {
            var planta = new PlantaDoMercadinho(largura);
            void Conferir(IReadOnlyList<LugarDoCartaz> lugares, Vector2 frente, float daParede, float inicio, float fim)
            {
                // Ao longo da parede: x nas viradas para o sul e z nas viradas para o oeste.
                var paraOSul = frente == Vector2.down;
                foreach (var lugar in lugares)
                {
                    var olhando = lugar.Rotacao * Vector3.back;
                    Assert.AreEqual(0f, Vector3.Distance(new Vector3(frente.x, 0f, frente.y), olhando), Tolerancia);
                    var cantos = lugar.Cantos();
                    foreach (var canto in cantos)
                    {
                        Assert.AreEqual(MedidasDoCartazDeParede.DistanciaDaCamada(lugar.Camada),
                            daParede - (paraOSul ? canto.z : canto.x), Tolerancia, "distância da parede");
                    }

                    var minimo = cantos.Min(canto => paraOSul ? canto.x : canto.z);
                    var maximo = cantos.Max(canto => paraOSul ? canto.x : canto.z);
                    Assert.GreaterOrEqual(minimo, inicio);
                    Assert.LessOrEqual(maximo, fim);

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

                    foreach (var coluna in planta.ColunasInternas)
                    {
                        Assert.IsFalse(Sobrepoe(espaco, new Retangulo(coluna, Vector2.one * PlantaDoMercadinho.LarguraDaColuna)),
                            $"{espaco.Centro} e a coluna {coluna}");
                    }
                }
            }

            Conferir(planta.CartazesDaParedeNordeste, Vector2.down, PlantaDoMercadinho.ZDoFundo,
                planta.ParedesInternas[2].Minimo.x, planta.PortaDoBanheiro.x);
            Conferir(planta.CartazesDaParedeNorte, Vector2.down, PlantaDoMercadinho.ZDaParedeNorte,
                -PlantaDoMercadinho.MetadeDaLargura, planta.Geladeiras[1].Minimo.x);
            Conferir(planta.CartazesDaParedeLeste, Vector2.left, PlantaDoMercadinho.XDaParedeLesteDoFundo,
                planta.ParedesInternas[4].Minimo.y, PlantaDoMercadinho.ZDaParedeNorte);
            Conferir(planta.CartazesDaEntradaDoFundo, Vector2.down, PlantaDoMercadinho.ZDoFundo,
                planta.ParedesInternas[0].Minimo.x, planta.EntradaDoFundo.x);
        }

        private static bool Sobrepoe(Retangulo a, Retangulo b) =>
            a.Minimo.x < b.Maximo.x && b.Minimo.x < a.Maximo.x && a.Minimo.y < b.Maximo.y && b.Minimo.y < a.Maximo.y;

        [Test]
        public void Planta_LugaresDeCadaParede()
        {
            var planta = new PlantaDoMercadinho();
            void Iguais(IReadOnlyList<LugarDoCartaz> lugares, params (float X, float Inclinacao, float Escala, float Baixo, int Camada)[] esperados)
            {
                Assert.AreEqual(esperados.Length, lugares.Count);
                for (var i = 0; i < esperados.Length; i++)
                {
                    var cantos = lugares[i].Cantos();
                    Assert.AreEqual(esperados[i].X, cantos.Average(canto => canto.x), Tolerancia, $"meio do cartaz {i}");
                    Assert.AreEqual(esperados[i].Inclinacao, lugares[i].Inclinacao, Tolerancia, $"cartaz {i}");
                    Assert.AreEqual(esperados[i].Escala, lugares[i].Escala, Tolerancia, $"cartaz {i}");
                    Assert.AreEqual(esperados[i].Baixo, cantos.Min(canto => canto.y), Tolerancia, $"ponto mais baixo do cartaz {i}");
                    Assert.AreEqual(esperados[i].Camada, lugares[i].Camada, $"cartaz {i}");
                }
            }

            Iguais(planta.CartazesDaParedeNorte, (-10.15f, 12f, 0.93f, 0.14f, 0), (-9.05f, -5f, 0.96f, 0.16f, 0),
                (-7.72f, 9f, 0.95f, 0.15f, 0), (-7.22f, -11f, 0.92f, 0.16f, 1), (-5.55f, 6f, 0.9f, 0.17f, 0));
            Iguais(planta.CartazesDaParedeNordeste, (4.42f, 8f, 0.9f, 0.16f, 0), (4.9f, -10f, 0.88f, 0.15f, 1));
            Iguais(planta.CartazesDaEntradaDoFundo, (-6.35f, -13f, 0.92f, 0.14f, 0), (-3.45f, 4f, 1f, 0.13f, 0));
            var leste = planta.CartazesDaParedeLeste.Single();
            Assert.AreEqual(7.6f, leste.Cantos().Average(canto => canto.z), Tolerancia);
            Assert.AreEqual(4f, leste.Inclinacao, Tolerancia);
            Assert.AreEqual(0.71f, leste.Escala, 0.005f);
        }

        [Test]
        public void Planta_TodosTortos_EntreOChaoEOTopoDaParede()
        {
            var planta = new PlantaDoMercadinho();
            var daLeste = planta.CartazesDaParedeLeste.Single();
            foreach (var (nome, lugar, _) in MontadorDoMercadinho.CartazesDasParedes(planta))
            {
                var alturas = lugar.Cantos().Select(canto => canto.y).ToList();
                Assert.GreaterOrEqual(Mathf.Abs(lugar.Inclinacao), 4f, nome);
                Assert.LessOrEqual(alturas.Max(), MedidasDoCartazDeParede.AlturaDaParede + Tolerancia, $"{nome}: topo da parede");
                if (lugar.Equals(daLeste))
                {
                    Assert.AreEqual(PlantaDoMercadinho.AlturaDoFreezer + MedidasDoCartazDeParede.FolgaEmbaixo, alturas.Min(), Tolerancia, nome);
                }
                else
                {
                    Assert.That(alturas.Min(), Is.InRange(0.13f - Tolerancia, 0.17f + Tolerancia), $"{nome}: acima do chão");
                }
            }
        }

        [Test]
        public void Planta_SoAsDuplasSeSobrepoem_SemCobrirPrecosNemAImagemDeTras()
        {
            var planta = new PlantaDoMercadinho();
            var paredes = new[]
            {
                planta.CartazesDaParedeNordeste, planta.CartazesDaParedeNorte, planta.CartazesDaParedeLeste, planta.CartazesDaEntradaDoFundo,
            };
            var duplas = new List<(LugarDoCartaz Atras, LugarDoCartaz Frente)>();
            foreach (var parede in paredes)
            {
                for (var i = 0; i < parede.Count; i++)
                {
                    for (var j = i + 1; j < parede.Count; j++)
                    {
                        if (SeCruzam(Trecho(parede[i], 0f, 240f), Trecho(parede[j], 0f, 240f)))
                        {
                            Assert.AreNotEqual(parede[i].Camada, parede[j].Camada, "cada um numa camada");
                            duplas.Add(parede[i].Camada < parede[j].Camada ? (parede[i], parede[j]) : (parede[j], parede[i]));
                        }
                    }
                }
            }

            CollectionAssert.AreEquivalent(new[]
            {
                (planta.CartazesDaParedeNordeste[0], planta.CartazesDaParedeNordeste[1]),
                (planta.CartazesDaParedeNorte[2], planta.CartazesDaParedeNorte[3]),
            }, duplas);
            foreach (var (atras, frente) in duplas)
            {
                // O cartaz da frente não tem nada na frente dele: basta conferir o de trás. As alturas são as do desenho,
                // de baixo para cima.
                var daFrente = Trecho(frente, 0f, 240f);
                Assert.IsFalse(SeCruzam(Trecho(atras, 6f, 72f), daFrente), $"preço do cartaz em {atras.Posicao}");
                Assert.IsFalse(SeCruzam(Trecho(atras, 72f, 164f, 12f), daFrente), $"imagem do cartaz em {atras.Posicao}");
            }
        }

        /// <summary>
        /// Os cantos de uma faixa do cartaz, vistos de frente. As alturas e a margem dos lados são as do desenho, em
        /// unidades do Canvas, com as alturas contadas a partir da base.
        /// </summary>
        private static Vector2[] Trecho(LugarDoCartaz lugar, float baixo, float cima, float margem = 0f)
        {
            var lado = MedidasDoCartazDeParede.LarguraDoDesenho * 0.5f - margem;
            var direita = Quaternion.Euler(0f, lugar.Giro, 0f) * Vector3.right;
            return new[] { new Vector2(-lado, baixo), new Vector2(lado, baixo), new Vector2(lado, cima), new Vector2(-lado, cima) }
                .Select(canto => lugar.Posicao + lugar.Rotacao * ((Vector3)canto * (lugar.Escala / MedidasDoCartazDeParede.UnidadesPorMetro)))
                .Select(canto => new Vector2(Vector3.Dot(canto, direita), canto.y)).ToArray();
        }

        /// <summary>
        /// Indica se dois quadriláteros convexos se cruzam: só não se cruzam quando há uma linha, na direção de um dos
        /// lados, que separa os dois.
        /// </summary>
        private static bool SeCruzam(Vector2[] a, Vector2[] b)
        {
            foreach (var forma in new[] { a, b })
            {
                for (var i = 0; i < forma.Length; i++)
                {
                    var lado = forma[(i + 1) % forma.Length] - forma[i];
                    var eixo = new Vector2(-lado.y, lado.x);
                    if (a.Max(p => Vector2.Dot(p, eixo)) <= b.Min(p => Vector2.Dot(p, eixo))
                        || b.Max(p => Vector2.Dot(p, eixo)) <= a.Min(p => Vector2.Dot(p, eixo)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        [Test]
        public void Cartazes_UmaOfertaParaCadaLugar_ENomesDeObjetoDiferentes()
        {
            var planta = new PlantaDoMercadinho();
            var cartazes = MontadorDoMercadinho.CartazesDasParedes(planta);
            CollectionAssert.AreEqual(
                planta.CartazesDaParedeNordeste.Concat(planta.CartazesDaParedeNorte).Concat(planta.CartazesDaParedeLeste)
                    .Concat(planta.CartazesDaEntradaDoFundo),
                cartazes.Select(cartaz => cartaz.Lugar));
            CollectionAssert.AreEqual(new[]
            {
                "Cartaz_Carne_Nordeste", "Cartaz_Coxa_Nordeste", "Cartaz_Cafe_Norte", "Cartaz_Rosquinha_Norte",
                "Cartaz_Refrigerante_Norte", "Cartaz_Pao_Norte", "Cartaz_Peixe_Norte", "Cartaz_Carne_Leste",
                "Cartaz_Peixe_EntradaDoFundo", "Cartaz_Pao_EntradaDoFundo",
            }, cartazes.Select(cartaz => cartaz.Nome));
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
