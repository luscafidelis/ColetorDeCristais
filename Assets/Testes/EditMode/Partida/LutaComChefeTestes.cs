using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Partida
{
    /// <summary>
    /// Testes da luta com o chefe no <see cref="ControladorDaPartida"/>, com a partida do Mercadinho (luta na onda 1): o
    /// jogo continua com o cronômetro parado, qualquer tecla não vence o chefe, a pausa e as ofertas funcionam, e
    /// <see cref="ControladorDaPartida.VencerLuta"/> começa a onda 2.
    /// </summary>
    public class LutaComChefeTestes
    {
        private float _velocidade;
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private GameObject _objetoDoNivel;
        private Transform _itens;
        private DefinicaoNivel _definicaoDoNivel;
        private ProgressoDeExperiencia _progresso;
        private ControladorDaPartida _partida;
        private ControladorDoNivel _nivel;
        private EscolhaDeEvolucao _escolha;
        private AvisosDeItens _avisos;
        private PausaDaPartida _pausa;

        [SetUp]
        public void Preparar()
        {
            _velocidade = Time.timeScale;
            Time.timeScale = 1f;
            _jogador = MontagemDeTeste.CriarJogador();
            _progresso = _jogador.GetComponent<ExperienciaDoJogador>().Progresso;
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            _itens = new GameObject("Itens").transform;
            _itens.SetParent(_objetoDaPartida.transform, false);
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao",
                MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaDoMercadinho.asset"));
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(_partida, "grupoDeItens", _itens);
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

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _objetoDoNivel = new GameObject("NivelDeTeste");
            _nivel = _objetoDoNivel.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(_nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(_nivel, "jogador", _jogador);
            MontagemDeTeste.Ligar(_nivel, "partida", _partida);
            MontagemDeTeste.Chamar(_nivel, "Awake");
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_objetoDoNivel);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicaoDoNivel);
            Time.timeScale = _velocidade;
        }

        // Um quadro na ordem do jogo, com o botão solto: ofertas, pausa, partida e avisos.
        private void Quadro()
        {
            MontagemDeTeste.Chamar(_escolha, "Update");
            MontagemDeTeste.Chamar(_pausa, "Atualizar", false);
            MontagemDeTeste.Chamar(_partida, "Update");
            MontagemDeTeste.Chamar(_avisos, "LateUpdate");
        }

        // Zera o tempo da onda 1 e passa um quadro: a luta começa.
        private void ComecarALuta()
        {
            _partida.Ciclo.Atualizar(1000f, segurarOFim: true);
            Quadro();
            Assert.IsTrue(_partida.Ciclo.EmLuta);
        }

        private void ConferirControles(bool ligados)
        {
            Assert.AreEqual(ligados, _jogador.GetComponent<MovimentoDoJogador>().enabled, "movimento");
            Assert.AreEqual(ligados, _jogador.GetComponent<InvestidaDoJogador>().enabled, "investida");
            Assert.AreEqual(ligados, _jogador.GetComponent<ImaDoJogador>().enabled, "ímã");
            Assert.AreEqual(ligados, _jogador.GetComponent<ColetorDoJogador>().enabled, "coleta");
            Assert.AreEqual(ligados, _jogador.GetComponent<CorpoDoJogador>().enabled, "corpo");
        }

        [Test]
        public void FimDaOndaUm_VemALuta_EOJogoContinua()
        {
            ComecarALuta();

            ConferirControles(true);
            Assert.IsFalse(_partida.AguardandoTecla);
            Assert.IsTrue(_nivel.EmJogo, "os carrinhos e os faxineiros andam");
            Assert.AreEqual(1, _partida.Ciclo.Onda);
        }

        [Test]
        public void NaLuta_OTempoFicaEmZero_EATeclaNaoVence()
        {
            ComecarALuta();

            for (var i = 0; i < 5; i++)
            {
                Quadro();
            }

            _partida.Continuar();

            Assert.IsTrue(_partida.Ciclo.EmLuta);
            Assert.AreEqual(0f, _partida.Ciclo.TempoRestante);
            Assert.AreEqual(1, _partida.Ciclo.Onda);
            ConferirControles(true);
        }

        [Test]
        public void VencerLuta_ComecaAOndaDois_ComOsItensNovos()
        {
            ComecarALuta();

            Assert.IsTrue(_partida.VencerLuta());

            Assert.IsTrue(_partida.Ciclo.EmOnda);
            Assert.AreEqual(2, _partida.Ciclo.Onda);
            Assert.AreEqual(150f, _partida.Ciclo.TempoRestante);
            Assert.Greater(_itens.childCount, 0, "os itens novos da onda 2");
            ConferirControles(true);
            Assert.IsFalse(_partida.VencerLuta(), "já não há luta");
        }

        [Test]
        public void ForaDaLuta_VencerLutaNaoFazNada()
        {
            Assert.IsFalse(_partida.VencerLuta());

            Assert.AreEqual(1, _partida.Ciclo.Onda);
            Assert.IsTrue(_partida.Ciclo.EmOnda);
            Assert.AreEqual(0, _itens.childCount);
        }

        [Test]
        public void DerrotaNaLuta_ParaOJogo()
        {
            ComecarALuta();

            _partida.DerrotarJogador();

            Assert.AreEqual(EstadoDaPartida.Derrota, _partida.Ciclo.Estado);
            ConferirControles(false);
            Assert.IsFalse(_nivel.EmJogo);
            Assert.IsFalse(_partida.VencerLuta());
        }

        [Test]
        public void NaLuta_APausaAbreEFecha()
        {
            ComecarALuta();

            MontagemDeTeste.Chamar(_pausa, "Atualizar", true);
            Assert.IsTrue(_pausa.Aberta);
            Assert.AreEqual(0f, Time.timeScale);

            MontagemDeTeste.Chamar(_pausa, "Atualizar", true);
            Assert.IsFalse(_pausa.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void NaLuta_AOfertaAbre()
        {
            ComecarALuta();
            _progresso.Ganhar(_progresso.Meta - _progresso.Pontos);

            Quadro();
            Assert.IsTrue(_escolha.Aberta);
            Assert.AreEqual(0f, Time.timeScale);

            Assert.IsTrue(_escolha.Escolher(0));
            Assert.IsFalse(_escolha.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsTrue(_partida.Ciclo.EmLuta);
        }

        [Test]
        public void OndaSemLuta_ParaOJogoComoAntes()
        {
            var objeto = new GameObject("PartidaDaArena");
            try
            {
                var arena = objeto.AddComponent<ControladorDaPartida>();
                MontagemDeTeste.Ligar(arena, "definicao", MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/Partida.asset"));
                MontagemDeTeste.Ligar(arena, "jogador", _jogador);
                MontagemDeTeste.Chamar(arena, "Awake");
                arena.Ciclo.Atualizar(1000f, segurarOFim: true);

                MontagemDeTeste.Chamar(arena, "Update");

                Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, arena.Ciclo.Estado);
                ConferirControles(false);
            }
            finally
            {
                Object.DestroyImmediate(objeto);
            }
        }
    }
}
