using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do <see cref="DropDoFaxineiro"/> num nível de teste, com os prefabs de item do jogo: o que cai na morte e
    /// onde cai.
    /// </summary>
    public class DropDoFaxineiroTestes
    {
        private const float Tolerancia = 0.001f;

        private GameObject _raiz;
        private Transform _grupo;
        private GameObject _objeto;
        private VidaDoInimigo _vida;
        private DropDoFaxineiro _drop;
        private DefinicaoNivel _definicaoDoNivel;
        private DefinicaoFaxineiro _definicao;

        [SetUp]
        public void Preparar()
        {
            ZerarQuedas();
            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            _grupo = new GameObject("Cristais").transform;
            _grupo.SetParent(_raiz.transform, false);
            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(nivel, "grupoDeItens", _grupo);

            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset"));
            _objeto = new GameObject("FaxineiroDeTeste");
            _objeto.transform.SetParent(_raiz.transform, false);
            var capsula = _objeto.AddComponent<CapsuleCollider>();
            capsula.radius = 0.22f;
            capsula.height = 0.72f;
            capsula.center = new Vector3(0f, 0.41f, 0f);
            var faxineiro = _objeto.AddComponent<Faxineiro>();
            MontagemDeTeste.Ligar(faxineiro, "definicao", _definicao);
            _drop = _objeto.AddComponent<DropDoFaxineiro>();
            _vida = _objeto.GetComponent<VidaDoInimigo>();
            MontagemDeTeste.Chamar(_vida, "Awake");
            MontagemDeTeste.Chamar(faxineiro, "Awake");
            MontagemDeTeste.Chamar(_drop, "Awake");
            Physics.SyncTransforms();
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_definicaoDoNivel);
            Object.DestroyImmediate(_definicao);
            ZerarQuedas();
        }

        // Fora do Play Mode, a Unity não chama o OnDestroy da queda, que a tiraria da lista.
        private static void ZerarQuedas() =>
            typeof(QuedaDoItem).GetMethod("ZerarContagem", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);

        private List<GameObject> Itens() => _grupo.Cast<Transform>().Select(item => item.gameObject).ToList();

        private static int Contar(IEnumerable<GameObject> itens, string prefixo) => itens.Count(item => item.name.StartsWith(prefixo));

        private Vector2 Centro => new Vector2(_objeto.transform.position.x, _objeto.transform.position.z);

        private static Vector2 NoChao(Vector3 ponto) => new Vector2(ponto.x, ponto.z);

        [Test]
        public void Definicao_DoJogo_UmaCarneEODropAleatorio()
        {
            Assert.AreEqual(1, _definicao.Carnes);
            Assert.IsTrue(_definicao.DropAleatorio);
            Assert.AreEqual(0.5f, _definicao.ChanceDeProduto);
            Assert.AreEqual(2, _definicao.CristaisNoDrop);
        }

        [Test]
        public void Morte_ComProduto_UmaCarneEUmProduto()
        {
            MontagemDeTeste.Definir(_definicao, "chanceDeProduto", 1f);

            _vida.ReceberDano(1f);

            var itens = Itens();
            Assert.AreEqual(2, itens.Count);
            Assert.AreEqual(1, Contar(itens, "Comida_Carne"));
            Assert.AreEqual(1, Contar(itens, "Produto_"));
        }

        [Test]
        public void Morte_SemProduto_UmaCarneEDoisCristais()
        {
            MontagemDeTeste.Definir(_definicao, "chanceDeProduto", 0f);

            _vida.ReceberDano(1f);

            var itens = Itens();
            Assert.AreEqual(3, itens.Count);
            Assert.AreEqual(1, Contar(itens, "Comida_Carne"));
            Assert.AreEqual(2, Contar(itens, "Cristal_Experiencia"));
        }

        [Test]
        public void SemDropAleatorio_SoAsCarnesDaDefinicao()
        {
            MontagemDeTeste.Definir(_definicao, "carnes", 4);
            MontagemDeTeste.Definir(_definicao, "dropAleatorio", false);

            _vida.ReceberDano(1f);

            Assert.AreEqual(4, Contar(Itens(), "Comida_Carne"));
            Assert.AreEqual(4, Itens().Count);
        }

        [Test]
        public void Morto_NaoDerrubaDeNovo()
        {
            _vida.ReceberDano(1f);
            var antes = Itens().Count;

            _vida.ReceberDano(1f);

            Assert.AreEqual(antes, Itens().Count);
        }

        [Test]
        public void Itens_CaemNumaRodaNoChao_ESoSaoColetadosDepois()
        {
            MontagemDeTeste.Definir(_definicao, "carnes", 4);
            MontagemDeTeste.Definir(_definicao, "dropAleatorio", false);

            var criados = _drop.Derrubar();

            var destinos = new List<Vector2>();
            foreach (var item in criados)
            {
                var queda = item.GetComponent<QuedaDoItem>();
                Assert.IsNotNull(queda, $"{item.name} cai em arco");
                Assert.AreEqual(0.8f, queda.Destino.y, Tolerancia, "na altura dos itens");
                Assert.AreEqual(0.5f, Vector2.Distance(Centro, NoChao(queda.Destino)), Tolerancia, "no raio da roda");
                Assert.AreEqual(0.4f, item.transform.position.y, Tolerancia, "sai do meio do faxineiro");
                Assert.IsFalse(item.GetComponent<Collider>().enabled, "não é coletado no ar");
                destinos.Add(NoChao(queda.Destino));
            }

            for (var i = 0; i < destinos.Count; i++)
            {
                for (var k = i + 1; k < destinos.Count; k++)
                {
                    Assert.Greater(Vector2.Distance(destinos[i], destinos[k]), 0.5f, $"itens {i} e {k} separados");
                }
            }
        }

        [Test]
        public void ParedeAoLado_NenhumItemCaiNelaNemAtrasDela()
        {
            MontagemDeTeste.Definir(_definicao, "carnes", 4);
            MontagemDeTeste.Definir(_definicao, "dropAleatorio", false);
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.size = new Vector3(0.2f, 6f, 6f);
            parede.transform.localPosition = new Vector3(0.35f, 0f, 0f);
            Physics.SyncTransforms();

            var criados = _drop.Derrubar();

            Assert.AreEqual(4, criados.Count);
            foreach (var item in criados)
            {
                var destino = item.GetComponent<QuedaDoItem>().Destino;
                Assert.Less(destino.x, parede.bounds.min.x - 0.1f, $"{item.name} do lado de cá da parede, com espaço");
            }
        }

        [Test]
        public void ItemNoVao_NaoCaiLa()
        {
            MontagemDeTeste.Definir(_definicao, "carnes", 4);
            MontagemDeTeste.Definir(_definicao, "dropAleatorio", false);
            // Um vão que cobre tudo a leste do faxineiro.
            var vao = new Retangulo(Centro + new Vector2(1.05f, 0f), new Vector2(2f, 4f));
            MontagemDeTeste.Definir(_definicaoDoNivel, "vaos", new List<Retangulo> { vao });

            foreach (var item in _drop.Derrubar())
            {
                Assert.IsFalse(vao.Contem(NoChao(item.GetComponent<QuedaDoItem>().Destino)), item.name);
            }
        }

        [Test]
        public void SemNivelNoPai_NaoDerrubaNada()
        {
            _objeto.transform.SetParent(null, true);

            Assert.AreEqual(0, _drop.Derrubar().Count);
            Object.DestroyImmediate(_objeto);
        }

        [Test]
        public void SemPrefabDaCarne_AvisaUmaVez_EOsOutrosCaem()
        {
            MontagemDeTeste.Definir(_definicao, "prefabDaCarne", null);
            MontagemDeTeste.Definir(_definicao, "chanceDeProduto", 0f);
            LogAssert.Expect(LogType.Warning, "FaxineiroDeTeste: falta um prefab de item em Faxineiro(Clone); esse item não cai.");

            Assert.AreEqual(2, _drop.Derrubar().Count, "os 2 cristais");
            Assert.AreEqual(2, _drop.Derrubar().Count, "sem avisar de novo");
        }
    }
}
