using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Partida
{
    /// <summary>
    /// Testes da luta com o chefe da arena no <see cref="ControladorDaPartida"/>, com uma cópia da partida do Mercadinho
    /// com luta nas ondas 1 e 3 e 2,1 s de apresentação: na apresentação, o jogador fica travado e a tecla não conta; a
    /// luta começa sozinha, com os controles de volta; e vencê-la leva à vitória.
    /// </summary>
    public class LutaComChefeDaArenaTestes
    {
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private DefinicaoPartida _definicao;
        private ControladorDaPartida _partida;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _definicao = Object.Instantiate(
                MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaDoMercadinho.asset"));
            var serializado = new SerializedObject(_definicao);
            var ondas = serializado.FindProperty("ondasComLuta");
            ondas.arraySize = 2;
            ondas.GetArrayElementAtIndex(0).intValue = 1;
            ondas.GetArrayElementAtIndex(1).intValue = 3;
            serializado.FindProperty("tempoDeApresentacao").floatValue = 2.1f;
            serializado.ApplyModifiedPropertiesWithoutUndo();

            _objetoDaPartida = new GameObject("PartidaDeTeste");
            var itens = new GameObject("Itens").transform;
            itens.SetParent(_objetoDaPartida.transform, false);
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao", _definicao);
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(_partida, "grupoDeItens", itens);
            MontagemDeTeste.Chamar(_partida, "Awake");
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicao);
        }

        private void Quadro() => MontagemDeTeste.Chamar(_partida, "Update");

        private void ConferirControles(bool ligados)
        {
            Assert.AreEqual(ligados, _jogador.GetComponent<MovimentoDoJogador>().enabled, "movimento");
            Assert.AreEqual(ligados, _jogador.GetComponent<InvestidaDoJogador>().enabled, "investida");
        }

        // Vence a luta da onda 1 e o chefe da onda 2 e acaba o tempo da onda 3: começa a apresentação.
        private void ChegarAApresentacao()
        {
            _partida.Ciclo.Atualizar(1000f);
            Assert.IsTrue(_partida.VencerLuta());
            _partida.Ciclo.Atualizar(1000f);
            Quadro();
            _partida.Continuar();
            Assert.AreEqual(3, _partida.Ciclo.Onda);
            _partida.Ciclo.Atualizar(1000f, segurarOFim: true);
            Quadro();
            Assert.IsTrue(_partida.Ciclo.EmApresentacao);
        }

        [Test]
        public void Definicao_TempoDeApresentacaoChegaAoCiclo()
        {
            Assert.AreEqual(2.1f, _definicao.Parametros.TempoDeApresentacao, 0.0001f);
            CollectionAssert.AreEqual(new[] { 1, 3 }, _definicao.Parametros.OndasComLuta);
        }

        [Test]
        public void Apresentacao_TravaOJogador_EATeclaNaoConta()
        {
            ChegarAApresentacao();

            ConferirControles(false);
            Assert.IsFalse(_partida.AguardandoTecla);
            _partida.Continuar();
            Assert.IsTrue(_partida.Ciclo.EmApresentacao, "a tecla não pula a apresentação");
            Assert.IsFalse(_partida.VencerLuta(), "ainda não é a luta");
        }

        [Test]
        public void FimDaApresentacao_ALutaComeca_EOsControlesVoltam()
        {
            ChegarAApresentacao();

            _partida.Ciclo.AvancarApresentacao(10f);
            Quadro();

            Assert.IsTrue(_partida.Ciclo.EmLutaDaArena);
            ConferirControles(true);
            Assert.IsFalse(_partida.AguardandoTecla);
        }

        [Test]
        public void LutaDaArenaVencida_Vitoria_EEsperaATecla()
        {
            ChegarAApresentacao();
            _partida.Ciclo.AvancarApresentacao(10f);
            Quadro();

            Assert.IsTrue(_partida.VencerLuta());

            Assert.AreEqual(EstadoDaPartida.Vitoria, _partida.Ciclo.Estado);
            ConferirControles(false);
            Assert.IsFalse(_partida.VencerLuta(), "depois da vitória, não há luta");
        }

        [Test]
        public void DerrotaNaApresentacao_OsControlesNaoVoltam()
        {
            ChegarAApresentacao();

            _partida.DerrotarJogador();
            Quadro();

            Assert.AreEqual(EstadoDaPartida.Derrota, _partida.Ciclo.Estado);
            ConferirControles(false);
        }
    }
}
