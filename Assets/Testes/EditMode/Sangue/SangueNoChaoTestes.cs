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
    /// Testes do <see cref="SangueNoChao"/>: o plano rente ao chão, as poças passadas ao material, o desenho só com poças,
    /// os valores inválidos e o asset e o shader do jogo.
    /// </summary>
    public class SangueNoChaoTestes
    {
        private const string CaminhoDaDefinicao = "Assets/Dados/Sangue/Sangue.asset";
        private const string CaminhoDoMaterial = "Assets/Materiais/SangueNoChao.mat";
        private const float Tolerancia = 0.0001f;

        private GameObject _objeto;
        private DefinicaoSangue _definicao;

        [SetUp]
        public void Preparar()
        {
            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoSangue>(CaminhoDaDefinicao));
        }

        [TearDown]
        public void Limpar()
        {
            if (_objeto != null)
            {
                var malha = _objeto.GetComponent<MeshFilter>().sharedMesh;
                Object.DestroyImmediate(_objeto);
                if (malha != null)
                {
                    Object.DestroyImmediate(malha);
                }
            }

            Object.DestroyImmediate(_definicao);
        }

        private SangueNoChao Criar(DefinicaoSangue definicao, Retangulo area, float altura = 0.01f) =>
            Criar(definicao, area.Centro, area.Tamanho, altura);

        // A área vai direto para o campo serializado: o construtor do Retangulo recusa tamanhos inválidos.
        private SangueNoChao Criar(DefinicaoSangue definicao, Vector2 centro, Vector2 tamanho, float altura = 0.01f)
        {
            _objeto = new GameObject("SangueDeTeste");
            _objeto.transform.position = MontagemDeTeste.Origem;
            var sangue = _objeto.AddComponent<SangueNoChao>();
            MontagemDeTeste.Ligar(sangue, "definicao", definicao);
            var serializado = new SerializedObject(sangue);
            serializado.FindProperty("area").FindPropertyRelative("centro").vector2Value = centro;
            serializado.FindProperty("area").FindPropertyRelative("tamanho").vector2Value = tamanho;
            serializado.FindProperty("altura").floatValue = altura;
            serializado.ApplyModifiedPropertiesWithoutUndo();
            MontagemDeTeste.Chamar(sangue, "Awake");
            return sangue;
        }

        private static Retangulo AreaDeTeste =>
            new Retangulo(new Vector2(MontagemDeTeste.Origem.x, MontagemDeTeste.Origem.z), new Vector2(20f, 10f));

        private MaterialPropertyBlock Bloco()
        {
            var bloco = new MaterialPropertyBlock();
            _objeto.GetComponent<MeshRenderer>().GetPropertyBlock(bloco);
            return bloco;
        }

        [Test]
        public void Definicao_DoJogo()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoSangue>(CaminhoDaDefinicao);

            Assert.AreEqual(1.2f, definicao.LarguraDaPoca);
            Assert.AreEqual(4f, definicao.RitmoDaRecargaNaPoca);
            Assert.AreEqual(6f, definicao.AceleracaoNaPoca);
            Assert.AreEqual(0.5f, definicao.LimpezaPorSegundo);
            Assert.AreEqual(0.5f, definicao.Parametros.LimpezaPorSegundo);
            Assert.AreEqual(0.15f, definicao.VariacaoDaBorda);
            Assert.AreEqual(0.5f, definicao.FolgaDaUniao);
            Assert.AreEqual(0.5f, definicao.TempoParaEspalhar);
            Assert.IsTrue(definicao.Parametros.Valido);
        }

        [Test]
        public void Material_DoJogo_UsaOShaderDoSangue_SemErros()
        {
            var material = MontagemDeTeste.Asset<Material>(CaminhoDoMaterial);

            Assert.AreEqual("ColetorDeCristais/SangueNoChao", material.shader.name);
            Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader));
            var cor = material.GetColor("_Cor");
            Assert.AreEqual(new Color32(0x5A, 0x0F, 0x14, 0xFF), (Color32)cor, "a cor Sangue da paleta");
        }

        [Test]
        public void Plano_CobreAArea_NaAltura_ViradoParaCima()
        {
            Criar(_definicao, AreaDeTeste, 0.01f);
            var malha = _objeto.GetComponent<MeshFilter>().sharedMesh;

            Assert.AreEqual(4, malha.vertexCount);
            var limites = new Bounds();
            for (var i = 0; i < malha.vertexCount; i++)
            {
                var ponto = _objeto.transform.TransformPoint(malha.vertices[i]);
                Assert.AreEqual(0.01f, ponto.y, Tolerancia);
                if (i == 0)
                {
                    limites = new Bounds(ponto, Vector3.zero);
                }
                else
                {
                    limites.Encapsulate(ponto);
                }
            }

            Assert.AreEqual(20f, limites.size.x, Tolerancia);
            Assert.AreEqual(10f, limites.size.z, Tolerancia);
            Assert.AreEqual(MontagemDeTeste.Origem.x, limites.center.x, Tolerancia);
            Assert.AreEqual(MontagemDeTeste.Origem.z, limites.center.z, Tolerancia);
            Assert.AreEqual(Vector3.up, Vector3.Cross(malha.vertices[1] - malha.vertices[0], malha.vertices[2] - malha.vertices[0]).normalized);
        }

        [Test]
        public void SemPocas_DesenhoDesligado()
        {
            Criar(_definicao, AreaDeTeste);

            Assert.IsFalse(_objeto.GetComponent<MeshRenderer>().enabled);
            Assert.IsEmpty(_objeto.GetComponent<SangueNoChao>().Campo.Pocas);
        }

        [Test]
        public void CriarPoca_LigaODesenho_EPassaAsPocasAoMaterial()
        {
            var sangue = Criar(_definicao, AreaDeTeste);
            var lugar = MontagemDeTeste.Origem + new Vector3(2f, 0.7f, -1f);

            var poca = sangue.CriarPoca(lugar, 2f, 11);

            Assert.IsTrue(_objeto.GetComponent<MeshRenderer>().enabled);
            Assert.AreEqual(new Vector2(lugar.x, lugar.z), poca.Centro);
            Assert.AreEqual(1.2f, poca.RaioAlvo, Tolerancia);
            var bloco = Bloco();
            Assert.AreEqual(1f, bloco.GetFloat("_QuantidadeDePocas"));
            Assert.AreEqual(sangue.Campo.Parametros.Suporte, bloco.GetFloat("_Suporte"), Tolerancia);
            Assert.AreEqual(0.15f, bloco.GetFloat("_VariacaoDaBorda"), Tolerancia);
            var pocas = bloco.GetVectorArray("_Pocas");
            Assert.AreEqual(CampoDeSangue.MaximoDePocas, pocas.Length);
            Assert.AreEqual(new Vector4(lugar.x, lugar.z, poca.Raio, 0f), pocas[0]);
            var fases = bloco.GetVectorArray("_Fases");
            Assert.AreEqual(new Vector4(poca.Fases.x, poca.Fases.y, poca.Fases.z, 0f), fases[0]);
            Assert.AreEqual(Vector4.zero, pocas[1]);
        }

        [Test]
        public void CriarPoca_EscalaInvalida_ContaComoUm()
        {
            var sangue = Criar(_definicao, AreaDeTeste);

            Assert.AreEqual(0.6f, sangue.CriarPoca(MontagemDeTeste.Origem, 0f, 1).RaioAlvo, Tolerancia);
            Assert.AreEqual(0.6f, sangue.CriarPoca(MontagemDeTeste.Origem, float.NaN, 2).RaioAlvo, Tolerancia);
        }

        private static void Gravar(Object alvo, string campo, float valor)
        {
            var serializado = new SerializedObject(alvo);
            serializado.FindProperty(campo).floatValue = valor;
            serializado.ApplyModifiedPropertiesWithoutUndo();
        }

        [Test]
        public void Limpar_UsaALimpezaDoAsset_EAtualizaOMaterial()
        {
            Gravar(_definicao, "tempoParaEspalhar", 0f);
            var sangue = Criar(_definicao, AreaDeTeste);
            var poca = sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 3);

            Assert.IsTrue(sangue.Limpar(MontagemDeTeste.Origem, 1f));

            Assert.AreEqual(Mathf.PI * 0.36f - 0.5f, Mathf.PI * poca.Raio * poca.Raio, Tolerancia);
            Assert.AreEqual(poca.Raio, Bloco().GetVectorArray("_Pocas")[0].z, Tolerancia);

            Assert.IsTrue(sangue.Limpar(MontagemDeTeste.Origem, 2f));
            Assert.IsEmpty(sangue.Campo.Pocas);
            Assert.AreEqual(0f, Bloco().GetFloat("_QuantidadeDePocas"));
            Assert.IsFalse(_objeto.GetComponent<MeshRenderer>().enabled, "sem poças, o desenho desliga");
        }

        [Test]
        public void Limpar_ForaDaPoca_NaoMuda()
        {
            Gravar(_definicao, "tempoParaEspalhar", 0f);
            var sangue = Criar(_definicao, AreaDeTeste);
            sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 3);

            Assert.IsFalse(sangue.Limpar(MontagemDeTeste.Origem + new Vector3(1f, 0f, 0f), 1f));
            Assert.Throws<System.ArgumentException>(() => sangue.Limpar(MontagemDeTeste.Origem, -1f));
            Assert.Throws<System.ArgumentException>(() => sangue.Limpar(MontagemDeTeste.Origem, 1f, -1f));
        }

        [Test]
        public void Limpar_ComAlcance_LimpaAPocaQueTocaOCorpo()
        {
            Gravar(_definicao, "tempoParaEspalhar", 0f);
            var sangue = Criar(_definicao, AreaDeTeste);
            var poca = sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 3);

            Assert.IsTrue(sangue.Limpar(MontagemDeTeste.Origem + new Vector3(0.7f, 0f, 0f), 1f, 0.22f));

            Assert.AreEqual(Mathf.PI * 0.36f - 0.5f, Mathf.PI * poca.Raio * poca.Raio, Tolerancia);
        }

        [Test]
        public void Contem_SoOndeHaSangue()
        {
            var semEspalhar = Object.Instantiate(_definicao);
            var serializado = new SerializedObject(semEspalhar);
            serializado.FindProperty("tempoParaEspalhar").floatValue = 0f;
            serializado.FindProperty("variacaoDaBorda").floatValue = 0f;
            serializado.ApplyModifiedPropertiesWithoutUndo();
            try
            {
                var sangue = Criar(semEspalhar, AreaDeTeste);
                sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 1);

                Assert.IsTrue(sangue.Contem(MontagemDeTeste.Origem + new Vector3(0.5f, 3f, 0f)), "a altura não conta");
                Assert.IsFalse(sangue.Contem(MontagemDeTeste.Origem + new Vector3(0.7f, 0f, 0f)));
            }
            finally
            {
                Object.DestroyImmediate(semEspalhar);
            }
        }

        [Test]
        public void SemDefinicao_RegistraErro_ENaoCriaPocas()
        {
            LogAssert.Expect(LogType.Error, "SangueDeTeste: falta a definição do sangue; o chão fica sem sangue.");

            var sangue = Criar(null, AreaDeTeste);

            Assert.IsFalse(sangue.enabled);
            Assert.IsNull(sangue.Campo);
            Assert.IsNull(sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 1));
            Assert.IsFalse(sangue.Contem(MontagemDeTeste.Origem));
            Assert.IsFalse(_objeto.GetComponent<MeshRenderer>().enabled);
        }

        [Test]
        public void ValoresInvalidos_RegistraErro_ESeDesliga()
        {
            var serializado = new SerializedObject(_definicao);
            serializado.FindProperty("folgaDaUniao").floatValue = 0f;
            serializado.ApplyModifiedPropertiesWithoutUndo();
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("^SangueDeTeste: valores do sangue inválidos"));

            var sangue = Criar(_definicao, AreaDeTeste);

            Assert.IsFalse(sangue.enabled);
            Assert.IsNull(sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 1));
        }

        [Test]
        public void AreaInvalida_RegistraErro_ESeDesliga()
        {
            LogAssert.Expect(LogType.Error, "SangueDeTeste: a área do sangue é inválida; o chão fica sem sangue.");

            var sangue = Criar(_definicao, Vector2.zero, new Vector2(0f, 5f));

            Assert.IsFalse(sangue.enabled);
            Assert.IsNull(sangue.Campo);
        }
    }
}
