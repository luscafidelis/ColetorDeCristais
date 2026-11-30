using System.Reflection;
using System.Text.RegularExpressions;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes da <see cref="PrateleiraSecreta"/>: qual item cai e onde ele pode cair. A cena é montada com objetos
    /// temporários, longe dos objetos da cena aberta na Editor.
    /// </summary>
    /// <remarks>
    /// A peça tem 2 m de largura (x) e 1 m de fundo (z), e o personagem bate na frente dela, virada para o sul. O item
    /// cai direto no chão (sem a animação da queda), a 0,8 m da frente e a até 1,5 m para o lado.
    /// </remarks>
    public class PrateleiraSecretaTestes
    {
        private const float Tolerancia = 0.001f;
        private static readonly Vector3 Origem = new Vector3(5000f, 0f, 5000f);
        private static readonly Vector3 Personagem = new Vector3(0f, 1f, -0.8f);

        private GameObject _raiz;
        private GameObject _jogador;
        private GameObject _doNivel;
        private GameObject _daPeca;
        private DefinicaoNivel _definicao;
        private PrateleiraSecreta _peca;

        [SetUp]
        public void Preparar()
        {
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = Origem;
            _raiz.SetActive(false);
            _doNivel = Item("ItemDoNivel");
            _daPeca = Item("ItemDaPeca");
            _jogador = new GameObject("JogadorDeTeste");
            _jogador.transform.position = Origem + Personagem;
            _jogador.AddComponent<CharacterController>();

            _definicao = ScriptableObject.CreateInstance<DefinicaoNivel>();
            var valores = new SerializedObject(_definicao);
            valores.FindProperty("duracaoDaQuedaDoProduto").floatValue = 0f;
            Preencher(valores.FindProperty("produtos"), _doNivel);
            valores.ApplyModifiedPropertiesWithoutUndo();

            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            var ligacoes = new SerializedObject(nivel);
            ligacoes.FindProperty("definicao").objectReferenceValue = _definicao;
            ligacoes.FindProperty("jogador").objectReferenceValue = _jogador;
            ligacoes.FindProperty("grupoDeItens").objectReferenceValue = _raiz.transform;
            ligacoes.ApplyModifiedPropertiesWithoutUndo();

            _peca = Bloco("Peca", Vector3.zero, new Vector3(2f, 2f, 1f)).AddComponent<PrateleiraSecreta>();
            _raiz.SetActive(true);

            // Fora do Play Mode, a Unity não chama o Awake destes componentes.
            ChamarAwake(nivel);
            ChamarAwake(_peca);
            Physics.SyncTransforms();
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_doNivel);
            Object.DestroyImmediate(_daPeca);
            Object.DestroyImmediate(_definicao);
        }

        private static GameObject Item(string nome)
        {
            var item = new GameObject(nome);
            item.transform.position = Origem + new Vector3(100f, 0f, 100f);
            item.AddComponent<SphereCollider>().isTrigger = true;
            return item;
        }

        private static void Preencher(SerializedProperty lista, params GameObject[] itens)
        {
            lista.arraySize = itens.Length;
            for (var i = 0; i < itens.Length; i++)
            {
                lista.GetArrayElementAtIndex(i).objectReferenceValue = itens[i];
            }
        }

        private static void ChamarAwake(MonoBehaviour componente) => Chamar(componente, "Awake");

        private static void Chamar(MonoBehaviour componente, string nome)
        {
            var metodo = componente.GetType().GetMethod(nome, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(metodo, $"{componente.GetType().Name} sem {nome}");
            metodo.Invoke(componente, null);
        }

        /// <summary>Uma caixa apoiada no chão, com a posição em relação ao centro da peça.</summary>
        private GameObject Bloco(string nome, Vector3 posicao, Vector3 tamanho)
        {
            var bloco = new GameObject(nome);
            bloco.transform.SetParent(_raiz.transform, false);
            bloco.transform.localPosition = posicao + Vector3.up * (tamanho.y * 0.5f);
            bloco.AddComponent<BoxCollider>().size = tamanho;
            Physics.SyncTransforms();
            return bloco;
        }

        private void DefinirVao(Vector2 centro, Vector2 tamanho)
        {
            var valores = new SerializedObject(_definicao);
            var vaos = valores.FindProperty("vaos");
            vaos.arraySize = 1;
            vaos.GetArrayElementAtIndex(0).FindPropertyRelative("centro").vector2Value = new Vector2(Origem.x, Origem.z) + centro;
            vaos.GetArrayElementAtIndex(0).FindPropertyRelative("tamanho").vector2Value = tamanho;
            valores.ApplyModifiedPropertiesWithoutUndo();
        }

        private GameObject Bater(bool emInvestida = true) => _peca.ReceberBatida(Origem + Personagem, emInvestida);

        private static Vector3 Relativa(GameObject item) => item.transform.position - Origem;

        [Test]
        public void SemObstaculo_CaiNaFrente_ParaOLado_UmaVezSo()
        {
            Assert.IsNull(Bater(false), "andando, não derruba");

            var item = Bater();

            Assert.IsNotNull(item);
            Assert.AreEqual(-1.3f, Relativa(item).z, Tolerancia, "a 0,8 m da frente");
            Assert.AreEqual(1.5f, Mathf.Abs(Relativa(item).x), Tolerancia, "a 1,5 m para o lado");
            Assert.AreEqual(0.8f, Relativa(item).y, Tolerancia);
            Assert.IsTrue(_peca.Derrubou);
            Assert.IsNull(Bater(), "uma vez só");
        }

        [TestCase(0f, 6f)]
        [TestCase(1.42f, 1.42f)]
        public void ColisaoMaisAltaQueAPeca_OProdutoSaiDoAltoDaPeca(float alturaDaPeca, float esperada)
        {
            var colisao = _peca.GetComponent<BoxCollider>();
            colisao.center = Vector3.up * 2f;
            colisao.size = new Vector3(2f, 6f, 1f);
            Physics.SyncTransforms();
            var daPeca = new SerializedObject(_peca);
            daPeca.FindProperty("alturaDaPeca").floatValue = alturaDaPeca;
            daPeca.ApplyModifiedPropertiesWithoutUndo();
            var valores = new SerializedObject(_definicao);
            valores.FindProperty("duracaoDaQuedaDoProduto").floatValue = 0.4f;
            valores.ApplyModifiedPropertiesWithoutUndo();

            var item = Bater();
            var queda = item.GetComponent<QuedaDoItem>();
            try
            {
                Assert.AreEqual(esperada, Relativa(item).y, Tolerancia);
                Assert.AreEqual(0.8f, queda.Destino.y - Origem.y, Tolerancia, "o lugar no chão não muda");
            }
            finally
            {
                // Fora do Play Mode, a Unity não chama o OnDestroy, que tira o item da lista dos que estão caindo.
                Chamar(queda, "OnDestroy");
            }
        }

        [Test]
        public void SemListaPropria_UsaADoNivel()
        {
            StringAssert.StartsWith("ItemDoNivel", Bater().name);
        }

        [Test]
        public void ComListaPropria_UsaADaPeca()
        {
            var valores = new SerializedObject(_peca);
            Preencher(valores.FindProperty("produtos"), _daPeca);
            valores.ApplyModifiedPropertiesWithoutUndo();

            StringAssert.StartsWith("ItemDaPeca", Bater().name);
        }

        [Test]
        public void SemProdutos_AvisaUmaVez_ENaoGastaAPeca()
        {
            var valores = new SerializedObject(_definicao);
            valores.FindProperty("produtos").arraySize = 0;
            valores.ApplyModifiedPropertiesWithoutUndo();
            LogAssert.Expect(LogType.Warning, new Regex("não têm o produto"));

            Assert.IsNull(Bater());
            Assert.IsNull(Bater());
            Assert.IsFalse(_peca.Derrubou);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void VaoNaFrente_NaoCai_EAPecaContinuaDisponivel()
        {
            DefinirVao(new Vector2(0f, -2.5f), new Vector2(20f, 3f));

            Assert.IsNull(Bater());
            Assert.IsFalse(_peca.Derrubou, "a batida não gastou a peça");

            // Pelo outro lado, longe do vão, a mesma peça derruba.
            var item = _peca.ReceberBatida(Origem + new Vector3(0f, 1f, 0.8f), true);
            Assert.IsNotNull(item);
            Assert.AreEqual(1.3f, Relativa(item).z, Tolerancia);
        }

        [TestCase(1f)]
        [TestCase(-1f)]
        public void PecaDeUmLado_CaiDoOutro(float lado)
        {
            Bloco("Vizinha", new Vector3(lado * 1.6f, 0f, -1.3f), new Vector3(1.6f, 2f, 1f));

            var item = Bater();

            Assert.IsNotNull(item);
            Assert.AreEqual(-lado * 1.5f, Relativa(item).x, Tolerancia);
        }

        [Test]
        public void PoucoEspaco_CaiMaisPerto()
        {
            // Livre até 1,4 m de cada lado: com 0,4 m de folga, só cabe a menor distância (0,9 m).
            Bloco("Oeste", new Vector3(-1.9f, 0f, -1.3f), new Vector3(1f, 2f, 1f));
            Bloco("Leste", new Vector3(1.9f, 0f, -1.3f), new Vector3(1f, 2f, 1f));

            var item = Bater();

            Assert.IsNotNull(item);
            Assert.AreEqual(0.9f, Mathf.Abs(Relativa(item).x), Tolerancia);
        }

        [Test]
        public void SemEspaco_NaoCai_EDepoisDeAbrirCai()
        {
            var parede = Bloco("Parede", new Vector3(0f, 0f, -1.6f), new Vector3(6f, 2f, 0.4f));

            Assert.IsNull(Bater(), "nenhum lugar livre");
            Assert.IsFalse(_peca.Derrubou);

            Object.DestroyImmediate(parede);
            Physics.SyncTransforms();
            Assert.IsNotNull(Bater(), "a peça continuava disponível");
        }

        [Test]
        public void AtrasDeUmaParedeFina_NaoCai()
        {
            // Duas paredes finas entre o personagem e os lugares: há espaço em volta deles, mas não dá para chegar lá.
            Bloco("Oeste", new Vector3(-0.35f, 0f, -1f), new Vector3(0.05f, 2f, 4f));
            Bloco("Leste", new Vector3(0.35f, 0f, -1f), new Vector3(0.05f, 2f, 4f));

            Assert.IsNull(Bater());
            Assert.IsFalse(_peca.Derrubou);
        }

        [Test]
        public void CarrinhoTriggerEJogador_NaoSaoObstaculos()
        {
            var tamanho = new Vector3(0.8f, 2f, 0.8f);
            Bloco("Carrinho", new Vector3(1.5f, 0f, -1.3f), tamanho).AddComponent<CarrinhoVaiEVem>();
            Bloco("Item", new Vector3(-1.5f, 0f, -1.3f), tamanho).GetComponent<BoxCollider>().isTrigger = true;
            var doJogador = Bloco("ParteDoJogador", new Vector3(0f, 0f, -1.3f), new Vector3(6f, 2f, 0.2f));
            doJogador.transform.SetParent(_jogador.transform, true);
            Physics.SyncTransforms();

            var item = Bater();

            Assert.IsNotNull(item);
            Assert.AreEqual(1.5f, Mathf.Abs(Relativa(item).x), Tolerancia, "a distância cheia");
        }

        [Test]
        public void PecaGirada_UsaAFrenteGirada_ENaoOsLimites()
        {
            const float giro = 30f;
            _peca.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            Physics.SyncTransforms();
            var rotacao = Quaternion.Euler(0f, giro, 0f);

            var item = _peca.ReceberBatida(Origem + rotacao * Personagem, true);

            Assert.IsNotNull(item);
            var nosEixosDaPeca = Quaternion.Inverse(rotacao) * Relativa(item);
            Assert.AreEqual(-1.3f, nosEixosDaPeca.z, Tolerancia);
            Assert.AreEqual(1.5f, Mathf.Abs(nosEixosDaPeca.x), Tolerancia);
        }

        [TestCase("Produto_Pao", "pao", "Pão", 1)]
        [TestCase("Produto_Tomate", "tomate", "Tomate", 0)]
        [TestCase("Produto_Picole", "picole", "Picolé", 0)]
        public void ItensPorTema_TemDefinicao_Efeitos_Atracao_EContorno(string prefab, string identificador, string nome, int efeitos)
        {
            var item = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{prefab}.prefab");
            Assert.IsNotNull(item, prefab);
            var definicao = item.GetComponent<CristalColetavel>().Definicao;

            Assert.AreEqual(identificador, definicao.Identificador);
            Assert.AreEqual(nome, definicao.NomeExibicao);
            Assert.AreEqual(efeitos, definicao.Efeitos.Count, "efeitos");
            Assert.AreEqual(AtracaoDoIma.Reduzida, definicao.AtracaoDoIma);
            Assert.IsNotNull(item.GetComponentInChildren<ColetorDeCristais.Contorno.ContornoDoObjeto>(true), "contorno");
            Assert.IsTrue(item.GetComponent<Collider>().isTrigger);
        }
    }
}
