using System.Linq;
using System.Text.RegularExpressions;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Partida
{
    /// <summary>
    /// Testes da <see cref="PausaDaPartida"/> e da tela dela (<see cref="PainelDeItens"/>) com a partida, as ofertas, os
    /// avisos e o Bote. Usa uma partida com fim antecipado (<c>PartidaTutorial</c>), sem nenhum item na cena: sem algo que
    /// segure a onda, ela acaba no primeiro quadro.
    /// </summary>
    public class PausaDaPartidaTestes
    {
        private float _velocidade;
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private ColetorDoJogador _coletor;
        private InvestidaDoJogador _investida;
        private ProgressoDeExperiencia _progresso;
        private ControladorDaPartida _partida;
        private EscolhaDeEvolucao _escolha;
        private AvisosDeItens _avisos;
        private PausaDaPartida _pausa;

        [SetUp]
        public void Preparar()
        {
            _velocidade = Time.timeScale;
            Time.timeScale = 1f;
            _jogador = MontagemDeTeste.CriarJogador();
            _coletor = _jogador.GetComponent<ColetorDoJogador>();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _progresso = _jogador.GetComponent<ExperienciaDoJogador>().Progresso;
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao", MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaTutorial.asset"));
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            _escolha = _objetoDaPartida.AddComponent<EscolhaDeEvolucao>();
            _avisos = _objetoDaPartida.AddComponent<AvisosDeItens>();
            _pausa = _objetoDaPartida.AddComponent<PausaDaPartida>();
            var fonte = MontagemDeTeste.Asset<Font>("Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf");
            foreach (var componente in new MonoBehaviour[] { _escolha, _avisos, _pausa })
            {
                MontagemDeTeste.Ligar(componente, "fonte", fonte);
            }

            foreach (var componente in new MonoBehaviour[] { _partida, _escolha, _avisos, _pausa })
            {
                MontagemDeTeste.Chamar(componente, "Awake");
            }

            MontagemDeTeste.Chamar(_escolha, "Start");
            MontagemDeTeste.Chamar(_pausa, "Atualizar", false); // a onda já está em andamento
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_jogador);
            Time.timeScale = _velocidade;
        }

        private static DefinicaoCristal Item(string nome) =>
            MontagemDeTeste.Asset<DefinicaoCristal>($"Assets/Dados/Cristais/{nome}.asset");

        // Coleta um item e descarta as ofertas dos níveis que ele der: com uma oferta pendente, a pausa não abre.
        private void Coletar(string nome)
        {
            _coletor.Registrar(Item(nome));
            while (_progresso.EscolhasPendentes > 0)
            {
                _progresso.ConcluirEscolha();
            }
        }

        private void Apertar() => MontagemDeTeste.Chamar(_pausa, "Atualizar", true);

        // Um quadro na ordem do jogo, com o botão solto: ofertas, pausa, partida e avisos.
        private void Quadro()
        {
            MontagemDeTeste.Chamar(_escolha, "Update");
            MontagemDeTeste.Chamar(_pausa, "Atualizar", false);
            MontagemDeTeste.Chamar(_partida, "Update");
            MontagemDeTeste.Chamar(_avisos, "LateUpdate");
        }

        // --- Abrir e fechar ---

        [Test]
        public void Botao_PausaEVolta()
        {
            Apertar();
            Assert.IsTrue(_pausa.Aberta);
            Assert.IsTrue(_pausa.Painel.Visivel);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(_investida.EntradaBloqueada);
            Assert.IsTrue(_investida.enabled, "a pausa não desliga os controles");

            Apertar();
            Assert.IsFalse(_pausa.Aberta);
            Assert.IsFalse(_pausa.Painel.Visivel);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void VelocidadeAnterior_Volta()
        {
            Time.timeScale = 0.5f;
            Apertar();
            Assert.IsFalse(_pausa.Abrir(), "já aberta");
            Apertar();
            Assert.AreEqual(0.5f, Time.timeScale);
            _pausa.Fechar();
            Assert.AreEqual(0.5f, Time.timeScale);
        }

        [Test]
        public void BotaoDoBote_SoVoltaNoQuadroSeguinte()
        {
            Apertar();
            Apertar();
            MontagemDeTeste.Definir(_pausa, "_quadroDoFechamento", Time.frameCount);
            MontagemDeTeste.Chamar(_pausa, "Atualizar", false);
            Assert.IsTrue(_investida.EntradaBloqueada, "mesmo quadro");
            MontagemDeTeste.Definir(_pausa, "_quadroDoFechamento", Time.frameCount - 1);
            MontagemDeTeste.Chamar(_pausa, "Atualizar", false);
            Assert.IsFalse(_investida.EntradaBloqueada, "quadro seguinte");
        }

        [Test]
        public void ReabrirNoQuadroSeguinte_ContinuaBloqueandoOBote()
        {
            Apertar();
            Apertar();
            MontagemDeTeste.Definir(_pausa, "_quadroDoFechamento", Time.frameCount - 1);
            Apertar();
            Assert.IsTrue(_pausa.Aberta);
            Assert.IsTrue(_investida.EntradaBloqueada);
        }

        [Test]
        public void Pausa_NaoCancelaOBoteEmAndamento()
        {
            _investida.Liberar();
            Assert.IsTrue(_investida.TentarIniciar());
            Apertar();
            Quadro();
            Assert.IsTrue(_investida.EmInvestida);
            Apertar();
            Assert.IsTrue(_investida.EmInvestida);
        }

        [Test]
        public void Desligar_VoltaAoJogoNaHora_ENaoAbreDesligada()
        {
            Apertar();
            MontagemDeTeste.Chamar(_pausa, "OnDisable");
            Assert.IsFalse(_pausa.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_investida.EntradaBloqueada);
            _pausa.enabled = false;
            Assert.IsFalse(_pausa.Abrir());
        }

        [Test]
        public void PainelDestruido_FecharVoltaAoJogoELiberaOBote()
        {
            Coletar("Lata");
            Coletar("Tomate");
            Apertar();
            Object.DestroyImmediate(_pausa.Painel.gameObject);
            Apertar();
            Assert.IsFalse(_pausa.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreSame(Item("Tomate").Cartaz, _avisos.Fila.Atual, "o cartaz lido sai");
            MontagemDeTeste.Definir(_pausa, "_quadroDoFechamento", Time.frameCount - 1);
            MontagemDeTeste.Chamar(_pausa, "Atualizar", false);
            Assert.IsFalse(_investida.EntradaBloqueada);
        }

        [Test]
        public void PainelDestruido_DesligarVoltaAoJogoELiberaOBote()
        {
            Apertar();
            Object.DestroyImmediate(_pausa.Painel.gameObject);
            MontagemDeTeste.Chamar(_pausa, "OnDisable");
            Assert.IsFalse(_pausa.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_investida.EntradaBloqueada);
        }

        // --- Partida ---

        [Test]
        public void Aberta_AOndaNaoAcabaEOTempoNaoPassa()
        {
            var tempo = _partida.Ciclo.TempoRestante;
            Apertar();
            for (var i = 0; i < 3; i++)
            {
                Quadro();
            }

            Assert.IsTrue(_partida.Ciclo.EmOnda);
            Assert.AreEqual(tempo, _partida.Ciclo.TempoRestante);
            Assert.AreEqual(0, _partida.ItensQueFaltam, "a contagem continua");
            Apertar();
            Quadro();
            Assert.IsFalse(_partida.Ciclo.EmOnda, "sem a pausa, a onda acaba");
        }

        [Test]
        public void Derrota_FechaENaoAbreDeNovo()
        {
            Apertar();
            _partida.DerrotarJogador();
            Quadro();
            Assert.IsFalse(_pausa.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(EstadoDaPartida.Derrota, _partida.Ciclo.Estado);
            Apertar();
            Assert.IsFalse(_pausa.Aberta);
            Assert.IsFalse(_pausa.Abrir());
        }

        [Test]
        public void BotaoQuePassaDoChefe_NaoPausaAOndaSeguinte()
        {
            // No quadro anterior, a partida ainda estava no chefe; neste, a onda já começou.
            MontagemDeTeste.Definir(_pausa, "_emJogoNoQuadroAnterior", false);
            Apertar();
            Assert.IsFalse(_pausa.Aberta);
            Apertar();
            Assert.IsTrue(_pausa.Aberta, "no quadro seguinte, o botão já vale");
        }

        // --- Ofertas ---

        [Test]
        public void OfertaPendenteOuAberta_NaoPausa()
        {
            _progresso.Ganhar(3);
            Apertar();
            Assert.IsFalse(_pausa.Aberta, "pendente");
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsTrue(_escolha.Aberta);
            Apertar();
            Assert.IsFalse(_pausa.Aberta, "na tela");
        }

        [Test]
        public void OfertaFechadaNesteQuadro_SoPausaNoSeguinte()
        {
            _progresso.Ganhar(3);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsTrue(_escolha.Escolher(0));
            MontagemDeTeste.Definir(_escolha, "_quadroDoFechamento", Time.frameCount);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Apertar();
            Assert.IsFalse(_pausa.Aberta);
            MontagemDeTeste.Definir(_escolha, "_quadroDoFechamento", Time.frameCount - 1);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Apertar();
            Assert.IsTrue(_pausa.Aberta);
        }

        [Test]
        public void OfertaGanhaComAPausaAberta_EsperaAPausaFechar()
        {
            Apertar();
            _progresso.Ganhar(3);
            Quadro();
            Assert.IsFalse(_escolha.Aberta);
            Apertar();
            Assert.AreEqual(1f, Time.timeScale);
            Quadro();
            Assert.IsTrue(_escolha.Aberta);
            _escolha.Escolher(0);
            Assert.AreEqual(1f, Time.timeScale, "as duas pausas não misturam as velocidades");
        }

        [Test]
        public void Bloqueios_UmaTelaNaoLiberaOBoteDaOutra()
        {
            Apertar();
            MontagemDeTeste.Chamar(_escolha, "OnDisable");
            Assert.IsTrue(_investida.EntradaBloqueada);
            MontagemDeTeste.Chamar(_pausa, "OnDisable");
            Assert.IsFalse(_investida.EntradaBloqueada);
        }

        // --- Itens ---

        [Test]
        public void SemItens_MostraOTextoESemCartaz()
        {
            Apertar();
            Assert.AreEqual(-1, _pausa.Painel.Selecionado);
            Assert.IsFalse(_pausa.Painel.Cartaz.gameObject.activeSelf);
            Assert.IsTrue(_pausa.Painel.transform.Find("Itens/SemItens").gameObject.activeSelf);
            Assert.IsEmpty(_pausa.Painel.GetComponentsInChildren<CelulaDeItem>());
        }

        [Test]
        public void ComCartazLateral_AbreNele_EEleSaiAoVoltar()
        {
            Coletar("Lata");
            Coletar("Tomate");
            MontagemDeTeste.Chamar(_avisos, "LateUpdate");
            Apertar();
            Assert.AreEqual(0, _pausa.Painel.Selecionado, "o da tela, e não o último");
            Assert.AreEqual("Lata", NomeNoCartaz());
            MontagemDeTeste.Chamar(_avisos, "LateUpdate");
            Assert.IsFalse(_avisos.Aviso.Visivel);

            Apertar();
            Assert.AreSame(Item("Tomate").Cartaz, _avisos.Fila.Atual);
            MontagemDeTeste.Chamar(_avisos, "LateUpdate");
            Assert.IsTrue(_avisos.Aviso.Visivel);
        }

        [Test]
        public void SemCartazLateral_AbreNoUltimoObtido_ComOEfeitoCompleto()
        {
            Coletar("Lata");
            Coletar("Experiencia");
            Coletar("Lata");
            Coletar("Experiencia");
            while (_avisos.Fila.Atual != null)
            {
                _avisos.Fila.Dispensar();
            }

            Apertar();
            Assert.AreEqual(1, _pausa.Painel.Selecionado);
            var cartaz = _pausa.Painel.Cartaz.transform;
            Assert.AreEqual("Experiência +1", cartaz.Find("Explicacao").GetComponent<UnityEngine.UI.Text>().text);
            Assert.AreEqual("O Faro puxa de mais longe", cartaz.Find("Observacao").GetComponent<UnityEngine.UI.Text>().text);
            Assert.IsNull(cartaz.Find("Tecla"));
            Assert.IsNull(_pausa.Painel.Cartaz.Botao);
        }

        [Test]
        public void Grade_NaOrdemComAsQuantidades_ESeAtualizaAoReabrir()
        {
            Coletar("Lata");
            Coletar("Tomate");
            Coletar("Lata");
            Apertar();
            CollectionAssert.AreEqual(new[] { "x2", "x1" }, Quantidades());
            Apertar();
            Coletar("Tomate");
            Coletar("Pao");
            Apertar();
            CollectionAssert.AreEqual(new[] { "x2", "x2", "x1" }, Quantidades());
        }

        [Test]
        public void Selecionar_TrocaOCartazEADestacada()
        {
            Coletar("Lata");
            Coletar("Tomate");
            Apertar();
            _pausa.Painel.Selecionar(1);
            Assert.AreEqual("Tomate", NomeNoCartaz());
            _pausa.Painel.Selecionar(2);
            _pausa.Painel.Selecionar(-1);
            Assert.AreEqual(1, _pausa.Painel.Selecionado);
            var bordas = _pausa.Painel.GetComponentsInChildren<CelulaDeItem>()
                .Select(celula => celula.transform.Find("Borda").gameObject.activeSelf);
            CollectionAssert.AreEqual(new[] { false, true }, bordas);
        }

        [Test]
        public void Grade_VizinhosLigadosNaNavegacao()
        {
            Coletar("Lata");
            Coletar("Tomate");
            Apertar();
            var celulas = _pausa.Painel.GetComponentsInChildren<CelulaDeItem>();
            Assert.AreSame(celulas[1].Botao, celulas[0].Botao.navigation.selectOnRight);
            Assert.AreSame(celulas[0].Botao, celulas[1].Botao.navigation.selectOnLeft);
            Assert.IsNull(celulas[1].Botao.navigation.selectOnRight);
            Assert.IsNull(celulas[0].Botao.navigation.selectOnDown);
        }

        // --- Mouse ---

        [Test]
        public void MouseParadoNaGrade_NaoTrocaOItemInicial_NemAoReabrir() => ComMouse(posicao =>
        {
            for (var vez = 0; vez < 2; vez++)
            {
                Apertar();
                var inicial = _pausa.Painel.Selecionado;
                Entrar(1 - inicial, posicao);
                Mover(1 - inicial, posicao);
                Assert.AreEqual(inicial, _pausa.Painel.Selecionado, $"abertura {vez + 1}");
                Mover(1 - inicial, posicao + Vector2.one);
                Assert.AreEqual(1 - inicial, _pausa.Painel.Selecionado, "o primeiro movimento vale na mesma célula");
                Apertar();
            }
        });

        [Test]
        public void MouseQueEntraNaGrade_TrocaOItem_EDepoisSoAoEntrarDeNovo() => ComMouse(posicao =>
        {
            Apertar();
            Assert.AreEqual(0, _pausa.Painel.Selecionado);
            Entrar(1, posicao + Vector2.right);
            Assert.AreEqual(1, _pausa.Painel.Selecionado);
            _pausa.Painel.Selecionar(0); // como as setas ou o controle
            Mover(1, posicao + (Vector2.right * 2f));
            Assert.AreEqual(0, _pausa.Painel.Selecionado, "mexer dentro da célula não troca");
            Entrar(1, posicao);
            Assert.AreEqual(1, _pausa.Painel.Selecionado, "voltar à posição inicial também vale");
        });

        [Test]
        public void MouseParadoNaGrade_OCliqueEASelecaoTrocamOItem() => ComMouse(posicao =>
        {
            Apertar();
            Entrar(1, posicao);
            Assert.AreEqual(0, _pausa.Painel.Selecionado);
            Celula(1).Botao.onClick.Invoke();
            Assert.AreEqual(1, _pausa.Painel.Selecionado, "clique");
            Celula(0).OnSelect(null);
            Assert.AreEqual(0, _pausa.Painel.Selecionado, "teclado ou controle");
        });

        // Dois itens, com o cartaz lateral do primeiro, e um mouse virtual parado. Devolve o ponteiro de antes no fim.
        private void ComMouse(System.Action<Vector2> teste)
        {
            Coletar("Lata");
            Coletar("Tomate");
            var anterior = Pointer.current;
            var mouse = InputSystem.AddDevice<Mouse>();
            try
            {
                var posicao = new Vector2(120f, 80f);
                InputState.Change(mouse.position, posicao);
                mouse.MakeCurrent();
                Assert.AreEqual(posicao, Pointer.current.position.ReadValue());
                teste(posicao);
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
                if (anterior != null && anterior.added)
                {
                    anterior.MakeCurrent();
                }
            }
        }

        private CelulaDeItem Celula(int indice) => _pausa.Painel.GetComponentsInChildren<CelulaDeItem>()[indice];

        private void Entrar(int indice, Vector2 posicao) => Celula(indice).OnPointerEnter(Ponteiro(posicao));

        private void Mover(int indice, Vector2 posicao) => Celula(indice).OnPointerMove(Ponteiro(posicao));

        private static PointerEventData Ponteiro(Vector2 posicao) => new PointerEventData(null) { position = posicao };

        // --- Ligações ---

        [Test]
        public void Ordem_DepoisDasOfertas_AntesDoBoteEDaPartida()
        {
            int Ordem<T>() where T : MonoBehaviour =>
                ((DefaultExecutionOrder)System.Attribute.GetCustomAttribute(typeof(T), typeof(DefaultExecutionOrder)))?.order ?? 0;

            Assert.Greater(Ordem<PausaDaPartida>(), Ordem<EscolhaDeEvolucao>());
            Assert.Less(Ordem<PausaDaPartida>(), Ordem<InvestidaDoJogador>());
            Assert.Less(Ordem<PausaDaPartida>(), Ordem<ControladorDaPartida>());
        }

        [Test]
        public void Acao_EscEStart_ENenhumaOutraDoJogadorUsaEles()
        {
            var mapa = MontagemDeTeste.Asset<InputActionAsset>("Assets/InputSystem_Actions.inputactions").FindActionMap("Player", true);
            var pausar = mapa.FindAction("Pausar", true);
            Assert.AreEqual(InputActionType.Button, pausar.type);
            var teclas = pausar.bindings.Select(ligacao => ligacao.path).ToArray();
            CollectionAssert.AreEquivalent(new[] { "<Keyboard>/escape", "<Gamepad>/start" }, teclas);
            foreach (var ligacao in mapa.bindings.Where(ligacao => ligacao.action != "Pausar"))
            {
                CollectionAssert.DoesNotContain(teclas, ligacao.path, ligacao.action);
            }
        }

        [Test]
        public void SemFonteNemAcao_AvisaEFunciona()
        {
            var objeto = new GameObject("PartidaSemFonte");
            var partida = objeto.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(partida, "jogador", _jogador);
            var pausa = objeto.AddComponent<PausaDaPartida>();
            Assert.IsNotNull(objeto.GetComponent<AvisosDeItens>(), "entra junto");
            LogAssert.Expect(LogType.Warning, new Regex("não tem fonte"));
            MontagemDeTeste.Chamar(pausa, "Awake");
            LogAssert.Expect(LogType.Warning, new Regex("ação de pausa"));
            MontagemDeTeste.Chamar(pausa, "OnEnable");
            MontagemDeTeste.Chamar(pausa, "Update");
            Assert.IsFalse(pausa.Aberta);
            Object.DestroyImmediate(objeto);
        }

        private string NomeNoCartaz() =>
            _pausa.Painel.Cartaz.transform.Find("Nome").GetComponent<UnityEngine.UI.Text>().text;

        private string[] Quantidades() => _pausa.Painel.GetComponentsInChildren<CelulaDeItem>()
            .Select(celula => celula.transform.Find("Quantidade").GetComponent<UnityEngine.UI.Text>().text).ToArray();
    }
}
