using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Sangue;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Sangue
{
    /// <summary>
    /// Testes do <see cref="SangueDoJogador"/>: a recarga 4× com o centro do Carniça no sangue, um efeito só com várias
    /// poças, a saída, o componente desligado e os valores inválidos.
    /// </summary>
    public class SangueDoJogadorTestes
    {
        private const string CaminhoDaDefinicao = "Assets/Dados/Sangue/Sangue.asset";
        private const float Tolerancia = 0.0001f;

        private GameObject _chao;
        private GameObject _jogador;
        private DefinicaoSangue _definicao;
        private SangueNoChao _sangue;
        private InvestidaDoJogador _investida;

        [SetUp]
        public void Preparar()
        {
            // As poças nascem prontas, para o teste não depender do tempo.
            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoSangue>(CaminhoDaDefinicao));
            Gravar(_definicao, "tempoParaEspalhar", 0f);

            _chao = new GameObject("SangueDeTeste");
            _chao.transform.position = MontagemDeTeste.Origem;
            _sangue = _chao.AddComponent<SangueNoChao>();
            MontagemDeTeste.Ligar(_sangue, "definicao", _definicao);
            var serializado = new SerializedObject(_sangue);
            var area = serializado.FindProperty("area");
            area.FindPropertyRelative("centro").vector2Value =
                new Vector2(MontagemDeTeste.Origem.x, MontagemDeTeste.Origem.z);
            area.FindPropertyRelative("tamanho").vector2Value = new Vector2(20f, 20f);
            serializado.ApplyModifiedPropertiesWithoutUndo();
            MontagemDeTeste.Chamar(_sangue, "Awake");

            _jogador = MontagemDeTeste.CriarJogador();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_jogador);
            var malha = _chao.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(_chao);
            if (malha != null)
            {
                Object.DestroyImmediate(malha);
            }

            Object.DestroyImmediate(_definicao);
        }

        private static void Gravar(Object alvo, string campo, float valor)
        {
            var serializado = new SerializedObject(alvo);
            serializado.FindProperty(campo).floatValue = valor;
            serializado.ApplyModifiedPropertiesWithoutUndo();
        }

        private SangueDoJogador CriarComponente(SangueNoChao sangue)
        {
            var componente = _jogador.AddComponent<SangueDoJogador>();
            MontagemDeTeste.Ligar(componente, "sangue", sangue);
            MontagemDeTeste.Chamar(componente, "Awake");
            return componente;
        }

        private void Levar(Vector3 deslocamento) =>
            _jogador.transform.position = MontagemDeTeste.Origem + Vector3.up * 0.41f + deslocamento;

        [Test]
        public void CentroNoSangue_Recarga4x()
        {
            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);

            componente.Conferir();

            Assert.IsTrue(componente.NoSangue);
            Assert.AreEqual(4f, _investida.RitmoDaRecarga.ValorFinal, Tolerancia);
        }

        [Test]
        public void ForaDoSangue_RitmoNormal()
        {
            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(new Vector3(3f, 0f, 0f));

            componente.Conferir();

            Assert.IsFalse(componente.NoSangue);
            Assert.AreEqual(1f, _investida.RitmoDaRecarga.ValorFinal);
        }

        [Test]
        public void VariasPocasEConferencias_UmEfeitoSo()
        {
            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            _sangue.CriarPoca(MontagemDeTeste.Origem + new Vector3(0.3f, 0f, 0f), 1f, 8);
            Levar(new Vector3(0.15f, 0f, 0f));

            componente.Conferir();
            componente.Conferir();

            Assert.AreEqual(4f, _investida.RitmoDaRecarga.ValorFinal, Tolerancia);
            Assert.AreEqual(1, _investida.RitmoDaRecarga.Modificadores.Count);
        }

        [Test]
        public void NaPonteEntrePocas_Recarga4x()
        {
            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            _sangue.CriarPoca(MontagemDeTeste.Origem + new Vector3(1.6f, 0f, 0f), 1f, 8);
            Levar(new Vector3(0.8f, 0f, 0f));
            Assert.IsTrue(_sangue.Contem(_jogador.transform.position), "o meio, a 0,4 m das bordas, é ponte");

            componente.Conferir();

            Assert.AreEqual(4f, _investida.RitmoDaRecarga.ValorFinal, Tolerancia);
        }

        [Test]
        public void AoSair_VoltaAoRitmoNormal_SemTirarOutrosModificadores()
        {
            var componente = CriarComponente(_sangue);
            var outro = Modificador.PercentualAditivo(0.5f);
            _investida.RitmoDaRecarga.AdicionarModificador(outro);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);
            componente.Conferir();
            Assert.AreEqual(6f, _investida.RitmoDaRecarga.ValorFinal, Tolerancia);

            Levar(new Vector3(3f, 0f, 0f));
            componente.Conferir();

            Assert.IsFalse(componente.NoSangue);
            Assert.AreEqual(1.5f, _investida.RitmoDaRecarga.ValorFinal, Tolerancia);
            CollectionAssert.AreEqual(new[] { outro }, _investida.RitmoDaRecarga.Modificadores);
        }

        [Test]
        public void Desligado_TiraOEfeito()
        {
            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);
            componente.Conferir();

            MontagemDeTeste.Chamar(componente, "OnDisable");

            Assert.IsFalse(componente.NoSangue);
            Assert.AreEqual(1f, _investida.RitmoDaRecarga.ValorFinal);
        }

        [Test]
        public void ComORitmoDoAsset_RecargaDe5sAcabaEm1_25s()
        {
            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);
            componente.Conferir();
            _investida.Liberar();
            Assert.IsTrue(_investida.TentarIniciar());

            MontagemDeTeste.Chamar(_investida, "Avancar", 1.24f);
            Assert.IsFalse(_investida.Investida.Pronta, "faltam 0,04 s de recarga");
            MontagemDeTeste.Chamar(_investida, "Avancar", 0.02f);

            Assert.IsTrue(_investida.Investida.Pronta);
        }

        [Test]
        public void SemSangue_RegistraErro_ESeDesliga()
        {
            LogAssert.Expect(LogType.Error,
                "JogadorDeTeste: falta o sangue do chão ou a definição dele; a poça não acelera a recarga.");

            var componente = CriarComponente(null);
            componente.Conferir();

            Assert.IsFalse(componente.enabled);
            Assert.AreEqual(1f, _investida.RitmoDaRecarga.ValorFinal);
        }

        [Test]
        public void SangueSemDefinicao_RegistraErro_ESeDesliga()
        {
            MontagemDeTeste.Ligar(_sangue, "definicao", null);
            LogAssert.Expect(LogType.Error,
                "JogadorDeTeste: falta o sangue do chão ou a definição dele; a poça não acelera a recarga.");

            var componente = CriarComponente(_sangue);

            Assert.IsFalse(componente.enabled);
        }

        [Test]
        public void RitmoInvalido_RegistraErro_ESeDesliga()
        {
            Gravar(_definicao, "ritmoDaRecargaNaPoca", 0f);
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex(
                "^JogadorDeTeste: valor do sangue inválido em .*: O ritmo da recarga no sangue precisa ser finito e maior que zero"));

            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);
            componente.Conferir();

            Assert.IsFalse(componente.enabled);
            Assert.AreEqual(1f, _investida.RitmoDaRecarga.ValorFinal);
        }
    }
}
