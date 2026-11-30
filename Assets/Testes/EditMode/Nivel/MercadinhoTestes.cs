using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes do Mercadinho como cena principal: a ordem das cenas no build, o asset de nível igual à planta e os itens
    /// novos das ondas 2 e 3. A Arena, sem nível, continua com o quadrado da <see cref="DefinicaoPartida"/>.
    /// </summary>
    public class MercadinhoTestes
    {
        private const string CenaDaArena = "Assets/Scenes/Arena.unity";

        private static DefinicaoNivel Nivel => MontagemDeTeste.Asset<DefinicaoNivel>(MontadorDoMercadinho.CaminhoDoNivel);

        private static DefinicaoPartida Partida => MontagemDeTeste.Asset<DefinicaoPartida>(MontadorDoMercadinho.CaminhoDaPartida);

        [Test]
        public void Build_MercadinhoPrimeiro_ArenaDepois_ComOsGuidsDasCenas()
        {
            var cenas = EditorBuildSettings.scenes;

            CollectionAssert.AreEqual(new[] { MontadorDoMercadinho.CaminhoDaCena, CenaDaArena }, cenas.Select(cena => cena.path));
            foreach (var cena in cenas)
            {
                Assert.IsTrue(cena.enabled, cena.path);
                Assert.AreEqual(AssetDatabase.AssetPathToGUID(cena.path), cena.guid.ToString(), cena.path);
            }
        }

        [Test]
        public void Cenas_MercadinhoUsaONivel_EAsDuasUsamAPartidaDeTresOndas()
        {
            Assert.AreEqual(3, Partida.Parametros.QuantidadeDeOndas);
            Assert.IsFalse(Partida.EncerrarAoColetarTudo, "a onda vai até o fim do tempo");
            var mercadinho = AssetDatabase.GetDependencies(MontadorDoMercadinho.CaminhoDaCena, true);
            CollectionAssert.Contains(mercadinho, MontadorDoMercadinho.CaminhoDoNivel);
            CollectionAssert.Contains(mercadinho, MontadorDoMercadinho.CaminhoDaPartida);
            CollectionAssert.DoesNotContain(mercadinho, "Assets/Dados/Partida/PartidaTutorial.asset");
            CollectionAssert.Contains(AssetDatabase.GetDependencies(CenaDaArena, true), MontadorDoMercadinho.CaminhoDaPartida);
        }

        [Test]
        public void Nivel_IgualAPlanta()
        {
            var planta = new PlantaDoMercadinho();
            var zonas = new List<Retangulo> { planta.Vao };
            zonas.AddRange(planta.AreasSemItensNovos);

            Iguais(planta.AreaDosItensNovos, Nivel.AreaDosItensNovos);
            Assert.AreEqual(PlantaDoMercadinho.FolgaDosItensNovos, Nivel.FolgaDosItensNovos);
            Assert.AreEqual(zonas.Count, Nivel.ZonasSemItensNovos.Count);
            for (var i = 0; i < zonas.Count; i++)
            {
                Iguais(zonas[i], Nivel.ZonasSemItensNovos[i]);
            }
        }

        [Test]
        public void Cena_ParedesDoVaoIguaisAPlanta_ComColisaoExataBasesEColunas()
        {
            var planta = new PlantaDoMercadinho();
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var objetos = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<Transform>(true)).ToList();
                Assert.AreEqual(planta.ParedesDoVao.Count, objetos.Count(objeto => objeto.name.StartsWith("Mureta_Vao_")));
                for (var i = 0; i < planta.ParedesDoVao.Count; i++)
                {
                    var parede = planta.ParedesDoVao[i];
                    var colisao = objetos.Single(objeto => objeto.name == $"Mureta_Vao_{i + 1}").GetComponent<BoxCollider>();
                    Assert.IsFalse(colisao.isTrigger);
                    var tamanho = Vector3.Scale(colisao.size, colisao.transform.lossyScale);
                    var altura = PlantaDoMercadinho.AlturaDaColisao;
                    Assert.AreEqual(0f, Vector3.Distance(new Vector3(parede.Tamanho.x, altura, parede.Tamanho.y), tamanho), 1e-3f, $"parede {i}");
                    var centro = colisao.transform.TransformPoint(colisao.center);
                    Assert.AreEqual(0f, Vector3.Distance(new Vector3(parede.Centro.x, altura * 0.5f, parede.Centro.y), centro), 1e-3f, $"parede {i}");
                }

                // Só as do sul ficam sobre o vão.
                var bases = objetos.Where(objeto => objeto.name.StartsWith("BaseDaParede_")).ToList();
                CollectionAssert.AreEquivalent(new[] { "BaseDaParede_1", "BaseDaParede_2" }, bases.Select(objeto => objeto.name));
                Assert.IsTrue(bases.All(objeto => objeto.GetComponent<Collider>() == null));

                foreach (var coluna in planta.ColunasDoVao)
                {
                    Assert.AreEqual(1, objetos.Count(objeto => objeto.name == "column" && objeto.parent.name == "Paredes"
                        && Vector3.Distance(objeto.position, new Vector3(coluna.x, 0f, coluna.y)) < 1e-3f), $"coluna em {coluna}");
                }

                Assert.AreEqual(78, objetos.Count(objeto => objeto.GetComponent<PrateleiraSecreta>() != null), "peças que derrubam itens");
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Cena_ParedesEPecasComColisaoAlta_EItensSaindoDoAltoDaPeca()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                // Menos o chão, baixo, e os carrinhos, que andam.
                var colisoes = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<BoxCollider>(true))
                    .Where(colisao => !colisao.isTrigger && colisao.name != "Chao"
                        && colisao.GetComponentInParent<CarrinhoVaiEVem>(true) == null).ToList();
                Assert.AreEqual(100, colisoes.Count);
                foreach (var colisao in colisoes)
                {
                    var nome = colisao.name;
                    Assert.AreEqual(PlantaDoMercadinho.AlturaDaColisao, colisao.size.y * colisao.transform.lossyScale.y, 1e-3f, nome);
                    var embaixo = colisao.center - Vector3.up * (colisao.size.y * 0.5f);
                    Assert.AreEqual(0f, colisao.transform.TransformPoint(embaixo).y, 1e-3f, $"{nome}: apoiada no chão");
                    var peca = colisao.GetComponent<PrateleiraSecreta>();
                    if (peca != null)
                    {
                        Assert.That(new SerializedObject(peca).FindProperty("alturaDaPeca").floatValue, Is.InRange(1f, 1.7f), nome);
                    }
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void ItensNovos_CabemOsDasOndas2E3_MesmoSemColetarNada()
        {
            // Pior caso: no chão, os itens que a cena já tem e todos os da onda 2.
            var inicio = new PlantaDoMercadinho().Inicio;
            var daCena = ItensDaCena();
            Assert.AreEqual(21, daCena.Count, "10 no salão e 11 do outro lado do vão");
            Assert.AreEqual(10, daCena.Count(p => p.y < PlantaDoMercadinho.ZDoInicioDoVao));
            var semEspaco = 0;
            for (var semente = 0; semente < 200; semente++)
            {
                var sorteio = new Random(semente);
                var onda2 = Sortear(14, inicio, daCena, sorteio);
                var onda3 = Sortear(22, inicio, daCena.Concat(onda2).ToList(), sorteio);
                semEspaco += 14 - onda2.Count + 22 - onda3.Count;
                foreach (var p in onda2.Concat(onda3))
                {
                    Assert.IsTrue(PodeFicarEm(p), $"semente {semente}: {p}");
                }
            }

            Assert.AreEqual(0, semEspaco, "itens que não couberam em 200 sorteios");
        }

        [TestCase(2, 14)]
        [TestCase(3, 22)]
        public void ColocarItensDaOnda_ComNivel_UsaAAreaEAFolgaDele(int onda, int esperado)
        {
            var itens = ColocarItens(Nivel, onda);

            Assert.AreEqual(esperado, itens.Count);
            foreach (var p in itens)
            {
                Assert.IsTrue(PodeFicarEm(p), $"{p}");
            }
        }

        [Test]
        public void ColocarItensDaOnda_SemNivelOuSemAreaPropria_UsaOLimiteDaPartida()
        {
            var semArea = ScriptableObject.CreateInstance<DefinicaoNivel>();
            try
            {
                foreach (var nivel in new[] { null, semArea })
                {
                    var itens = ColocarItens(nivel, 3);

                    Assert.AreEqual(22, itens.Count);
                    foreach (var p in itens)
                    {
                        Assert.That(Mathf.Abs(p.x), Is.LessThanOrEqualTo(Partida.LimiteDaArea), $"{p}");
                        Assert.That(Mathf.Abs(p.y), Is.LessThanOrEqualTo(Partida.LimiteDaArea), $"{p}");
                    }
                }
            }
            finally
            {
                Object.DestroyImmediate(semArea);
            }
        }

        /// <summary>Posições dos itens que a cena já tem, lidas sem abrir a cena na Editor.</summary>
        private static List<Vector2> ItensDaCena()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                return cena.GetRootGameObjects()
                    .SelectMany(raiz => raiz.GetComponentsInChildren<CristalColetavel>())
                    .Select(item => new Vector2(item.transform.position.x, item.transform.position.z))
                    .ToList();
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        private static bool PodeFicarEm(Vector2 ponto) =>
            Nivel.AreaDosItensNovos.Contem(ponto) &&
            Nivel.ZonasSemItensNovos.All(zona => zona.DistanciaAte(ponto) >= PlantaDoMercadinho.FolgaDosItensNovos);

        private static List<Vector2> Sortear(int quantidade, Vector2 jogador, IReadOnlyList<Vector2> ocupadas, Random sorteio) =>
            GeradorDePosicoes.Gerar(quantidade, Nivel.AreaDosItensNovos, jogador, ocupadas, Partida.DistanciaMinima, sorteio,
                GeradorDePosicoes.TentativasNaAreaDoNivel, proibidas: Nivel.ZonasSemItensNovos, folga: Nivel.FolgaDosItensNovos);

        private static void Iguais(Retangulo esperado, Retangulo atual)
        {
            Assert.That(Vector2.Distance(esperado.Centro, atual.Centro), Is.LessThan(0.0001f), $"centro {atual.Centro}");
            Assert.That(Vector2.Distance(esperado.Tamanho, atual.Tamanho), Is.LessThan(0.0001f), $"tamanho {atual.Tamanho}");
        }

        /// <summary>Coloca os itens novos da onda, como o jogo faz, e devolve as posições deles no chão.</summary>
        private static List<Vector2> ColocarItens(DefinicaoNivel nivel, int onda)
        {
            var objeto = new GameObject("PartidaDeTeste");
            var grupo = new GameObject("ItensDeTeste");
            var jogador = new GameObject("JogadorDeTeste");
            try
            {
                jogador.transform.position = MontagemDeTeste.Origem;
                var partida = objeto.AddComponent<ControladorDaPartida>();
                MontagemDeTeste.Ligar(partida, "definicao", Partida);
                MontagemDeTeste.Ligar(partida, "jogador", jogador);
                MontagemDeTeste.Ligar(partida, "grupoDeItens", grupo.transform);
                MontagemDeTeste.Ligar(partida, "nivel", nivel);
                MontagemDeTeste.Chamar(partida, "ColocarItensDaOnda", onda);
                return grupo.transform.Cast<Transform>().Select(item => new Vector2(item.position.x, item.position.z)).ToList();
            }
            finally
            {
                Object.DestroyImmediate(objeto);
                Object.DestroyImmediate(grupo);
                Object.DestroyImmediate(jogador);
            }
        }
    }
}
