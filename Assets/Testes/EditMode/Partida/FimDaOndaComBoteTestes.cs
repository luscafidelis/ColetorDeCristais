using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Partida
{
    /// <summary>
    /// Testes do fim da onda durante um Bote: num nível com vão, a onda espera o Bote terminar. Quem termina sobre o vão
    /// cai na mesma onda, e não no começo da seguinte. Sem vão (o Mercadinho) ou sem nível (a Arena), a onda acaba na
    /// hora. Usa um nível com vão feito só para os testes e um jogador de teste, sem nenhum item na cena.
    /// </summary>
    public class FimDaOndaComBoteTestes
    {
        private static readonly Vector2 NoSalao = new Vector2(-0.5f, 1f);
        private static readonly Vector2 NoVao = new Vector2(-0.5f, 3.5f);
        private static readonly Vector2 NoFundo = new Vector2(-0.5f, 6f);

        private DefinicaoNivel _nivelComVao;
        private float _velocidade;
        private GameObject _jogador;
        private GameObject _objetoDaPartida;
        private GameObject _objetoDoNivel;
        private InvestidaDoJogador _investida;
        private ControladorDaPartida _partida;
        private ControladorDoNivel _nivel;

        [SetUp]
        public void Preparar()
        {
            _velocidade = Time.timeScale;
            Time.timeScale = 1f;
            _jogador = MontagemDeTeste.CriarJogador();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _investida.Liberar();
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            _objetoDoNivel = new GameObject("NivelDeTeste");
            _nivelComVao = CriarNivelComVao();
            CriarPartida("Partida", _nivelComVao);
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_objetoDoNivel);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_nivelComVao);
            Time.timeScale = _velocidade;
        }

        /// <summary>Um nível só na memória, com um vão de 3 m entre o salão e o fundo.</summary>
        private static DefinicaoNivel CriarNivelComVao()
        {
            var nivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            using (var serializado = new SerializedObject(nivel))
            {
                var vaos = serializado.FindProperty("vaos");
                vaos.arraySize = 1;
                vaos.GetArrayElementAtIndex(0).FindPropertyRelative("centro").vector2Value = new Vector2(0f, 3.5f);
                vaos.GetArrayElementAtIndex(0).FindPropertyRelative("tamanho").vector2Value = new Vector2(20f, 3f);
                serializado.ApplyModifiedPropertiesWithoutUndo();
            }

            return nivel;
        }

        private void RecriarPartida(string definicao, DefinicaoNivel nivel)
        {
            Object.DestroyImmediate(_nivel);
            Object.DestroyImmediate(_partida);
            CriarPartida(definicao, nivel);
        }

        private void CriarPartida(string definicao, DefinicaoNivel nivel)
        {
            _partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(_partida, "definicao",
                MontagemDeTeste.Asset<DefinicaoPartida>($"Assets/Dados/Partida/{definicao}.asset"));
            MontagemDeTeste.Ligar(_partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(_partida, "nivel", nivel);
            MontagemDeTeste.Chamar(_partida, "Awake");
            _nivel = _objetoDoNivel.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(_nivel, "definicao", nivel);
            MontagemDeTeste.Ligar(_nivel, "jogador", _jogador);
            MontagemDeTeste.Ligar(_nivel, "partida", _partida);
            MontagemDeTeste.Chamar(_nivel, "Awake");
        }

        private void IrPara(Vector2 ponto) =>
            _jogador.transform.position = new Vector3(ponto.x, _jogador.transform.position.y, ponto.y);

        /// <summary>Um quadro na ordem do jogo: a partida no Update e a queda no LateUpdate.</summary>
        private void Quadro()
        {
            MontagemDeTeste.Chamar(_partida, "Update");
            MontagemDeTeste.Chamar(_nivel, "LateUpdate");
        }

        private void ZerarOTempo()
        {
            _partida.Ciclo.Atualizar(1000f, segurarOFim: true);
            Assert.AreEqual(0f, _partida.Ciclo.TempoRestante);
            Assert.IsTrue(_partida.Ciclo.EmOnda);
        }

        private void ComecarOBote(Vector2 ponto)
        {
            IrPara(ponto);
            Assert.IsTrue(_investida.TentarIniciar());
        }

        private void TerminarOBote(Vector2 ponto)
        {
            _investida.Investida.Atualizar(10f);
            Assert.IsFalse(_investida.EmInvestida);
            IrPara(ponto);
        }

        [Test]
        public void SemBote_ForaDoVao_AcabaNaHora()
        {
            IrPara(NoSalao);
            ZerarOTempo();
            Quadro();
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, _partida.Ciclo.Estado);
        }

        [Test]
        public void BoteSobreOVao_EsperaEAtravessa_SemCairNaOndaSeguinte()
        {
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            ZerarOTempo();
            for (var i = 0; i < 3; i++)
            {
                Quadro();
                Assert.IsTrue(_partida.Ciclo.EmOnda, "a onda espera o Bote");
                Assert.IsTrue(_investida.enabled, "o Bote continua");
                Assert.IsTrue(_investida.EmInvestida);
                Assert.AreEqual(0f, _partida.Ciclo.TempoRestante);
            }

            TerminarOBote(NoFundo);
            Quadro();
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, _partida.Ciclo.Estado, "acaba no quadro em que o Bote termina");
            Assert.IsFalse(_nivel.Caiu);

            _partida.Ciclo.DerrotarChefe();
            Quadro();
            Assert.AreEqual(2, _partida.Ciclo.Onda);
            Assert.IsTrue(_partida.Ciclo.EmOnda);
            Assert.IsFalse(_nivel.Caiu);
        }

        [Test]
        public void BoteQueTerminaSobreOVao_CaiNaMesmaOnda()
        {
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            ZerarOTempo();
            Quadro();

            TerminarOBote(NoVao);
            MontagemDeTeste.Chamar(_partida, "Update");
            Assert.IsTrue(_partida.Ciclo.EmOnda, "o Bote já terminou, mas a queda ainda não foi conferida");
            MontagemDeTeste.Chamar(_nivel, "LateUpdate");

            Assert.IsTrue(_nivel.Caiu);
            Assert.AreEqual(1, _partida.Ciclo.Onda);
            Assert.AreEqual(EstadoDaPartida.Derrota, _partida.Ciclo.Estado);
        }

        [Test]
        public void BoteLongeDoVao_TambemTerminaAntes()
        {
            ComecarOBote(NoSalao);
            ZerarOTempo();
            Quadro();
            Assert.IsTrue(_partida.Ciclo.EmOnda);
            TerminarOBote(NoSalao);
            Quadro();
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, _partida.Ciclo.Estado);
        }

        [Test]
        public void SemNivel_ComoNaArena_AcabaNaHora_NoMeioDoBote()
        {
            MontagemDeTeste.Ligar(_partida, "nivel", null);
            ComecarOBote(NoVao);
            ZerarOTempo();
            MontagemDeTeste.Chamar(_partida, "Update");
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, _partida.Ciclo.Estado);
            Assert.IsFalse(_investida.enabled);
        }

        [Test]
        public void NoMercadinho_SemVao_AcabaNaHora_NoMeioDoBote_ESemCair()
        {
            var mercadinho = MontagemDeTeste.Asset<DefinicaoNivel>(MontadorDoMercadinho.CaminhoDoNivel);
            RecriarPartida("PartidaDoMercadinho", mercadinho);
            Assert.IsEmpty(mercadinho.Vaos);
            // A onda 1 acaba na luta com o chefe (ver o teste seguinte); a onda 2, na vez do chefe.
            _partida.Ciclo.EncerrarOnda();
            Assert.IsTrue(_partida.Ciclo.DerrotarChefe());
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            ZerarOTempo();
            Quadro();
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, _partida.Ciclo.Estado);
            Assert.IsFalse(_investida.enabled);
            Assert.IsFalse(_nivel.Caiu);

            _partida.Ciclo.DerrotarChefe();
            Quadro();
            Assert.AreEqual(3, _partida.Ciclo.Onda);
            Assert.IsTrue(_partida.Ciclo.EmOnda);
            Assert.IsFalse(_nivel.Caiu, "quem termina o Bote entre o salão e o fundo continua no piso");
        }

        [Test]
        public void NoMercadinho_FimDaOndaUmNoMeioDoBote_VemALuta_EOBoteContinua()
        {
            var mercadinho = MontagemDeTeste.Asset<DefinicaoNivel>(MontadorDoMercadinho.CaminhoDoNivel);
            RecriarPartida("PartidaDoMercadinho", mercadinho);
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            ZerarOTempo();
            Quadro();
            Assert.IsTrue(_partida.Ciclo.EmLuta);
            Assert.IsTrue(_investida.enabled);
            Assert.IsTrue(_investida.EmInvestida, "o jogo continua na luta");

            TerminarOBote(NoVao);
            Quadro();
            Assert.IsTrue(_partida.Ciclo.EmLuta);
            Assert.IsFalse(_nivel.Caiu);
        }

        [Test]
        public void DerrotaNaEspera_AcabaAPartida_EATrava()
        {
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            ZerarOTempo();
            Quadro();
            _partida.DerrotarJogador();
            Quadro();
            Assert.AreEqual(EstadoDaPartida.Derrota, _partida.Ciclo.Estado);
            Assert.IsFalse(_investida.enabled);
            Assert.AreEqual(1, _partida.Ciclo.Onda);
        }

        [Test]
        public void FimAntecipado_TambemEsperaOBote_EAContagemContinua()
        {
            RecriarPartida("PartidaTutorial", _nivelComVao);
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            Quadro();
            Assert.AreEqual(0, _partida.ItensQueFaltam);
            Assert.IsTrue(_partida.Ciclo.EmOnda, "tudo coletado, mas no meio do Bote");
            Assert.That(_partida.Ciclo.TempoRestante, Is.GreaterThan(0f));

            TerminarOBote(NoFundo);
            Quadro();
            Assert.AreEqual(EstadoDaPartida.ChefeDaArena, _partida.Ciclo.Estado);
        }

        [Test]
        public void OfertaAbertaNoSalto_OBoteContinuaDepoisDaEscolha_ESoEntaoAOndaAcaba()
        {
            var escolha = _objetoDaPartida.AddComponent<EscolhaDeEvolucao>();
            MontagemDeTeste.Ligar(escolha, "fonte",
                MontagemDeTeste.Asset<Font>("Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf"));
            MontagemDeTeste.Chamar(escolha, "Awake");
            MontagemDeTeste.Chamar(escolha, "Start");
            MontagemDeTeste.Definir(_partida, "_escolha", escolha);
            ComecarOBote(NoSalao);
            IrPara(NoVao);
            ZerarOTempo();
            _jogador.GetComponent<ExperienciaDoJogador>().Ganhar(3);

            MontagemDeTeste.Chamar(escolha, "Update");
            Quadro();
            Assert.IsTrue(escolha.Aberta);
            Assert.IsTrue(_partida.Ciclo.EmOnda);

            Assert.IsTrue(escolha.Escolher(0));
            Quadro();
            Assert.IsTrue(_investida.EmInvestida, "a escolha não cancela o Bote");
            Assert.IsTrue(_partida.Ciclo.EmOnda);

            TerminarOBote(NoFundo);
            Quadro();
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, _partida.Ciclo.Estado);
            Assert.IsFalse(_nivel.Caiu);
        }
    }
}
