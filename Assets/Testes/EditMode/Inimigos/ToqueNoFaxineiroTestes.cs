using ColetorDeCristais.Atributos;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do toque do <see cref="Faxineiro"/> com o Carniça de verdade, num nível de teste: a batida fraca, comer pelo
    /// tamanho, a barreira de gelo e o Bote. O faxineiro fica no centro, e o Carniça, a leste dele.
    /// </summary>
    public class ToqueNoFaxineiroTestes
    {
        private const float RaioDoFaxineiro = 0.22f;
        private const float Tolerancia = 0.0001f;

        private GameObject _jogador;
        private GameObject _raiz;
        private Faxineiro _faxineiro;
        private CorpoDoJogador _corpo;
        private InvestidaDoJogador _investida;
        private DefinicaoCorpo _definicaoDoCorpo;
        private DefinicaoNivel _definicaoDoNivel;
        private DefinicaoFaxineiro _definicao;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _corpo = _jogador.GetComponent<CorpoDoJogador>();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _investida.Liberar();
            // Sem o sorteio da carne estragada, que criaria um item na cena aberta.
            _definicaoDoCorpo = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset"));
            MontagemDeTeste.Definir(_definicaoDoCorpo, "chanceDeCarneEstragada", 0f);
            MontagemDeTeste.Ligar(_corpo, "definicao", _definicaoDoCorpo);
            // Aplica o tamanho inicial na escala, como no jogo.
            MontagemDeTeste.Chamar(_corpo, "LateUpdate");

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(nivel, "Awake");

            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset"));
            var objeto = new GameObject("FaxineiroDeTeste");
            objeto.transform.SetParent(_raiz.transform, false);
            var capsula = objeto.AddComponent<CapsuleCollider>();
            capsula.radius = RaioDoFaxineiro;
            capsula.height = 0.72f;
            capsula.center = new Vector3(0f, 0.41f, 0f);
            _faxineiro = objeto.AddComponent<Faxineiro>();
            MontagemDeTeste.Ligar(_faxineiro, "definicao", _definicao);
            MontagemDeTeste.Chamar(objeto.GetComponent<VidaDoInimigo>(), "Awake");
            MontagemDeTeste.Chamar(_faxineiro, "Awake");
            MontagemDeTeste.Chamar(_faxineiro, "Start");
            Physics.SyncTransforms();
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

        private float RaioDoJogador => 0.5f * _jogador.transform.lossyScale.x;

        // Põe o Carniça a leste, com o espaço dado entre as bordas.
        private void PorJogador(float folga)
        {
            var x = _faxineiro.transform.position.x + RaioDoFaxineiro + RaioDoJogador + folga;
            _jogador.transform.position = new Vector3(x, _jogador.transform.position.y, _faxineiro.transform.position.z);
            Physics.SyncTransforms();
        }

        private void Tamanho(float tamanho)
        {
            _corpo.Tamanho.AdicionarModificador(new Modificador(tamanho - _corpo.Tamanho.ValorFinal, TipoModificador.Plano));
            MontagemDeTeste.Chamar(_corpo, "LateUpdate");
        }

        private void Sorvete() => MontagemDeTeste.Efeito("BarreiraSorvete").Aplicar(_jogador.GetComponent<ColetorDoJogador>());

        private float Fator() => (float)MontagemDeTeste.Chamar(_faxineiro, "FatorDaBarreira");

        [Test]
        public void Longe_NaoToca()
        {
            PorJogador(0.5f);

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _faxineiro.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Encostado_Pequeno_LevaABatidaFraca()
        {
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Bater, _faxineiro.Tocar());
            Assert.AreEqual(1f / 3f - 1f / 12f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsTrue(_corpo.EmTranco);
            Assert.IsTrue(_corpo.Invulneravel);
            Assert.IsFalse(_faxineiro.Morto);
        }

        [Test]
        public void ATeOAlcanceDoToque_Conta()
        {
            PorJogador(_definicao.AlcanceDoToque - 0.005f);
            Assert.AreEqual(ReacaoAoToque.Bater, _faxineiro.Tocar());
        }

        [Test]
        public void LogoDepoisDaBatida_InvulneravelNaoEncolheDeNovo()
        {
            PorJogador(0.1f);
            _faxineiro.Tocar();

            _faxineiro.Tocar();

            Assert.AreEqual(1f / 3f - 1f / 12f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Grande_ComeOFaxineiro_SemEncolher()
        {
            Tamanho(1.5f);
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Comer, _faxineiro.Tocar());
            Assert.IsTrue(_faxineiro.Morto);
            Assert.IsFalse(_faxineiro.GetComponent<CapsuleCollider>().enabled);
            Assert.AreEqual(1.5f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsFalse(_corpo.Invulneravel);
        }

        [Test]
        public void QueNaoPodeSerComido_GrandeLevaABatida()
        {
            MontagemDeTeste.Definir(_definicao, "podeSerComido", false);
            Tamanho(3f);
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Bater, _faxineiro.Tocar());
            Assert.IsFalse(_faxineiro.Morto);
            Assert.AreEqual(3f - 1f / 12f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void QuaseGrande_AindaLevaABatida()
        {
            Tamanho(1.5f - 1f / 24f);
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Bater, _faxineiro.Tocar());
            Assert.IsFalse(_faxineiro.Morto);
        }

        [Test]
        public void Morto_NaoTocaMais()
        {
            _faxineiro.GetComponent<VidaDoInimigo>().ReceberDano(1f);
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _faxineiro.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void ComBarreira_BloqueiaABatida()
        {
            Sorvete();
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Bater, _faxineiro.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsFalse(_corpo.EmTranco);
            Assert.IsTrue(_corpo.Invulneravel);
        }

        [Test]
        public void Barreira_DeixaLentoATe2MDaBorda()
        {
            PorJogador(1f);
            Assert.AreEqual(1f, Fator(), "sem barreira");
            Sorvete();
            Assert.AreEqual(0.5f, Fator(), "perto");
            // A distância vai do centro do Carniça até a borda do faxineiro.
            PorJogador(1.99f - RaioDoJogador);
            Assert.AreEqual(0.5f, Fator(), "a 1,99 m");
            PorJogador(2.01f - RaioDoJogador);
            Assert.AreEqual(1f, Fator(), "a 2,01 m");
        }

        [Test]
        public void NoBote_OToqueNaoMachuca()
        {
            Assert.IsTrue(_investida.TentarIniciar());
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _faxineiro.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsFalse(_faxineiro.Morto, "o Bote vai para o norte, sem ir contra ele");
        }

        [Test]
        public void AndandoAteOCarnicaNumBoteContraEle_Morre()
        {
            // O Carniça a leste, virado para o oeste, num Bote contra o faxineiro, que anda para o leste.
            _jogador.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
            PorJogador(0.14f);
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsTrue(_faxineiro.Andar(1f / 60f), "ainda há espaço para um passo");

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _faxineiro.Tocar());
            Assert.IsTrue(_faxineiro.Morto);
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void SemNivel_NaoHaToque()
        {
            _faxineiro.transform.SetParent(null, true);
            MontagemDeTeste.Chamar(_faxineiro, "Start");
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _faxineiro.Tocar());
            Object.DestroyImmediate(_faxineiro.gameObject);
        }
    }
}
