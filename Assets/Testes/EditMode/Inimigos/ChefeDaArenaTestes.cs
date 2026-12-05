using ColetorDeCristais.Atributos;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do <see cref="ChefeDaArena"/> com o Carniça de verdade, num nível de teste: a perseguição em linha reta, a
    /// batida forte (nunca é comido), a barreira de gelo, o Bote e a morte, que leva à vitória na luta da última onda. O
    /// chefe fica no centro, e o Carniça, a leste dele.
    /// </summary>
    public class ChefeDaArenaTestes
    {
        private const float RaioDoChefe = 0.9f;
        private const float Tolerancia = 0.0001f;

        private GameObject _jogador;
        private GameObject _raiz;
        private ControladorDoNivel _nivel;
        private ChefeDaArena _chefe;
        private CorpoDoJogador _corpo;
        private InvestidaDoJogador _investida;
        private DefinicaoCorpo _definicaoDoCorpo;
        private DefinicaoNivel _definicaoDoNivel;
        private DefinicaoChefeDaArena _definicao;
        private GameObject _objetoDaPartida;
        private DefinicaoPartida _definicaoDaPartida;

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
            MontagemDeTeste.Chamar(_corpo, "LateUpdate");

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            _nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(_nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(_nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(_nivel, "Awake");

            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoChefeDaArena>("Assets/Dados/Inimigos/ChefeDaArena.asset"));
            var objeto = new GameObject("ChefeDeTeste");
            objeto.transform.position = MontagemDeTeste.Origem;
            var capsula = objeto.AddComponent<CapsuleCollider>();
            capsula.radius = RaioDoChefe;
            capsula.height = 3f;
            capsula.center = new Vector3(0f, 1.55f, 0f);
            var vida = objeto.AddComponent<VidaDoInimigo>();
            MontagemDeTeste.Definir(vida, "vidaMaxima", 3f);
            _chefe = objeto.AddComponent<ChefeDaArena>();
            MontagemDeTeste.Ligar(_chefe, "definicao", _definicao);
            MontagemDeTeste.Ligar(_chefe, "nivel", _nivel);
            MontagemDeTeste.Chamar(vida, "Awake");
            MontagemDeTeste.Chamar(_chefe, "Awake");
            Physics.SyncTransforms();
        }

        [TearDown]
        public void Limpar()
        {
            if (_chefe != null)
            {
                Object.DestroyImmediate(_chefe.gameObject);
            }

            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicaoDoCorpo);
            Object.DestroyImmediate(_definicaoDoNivel);
            Object.DestroyImmediate(_definicao);
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_definicaoDaPartida);
        }

        private float RaioDoJogador => 0.5f * _jogador.transform.lossyScale.x;

        private float Espaco => _jogador.transform.position.x - _chefe.transform.position.x - RaioDoChefe - RaioDoJogador;

        // Põe o Carniça a leste, com o espaço dado entre as bordas.
        private void PorJogador(float folga)
        {
            var x = _chefe.transform.position.x + RaioDoChefe + RaioDoJogador + folga;
            _jogador.transform.position = new Vector3(x, _jogador.transform.position.y, _chefe.transform.position.z);
            Physics.SyncTransforms();
        }

        private void Tamanho(float tamanho)
        {
            _corpo.Tamanho.AdicionarModificador(new Modificador(tamanho - _corpo.Tamanho.ValorFinal, TipoModificador.Plano));
            MontagemDeTeste.Chamar(_corpo, "LateUpdate");
        }

        private void Sorvete() => MontagemDeTeste.Efeito("BarreiraSorvete").Aplicar(_jogador.GetComponent<ColetorDoJogador>());

        [Test]
        public void Longe_NaoToca()
        {
            PorJogador(0.5f);

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _chefe.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Encostado_LevaABatidaForte_E3MDeTranco()
        {
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
            Assert.AreEqual(1f / 3f - 1f / 4f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsTrue(_corpo.EmTranco);
            Assert.IsTrue(_corpo.Invulneravel);
        }

        [Test]
        public void AteOAlcanceDoToque_Conta()
        {
            PorJogador(0.145f);
            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
        }

        [Test]
        public void Grande_NuncaComeOChefe()
        {
            Tamanho(5f);
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
            Assert.IsFalse(_chefe.Morto);
            Assert.AreEqual(5f - 1f / 4f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void ComBarreira_BloqueiaABatida()
        {
            Sorvete();
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsFalse(_corpo.EmTranco);
        }

        [Test]
        public void ComBarreira_FicaMaisLentoPerto()
        {
            PorJogador(1f);
            var semBarreira = (float)MontagemDeTeste.Chamar(_chefe, "FatorDaBarreira");
            Sorvete();
            var comBarreira = (float)MontagemDeTeste.Chamar(_chefe, "FatorDaBarreira");

            Assert.AreEqual(1f, semBarreira);
            Assert.Less(comBarreira, 1f);
        }

        [Test]
        public void Mover_AndaAteOCarnica_AVelocidadeDaDefinicao_EVirado()
        {
            PorJogador(5f);
            var antes = _chefe.transform.position;

            Assert.IsTrue(_chefe.Mover(0.5f));

            Assert.AreEqual(1f, _chefe.transform.position.x - antes.x, Tolerancia, "2 m/s por 0,5 s");
            Assert.AreEqual(antes.z, _chefe.transform.position.z, Tolerancia);
            Assert.AreEqual(1f, _chefe.transform.forward.x, Tolerancia);
        }

        [Test]
        public void Mover_ParaPertoDoCarnica_SemEntrarNele_EAlcancaOToque()
        {
            PorJogador(2f);
            for (var i = 0; i < 120; i++)
            {
                _chefe.Mover(1f / 60f);
                Physics.SyncTransforms();
            }

            // O Carniça pequeno fica abaixo da base arredondada da cápsula, então a sobreposição é conferida em 3D.
            var controle = _jogador.GetComponent<CharacterController>();
            var capsula = _chefe.GetComponent<CapsuleCollider>();
            var sobrepostos = Physics.ComputePenetration(capsula, capsula.transform.position, capsula.transform.rotation,
                controle, controle.transform.position, controle.transform.rotation, out _, out var profundidade);
            Assert.IsFalse(sobrepostos && profundidade > 0.001f, $"não entra no Carniça (entrou {profundidade:F3} m)");
            Assert.GreaterOrEqual(Espaco, _definicao.Parametros.Folga - 0.001f, "para na folga, medida no chão");
            Assert.LessOrEqual(Espaco, _definicao.Parametros.AlcanceDoToque, "fica ao alcance do toque");
            Assert.IsFalse(_chefe.Mover(1f / 60f), "parado na folga");
        }

        [Test]
        public void Mover_SemOCarnicaLigado_FicaParado()
        {
            PorJogador(5f);
            _jogador.GetComponent<CharacterController>().gameObject.SetActive(false);

            Assert.IsFalse(_chefe.Mover(0.5f));
            Assert.AreEqual(Vector2.zero, _chefe.UltimoPasso);
        }

        [Test]
        public void AndandoAteOCarnicaNumBoteContraEle_PerdeVida_ENaoMachuca()
        {
            _jogador.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
            PorJogador(0.14f);
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsTrue(_chefe.Mover(1f / 60f), "ainda há espaço para um passo");

            _chefe.Tocar();

            Assert.Less(_chefe.Vida.Atual, 3f);
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Morto_NaoTocaNemAnda_EDesligaOColisor()
        {
            _chefe.Vida.ReceberDano(3f);
            PorJogador(0.05f);

            Assert.IsTrue(_chefe.Morto);
            Assert.IsFalse(_chefe.GetComponent<CapsuleCollider>().enabled);
            Assert.AreEqual(ReacaoAoToque.Nenhuma, _chefe.Tocar());
            PorJogador(5f);
            Assert.IsFalse(_chefe.Mover(0.5f));
        }

        [Test]
        public void SemPartida_LutaComONivelEmJogo()
        {
            Assert.IsTrue(_chefe.EmLuta);
        }

        [Test]
        public void ComPartida_SoLutaNaLutaDaArena()
        {
            var partida = CriarPartida();
            Assert.IsFalse(_chefe.EmLuta, "na onda 1");

            ChegarALutaDaArena(partida);

            Assert.IsTrue(_chefe.EmLuta);
        }

        private ControladorDaPartida CriarPartida()
        {
            _jogador.transform.position = MontagemDeTeste.Origem + new Vector3(30f, 0f, 0f);
            _definicaoDaPartida = Object.Instantiate(
                MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaDoMercadinho.asset"));
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            var itens = new GameObject("Itens").transform;
            itens.SetParent(_objetoDaPartida.transform, false);
            var partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(partida, "definicao", _definicaoDaPartida);
            MontagemDeTeste.Ligar(partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(partida, "grupoDeItens", itens);
            MontagemDeTeste.Chamar(partida, "Awake");
            MontagemDeTeste.Ligar(_nivel, "partida", partida);
            return partida;
        }

        // Vence a luta da onda 1, passa pelo chefe da onda 2 e pela apresentação do chefe da arena.
        private static void ChegarALutaDaArena(ControladorDaPartida partida)
        {
            partida.Ciclo.Atualizar(1000f);
            Assert.IsTrue(partida.VencerLuta());
            partida.Ciclo.Atualizar(1000f);
            MontagemDeTeste.Chamar(partida, "Update");
            partida.Continuar();
            partida.Ciclo.Atualizar(1000f, segurarOFim: true);
            MontagemDeTeste.Chamar(partida, "Update");
            Assert.IsTrue(partida.Ciclo.EmApresentacao);
            Assert.IsFalse(partida.Ciclo.EmLutaDaArena);
            partida.Ciclo.AvancarApresentacao(10f);
            Assert.IsTrue(partida.Ciclo.EmLutaDaArena);
        }

        [Test]
        public void Morrer_NaLutaDaArena_LevaAVitoria()
        {
            var partida = CriarPartida();
            ChegarALutaDaArena(partida);

            _chefe.Vida.ReceberDano(3f);

            Assert.AreEqual(EstadoDaPartida.Vitoria, partida.Ciclo.Estado);
        }

        [Test]
        public void SemNivel_RegistraErroESeDesliga()
        {
            var objeto = new GameObject("ChefeSemNivel");
            objeto.AddComponent<CapsuleCollider>();
            var chefe = objeto.AddComponent<ChefeDaArena>();
            MontagemDeTeste.Ligar(chefe, "definicao", _definicao);
            MontagemDeTeste.Chamar(objeto.GetComponent<VidaDoInimigo>(), "Awake");
            LogAssert.Expect(LogType.Error, "ChefeSemNivel: o chefe da arena precisa da definição e do nível; ele não vai lutar.");

            MontagemDeTeste.Chamar(chefe, "Awake");

            Assert.IsFalse(chefe.enabled);
            Assert.AreEqual(ReacaoAoToque.Nenhuma, chefe.Tocar());
            Object.DestroyImmediate(objeto);
        }
    }
}
