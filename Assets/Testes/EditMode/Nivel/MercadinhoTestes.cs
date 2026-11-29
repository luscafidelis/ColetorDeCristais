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
