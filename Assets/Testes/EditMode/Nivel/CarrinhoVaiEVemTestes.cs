using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes do <see cref="CarrinhoVaiEVem"/> com a barreira de gelo, com os ricochetes e com o personagem sem ter para
    /// onde ir. O carrinho tem 1 m de lado e anda para +Z; o personagem fica na frente dele.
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
        private BoxCollider _parede;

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
            // Como na cena.
            objeto.AddComponent<Rigidbody>().isKinematic = true;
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

        private float Raio => _jogador.GetComponent<CharacterController>().radius * _jogador.transform.lossyScale.x;

        // Parede na frente do carrinho: o personagem fica entre os dois, quase encostado nela.
        private void PorParede(float folga)
        {
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.size = new Vector3(6f, 6f, 1f);
            parede.transform.position = _jogador.transform.position + new Vector3(0f, 0f, Raio + folga + 0.5f);
            _parede = parede;
            Physics.SyncTransforms();
        }

        // Anda em passos de 1/60 s e devolve o maior e o último Z do carrinho (a partir da posição inicial dele).
        private (float Maior, float Ultimo) Andar(float segundos)
        {
            var inicio = _raiz.transform.position.z;
            var maior = float.MinValue;
            for (var i = 0; i < Mathf.RoundToInt(segundos * 60f); i++)
            {
                MontagemDeTeste.Chamar(_carrinho, "Andar", 1f / 60f);
                Physics.SyncTransforms();
                var carrinho = _carrinho.transform.position;
                maior = Mathf.Max(maior, carrinho.z - inicio);
                var jogador = _jogador.transform.position;
                var distancia = new Retangulo(new Vector2(carrinho.x, carrinho.z), Vector2.one).DistanciaAte(new Vector2(jogador.x, jogador.z));
                Assert.GreaterOrEqual(distancia, Raio - 0.001f, $"passo {i}: o carrinho não entra no personagem");
                if (_parede != null)
                {
                    var ateAParede = _parede.bounds.min.z - jogador.z - Raio;
                    Assert.GreaterOrEqual(ateAParede, -0.001f, $"passo {i}: o personagem não entra na parede");
                    // Com menos espaço, em Play Mode, o CharacterController se afasta do carrinho entrando na parede. Aqui
                    // (EditMode) isso não acontece, então o teste confere o espaço.
                    Assert.GreaterOrEqual(distancia - Raio + ateAParede, 2f * _jogador.GetComponent<CharacterController>().skinWidth - 0.001f,
                        $"passo {i}: cabe uma pele de cada lado");
                }
            }

            return (maior, _carrinho.transform.position.z - inicio);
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
        public void SemParaOndeIr_VoltaDoMesmoLugarEBateUmaVez()
        {
            PorJogador(1.5f);
            PorParede(0.1f);
            var jogador = _jogador.transform.position;
            var (maior, ultimo) = Andar(0.6f);

            Assert.That(maior, Is.InRange(0.5f, 1.2f), "chega ao personagem e vira");
            Assert.Less(ultimo, maior - 0.3f, "voltando");
            Assert.AreEqual(1f / 6f, _corpo.Tamanho.ValorFinal, 0.0001f, "uma batida");
            Assert.AreEqual(jogador.y, _jogador.transform.position.y, 0.001f, "na mesma altura");
        }

        // Com o bloqueio do sorvete, o tamanho não muda e o personagem fica invulnerável: nada o solta, só a virada.
        [TestCase(0.3333f, 0f)]
        [TestCase(0.3333f, 0.1f)]
        [TestCase(0.5f, 0.1f)]
        [TestCase(1f, 0.1f)]
        [TestCase(1f, 0.5f)]
        [TestCase(2f, 0.1f)]
        public void SemParaOndeIr_EmVariosTamanhos_NaoEntraNaParede(float tamanho, float folga)
        {
            Sorvete();
            _corpo.Tamanho.AdicionarModificador(Modificador.Plano(tamanho - _corpo.Tamanho.ValorFinal));
            MontagemDeTeste.Chamar(_corpo, "AplicarTamanho");
            PorJogador(0.5f + Raio + 1.4f);
            // Encostado, o CharacterController fica a uma pele da parede.
            PorParede(_jogador.GetComponent<CharacterController>().skinWidth + folga);
            var altura = _jogador.transform.position.y;
            var (maior, ultimo) = Andar(1.2f);

            Assert.Less(ultimo, maior - 0.3f, "voltando");
            Assert.AreEqual(altura, _jogador.transform.position.y, 0.001f, "na mesma altura");
            Assert.IsTrue(_corpo.Invulneravel, "a batida aconteceu e gastou o bloqueio");
        }

        [Test]
        public void SemParaOndeIr_DepoisDeVirar_SegueOVaiEVem()
        {
            PorJogador(1.5f);
            PorParede(0.1f);
            Andar(1f);
            _jogador.transform.position += new Vector3(4f, 0f, 0f);
            Physics.SyncTransforms();

            var (maior, _) = Andar(6f);
            Assert.AreEqual(5f, maior, 0.05f, "sem o personagem na frente, chega à outra ponta");
        }

        [Test]
        public void ComEspacoNaFrente_EmpurraSemVirar()
        {
            PorJogador(1.5f);
            var (maior, ultimo) = Andar(1.5f);

            Assert.AreEqual(3f, ultimo, 0.01f);
            Assert.AreEqual(maior, ultimo, 0.0001f);
        }

        // A parede fica a 0,05 m do personagem e gira em volta dele. Nos três casos, ela está no alcance da medida.
        [TestCase(0f, 0.05f)]
        [TestCase(30f, 0.059f)]
        [TestCase(60f, float.PositiveInfinity)]
        public void EspacoLivre_ContaSoAParedeQueSegura(float giro, float esperado)
        {
            PorJogador(1.5f);
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.size = new Vector3(6f, 6f, 1f);
            var rotacao = Quaternion.Euler(0f, giro, 0f);
            parede.transform.rotation = rotacao;
            parede.transform.position = _jogador.transform.position + rotacao * new Vector3(0f, 0f, Raio + 0.05f + 0.5f);
            Physics.SyncTransforms();

            var livre = (float)MontagemDeTeste.Chamar(_carrinho, "EspacoLivre", _jogador.GetComponent<CharacterController>(), Raio, Vector2.up, 0.17f);
            Assert.AreEqual(esperado, livre, 0.005f);
        }

        [Test]
        public void SemParaOndeIr_ComABatidaBloqueada_TambemVira()
        {
            Sorvete();
            PorJogador(1.5f);
            PorParede(0.1f);
            var (maior, ultimo) = Andar(0.6f);

            Assert.Less(ultimo, maior - 0.3f);
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, 0.0001f, "sem dano");
        }

        [Test]
        public void SemParaOndeIr_DepoisDeRicochetearNoCarrinho_ViraSemBater()
        {
            Ricochetes(1f);
            _jogador.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            PorJogador(1.5f);
            PorParede(0.1f);
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsTrue(_investida.TentarRicochetear(Vector3.forward, _carrinho.GetComponent<Collider>()));
            var (maior, ultimo) = Andar(0.6f);

            Assert.Less(ultimo, maior - 0.3f);
            Assert.IsFalse(_corpo.Invulneravel, "sem batida");
        }

        [Test]
        public void InvestidaSemRicochetes_LevaABatida()
        {
            _jogador.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Assert.IsTrue(_investida.TentarIniciar());
            Bater();
            Assert.IsTrue(_corpo.Invulneravel);
        }

        // Um chefe da arena (cápsula de 0,9 m de raio) com o centro a z do carrinho; sem definição, só serve de obstáculo.
        private ChefeDaArena PorChefe(float z)
        {
            _jogador.transform.position += new Vector3(30f, 0f, 0f);
            var objeto = new GameObject("ChefeDeTeste");
            objeto.transform.SetParent(_raiz.transform, false);
            objeto.transform.localPosition = new Vector3(0f, 0f, z);
            var capsula = objeto.AddComponent<CapsuleCollider>();
            capsula.radius = 0.9f;
            capsula.height = 3f;
            capsula.center = new Vector3(0f, 1.55f, 0f);
            var vida = objeto.AddComponent<VidaDoInimigo>();
            MontagemDeTeste.Definir(vida, "vidaMaxima", 3f);
            MontagemDeTeste.Chamar(vida, "Awake");
            var chefe = objeto.AddComponent<ChefeDaArena>();
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                "ChefeDeTeste: o chefe da arena precisa da definição e do nível; ele não vai lutar.");
            MontagemDeTeste.Chamar(chefe, "Awake");
            Physics.SyncTransforms();
            return chefe;
        }

        private bool EmpurrarFaxineiros()
        {
            var posicao = _carrinho.transform.position;
            return (bool)MontagemDeTeste.Chamar(_carrinho, "EmpurrarFaxineiros", new Vector2(0f, 0.1f),
                new Vector2(posicao.x, posicao.z + 0.1f));
        }

        [Test]
        public void ChefeDaArenaAFrente_Vira()
        {
            PorChefe(1.6f);
            Assert.IsTrue(EmpurrarFaxineiros());
        }

        [Test]
        public void ChefeDaArenaAtras_NaoVira()
        {
            PorChefe(-1.6f);
            Assert.IsFalse(EmpurrarFaxineiros());
        }

        [Test]
        public void ChefeDaArenaMorto_NaoVira()
        {
            var chefe = PorChefe(1.6f);
            chefe.Vida.ReceberDano(3f);
            Physics.SyncTransforms();
            Assert.IsTrue(chefe.Morto);
            Assert.IsFalse(EmpurrarFaxineiros());
        }
    }
}
