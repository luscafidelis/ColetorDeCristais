using System.Linq;
using System.Text.RegularExpressions;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Enquadramento;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Enquadramento
{
    /// <summary>
    /// Testes da <see cref="CameraDoJogador"/> com o jogador, a partida e o chefe, e da ligação dela nas cenas. O asset da
    /// câmera é o do Mercadinho.
    /// </summary>
    public class CameraDoJogadorTestes
    {
        private const float Tolerancia = 0.002f;
        private const float Quadro = 1f / 60f;

        private float _velocidade;
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private GameObject _objetoDaCamera;
        private GameObject _chefe;
        private DefinicaoNivel _nivel;
        private DefinicaoCamera _valores;
        private ControladorDaPartida _partida;
        private ApresentacaoDoChefe _apresentacao;
        private CameraDoJogador _camera;

        [SetUp]
        public void Preparar()
        {
            _velocidade = Time.timeScale;
            Time.timeScale = 1f;
            _valores = MontagemDeTeste.Asset<DefinicaoCamera>(MontadorDoMercadinho.CaminhoDaCamera);
            _jogador = MontagemDeTeste.CriarJogador();

            // Um mapa grande em volta do jogador: longe dos limites, ele fica no meio da tela.
            _nivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            MontagemDeTeste.Definir(_nivel, "limitesDaCamera", new Retangulo(NoChao(_jogador), new Vector2(400f, 400f)));

            _chefe = new GameObject("ChefeDeTeste");
            _chefe.transform.position = _jogador.transform.position + new Vector3(30f, 0f, 20f);

            _objetoDaPartida = new GameObject("PartidaDeTeste");
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao", MontagemDeTeste.Asset<DefinicaoPartida>(MontadorDoMercadinho.CaminhoDaPartida));
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(_partida, "nivel", _nivel);
            _apresentacao = _objetoDaPartida.AddComponent<ApresentacaoDoChefe>();
            MontagemDeTeste.Ligar(_apresentacao, "chefe", _chefe);
            MontagemDeTeste.Chamar(_partida, "Awake");
            MontagemDeTeste.Chamar(_apresentacao, "Awake");

            _objetoDaCamera = new GameObject("CameraDeTeste") { hideFlags = HideFlags.HideAndDontSave };
            _objetoDaCamera.AddComponent<Camera>().enabled = false;
            _camera = _objetoDaCamera.AddComponent<CameraDoJogador>();
            MontagemDeTeste.Ligar(_camera, "definicao", _valores);
            MontagemDeTeste.Ligar(_camera, "partida", _partida);
        }

        [TearDown]
        public void Limpar()
        {
            foreach (var objeto in new Object[] { _objetoDaCamera, _objetoDaPartida, _chefe, _jogador, _nivel })
            {
                Object.DestroyImmediate(objeto);
            }

            Time.timeScale = _velocidade;
        }

        private static Vector2 NoChao(GameObject objeto) =>
            new Vector2(objeto.transform.position.x, objeto.transform.position.z);

        private void Iniciar()
        {
            MontagemDeTeste.Chamar(_camera, "Awake");
            MontagemDeTeste.Chamar(_camera, "Start");
        }

        private void Passar(float segundos)
        {
            for (var i = 0; i < Mathf.RoundToInt(segundos / Quadro); i++)
            {
                MontagemDeTeste.Chamar(_apresentacao, "LateUpdate");
                MontagemDeTeste.Chamar(_camera, "Atualizar", Quadro);
            }
        }

        private void MiraEm(GameObject objeto) =>
            Assert.AreEqual(0f, Vector2.Distance(NoChao(objeto), _camera.Seguidor.Mira), 0.01f, objeto.name);

        // --- Início, posição e zoom ---

        [Test]
        public void Inicio_NoLugarCerto_ComALenteEOFundoDoAsset()
        {
            Iniciar();

            var camera = _objetoDaCamera.GetComponent<Camera>();
            MiraEm(_jogador);
            Assert.AreEqual(_valores.Parametros.Zoom.DistanciaInicial, _camera.Seguidor.Enquadramento.Distancia, Tolerancia);
            Assert.AreEqual(0f, Vector3.Distance(_camera.Seguidor.Posicao, camera.transform.position), Tolerancia);
            Assert.AreEqual(_valores.Parametros.Lente, camera.fieldOfView, Tolerancia);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.Euler(_valores.Parametros.Inclinacao, 0f, 0f), camera.transform.rotation), 0.05f);
            Assert.AreEqual(CameraClearFlags.SolidColor, camera.clearFlags);
            Assert.AreEqual(_valores.CorDoFundo, camera.backgroundColor);
        }

        [Test]
        public void JogadorAndou_ACameraSegue()
        {
            Iniciar();
            _jogador.transform.position += new Vector3(5f, 0f, -3f);

            Passar(3f);

            MiraEm(_jogador);
            Assert.AreEqual(0f, Vector3.Distance(_camera.Seguidor.Posicao, _objetoDaCamera.transform.position), Tolerancia);
        }

        [Test]
        public void JogadorCresceu_ACameraSeAfasta()
        {
            Iniciar();
            _jogador.GetComponent<CorpoDoJogador>().Tamanho.AdicionarModificador(Modificador.Plano(2f));

            Passar(6f);

            Assert.AreEqual(_valores.Parametros.Zoom.DistanciaMaxima, _camera.Seguidor.Enquadramento.Distancia, Tolerancia);
        }

        [Test]
        public void SemCorpo_OZoomNaoMuda()
        {
            Object.DestroyImmediate(_jogador.GetComponent<CorpoDoJogador>());
            Iniciar();
            Passar(1f);

            Assert.AreEqual(_valores.Parametros.Zoom.DistanciaInicial, _camera.Seguidor.Enquadramento.Distancia, Tolerancia);
        }

        [Test]
        public void QuedaNoVao_ACameraNaoDesce()
        {
            Iniciar();
            var antes = _objetoDaCamera.transform.position;
            _partida.DerrotarJogador();
            _jogador.transform.position += Vector3.down * 5f;

            Passar(1f);

            Assert.AreEqual(0f, Vector3.Distance(antes, _objetoDaCamera.transform.position), Tolerancia);
        }

        [Test]
        public void JogoPausado_ACameraNaoAnda()
        {
            Iniciar();
            _jogador.transform.position += Vector3.right * 2f;
            var antes = _objetoDaCamera.transform.position;
            var pausa = new PausaDoJogo();
            pausa.Pausar();
            try
            {
                // Pausado, o Time.deltaTime do jogo é zero.
                MontagemDeTeste.Chamar(_camera, "Atualizar", Time.timeScale * Quadro);
                Assert.AreEqual(0f, Vector3.Distance(antes, _objetoDaCamera.transform.position), Tolerancia);
            }
            finally
            {
                pausa.Retomar();
            }

            MontagemDeTeste.Chamar(_camera, "Atualizar", Time.timeScale * Quadro);
            Assert.Greater(_objetoDaCamera.transform.position.x, antes.x);
        }

        // --- Chefe ---

        [Test]
        public void Chefe_VaiAteEle_EVoltaNaOndaSeguinte()
        {
            Iniciar();
            // A onda 1 do Mercadinho acaba na luta; o chefe da onda 2 é o da apresentação.
            _partida.Ciclo.Atualizar(1000f);
            _partida.Ciclo.DerrotarChefe();
            _partida.Ciclo.Atualizar(1000f);
            Assert.IsTrue(_partida.Ciclo.EmChefe);

            Passar(1f);
            Assert.IsTrue(_chefe.activeSelf);
            MiraEm(_chefe);

            Assert.IsTrue(_partida.Ciclo.DerrotarChefe());
            Passar(1f);
            MiraEm(_jogador);
        }

        [Test]
        public void VitoriaEDerrota_FicamNoJogador()
        {
            Iniciar();
            for (var onda = 0; onda < 3; onda++)
            {
                _partida.Ciclo.Atualizar(1000f);
                Passar(1f);
                _partida.Ciclo.AvancarApresentacao(1000f);
                _partida.Ciclo.DerrotarChefe();
            }

            Assert.AreEqual(EstadoDaPartida.Vitoria, _partida.Ciclo.Estado);
            Passar(1f);
            MiraEm(_jogador);

            _partida.Ciclo.Reiniciar();
            _partida.Ciclo.Atualizar(1000f);
            _partida.Ciclo.DerrotarChefe();
            _partida.Ciclo.Atualizar(1000f);
            Passar(1f);
            MiraEm(_chefe);
            _partida.Ciclo.DerrotarJogador();
            Passar(1f);
            MiraEm(_jogador);
        }

        [Test]
        public void LutaComOChefe_FicaNoJogador()
        {
            Iniciar();
            _partida.Ciclo.Atualizar(1000f);
            Assert.IsTrue(_partida.Ciclo.EmLuta);

            Passar(1f);

            Assert.IsFalse(_chefe.activeSelf);
            MiraEm(_jogador);
        }

        [Test]
        public void SemChefe_FicaNoJogador()
        {
            MontagemDeTeste.Ligar(_apresentacao, "chefe", null);
            Iniciar();
            _partida.Ciclo.Atualizar(1000f);
            MontagemDeTeste.Chamar(_camera, "Atualizar", 1f);
            MiraEm(_jogador);

            Object.DestroyImmediate(_apresentacao);
            Iniciar();
            MontagemDeTeste.Chamar(_camera, "Atualizar", 1f);
            MiraEm(_jogador);
        }

        // --- Algo faltando ---

        [TestCase("definicao")]
        [TestCase("partida")]
        public void SemAlgoEssencial_ErroECameraParada(string campo)
        {
            MontagemDeTeste.Ligar(_camera, campo, null);
            ErroAoIniciar("vai ficar parada");
        }

        [TestCase("jogador")]
        [TestCase("nivel")]
        public void PartidaIncompleta_ErroECameraParada(string campo)
        {
            MontagemDeTeste.Ligar(_partida, campo, null);
            ErroAoIniciar("vai ficar parada");
        }

        [Test]
        public void LimitesInvalidos_ErroECameraParada()
        {
            MontagemDeTeste.Definir(_nivel, "limitesDaCamera", default(Retangulo));
            ErroAoIniciar("valores inválidos");
        }

        [Test]
        public void ValoresInvalidos_ErroECameraParada()
        {
            var invalidos = ScriptableObject.CreateInstance<DefinicaoCamera>();
            try
            {
                MontagemDeTeste.Definir(invalidos, "distanciaMaxima", 1f);
                MontagemDeTeste.Ligar(_camera, "definicao", invalidos);
                ErroAoIniciar("valores inválidos");
            }
            finally
            {
                Object.DestroyImmediate(invalidos);
            }
        }

        private void ErroAoIniciar(string trecho)
        {
            var camera = _objetoDaCamera.GetComponent<Camera>();
            var posicao = camera.transform.position;
            var fundo = camera.clearFlags;
            LogAssert.Expect(LogType.Error, new Regex(trecho));

            MontagemDeTeste.Chamar(_camera, "Awake");

            Assert.IsFalse(_camera.enabled);
            Assert.IsNull(_camera.Seguidor);
            Assert.AreEqual(posicao, camera.transform.position);
            Assert.AreEqual(fundo, camera.clearFlags);
        }

        // --- Cenas ---

        [Test]
        public void Mercadinho_CameraLigada_NoInicio_ComOsLimitesDaPlanta()
        {
            var planta = new PlantaDoMercadinho();
            var limites = MontagemDeTeste.Asset<DefinicaoNivel>(MontadorDoMercadinho.CaminhoDoNivel).LimitesDaCamera;
            Assert.AreEqual(0f, Vector2.Distance(planta.LimitesDaCamera.Minimo, limites.Minimo), Tolerancia);
            Assert.AreEqual(0f, Vector2.Distance(planta.LimitesDaCamera.Maximo, limites.Maximo), Tolerancia);

            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var camera = NaCena<Camera>(cena).Single();
                var componente = camera.GetComponents<CameraDoJogador>().Single();
                Assert.AreSame(_valores, Campo(componente, "definicao"));
                Assert.AreSame(NaCena<ControladorDaPartida>(cena).Single(), Campo(componente, "partida"));
                Assert.AreEqual(CameraClearFlags.SolidColor, camera.clearFlags);
                Assert.AreEqual(_valores.CorDoFundo, camera.backgroundColor);

                var seguidor = new SeguidorDaCamera(_valores.Parametros, planta.LimitesDaCamera);
                seguidor.Posicionar(planta.Inicio, _valores.Parametros.Zoom.TamanhoInicial, 16f / 9f);
                Assert.AreEqual(0f, Vector3.Distance(seguidor.Posicao, camera.transform.position), Tolerancia);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Mercadinho_OZoomComecaNoTamanhoInicialDoCarnica()
        {
            var corpo = MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset");
            Assert.AreEqual(corpo.TamanhoInicial, _valores.Parametros.Zoom.TamanhoInicial, Tolerancia);
        }

        [Test]
        public void Arena_CameraFixaComoAntes()
        {
            var cena = EditorSceneManager.OpenPreviewScene("Assets/Scenes/Arena.unity");
            try
            {
                var camera = NaCena<Camera>(cena).Single();
                Assert.IsNull(camera.GetComponent<CameraDoJogador>());
                Assert.AreEqual(CameraClearFlags.Skybox, camera.clearFlags);
                Assert.AreEqual(0f, Vector3.Distance(new Vector3(0f, 19.27f, -13.06f), camera.transform.position), Tolerancia);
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
