using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes da perseguição no <see cref="Faxineiro"/>, com o Carniça de verdade num nível de teste: quando começa, quando
    /// desiste, o caminho livre e o passo até ele. O faxineiro começa na origem, virado para o leste.
    /// </summary>
    public class PerseguicaoNoFaxineiroTestes
    {
        private const float RaioDoFaxineiro = 0.22f;
        private const float Quadro = 1f / 60f;
        private const float Tolerancia = 0.0001f;

        private GameObject _jogador;
        private GameObject _raiz;
        private Faxineiro _faxineiro;
        private DefinicaoCorpo _definicaoDoCorpo;
        private DefinicaoNivel _definicaoDoNivel;
        private DefinicaoFaxineiro _definicao;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            // Sem o sorteio da carne estragada, que criaria um item na cena aberta.
            _definicaoDoCorpo = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset"));
            MontagemDeTeste.Definir(_definicaoDoCorpo, "chanceDeCarneEstragada", 0f);
            var corpo = _jogador.GetComponent<CorpoDoJogador>();
            MontagemDeTeste.Ligar(corpo, "definicao", _definicaoDoCorpo);
            MontagemDeTeste.Chamar(corpo, "LateUpdate");

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(nivel, "Awake");

            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset"));
            _faxineiro = CriarFaxineiro(Vector3.zero);
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicaoDoCorpo);
            Object.DestroyImmediate(_definicaoDoNivel);
            Object.DestroyImmediate(_definicao);
        }

        private Faxineiro CriarFaxineiro(Vector3 local)
        {
            var objeto = new GameObject("FaxineiroDeTeste");
            objeto.transform.SetParent(_raiz.transform, false);
            objeto.transform.localPosition = local;
            var capsula = objeto.AddComponent<CapsuleCollider>();
            capsula.radius = RaioDoFaxineiro;
            capsula.height = 0.72f;
            capsula.center = new Vector3(0f, 0.41f, 0f);
            var faxineiro = objeto.AddComponent<Faxineiro>();
            MontagemDeTeste.Ligar(faxineiro, "definicao", _definicao);
            MontagemDeTeste.Chamar(objeto.GetComponent<VidaDoInimigo>(), "Awake");
            MontagemDeTeste.Chamar(faxineiro, "Awake");
            MontagemDeTeste.Chamar(faxineiro, "Start");
            Physics.SyncTransforms();
            return faxineiro;
        }

        private float RaioDoJogador => 0.5f * _jogador.transform.lossyScale.x;

        private Vector2 NoChao(Transform objeto) => new Vector2(objeto.position.x, objeto.position.z);

        // Põe o Carniça na direção dada (no chão), com o espaço dado entre as bordas.
        private void PorJogador(Vector2 direcao, float folga)
        {
            var centro = NoChao(_faxineiro.transform) + direcao.normalized * (RaioDoFaxineiro + RaioDoJogador + folga);
            _jogador.transform.position = new Vector3(centro.x, _jogador.transform.position.y, centro.y);
            Physics.SyncTransforms();
        }

        private float Folga() =>
            Vector2.Distance(NoChao(_faxineiro.transform), NoChao(_jogador.transform)) - RaioDoFaxineiro - RaioDoJogador;

        private BoxCollider Parede(Vector2 centroLocal, Vector2 tamanho)
        {
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.transform.localPosition = new Vector3(centroLocal.x, 1f, centroLocal.y);
            parede.size = new Vector3(tamanho.x, 2f, tamanho.y);
            Physics.SyncTransforms();
            return parede;
        }

        private bool Mover()
        {
            var andou = _faxineiro.Mover(Quadro);
            Physics.SyncTransforms();
            return andou;
        }

        [Test]
        public void Longe_AndaARonda()
        {
            PorJogador(new Vector2(0f, 1f), 3.5f);

            Assert.IsTrue(Mover());

            Assert.IsFalse(_faxineiro.Perseguicao.Perseguindo);
            Assert.AreEqual(1.5f * Quadro, _faxineiro.UltimoPasso.x, Tolerancia);
            Assert.AreEqual(0f, _faxineiro.UltimoPasso.y, Tolerancia);
        }

        [Test]
        public void Perto_PersegueEmLinhaRetaNaMesmaVelocidade()
        {
            var direcao = new Vector2(-1f, 2f).normalized;
            PorJogador(direcao, 2.9f);

            Assert.IsTrue(Mover());

            Assert.IsTrue(_faxineiro.Perseguicao.Perseguindo);
            Assert.AreEqual(1.5f * Quadro, _faxineiro.UltimoPasso.magnitude, Tolerancia);
            Assert.AreEqual(1f, Vector2.Dot(_faxineiro.UltimoPasso.normalized, direcao), Tolerancia);
            var frente = _faxineiro.transform.forward;
            Assert.AreEqual(1f, Vector2.Dot(new Vector2(frente.x, frente.z), direcao), Tolerancia, "virado para o Carniça");
        }

        [Test]
        public void Perseguindo_SoDesisteDepoisDeCincoMetros()
        {
            var direcao = new Vector2(0f, 1f);
            PorJogador(direcao, 2f);
            Mover();

            PorJogador(direcao, 4.9f);
            Mover();
            Assert.IsTrue(_faxineiro.Perseguicao.Perseguindo, "a 4,9 m");

            PorJogador(direcao, 5.1f);
            Mover();
            Assert.IsFalse(_faxineiro.Perseguicao.Perseguindo, "a 5,1 m");
        }

        [Test]
        public void AoDesistir_VoltaARondaParaOndeEstavaVirado()
        {
            var direcao = new Vector2(-2f, 1f);
            PorJogador(direcao, 2f);
            Mover();
            Assert.AreEqual(1, _faxineiro.Ronda.Sentido, "começa para o leste");

            PorJogador(direcao, 6f);
            Mover();

            Assert.AreEqual(-1, _faxineiro.Ronda.Sentido, "estava virado para o oeste");
            Assert.Less(_faxineiro.UltimoPasso.x, 0f);
            Assert.AreEqual(0f, _faxineiro.UltimoPasso.y, Tolerancia);
        }

        [Test]
        public void ParedeNoCaminho_NaoPersegue()
        {
            PorJogador(new Vector2(0f, 1f), 2f);
            Parede(new Vector2(0f, 1f), new Vector2(3f, 0.2f));

            Assert.IsFalse(_faxineiro.CaminhoLivreAteOJogador());
            Mover();
            Assert.IsFalse(_faxineiro.Perseguicao.Perseguindo);
        }

        [Test]
        public void OutroFaxineiroNoCaminho_NaoPersegue()
        {
            PorJogador(new Vector2(0f, 1f), 2f);
            CriarFaxineiro(new Vector3(0f, 0f, 1.2f));

            Assert.IsFalse(_faxineiro.CaminhoLivreAteOJogador());
        }

        [Test]
        public void CaminhoFechadoNaPerseguicao_Desiste()
        {
            PorJogador(new Vector2(0f, 1f), 2f);
            Mover();
            Assert.IsTrue(_faxineiro.Perseguicao.Perseguindo);

            Parede(new Vector2(0f, 1f), new Vector2(3f, 0.2f));
            Mover();

            Assert.IsFalse(_faxineiro.Perseguicao.Perseguindo);
        }

        [Test]
        public void SemParedes_CaminhoLivre()
        {
            PorJogador(new Vector2(1f, 1f), 1f);

            Assert.IsTrue(_faxineiro.CaminhoLivreAteOJogador());
        }

        [Test]
        public void AlcancaOCarnica_EParaNaFolga()
        {
            PorJogador(new Vector2(1f, -1f), 1f);
            for (var i = 0; i < 120 && Mover(); i++)
            {
            }

            Assert.IsTrue(_faxineiro.Perseguicao.Perseguindo);
            Assert.That(Folga(), Is.InRange(0.05f, _definicao.FolgaParaVirar + 0.001f));
            Assert.LessOrEqual(Folga(), _definicao.AlcanceDoToque, "perto o bastante para o toque");
        }

        [Test]
        public void SemNivelNoPai_SoARonda()
        {
            _faxineiro.transform.SetParent(null, true);
            MontagemDeTeste.Chamar(_faxineiro, "Start");
            PorJogador(new Vector2(0f, 1f), 1f);

            Mover();

            Assert.IsFalse(_faxineiro.Perseguicao.Perseguindo);
            Assert.AreEqual(0f, _faxineiro.UltimoPasso.y, Tolerancia);
            Object.DestroyImmediate(_faxineiro.gameObject);
        }

        [Test]
        public void ValoresInvalidos_RegistraErroESoARonda()
        {
            MontagemDeTeste.Definir(_definicao, "distanciaParaDesistir", 1f);
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("valores inválidos de perseguição"));

            var outro = CriarFaxineiro(new Vector3(0f, 0f, -3f));

            Assert.IsNull(outro.Perseguicao);
            Assert.IsTrue(outro.Mover(Quadro));
            Assert.AreEqual(0f, outro.UltimoPasso.y, Tolerancia);
        }

        [Test]
        public void Morto_NaoPersegue()
        {
            PorJogador(new Vector2(0f, 1f), 2f);
            _faxineiro.GetComponent<VidaDoInimigo>().ReceberDano(1f);

            Assert.IsFalse(Mover());
            Assert.AreEqual(Vector2.zero, _faxineiro.UltimoPasso);
        }
    }
}
