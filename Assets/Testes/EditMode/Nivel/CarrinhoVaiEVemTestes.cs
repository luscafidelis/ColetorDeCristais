using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes do <see cref="CarrinhoVaiEVem"/> com a barreira de gelo e com os ricochetes. O carrinho tem 1 m de lado e
    /// anda para +Z; o personagem fica na frente dele.
    /// </summary>
    public class CarrinhoVaiEVemTestes
    {
        private GameObject _jogador;
        private GameObject _raiz;
        private CarrinhoVaiEVem _carrinho;
        private InvestidaDoJogador _investida;
        private CorpoDoJogador _corpo;
        private DefinicaoCorpo _definicaoDoCorpo;
        private DefinicaoNivel _definicaoDoNivel;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _investida.Liberar();
            _corpo = _jogador.GetComponent<CorpoDoJogador>();
            // Sem o sorteio da carne estragada, que criaria um item na cena aberta.
            _definicaoDoCorpo = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset"));
            MontagemDeTeste.Definir(_definicaoDoCorpo, "chanceDeCarneEstragada", 0f);
            MontagemDeTeste.Ligar(_corpo, "definicao", _definicaoDoCorpo);

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(nivel, "Awake");

            var objeto = new GameObject("Carrinho");
            objeto.transform.SetParent(_raiz.transform, false);
            objeto.AddComponent<BoxCollider>();
            _carrinho = objeto.AddComponent<CarrinhoVaiEVem>();
            Physics.SyncTransforms();
            MontagemDeTeste.Chamar(_carrinho, "Start");
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicaoDoCorpo);
            Object.DestroyImmediate(_definicaoDoNivel);
        }

        private void PorJogador(float z)
        {
            var posicao = _carrinho.transform.position;
            _jogador.transform.position = new Vector3(posicao.x, _jogador.transform.position.y, posicao.z + z);
            Physics.SyncTransforms();
        }

        // O carrinho anda 0,1 m para +Z e alcança o personagem, que está a 0,1 m da base dele.
        private void Bater()
        {
            PorJogador(0.6f);
            var posicao = _carrinho.transform.position;
            MontagemDeTeste.Chamar(_carrinho, "Empurrar", new Vector2(0f, 0.1f), new Vector2(posicao.x, posicao.z + 0.1f));
        }

        private float Fator() => (float)MontagemDeTeste.Chamar(_carrinho, "FatorDaBarreira");

        private void Sorvete() => MontagemDeTeste.Efeito("BarreiraSorvete").Aplicar(_jogador.GetComponent<ColetorDoJogador>());

        private void Ricochetes(float quantidade) =>
            _investida.Ricochetes.AdicionarModificador(new Modificador(quantidade, TipoModificador.Plano));

        [Test]
        public void Lentidao_PelaDistanciaAteABaseDoCarrinho()
        {
            PorJogador(0.5f);
            Assert.AreEqual(1f, Fator(), "sem barreira");
            Sorvete();
            Assert.AreEqual(0.5f, Fator(), "encostado");
            PorJogador(2.49f);
            Assert.AreEqual(0.5f, Fator(), "a 1,99 m da base");
            PorJogador(2.51f);
            Assert.AreEqual(1f, Fator(), "a 2,01 m da base");
        }

        [Test]
        public void SemInvestida_BateEEmpurra()
        {
            Bater();
            Assert.IsTrue(_corpo.EmTranco);
            Assert.AreEqual(1f / 6f, _corpo.Tamanho.ValorFinal, 0.0001f);
            Assert.Greater(_jogador.transform.position.z - _carrinho.transform.position.z, 0.6f);
        }

        [Test]
        public void ComBarreira_BloqueiaMasEmpurra()
        {
            Sorvete();
            Bater();
            Assert.IsFalse(_corpo.EmTranco);
            Assert.IsTrue(_corpo.Invulneravel);
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, 0.0001f);
            Assert.Greater(_jogador.transform.position.z - _carrinho.transform.position.z, 0.6f);
        }

        [Test]
        public void JaRicocheteouNoCarrinho_NaoBate_DepoisBateNormalmente()
        {
            Ricochetes(1f);
            _jogador.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsTrue(_investida.TentarRicochetear(Vector3.forward, _carrinho.GetComponent<Collider>()));
            Bater();
            Assert.IsFalse(_corpo.Invulneravel, "durante a investida");
            Assert.Greater(_jogador.transform.position.z - _carrinho.transform.position.z, 0.6f, "continua empurrando");

            _investida.Investida.Cancelar();
            Bater();
            Assert.IsTrue(_corpo.Invulneravel, "depois da investida");
        }

        [Test]
        public void CarrinhoAlcancaAInvestidaContraEle_ContaComoRicochete()
        {
            Ricochetes(1f);
            _jogador.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Assert.IsTrue(_investida.TentarIniciar());
            Bater();
            Assert.IsFalse(_corpo.Invulneravel);
            Assert.AreEqual(0, _investida.Investida.RicochetesRestantes);
            Assert.Greater(_investida.Investida.Velocidade.z, 0f);
        }

        [Test]
        public void InvestidaSemRicochetes_LevaABatida()
        {
            _jogador.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Assert.IsTrue(_investida.TentarIniciar());
            Bater();
            Assert.IsTrue(_corpo.Invulneravel);
        }
    }
}
