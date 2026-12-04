using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Sangue;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Sangue
{
    /// <summary>
    /// Testes do <see cref="SangueDoJogador"/>: a recarga 4× e o chão escorregadio com o centro do Carniça no sangue, um
    /// efeito só com várias poças, a saída, o tranco, o Carniça sujo manchando as paredes, o componente desligado e os
    /// valores inválidos.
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

        private SangueDoJogador CriarComponente(SangueNoChao sangue, MarcasDeSangue marcas = null)
        {
            var componente = _jogador.AddComponent<SangueDoJogador>();
            MontagemDeTeste.Ligar(componente, "sangue", sangue);
            if (marcas != null)
            {
                MontagemDeTeste.Ligar(componente, "marcas", marcas);
            }

            MontagemDeTeste.Chamar(componente, "Awake");
            return componente;
        }

        // As manchas das paredes, filhas do chão de teste (destruídas com ele).
        private MarcasDeSangue CriarMarcas()
        {
            var objeto = new GameObject("Manchas");
            objeto.transform.SetParent(_chao.transform, false);
            var marcas = objeto.AddComponent<MarcasDeSangue>();
            MontagemDeTeste.Ligar(marcas, "definicao", _definicao);
            MontagemDeTeste.Ligar(marcas, "material", MontagemDeTeste.Asset<Material>("Assets/Materiais/ManchaDeSangue.mat"));
            MontagemDeTeste.Chamar(marcas, "Awake");
            return marcas;
        }

        // Uma parede a leste do Carniça, filha do chão de teste.
        private BoxCollider CriarParede()
        {
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_chao.transform, false);
            parede.transform.localPosition = new Vector3(2.1f, 1f, 0f);
            parede.size = new Vector3(0.2f, 2f, 6f);
            return parede;
        }

        private static Vector3 NaParede(float z) => MontagemDeTeste.Origem + new Vector3(2f, 0.4f, z);

        // Um Carniça sujo: no centro de uma poça, conferido.
        private SangueDoJogador CarnicaSujo(MarcasDeSangue marcas)
        {
            var componente = CriarComponente(_sangue, marcas);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);
            componente.Conferir();
            componente.Secar(0.02f);
            return componente;
        }

        [Test]
        public void Sujo_NoSangue_EPorTresSegundosDepoisDeSair()
        {
            var componente = CarnicaSujo(CriarMarcas());
            Assert.IsTrue(componente.Sujo);

            Levar(new Vector3(3f, 0f, 0f));
            componente.Conferir();
            componente.Secar(2.9f);
            Assert.IsFalse(componente.NoSangue);
            Assert.IsTrue(componente.Sujo, "ainda sujo 2,9 s depois");

            componente.Secar(0.11f);
            Assert.IsFalse(componente.Sujo);

            Levar(Vector3.zero);
            componente.Conferir();
            componente.Secar(10f);
            Assert.IsTrue(componente.Sujo, "de volta ao sangue, suja de novo");
        }

        [Test]
        public void Sujo_BateNaParede_ManchaSoNoFimDoQuadro_ComALarguraDele()
        {
            var marcas = CriarMarcas();
            var componente = CarnicaSujo(marcas);
            var parede = CriarParede();

            Assert.IsTrue(componente.Tocar(parede, NaParede(0f), Vector3.left));

            Assert.AreEqual(1, componente.ToquesGuardados);
            Assert.IsEmpty(marcas.Manchas.Manchas, "a parede continua limpa até o fim do quadro");
            Assert.AreEqual(1, componente.Manchar());
            Assert.AreEqual(0, componente.ToquesGuardados);
            var mancha = marcas.Manchas.Manchas[0];
            Assert.AreSame(parede, mancha.Superficie);
            Assert.AreEqual(NaParede(0f), mancha.Ponto);
            var largura = 2f * _jogador.GetComponent<CharacterController>().radius * _jogador.transform.lossyScale.x;
            Assert.AreEqual(0.8f * largura * 0.5f, mancha.Raio, Tolerancia, "0,8 × a largura do Carniça");
        }

        [Test]
        public void Sujo_BatidasPerto_UmaManchaAteSeAfastar04m()
        {
            var marcas = CriarMarcas();
            var componente = CarnicaSujo(marcas);
            var parede = CriarParede();

            componente.Tocar(parede, NaParede(0f), Vector3.left);
            componente.Tocar(parede, NaParede(0.3f), Vector3.left);
            componente.Tocar(parede, NaParede(0.5f), Vector3.left);

            Assert.AreEqual(2, componente.Manchar());
            Assert.AreEqual(2, marcas.Manchas.Manchas.Count);
        }

        [Test]
        public void Limpo_NaoMancha()
        {
            var marcas = CriarMarcas();
            var componente = CriarComponente(_sangue, marcas);
            Levar(new Vector3(3f, 0f, 0f));
            componente.Conferir();
            componente.Secar(0.02f);

            Assert.IsFalse(componente.Sujo);
            Assert.IsFalse(componente.Tocar(CriarParede(), NaParede(0f), Vector3.left));
            Assert.AreEqual(0, componente.Manchar());
        }

        [Test]
        public void Sujo_ChaoOuInimigo_NaoMancha()
        {
            var componente = CarnicaSujo(CriarMarcas());
            var parede = CriarParede();
            var inimigo = new GameObject("Inimigo");
            inimigo.transform.SetParent(_chao.transform, false);
            inimigo.AddComponent<ColetorDeCristais.Combate.VidaDoInimigo>();
            var corpo = inimigo.AddComponent<CapsuleCollider>();

            Assert.IsFalse(componente.Tocar(parede, NaParede(0f), Vector3.up), "o chão");
            Assert.IsFalse(componente.Tocar(corpo, NaParede(0f), Vector3.left), "um inimigo");
            Assert.AreEqual(0, componente.ToquesGuardados);
        }

        [Test]
        public void SemManchas_NaoGuardaNada()
        {
            var componente = CarnicaSujo(null);

            Assert.IsTrue(componente.NoSangue);
            Assert.IsFalse(componente.Tocar(CriarParede(), NaParede(0f), Vector3.left));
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
            Assert.IsTrue(_jogador.GetComponent<MovimentoDoJogador>().Escorregando);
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
            Assert.IsFalse(_jogador.GetComponent<MovimentoDoJogador>().Escorregando);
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
            Assert.IsFalse(_jogador.GetComponent<MovimentoDoJogador>().Escorregando, "o controle volta a ser imediato");
        }

        [Test]
        public void NoSangue_EscorregaComAAceleracaoDoAsset()
        {
            var componente = CriarComponente(_sangue);
            var movimento = _jogador.GetComponent<MovimentoDoJogador>();
            _sangue.CriarPoca(MontagemDeTeste.Origem, 3f, 7);
            Levar(Vector3.zero);
            componente.Conferir();

            MontagemDeTeste.Chamar(movimento, "Mover", Vector2.right, 0.1f);

            Assert.AreEqual(0.6f, movimento.VelocidadeDoAndar.x, 0.001f, "6 m/s² por 0,1 s");
        }

        [Test]
        public void TrancoNoSangue_ZeraAVelocidadeDoAndar()
        {
            var componente = CriarComponente(_sangue);
            var movimento = _jogador.GetComponent<MovimentoDoJogador>();
            var corpo = _jogador.GetComponent<CorpoDoJogador>();
            _sangue.CriarPoca(MontagemDeTeste.Origem, 3f, 7);
            Levar(Vector3.zero);
            componente.Conferir();
            MontagemDeTeste.Chamar(movimento, "Mover", Vector2.right, 0.3f);
            Assert.Greater(movimento.VelocidadeDoAndar.magnitude, 1f);

            Assert.AreEqual(ResultadoDaBatida.Dano, corpo.ReceberBatida(Vector2.left));
            Assert.IsTrue(corpo.EmTranco);
            componente.Conferir();

            Assert.AreEqual(Vector3.zero, movimento.VelocidadeDoAndar);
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
            Assert.IsFalse(_jogador.GetComponent<MovimentoDoJogador>().Escorregando);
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
                "JogadorDeTeste: falta o sangue do chão ou a definição dele; o sangue não muda nada no Carniça.");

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
                "JogadorDeTeste: falta o sangue do chão ou a definição dele; o sangue não muda nada no Carniça.");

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

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        public void AceleracaoInvalida_RegistraErro_ESeDesliga(float aceleracao)
        {
            Gravar(_definicao, "aceleracaoNaPoca", aceleracao);
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex(
                "^JogadorDeTeste: valor do sangue inválido em .*: A aceleração no sangue precisa ser finita e maior que zero"));

            var componente = CriarComponente(_sangue);
            _sangue.CriarPoca(MontagemDeTeste.Origem, 1f, 7);
            Levar(Vector3.zero);
            componente.Conferir();

            Assert.IsFalse(componente.enabled);
            Assert.AreEqual(1f, _investida.RitmoDaRecarga.ValorFinal);
            Assert.IsFalse(_jogador.GetComponent<MovimentoDoJogador>().Escorregando);
        }

        [Test]
        public void ParedeManchada_DaRicocheteGratis_SoDepoisDoFimDoQuadro()
        {
            var marcas = CriarMarcas();
            var componente = CarnicaSujo(marcas);
            var parede = CriarParede();
            Assert.IsFalse(_investida.RicocheteGratis(parede, NaParede(0f)));

            componente.Tocar(parede, NaParede(0f), Vector3.left);
            Assert.IsFalse(_investida.RicocheteGratis(parede, NaParede(0f)), "a batida que suja ainda é normal");
            MontagemDeTeste.Chamar(componente, "LateUpdate");

            Assert.IsTrue(componente.TemManchaEm(parede, NaParede(0f)));
            Assert.IsTrue(_investida.RicocheteGratis(parede, NaParede(0f)));
            Assert.IsFalse(_investida.RicocheteGratis(parede, NaParede(2f)), "longe da mancha");
        }

        [Test]
        public void ManchaFeitaDuranteOBote_SoValeNoProximo()
        {
            var marcas = CriarMarcas();
            var componente = CarnicaSujo(marcas);
            var parede = CriarParede();
            _investida.Liberar();
            Assert.IsTrue(_investida.TentarIniciar());

            componente.Tocar(parede, NaParede(0f), Vector3.left);
            MontagemDeTeste.Chamar(componente, "LateUpdate");
            Assert.IsTrue(componente.TemManchaEm(parede, NaParede(0f)));
            Assert.IsFalse(componente.ManchadaAntesDoBote(parede, NaParede(0f)));
            Assert.IsFalse(_investida.RicocheteGratis(parede, NaParede(0f)), "ainda empurrando a parede que acabou de sujar");

            _investida.Investida.Cancelar();
            MontagemDeTeste.Chamar(componente, "LateUpdate");
            Assert.IsTrue(_investida.RicocheteGratis(parede, NaParede(0f)), "no próximo Bote");
        }

        [Test]
        public void SemMarcas_NenhumaParedeDaRicocheteGratis()
        {
            var componente = CriarComponente(_sangue);
            var parede = CriarParede();

            Assert.IsFalse(componente.TemManchaEm(parede, NaParede(0f)));
            Assert.IsFalse(_investida.RicocheteGratis(parede, NaParede(0f)));
        }
    }
}
