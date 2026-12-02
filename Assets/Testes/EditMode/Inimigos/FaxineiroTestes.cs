using ColetorDeCristais.Combate;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do <see cref="Faxineiro"/> com física: a medida do espaço livre, virar antes de uma parede, o piso e os
    /// gatilhos que não seguram a ronda e a morte. O faxineiro tem a cápsula do prefab e começa para o leste.
    /// </summary>
    public class FaxineiroTestes
    {
        private const float Raio = 0.22f;
        private const float Tolerancia = 0.001f;

        private GameObject _raiz;
        private Faxineiro _faxineiro;
        private VidaDoInimigo _vida;
        private DefinicaoFaxineiro _definicao;

        [SetUp]
        public void Preparar()
        {
            _raiz = new GameObject("RaizDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            _definicao = ScriptableObject.CreateInstance<DefinicaoFaxineiro>();

            var objeto = new GameObject("FaxineiroDeTeste");
            objeto.transform.SetParent(_raiz.transform, false);
            var capsula = objeto.AddComponent<CapsuleCollider>();
            capsula.radius = Raio;
            capsula.height = 0.72f;
            capsula.center = new Vector3(0f, 0.41f, 0f);
            _faxineiro = objeto.AddComponent<Faxineiro>();
            _vida = objeto.GetComponent<VidaDoInimigo>();
            MontagemDeTeste.Ligar(_faxineiro, "definicao", _definicao);
            MontagemDeTeste.Chamar(_vida, "Awake");
            MontagemDeTeste.Chamar(_faxineiro, "Awake");
            MontagemDeTeste.Chamar(_faxineiro, "Start");
            Physics.SyncTransforms();
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_definicao);
        }

        // Um bloco de 1 m de lado com a face oeste a 'distancia' do centro do faxineiro, a leste dele.
        private BoxCollider Parede(float distancia, bool gatilho = false)
        {
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.transform.localPosition = new Vector3(distancia + 0.5f, 0.5f, 0f);
            parede.isTrigger = gatilho;
            Physics.SyncTransforms();
            return parede;
        }

        private float X => _faxineiro.transform.position.x - MontagemDeTeste.Origem.x;

        [Test]
        public void SemNadaPorPerto_EspacoInfinito()
        {
            Assert.AreEqual(float.PositiveInfinity, _faxineiro.EspacoLivre(1, 1f));
        }

        [Test]
        public void EspacoLivre_ATeAFaceDaParede()
        {
            Parede(1f);

            Assert.AreEqual(1f - Raio, _faxineiro.EspacoLivre(1, 2f), Tolerancia);
            Assert.AreEqual(float.PositiveInfinity, _faxineiro.EspacoLivre(-1, 2f), "a parede está a leste");
        }

        [Test]
        public void ParedeAlemDoAlcance_NaoConta()
        {
            Parede(1f);

            Assert.AreEqual(float.PositiveInfinity, _faxineiro.EspacoLivre(1, 0.5f));
        }

        [Test]
        public void Gatilho_NaoSeguraARonda()
        {
            Parede(1f, gatilho: true);

            Assert.AreEqual(float.PositiveInfinity, _faxineiro.EspacoLivre(1, 2f));
        }

        [Test]
        public void Piso_NaoSeguraARonda()
        {
            var piso = new GameObject("Piso").AddComponent<BoxCollider>();
            piso.transform.SetParent(_raiz.transform, false);
            piso.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            piso.transform.localScale = new Vector3(20f, 1f, 20f);
            Physics.SyncTransforms();

            Assert.AreEqual(float.PositiveInfinity, _faxineiro.EspacoLivre(1, 2f));
        }

        [Test]
        public void Anda_NoSentidoEVirado()
        {
            Assert.IsTrue(_faxineiro.Andar(1f / 60f));

            Assert.AreEqual(1.5f / 60f, X, Tolerancia);
            Assert.AreEqual(1f, _faxineiro.transform.forward.x, Tolerancia);
        }

        [Test]
        public void ViraAntesDeBaterNaParede_SemEntrarNela()
        {
            Parede(1f);
            var maisALeste = float.NegativeInfinity;
            for (var i = 0; i < 120; i++)
            {
                _faxineiro.Andar(1f / 60f);
                Physics.SyncTransforms();
                maisALeste = Mathf.Max(maisALeste, X);
            }

            Assert.LessOrEqual(maisALeste + Raio, 1f - _definicao.FolgaParaVirar + Tolerancia);
            Assert.AreEqual(-1, _faxineiro.Ronda.Sentido);
            Assert.AreEqual(-1f, _faxineiro.transform.forward.x, Tolerancia, "virado para o oeste");
        }

        [Test]
        public void ParedesNosDoisLados_FicaParado()
        {
            Parede(Raio + 0.05f);
            var oeste = Parede(0f);
            oeste.transform.localPosition = new Vector3(-(Raio + 0.05f) - 0.5f, 0.5f, 0f);
            Physics.SyncTransforms();

            Assert.IsFalse(_faxineiro.Andar(1f / 60f));
            Assert.AreEqual(0f, X, Tolerancia);
            Assert.IsTrue(_faxineiro.Ronda.Parado);
        }

        [Test]
        public void AoMorrer_DesligaOColisorEParaDeAndar()
        {
            Assert.AreEqual(ResultadoDoDano.Morte, _vida.ReceberDano(1f));

            Assert.IsTrue(_faxineiro.Morto);
            Assert.IsFalse(_faxineiro.GetComponent<CapsuleCollider>().enabled);
            Assert.IsFalse(_faxineiro.Andar(1f / 60f));
            Assert.AreEqual(0f, X, Tolerancia);
        }

        [Test]
        public void SemAnimacaoDeMorrer_OCorpoFicaSoOTempoCaido()
        {
            Assert.AreEqual(_definicao.TempoCaido, _faxineiro.DuracaoDoCorpo, Tolerancia);
        }

        [Test]
        public void ValoresPadrao_DaDefinicao()
        {
            Assert.AreEqual(1.5f, _definicao.Velocidade);
            Assert.AreEqual(0.1f, _definicao.FolgaParaVirar);
            Assert.AreEqual(1f, _definicao.TempoCaido);
            Assert.AreEqual(0.15f, _definicao.AlcanceDoToque);
            Assert.AreEqual(1f / 12f, _definicao.DanoDoToque);
            Assert.AreEqual(1.5f, _definicao.DistanciaDoTranco);
            Assert.AreEqual(1.5f, _definicao.TamanhoParaComer);
            Assert.AreEqual(3f, _definicao.DistanciaParaPerseguir);
            Assert.AreEqual(5f, _definicao.DistanciaParaDesistir);
            Assert.AreEqual(1, _definicao.Carnes);
            Assert.IsTrue(_definicao.DropAleatorio);
            Assert.AreEqual(0.5f, _definicao.ChanceDeProduto);
            Assert.AreEqual(2, _definicao.CristaisNoDrop);
            Assert.AreEqual(0.5f, _definicao.RaioDosItens);
            Assert.AreEqual(0.8f, _definicao.AlturaDosItens);
            Assert.AreEqual(0.4f, _definicao.DuracaoDaQuedaDosItens);
            Assert.AreEqual(0.6f, _definicao.AlturaDoArcoDosItens);
        }
    }
}
