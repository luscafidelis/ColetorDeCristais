using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do empurrão dos carrinhos no <see cref="Faxineiro"/>: <see cref="Faxineiro.SerEmpurrado"/> sozinho e com o
    /// <see cref="CarrinhoVaiEVem"/> de verdade. O carrinho tem 1 m de lado, começa na origem do nível e anda para +Z; o
    /// Carniça fica longe, para não entrar na conta.
    /// </summary>
    public class EmpurraoNoFaxineiroTestes
    {
        private const float RaioDoFaxineiro = 0.22f;
        private const float Quadro = 1f / 60f;
        private const float Tolerancia = 0.002f;

        private GameObject _jogador;
        private GameObject _raiz;
        private CarrinhoVaiEVem _carrinho;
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
            MontagemDeTeste.Ligar(_jogador.GetComponent<CorpoDoJogador>(), "definicao", _definicaoDoCorpo);

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(nivel, "Awake");
            _jogador.transform.position = MontagemDeTeste.Origem + new Vector3(20f, _jogador.transform.position.y, 0f);

            var objeto = new GameObject("Carrinho");
            objeto.transform.SetParent(_raiz.transform, false);
            objeto.AddComponent<BoxCollider>();
            // Como na cena.
            objeto.AddComponent<Rigidbody>().isKinematic = true;
            _carrinho = objeto.AddComponent<CarrinhoVaiEVem>();
            Physics.SyncTransforms();
            MontagemDeTeste.Chamar(_carrinho, "Start");

            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset"));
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

        private BoxCollider Parede(Vector3 centroLocal, Vector3 tamanho)
        {
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.transform.localPosition = centroLocal;
            parede.size = tamanho;
            Physics.SyncTransforms();
            return parede;
        }

        private static Vector2 NoChao(Vector3 ponto) => new Vector2(ponto.x, ponto.z);

        // Base de 1 m de lado com o centro no ponto dado, em relação à origem do nível.
        private static Retangulo Base(float x, float z) => new Retangulo(NoChao(MontagemDeTeste.Origem) + new Vector2(x, z), Vector2.one);

        private Retangulo BaseDoCarrinho => new Retangulo(NoChao(_carrinho.transform.position), Vector2.one);

        private float Folga(Faxineiro faxineiro) =>
            BaseDoCarrinho.DistanciaAte(NoChao(faxineiro.transform.position)) - RaioDoFaxineiro;

        private static float VidaAtual(Faxineiro faxineiro) => faxineiro.GetComponent<VidaDoInimigo>().Atual;

        // Anda o carrinho em passos de 1/60 s, conferindo que ele nunca entra no faxineiro. Devolve o maior e o último Z do
        // carrinho, a partir da origem do nível.
        private (float Maior, float Ultimo) Andar(float segundos, Faxineiro faxineiro)
        {
            var inicio = _raiz.transform.position.z;
            var maior = float.MinValue;
            for (var i = 0; i < Mathf.RoundToInt(segundos * 60f); i++)
            {
                MontagemDeTeste.Chamar(_carrinho, "Andar", Quadro);
                Physics.SyncTransforms();
                maior = Mathf.Max(maior, _carrinho.transform.position.z - inicio);
                Assert.GreaterOrEqual(Folga(faxineiro), -0.001f, $"passo {i}: o carrinho não entra no faxineiro");
            }

            return (maior, _carrinho.transform.position.z - inicio);
        }

        [Test]
        public void SerEmpurrado_SaiDaFrenteNaDirecaoDoCarrinho()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            var antes = faxineiro.transform.position;
            // A base vai até z = 2,8: entra 0,02 m no faxineiro, que começa em z = 2,78.
            var baseDoCarrinho = Base(0f, 2.3f);

            Assert.IsFalse(faxineiro.SerEmpurrado(baseDoCarrinho, new Vector2(0f, 0.1f), null));

            var depois = faxineiro.transform.position;
            Assert.AreEqual(antes.x, depois.x, Tolerancia, "só anda na direção do carrinho");
            Assert.Greater(depois.z, antes.z);
            Assert.AreEqual(RaioDoFaxineiro, baseDoCarrinho.DistanciaAte(NoChao(depois)), 0.02f, "encostado na frente da base");
            Assert.GreaterOrEqual(baseDoCarrinho.DistanciaAte(NoChao(depois)), RaioDoFaxineiro);
        }

        [Test]
        public void SerEmpurrado_NaoTomaDano()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            var vida = VidaAtual(faxineiro);

            faxineiro.SerEmpurrado(Base(0f, 2.3f), new Vector2(0f, 0.1f), null);

            Assert.AreEqual(vida, VidaAtual(faxineiro));
            Assert.IsFalse(faxineiro.Morto);
        }

        [Test]
        public void SerEmpurrado_LongeDoCarrinho_NaoAnda()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            var antes = faxineiro.transform.position;

            Assert.IsFalse(faxineiro.SerEmpurrado(Base(0f, 1f), new Vector2(0f, 0.1f), null));

            Assert.AreEqual(antes, faxineiro.transform.position);
        }

        [Test]
        public void SerEmpurrado_ParedeAtras_ParaNelaESemSaida()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            // A parede começa em z = 3,23: sobra 0,01 m atrás do faxineiro, menos que o empurrão.
            var parede = Parede(new Vector3(0f, 1f, 3.73f), new Vector3(3f, 2f, 1f));

            Assert.IsTrue(faxineiro.SerEmpurrado(Base(0f, 2.3f), new Vector2(0f, 0.1f), null));

            Assert.LessOrEqual(faxineiro.transform.position.z + RaioDoFaxineiro, parede.bounds.min.z + 0.001f,
                "não entra na parede");
        }

        [Test]
        public void SerEmpurrado_ObjetoIgnorado_NaoSegura()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            var parede = Parede(new Vector3(0f, 1f, 3.73f), new Vector3(3f, 2f, 1f));

            Assert.IsFalse(faxineiro.SerEmpurrado(Base(0f, 2.3f), new Vector2(0f, 0.1f), parede.transform));
        }

        [Test]
        public void SerEmpurrado_Morto_NaoAnda()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            faxineiro.GetComponent<VidaDoInimigo>().ReceberDano(1f);
            var antes = faxineiro.transform.position;

            Assert.IsFalse(faxineiro.SerEmpurrado(Base(0f, 2.3f), new Vector2(0f, 0.1f), null));

            Assert.AreEqual(antes, faxineiro.transform.position);
        }

        [Test]
        public void SerEmpurrado_ColisorDesligado_NaoAnda()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 3f));
            faxineiro.GetComponent<CapsuleCollider>().enabled = false;
            var antes = faxineiro.transform.position;

            Assert.IsFalse(faxineiro.SerEmpurrado(Base(0f, 2.3f), new Vector2(0f, 0.1f), null));

            Assert.AreEqual(antes, faxineiro.transform.position);
        }

        [Test]
        public void Carrinho_EmpurraOFaxineiroNaFrenteSemDano()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 1f));
            var vida = VidaAtual(faxineiro);

            var (_, ultimo) = Andar(1f, faxineiro);

            Assert.AreEqual(2f, ultimo, 0.05f, "o carrinho anda sem parar");
            Assert.Greater(faxineiro.transform.position.z - MontagemDeTeste.Origem.z, 2.5f, "foi empurrado");
            Assert.AreEqual(0f, faxineiro.transform.position.x - MontagemDeTeste.Origem.x, Tolerancia);
            Assert.AreEqual(vida, VidaAtual(faxineiro));
        }

        [Test]
        public void Carrinho_FaxineiroContraAParede_Vira()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 1f));
            var parede = Parede(new Vector3(0f, 1f, 3f), new Vector3(3f, 2f, 1f));

            var (maior, ultimo) = Andar(2f, faxineiro);

            Assert.Less(maior, 2.5f - 2f * RaioDoFaxineiro - 0.5f + 0.05f, "para antes de prender o faxineiro");
            Assert.Less(ultimo, maior, "voltou");
            Assert.LessOrEqual(faxineiro.transform.position.z + RaioDoFaxineiro, parede.bounds.min.z + 0.001f,
                "o faxineiro não entra na parede");
        }

        [Test]
        public void Carrinho_FaxineiroAoLado_NaoEmpurra()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0.8f, 0f, 1f));
            var antes = faxineiro.transform.position;

            var (_, ultimo) = Andar(1f, faxineiro);

            Assert.AreEqual(2f, ultimo, 0.05f);
            Assert.AreEqual(antes, faxineiro.transform.position);
        }

        [Test]
        public void Carrinho_FaxineiroMorto_NaoEmpurra()
        {
            var faxineiro = CriarFaxineiro(new Vector3(0f, 0f, 1f));
            faxineiro.GetComponent<VidaDoInimigo>().ReceberDano(1f);
            var antes = faxineiro.transform.position;

            for (var i = 0; i < 30; i++)
            {
                MontagemDeTeste.Chamar(_carrinho, "Andar", Quadro);
                Physics.SyncTransforms();
            }

            Assert.AreEqual(antes, faxineiro.transform.position);
        }
    }
}
