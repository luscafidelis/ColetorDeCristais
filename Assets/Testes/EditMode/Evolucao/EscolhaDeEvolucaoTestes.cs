using System.Linq;
using System.Text.RegularExpressions;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>
    /// Testes do fluxo da <see cref="EscolhaDeEvolucao"/> com a partida: pausa, fila, fim da onda e derrota. Usa uma
    /// partida com fim antecipado (<c>PartidaTutorial</c>) e um jogador de teste, sem nenhum item na cena.
    /// </summary>
    public class EscolhaDeEvolucaoTestes
    {
        private float _velocidade;
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private ControladorDaPartida _partida;
        private EscolhaDeEvolucao _escolha;
        private ProgressoDeExperiencia _progresso;
        private InvestidaDoJogador _investida;

        [SetUp]
        public void Preparar()
        {
            _velocidade = Time.timeScale;
            Time.timeScale = 1f;
            _jogador = MontagemDeTeste.CriarJogador();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _progresso = _jogador.GetComponent<ExperienciaDoJogador>().Progresso;
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao", MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaTutorial.asset"));
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            _escolha = _objetoDaPartida.AddComponent<EscolhaDeEvolucao>();
            MontagemDeTeste.Ligar(_escolha, "fonte",
                MontagemDeTeste.Asset<Font>("Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf"));
            MontagemDeTeste.Chamar(_partida, "Awake");
            MontagemDeTeste.Chamar(_escolha, "Awake");
            MontagemDeTeste.Chamar(_escolha, "Start");
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_jogador);
            Time.timeScale = _velocidade;
        }

        private void Quadro()
        {
            MontagemDeTeste.Chamar(_escolha, "Update");
            MontagemDeTeste.Chamar(_partida, "Update");
        }

        [Test]
        public void SemEscolhaPendente_OJogoNaoPara()
        {
            _progresso.Ganhar(2);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsFalse(_escolha.Aberta);
            Assert.IsFalse(_escolha.SegurandoAPartida);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void SubirDeNivel_PausaEMostraTresOpcoesDiferentes()
        {
            _progresso.Ganhar(3);
            Quadro();
            Assert.IsTrue(_escolha.Aberta);
            Assert.IsTrue(_escolha.Painel.Visivel);
            Assert.AreEqual(3, _escolha.Opcoes.Distinct().Count());
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(_investida.EntradaBloqueada);
            Assert.IsTrue(_investida.enabled, "a pausa não desliga os controles");
        }

        [Test]
        public void Escolher_AplicaUmaVezEVolta()
        {
            _progresso.Ganhar(3);
            Quadro();
            _escolha.TrocarOpcoes(new[] { MontagemDeTeste.Opcao("Pimenta"), MontagemDeTeste.Opcao("Pao") });
            Assert.IsFalse(_escolha.Escolher(-1));
            Assert.IsFalse(_escolha.Escolher(2));
            Assert.IsTrue(_escolha.Escolher(0));
            Assert.IsFalse(_escolha.Escolher(0), "não há mais escolha aberta");
            Assert.AreEqual(4.5f, _investida.Recarga.ValorFinal, 0.0001f);
            Assert.AreEqual(0, _progresso.EscolhasPendentes);
            Assert.IsFalse(_escolha.Painel.Visivel);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(0, _jogador.GetComponent<ColetorDoJogador>().Contador.Total);
        }

        [Test]
        public void VelocidadeAnterior_Volta()
        {
            Time.timeScale = 0.5f;
            _progresso.Ganhar(3);
            Quadro();
            _escolha.Escolher(0);
            Assert.AreEqual(0.5f, Time.timeScale);
        }

        [Test]
        public void EntradaDoBote_SoVoltaNoQuadroSeguinte()
        {
            _progresso.Ganhar(3);
            Quadro();
            _escolha.Escolher(0);
            MontagemDeTeste.Definir(_escolha, "_quadroDoFechamento", Time.frameCount);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsTrue(_investida.EntradaBloqueada, "mesmo quadro");
            MontagemDeTeste.Definir(_escolha, "_quadroDoFechamento", Time.frameCount - 1);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsFalse(_investida.EntradaBloqueada, "quadro seguinte");
        }

        [Test]
        public void DuasEscolhas_EmSequenciaSemOJogoVoltar()
        {
            _progresso.Ganhar(9);
            Quadro();
            Assert.AreEqual(2, _progresso.NivelDaEscolha);
            Assert.IsTrue(_escolha.Escolher(0));
            Assert.IsTrue(_escolha.Aberta);
            Assert.AreEqual(3, _progresso.NivelDaEscolha);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(_escolha.Escolher(0));
            Assert.IsFalse(_escolha.Aberta);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void CliqueDuplo_SoValeUmaVez()
        {
            _progresso.Ganhar(9);
            Quadro();
            Assert.IsFalse(_escolha.Painel.Confirmar(0), "durante a espera");
            MontagemDeTeste.Definir(_escolha.Painel, "_mostradoEm", Time.unscaledTime - 1f);
            Assert.IsTrue(_escolha.Painel.Confirmar(0));
            Assert.IsFalse(_escolha.Painel.Confirmar(0), "a próxima escolha recomeça a espera");
            Assert.AreEqual(1, _progresso.EscolhasPendentes);
        }

        [Test]
        public void EscolhaPendente_SeguraOFimAntecipadoDaOnda()
        {
            // Sem nenhum item na cena, a onda acabaria já neste quadro.
            _progresso.Ganhar(3);
            Quadro();
            Assert.IsTrue(_partida.Ciclo.EmOnda);
            Assert.AreEqual(0, _partida.ItensQueFaltam, "a contagem continua");
            _escolha.Escolher(0);
            Quadro();
            Assert.IsFalse(_partida.Ciclo.EmOnda);
        }

        [Test]
        public void EscolhaPendente_OTempoDaOndaNaoPassa()
        {
            _progresso.Ganhar(3);
            var antes = _partida.Ciclo.TempoRestante;
            for (var i = 0; i < 5; i++)
            {
                Quadro();
            }

            Assert.AreEqual(antes, _partida.Ciclo.TempoRestante);
        }

        [Test]
        public void Derrota_FechaOPainelEOJogoVolta()
        {
            _progresso.Ganhar(3);
            Quadro();
            _partida.DerrotarJogador();
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsFalse(_escolha.Aberta);
            Assert.IsFalse(_escolha.Painel.Visivel);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(EstadoDaPartida.Derrota, _partida.Ciclo.Estado);
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsFalse(_escolha.Aberta, "não abre de novo");
        }

        [Test]
        public void Derrota_AntesDeEscolher_NaoAplica()
        {
            _progresso.Ganhar(3);
            Quadro();
            _escolha.TrocarOpcoes(new[] { MontagemDeTeste.Opcao("Pimenta") });
            _partida.DerrotarJogador();
            Assert.IsFalse(_escolha.Escolher(0));
            Assert.AreEqual(5f, _investida.Recarga.ValorFinal, 0.0001f);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [Test]
        public void Desligar_DevolveAVelocidadeEAEntrada()
        {
            _progresso.Ganhar(3);
            Quadro();
            MontagemDeTeste.Chamar(_escolha, "OnDisable");
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_investida.EntradaBloqueada);
            Assert.IsFalse(_escolha.Aberta);
        }

        [Test]
        public void Desligada_NaoSeguraAPartida()
        {
            _progresso.Ganhar(3);
            Assert.IsTrue(_escolha.SegurandoAPartida);
            _escolha.enabled = false;
            Assert.IsFalse(_escolha.SegurandoAPartida);
        }

        [Test]
        public void ErroEmUmEfeito_OJogoVolta()
        {
            var efeito = ScriptableObject.CreateInstance<EfeitoComErro>();
            var opcao = ScriptableObject.CreateInstance<OpcaoDeEvolucao>();
            var serializado = new SerializedObject(opcao);
            serializado.FindProperty("efeitos").arraySize = 1;
            serializado.FindProperty("efeitos").GetArrayElementAtIndex(0).objectReferenceValue = efeito;
            serializado.ApplyModifiedPropertiesWithoutUndo();
            _progresso.Ganhar(3);
            Quadro();
            _escolha.TrocarOpcoes(new[] { opcao });
            LogAssert.Expect(LogType.Exception, new Regex("efeito de teste"));
            Assert.IsTrue(_escolha.Escolher(0));
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(0, _progresso.EscolhasPendentes);
            Object.DestroyImmediate(opcao);
            Object.DestroyImmediate(efeito);
        }

        [Test]
        public void SemOpcoes_DescartaAsEscolhasSemPausar()
        {
            var vazia = ScriptableObject.CreateInstance<DefinicaoEvolucao>();
            MontagemDeTeste.Ligar(_jogador.GetComponent<ExperienciaDoJogador>(), "definicao", vazia);
            _progresso.Ganhar(9);
            LogAssert.Expect(LogType.Warning, new Regex("nível 2 foi descartada"));
            LogAssert.Expect(LogType.Warning, new Regex("nível 3 foi descartada"));
            MontagemDeTeste.Chamar(_escolha, "Update");
            Assert.IsFalse(_escolha.Aberta);
            Assert.AreEqual(0, _progresso.EscolhasPendentes);
            Assert.AreEqual(1f, Time.timeScale);
            Object.DestroyImmediate(vazia);
        }

        [Test]
        public void Pausa_NaoCancelaOBoteEmAndamento()
        {
            _investida.Liberar();
            Assert.IsTrue(_investida.TentarIniciar());
            _progresso.Ganhar(3);
            Quadro();
            Assert.IsTrue(_investida.EmInvestida);
            _escolha.Escolher(0);
            Assert.IsTrue(_investida.EmInvestida);
        }

        [Test]
        public void SemFonte_AvisaEUsaADaHud()
        {
            var objeto = new GameObject("PartidaSemFonte");
            var partida = objeto.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(partida, "jogador", _jogador);
            var escolha = objeto.AddComponent<EscolhaDeEvolucao>();
            MontagemDeTeste.Chamar(escolha, "Awake");
            LogAssert.Expect(LogType.Warning, new Regex("não tem fonte"));
            MontagemDeTeste.Chamar(escolha, "Start");
            Assert.IsNotNull(escolha.Painel);
            Assert.IsNotNull(escolha.Painel.Fonte);
            Assert.AreNotEqual("Oferta-do-Dia", escolha.Painel.Fonte.name);
            escolha.Painel.Mostrar(2, new[] { MontagemDeTeste.Opcao("Pao") });
            Assert.IsTrue(escolha.Painel.Visivel);
            Object.DestroyImmediate(objeto);
        }

        private sealed class EfeitoComErro : EfeitoDeCristal
        {
            public override void Aplicar(ColetorDoJogador coletor) =>
                throw new System.InvalidOperationException("efeito de teste");
        }
    }
}
