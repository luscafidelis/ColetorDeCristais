using System.Linq;
using System.Text.RegularExpressions;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>
    /// Testes dos <see cref="AvisosDeItens"/> com a partida e as ofertas: o que mostra o cartaz lateral, quando ele some
    /// e os erros de quem escuta as coletas e as ofertas.
    /// </summary>
    public class AvisosDeItensTestes
    {
        private float _velocidade;
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private ColetorDoJogador _coletor;
        private ControladorDaPartida _partida;
        private EscolhaDeEvolucao _escolha;
        private AvisosDeItens _avisos;

        [SetUp]
        public void Preparar()
        {
            _velocidade = Time.timeScale;
            Time.timeScale = 1f;
            _jogador = MontagemDeTeste.CriarJogador();
            _coletor = _jogador.GetComponent<ColetorDoJogador>();
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao", MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/Partida.asset"));
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            _escolha = _objetoDaPartida.AddComponent<EscolhaDeEvolucao>();
            _avisos = _objetoDaPartida.AddComponent<AvisosDeItens>();
            var fonte = MontagemDeTeste.Asset<Font>("Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf");
            MontagemDeTeste.Ligar(_escolha, "fonte", fonte);
            MontagemDeTeste.Ligar(_avisos, "fonte", fonte);
            MontagemDeTeste.Chamar(_partida, "Awake");
            MontagemDeTeste.Chamar(_escolha, "Awake");
            MontagemDeTeste.Chamar(_avisos, "Awake");
            MontagemDeTeste.Chamar(_escolha, "Start");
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

        private void Quadro() => MontagemDeTeste.Chamar(_avisos, "LateUpdate");

        private void AbrirOferta(string opcao)
        {
            _jogador.GetComponent<ExperienciaDoJogador>().Progresso.Ganhar(3);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsTrue(_escolha.TrocarOpcoes(new[] { MontagemDeTeste.Opcao(opcao) }));
        }

        [Test]
        public void SemColetas_NenhumCartaz()
        {
            Quadro();
            Assert.IsFalse(_avisos.Aviso.Visivel);
        }

        [Test]
        public void PrimeiraColeta_MostraOCartazComADica_SemParar()
        {
            _coletor.Registrar(Item("Lata"));
            Quadro();
            Assert.IsTrue(_avisos.Aviso.Visivel);
            string Texto(string nome) => _avisos.Aviso.Cartaz.transform.Find(nome).GetComponent<UnityEngine.UI.Text>().text;
            Assert.AreEqual("Lata", Texto("Nome"));
            Assert.AreEqual(Item("Lata").Cartaz.Dica, Texto("Dica"));
            Assert.AreEqual(CartazDeOferta.TextoDoLembrete, Texto("Lembrete"));
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_jogador.GetComponent<InvestidaDoJogador>().EntradaBloqueada);
        }

        [Test]
        public void CartazLateral_NaoRecebeCliquesNemMostraOEfeito()
        {
            var cartaz = _avisos.Aviso.Cartaz;
            Assert.IsNull(cartaz.Botao);
            Assert.IsFalse(_avisos.Aviso.GetComponentsInChildren<UnityEngine.UI.Graphic>(true).Any(desenho => desenho.raycastTarget));
            Assert.IsNull(_avisos.Aviso.GetComponent<UnityEngine.UI.GraphicRaycaster>());
            foreach (var nome in new[] { "Explicacao", "Observacao", "Tecla", "Borda", "Veu" })
            {
                Assert.IsNull(cartaz.transform.Find(nome), nome);
            }
        }

        [Test]
        public void ColetaRepetida_SoConta()
        {
            _coletor.Registrar(Item("Lata"));
            _avisos.Fila.Dispensar();
            _coletor.Registrar(Item("Lata"));
            Quadro();
            Assert.IsFalse(_avisos.Aviso.Visivel);
            Assert.AreEqual(2, _avisos.Historico.Quantidade(Item("Lata").Cartaz));
        }

        [Test]
        public void ItensNovosEmSequencia_FormamUmaFila()
        {
            _coletor.Registrar(Item("Lata"));
            _coletor.Registrar(Item("Tomate"));
            _coletor.Registrar(Item("Experiencia"));
            Assert.AreSame(Item("Lata").Cartaz, _avisos.Fila.Atual);
            Assert.AreEqual(2, _avisos.Fila.Esperando);
        }

        [Test]
        public void ItemSemCartaz_Ignorado()
        {
            _coletor.Registrar(Item("CristalBase"));
            Quadro();
            Assert.IsEmpty(_avisos.Historico.Itens);
            Assert.IsFalse(_avisos.Aviso.Visivel);
        }

        [Test]
        public void OfertaEscolhida_EntraNoHistoricoSemCartaz_EAPrimeiraDoChaoAindaMostra()
        {
            AbrirOferta("Pao");
            Assert.IsTrue(_escolha.Escolher(0));
            Assert.AreEqual(1, _avisos.Historico.Quantidade(MontagemDeTeste.Opcao("Pao")));
            Assert.IsNull(_avisos.Fila.Atual);

            _coletor.Registrar(Item("Pao"));
            Assert.AreSame(MontagemDeTeste.Opcao("Pao"), _avisos.Fila.Atual);
            Assert.AreEqual(2, _avisos.Historico.Quantidade(MontagemDeTeste.Opcao("Pao")));
        }

        [Test]
        public void Oferta_EscondeOCartaz_QueVoltaNoQuadroSeguinteAoFechamento()
        {
            _coletor.Registrar(Item("Lata"));
            Quadro();
            AbrirOferta("Pao");
            Quadro();
            Assert.IsFalse(_avisos.Aviso.Visivel);
            _escolha.Escolher(0);
            Quadro();
            Assert.IsFalse(_avisos.Aviso.Visivel, "mesmo quadro do fechamento");
            MontagemDeTeste.Definir(_escolha, "_quadroDoFechamento", Time.frameCount - 1);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Quadro();
            Assert.IsTrue(_avisos.Aviso.Visivel);
            Assert.AreSame(Item("Lata").Cartaz, _avisos.Fila.Atual);
        }

        [Test]
        public void ForaDaOnda_NaoMostraENaoGastaOTempo()
        {
            _coletor.Registrar(Item("Lata"));
            _avisos.Fila.Atualizar(1f);
            _partida.DerrotarJogador();
            Quadro();
            Assert.IsFalse(_avisos.Aviso.Visivel);
            Assert.AreEqual(1f, _avisos.Fila.Tempo);
        }

        [Test]
        public void Desligar_EscondeOCartaz()
        {
            _coletor.Registrar(Item("Lata"));
            Quadro();
            MontagemDeTeste.Chamar(_avisos, "OnDisable");
            Assert.IsFalse(_avisos.Aviso.Visivel);
        }

        [Test]
        public void Destruir_ParaDeEscutar()
        {
            MontagemDeTeste.Chamar(_avisos, "OnDestroy");
            _coletor.Registrar(Item("Lata"));
            AbrirOferta("Pao");
            _escolha.Escolher(0);
            Assert.IsEmpty(_avisos.Historico.Itens);
        }

        [Test]
        public void Coleta_AvisaDepoisDaExperienciaEDosEfeitos()
        {
            var antes = _jogador.GetComponent<ColetorDeCristais.Corpo.CorpoDoJogador>().Tamanho.ValorFinal;
            var pontos = -1;
            var tamanho = 0f;
            _coletor.Coletado += _ =>
            {
                pontos = _jogador.GetComponent<ExperienciaDoJogador>().Progresso.Pontos;
                tamanho = _jogador.GetComponent<ColetorDeCristais.Corpo.CorpoDoJogador>().Tamanho.ValorFinal;
            };
            _coletor.Registrar(Item("Carne"));
            Assert.AreEqual(2, pontos);
            Assert.Greater(tamanho, antes);
        }

        [Test]
        public void ErroEmQuemEscutaAColeta_AColetaContinua()
        {
            _coletor.Coletado += _ => throw new System.InvalidOperationException("coleta de teste");
            LogAssert.Expect(LogType.Exception, new Regex("coleta de teste"));
            Assert.DoesNotThrow(() => _coletor.Registrar(Item("Lata")));
            Assert.AreEqual(1, _coletor.Contador.Total);
            Assert.AreEqual(1, _avisos.Historico.Quantidade(Item("Lata").Cartaz));
        }

        [Test]
        public void ErroEmQuemEscutaAOferta_OJogoVolta()
        {
            _escolha.OfertaAplicada += _ => throw new System.InvalidOperationException("oferta de teste");
            AbrirOferta("Pao");
            LogAssert.Expect(LogType.Exception, new Regex("oferta de teste"));
            Assert.IsTrue(_escolha.Escolher(0));
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_escolha.Aberta);
        }

        [Test]
        public void SemJogador_ErroEDesliga()
        {
            var objeto = new GameObject("PartidaSemJogador");
            objeto.AddComponent<ControladorDaPartida>();
            var avisos = objeto.AddComponent<AvisosDeItens>();
            LogAssert.Expect(LogType.Error, new Regex("precisam de um jogador"));
            MontagemDeTeste.Chamar(avisos, "Awake");
            Assert.IsFalse(avisos.enabled);
            Assert.DoesNotThrow(() => MontagemDeTeste.Chamar(avisos, "OnDisable"));
            Assert.DoesNotThrow(() => MontagemDeTeste.Chamar(avisos, "OnDestroy"));
            Object.DestroyImmediate(objeto);
        }
    }
}
