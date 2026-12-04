using System.Text.RegularExpressions;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Sangue;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Sangue
{
    /// <summary>
    /// Testes do <see cref="MarcasDeSangue"/>: o desenho de cada mancha colado na superfície, a saída do desenho da mais
    /// antiga, o espaço mínimo, quais superfícies podem ser manchadas e os valores inválidos.
    /// </summary>
    public class MarcasDeSangueTestes
    {
        private const string CaminhoDaDefinicao = "Assets/Dados/Sangue/Sangue.asset";
        private const string CaminhoDoMaterial = "Assets/Materiais/ManchaDeSangue.mat";
        private const float Tolerancia = 0.0001f;

        private GameObject _raiz;
        private BoxCollider _parede;
        private DefinicaoSangue _definicao;

        // A face oeste da parede fica em x = origem + 2, virada para -x.
        private Vector3 PontoNaParede(float z = 0f, float y = 0.4f) =>
            MontagemDeTeste.Origem + new Vector3(2f, y, z);

        [SetUp]
        public void Preparar()
        {
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            _parede = new GameObject("Parede").AddComponent<BoxCollider>();
            _parede.transform.SetParent(_raiz.transform, false);
            _parede.transform.localPosition = new Vector3(2.1f, 1f, 0f);
            _parede.size = new Vector3(0.2f, 2f, 6f);
            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoSangue>(CaminhoDaDefinicao));
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_definicao);
        }

        private static void Gravar(Object alvo, string campo, float valor)
        {
            var serializado = new SerializedObject(alvo);
            var propriedade = serializado.FindProperty(campo);
            if (propriedade.propertyType == SerializedPropertyType.Integer)
            {
                propriedade.intValue = (int)valor;
            }
            else
            {
                propriedade.floatValue = valor;
            }

            serializado.ApplyModifiedPropertiesWithoutUndo();
        }

        private MarcasDeSangue Criar(DefinicaoSangue definicao, Material material)
        {
            var objeto = new GameObject("Manchas");
            objeto.transform.SetParent(_raiz.transform, false);
            var marcas = objeto.AddComponent<MarcasDeSangue>();
            MontagemDeTeste.Ligar(marcas, "definicao", definicao);
            MontagemDeTeste.Ligar(marcas, "material", material);
            MontagemDeTeste.Chamar(marcas, "Awake");
            return marcas;
        }

        private MarcasDeSangue Criar() => Criar(_definicao, MontagemDeTeste.Asset<Material>(CaminhoDoMaterial));

        [Test]
        public void Definicao_DoJogo()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoSangue>(CaminhoDaDefinicao);

            Assert.AreEqual(0.6f, definicao.LarguraDoRespingo);
            Assert.AreEqual(1f, definicao.AlcanceDoRespingo);
            Assert.AreEqual(3f, definicao.TempoSujo);
            Assert.AreEqual(0.8f, definicao.LarguraDaManchaDoCarnica);
            Assert.AreEqual(0.4f, definicao.EspacoEntreManchas);
            Assert.AreEqual(150, definicao.MaximoDeManchas);
        }

        [Test]
        public void Material_UsaOShaderDaMancha()
        {
            var material = MontagemDeTeste.Asset<Material>(CaminhoDoMaterial);

            Assert.AreEqual("ColetorDeCristais/ManchaDeSangue", material.shader.name);
            Assert.IsTrue(material.shader.isSupported);
            ColorUtility.TryParseHtmlString("#5A0F14", out var cor);
            var doMaterial = material.GetColor("_Cor");
            Assert.AreEqual(cor.r, doMaterial.r, 0.002f);
            Assert.AreEqual(cor.g, doMaterial.g, 0.002f);
            Assert.AreEqual(cor.b, doMaterial.b, 0.002f);
            Assert.AreEqual(1f, doMaterial.a, 0.002f);
        }

        [Test]
        public void Manchar_CriaODesenhoColadoNaSuperficie()
        {
            var marcas = Criar();

            var mancha = marcas.Manchar(_parede, PontoNaParede(), Vector3.left, 0.6f, 0f);

            Assert.IsNotNull(mancha);
            Assert.AreEqual(0.3f, mancha.Raio, Tolerancia);
            Assert.IsTrue(marcas.TemManchaEm(_parede, PontoNaParede()));
            var desenho = marcas.DesenhoDe(mancha);
            Assert.AreEqual(marcas.transform, desenho.transform.parent);
            Assert.AreEqual(PontoNaParede() + Vector3.left * MarcasDeSangue.Afastamento, desenho.transform.position);
            Assert.AreEqual(0f, Vector3.Distance(Vector3.left, desenho.transform.forward), 0.0001f,
                "o quadrado fica virado para fora da parede");
            Assert.AreEqual(0f, Vector3.Distance(mancha.Tangente, desenho.transform.right), 0.0001f);
            Assert.AreEqual(0.3f * 1.15f, desenho.transform.localScale.x, Tolerancia, "cobre a borda mais larga");
            var renderizador = desenho.GetComponent<MeshRenderer>();
            Assert.AreEqual(MontagemDeTeste.Asset<Material>(CaminhoDoMaterial), renderizador.sharedMaterial);
            Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off, renderizador.shadowCastingMode);
            var bloco = new MaterialPropertyBlock();
            renderizador.GetPropertyBlock(bloco);
            Assert.AreEqual(new Vector4(mancha.Fases.x, mancha.Fases.y, mancha.Fases.z, 0f), bloco.GetVector("_Fases"));
            Assert.AreEqual(0.15f, bloco.GetFloat("_VariacaoDaBorda"), Tolerancia);
            Assert.IsNotNull(desenho.GetComponent<MeshFilter>().sharedMesh);
        }

        [Test]
        public void Cheia_ApagaODesenhoDaMaisAntiga()
        {
            Gravar(_definicao, "maximoDeManchas", 2f);
            var marcas = Criar();
            var primeira = marcas.Manchar(_parede, PontoNaParede(-1f), Vector3.left, 0.6f, 0f);
            marcas.Manchar(_parede, PontoNaParede(0f), Vector3.left, 0.6f, 0f);

            marcas.Manchar(_parede, PontoNaParede(1f), Vector3.left, 0.6f, 0f);

            Assert.IsNull(marcas.DesenhoDe(primeira));
            Assert.AreEqual(2, marcas.transform.childCount);
            Assert.IsFalse(marcas.TemManchaEm(_parede, PontoNaParede(-1f)));
        }

        [Test]
        public void PertoDemais_NaoDesenha()
        {
            var marcas = Criar();
            marcas.Manchar(_parede, PontoNaParede(), Vector3.left, 0.6f, 0.4f);

            Assert.IsNull(marcas.Manchar(_parede, PontoNaParede(0.3f), Vector3.left, 0.6f, 0.4f));

            Assert.AreEqual(1, marcas.transform.childCount);
        }

        [Test]
        public void PodeManchar_SoParedesEMoveisSolidos()
        {
            Assert.IsTrue(MarcasDeSangue.PodeManchar(_parede, Vector3.left));
            Assert.IsTrue(MarcasDeSangue.PodeManchar(_parede, new Vector3(-1f, 0.29f, 0f)), "quase vertical");
            Assert.IsFalse(MarcasDeSangue.PodeManchar(_parede, Vector3.up), "o chão e os tampos não");
            Assert.IsFalse(MarcasDeSangue.PodeManchar(_parede, new Vector3(-1f, 0.5f, 0f)));
            Assert.IsFalse(MarcasDeSangue.PodeManchar(null, Vector3.left));
            Assert.IsFalse(MarcasDeSangue.PodeManchar(_parede, Vector3.zero));

            var inimigo = new GameObject("Inimigo");
            inimigo.transform.SetParent(_raiz.transform, false);
            inimigo.AddComponent<VidaDoInimigo>();
            var doInimigo = new GameObject("Corpo").AddComponent<CapsuleCollider>();
            doInimigo.transform.SetParent(inimigo.transform, false);
            Assert.IsFalse(MarcasDeSangue.PodeManchar(doInimigo, Vector3.left), "inimigo");

            var carrinho = new GameObject("Carrinho");
            carrinho.transform.SetParent(_raiz.transform, false);
            carrinho.AddComponent<CarrinhoVaiEVem>();
            Assert.IsFalse(MarcasDeSangue.PodeManchar(carrinho.GetComponent<BoxCollider>(), Vector3.left), "carrinho");

            var carnica = new GameObject("Carnica");
            carnica.transform.SetParent(_raiz.transform, false);
            Assert.IsFalse(MarcasDeSangue.PodeManchar(carnica.AddComponent<CharacterController>(), Vector3.left));

            var gatilho = new GameObject("Gatilho").AddComponent<BoxCollider>();
            gatilho.transform.SetParent(_raiz.transform, false);
            gatilho.isTrigger = true;
            Assert.IsFalse(MarcasDeSangue.PodeManchar(gatilho, Vector3.left), "gatilho");

            _parede.enabled = false;
            Assert.IsFalse(MarcasDeSangue.PodeManchar(_parede, Vector3.left), "colisor desligado");
        }

        [Test]
        public void Manchar_SuperficieQueNaoPode_NaoFazNada()
        {
            var marcas = Criar();

            Assert.IsNull(marcas.Manchar(_parede, PontoNaParede(), Vector3.up, 0.6f, 0f));
            Assert.IsNull(marcas.Manchar(_parede, PontoNaParede(), Vector3.left, 0f, 0f), "largura inválida");
            Assert.IsEmpty(marcas.Manchas.Manchas);
            Assert.AreEqual(0, marcas.transform.childCount);
        }

        [Test]
        public void SemDefinicaoOuMaterial_RegistraErro_ENaoMancha()
        {
            LogAssert.Expect(LogType.Error, new Regex("falta a definição do sangue ou o material das manchas"));
            var marcas = Criar(_definicao, null);

            Assert.IsFalse(marcas.enabled);
            Assert.IsNull(marcas.Manchas);
            Assert.IsNull(marcas.Manchar(_parede, PontoNaParede(), Vector3.left, 0.6f, 0f));
            Assert.IsFalse(marcas.TemManchaEm(_parede, PontoNaParede()));
        }

        [Test]
        public void ValorInvalido_RegistraErro_ENaoMancha()
        {
            Gravar(_definicao, "tempoSujo", -1f);
            LogAssert.Expect(LogType.Error, new Regex("valores das manchas inválidos"));

            var marcas = Criar();

            Assert.IsFalse(marcas.enabled);
            Assert.IsNull(marcas.Manchar(_parede, PontoNaParede(), Vector3.left, 0.6f, 0f));
        }
    }
}
