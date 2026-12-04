using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Habilidades
{
    /// <summary>
    /// Testes da <see cref="InvestidaDoJogador"/> com os valores do jogo: bônus, carga, bloqueio da entrada e ricochete.
    /// As batidas de verdade no cenário dependem da física em jogo e não são testadas aqui.
    /// </summary>
    public class InvestidaDoJogadorTestes
    {
        private const float Tolerancia = 0.0001f;

        private GameObject _jogador;
        private InvestidaDoJogador _investida;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _investida.Liberar();
        }

        [TearDown]
        public void Limpar() => Object.DestroyImmediate(_jogador);

        private void Carregar()
        {
            _investida.Gatilho.Atualizar(true, true, false, true, 0f, 1f);
            _investida.Gatilho.Atualizar(false, true, false, true, 1f, 1f);
            MontagemDeTeste.Chamar(_investida, "AjustarPes", true);
        }

        [Test]
        public void SemBonus_ValoresDoAsset()
        {
            var parametros = _investida.CalcularParametros(1f);
            Assert.AreEqual(4.375f, parametros.Distancia(3.5f), Tolerancia, "sem itens de carga, a carga não muda nada");
            Assert.AreEqual(5f, parametros.Recarga, Tolerancia);
        }

        [Test]
        public void Carga_CresceComOTempoEMultiplicaOChocolate()
        {
            _investida.ItensDeCarga.AdicionarModificador(new Modificador(1f, TipoModificador.Plano));
            Assert.AreEqual(4.375f, _investida.CalcularParametros(0f).Distancia(3.5f), Tolerancia);
            Assert.AreEqual(4.375f * 1.25f, _investida.CalcularParametros(0.5f).Distancia(3.5f), Tolerancia);
            Assert.AreEqual(4.375f * 1.5f, _investida.CalcularParametros(1f).Distancia(3.5f), Tolerancia);
            Assert.AreEqual(4.375f * 1.5f, _investida.CalcularParametros(9f).Distancia(3.5f), Tolerancia, "no máximo 1");

            _investida.Duracao.AdicionarModificador(new Modificador(0.1f, TipoModificador.PercentualAditivo));
            Assert.AreEqual(4.375f * 1.1f * 1.5f, _investida.CalcularParametros(1f).Distancia(3.5f), Tolerancia);
            Assert.AreEqual(0.275f, _investida.Duracao.ValorFinal, Tolerancia, "a carga não fica no atributo");
        }

        [Test]
        public void RitmoDaRecarga_Base1_EValeNoMeioDaRecarga()
        {
            Assert.AreEqual(1f, _investida.RitmoDaRecarga.ValorFinal);
            Assert.AreEqual(0f, _investida.RitmoDaRecarga.ValorMinimo);
            Assert.IsTrue(_investida.TentarIniciar());
            MontagemDeTeste.Chamar(_investida, "Avancar", 0.5f);
            Assert.AreEqual(4.5f, _investida.Investida.RecargaRestante, Tolerancia);

            _investida.RitmoDaRecarga.AdicionarModificador(Modificador.PercentualMultiplicativo(3f));
            MontagemDeTeste.Chamar(_investida, "Avancar", 0.5f);

            Assert.AreEqual(2.5f, _investida.Investida.RecargaRestante, Tolerancia);
        }

        [Test]
        public void InvestidaIniciada_MantemOsValoresDela()
        {
            Assert.IsTrue(_investida.TentarIniciar());
            _investida.Recarga.AdicionarModificador(new Modificador(-2f, TipoModificador.Plano));
            _investida.Ricochetes.AdicionarModificador(new Modificador(1f, TipoModificador.Plano));
            Assert.AreEqual(5f, _investida.Investida.RecargaRestante, Tolerancia);
            Assert.AreEqual(0, _investida.Investida.RicochetesRestantes);
            Assert.AreEqual(3f, _investida.CalcularParametros(0f).Recarga, Tolerancia, "vale na próxima");
        }

        [Test]
        public void EntradaBloqueada_NaoCancelaAInvestida()
        {
            Assert.IsTrue(_investida.TentarIniciar());
            _investida.BloquearEntrada(this);
            Assert.IsTrue(_investida.EmInvestida);
        }

        [Test]
        public void EntradaBloqueada_AteTodosQueBloquearamLiberarem()
        {
            var tela = new object();
            var outra = new object();
            _investida.BloquearEntrada(tela);
            _investida.BloquearEntrada(tela);
            _investida.BloquearEntrada(outra);
            _investida.LiberarEntrada(tela);
            Assert.IsTrue(_investida.EntradaBloqueada, "a outra tela ainda bloqueia");
            _investida.LiberarEntrada(tela);
            Assert.IsTrue(_investida.EntradaBloqueada, "liberar de novo não tira o bloqueio da outra");
            _investida.LiberarEntrada(outra);
            Assert.IsFalse(_investida.EntradaBloqueada);
        }

        [Test]
        public void CancelarCarga_SoltaOsPesSemGastarARecarga()
        {
            var movimento = _jogador.GetComponent<MovimentoDoJogador>();
            Carregar();
            Assert.IsTrue(movimento.SoGirar);
            _investida.CancelarCarga();
            Assert.IsFalse(movimento.SoGirar);
            Assert.IsFalse(_investida.Gatilho.Carregando);
            Assert.AreEqual(0f, _investida.Investida.RecargaRestante);
        }

        [Test]
        public void Desligar_CancelaACarga()
        {
            Carregar();
            MontagemDeTeste.Chamar(_investida, "OnDisable");
            Assert.IsFalse(_investida.Gatilho.Carregando);
            Assert.IsFalse(_jogador.GetComponent<MovimentoDoJogador>().SoGirar);
        }

        [TestCase(false, ResultadoDaBatida.Dano)]
        [TestCase(true, ResultadoDaBatida.Bloqueada)]
        public void Batida_CancelaACarga_MesmoBloqueada(bool comBarreira, ResultadoDaBatida esperado)
        {
            if (comBarreira)
            {
                MontagemDeTeste.Efeito("BarreiraSorvete").Aplicar(_jogador.GetComponent<ColetorDeCristais.Cristais.ColetorDoJogador>());
            }

            // Sem o sorteio da carne estragada, que criaria um item na cena aberta.
            var corpo = _jogador.GetComponent<CorpoDoJogador>();
            var definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset"));
            MontagemDeTeste.Definir(definicao, "chanceDeCarneEstragada", 0f);
            MontagemDeTeste.Ligar(corpo, "definicao", definicao);
            Carregar();
            Assert.AreEqual(esperado, corpo.ReceberBatida(Vector2.up));
            Assert.IsFalse(_investida.Gatilho.Carregando);
            Assert.AreEqual(0f, _investida.Investida.RecargaRestante);
            Assert.AreEqual(!comBarreira, corpo.EmTranco);
            Assert.IsTrue(corpo.Invulneravel);
            Object.DestroyImmediate(definicao);
        }

        [Test]
        public void Ricochete_ViraOPersonagemELembraOColisor_SoNestaInvestida()
        {
            var obstaculo = new GameObject("Obstaculo");
            obstaculo.transform.position = MontagemDeTeste.Origem + Vector3.right * 50f;
            var colisor = obstaculo.AddComponent<BoxCollider>();
            _jogador.transform.rotation = Quaternion.identity;
            _investida.Ricochetes.AdicionarModificador(new Modificador(1f, TipoModificador.Plano));

            Assert.IsFalse(_investida.TentarRicochetear(Vector3.back, colisor), "parado");
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsFalse(_investida.RicocheteouEm(colisor));
            Assert.IsTrue(_investida.TentarRicochetear(Vector3.back, colisor));
            Assert.IsTrue(_investida.RicocheteouEm(colisor));
            Assert.Less(Vector3.Angle(Vector3.back, _jogador.transform.forward), 0.1f);

            _investida.Investida.Atualizar(10f);
            Assert.IsFalse(_investida.RicocheteouEm(colisor), "depois que a investida acaba");
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsFalse(_investida.RicocheteouEm(colisor), "na próxima investida");
            Object.DestroyImmediate(obstaculo);
        }

        [Test]
        public void ParedeEnsanguentada_RicocheteiaDeGraca_SemRicochetes()
        {
            var obstaculo = new GameObject("Obstaculo");
            obstaculo.transform.position = MontagemDeTeste.Origem + Vector3.right * 50f;
            var colisor = obstaculo.AddComponent<BoxCollider>();
            var manchado = MontagemDeTeste.Origem + Vector3.up;
            Assert.IsFalse(_investida.RicocheteGratis(colisor, manchado), "sem quem diga onde há sangue");
            _investida.ParedeEnsanguentada = (superficie, ponto) => superficie == colisor && ponto == manchado;
            Assert.IsTrue(_investida.RicocheteGratis(colisor, manchado));
            Assert.IsFalse(_investida.RicocheteGratis(colisor, Vector3.zero), "ponto limpo");
            Assert.IsFalse(_investida.RicocheteGratis(null, manchado));
            _jogador.transform.rotation = Quaternion.identity;
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.AreEqual(0, _investida.Investida.RicochetesRestantes);

            Assert.IsFalse((bool)MontagemDeTeste.Chamar(_investida, "Ricochetear", Vector3.back, colisor, (Vector3?)Vector3.zero),
                "ponto limpo, sem ricochetes");
            Assert.IsTrue((bool)MontagemDeTeste.Chamar(_investida, "Ricochetear", Vector3.back, colisor, (Vector3?)manchado));

            Assert.AreEqual(0, _investida.Investida.RicochetesUsados);
            Assert.IsTrue(_investida.RicocheteouEm(colisor));
            Assert.Less(Vector3.Angle(Vector3.back, _jogador.transform.forward), 0.1f);
            Object.DestroyImmediate(obstaculo);
        }

        [Test]
        public void ObstaculoQueAnda_NuncaRicocheteiaDeGraca()
        {
            var obstaculo = new GameObject("Carrinho");
            obstaculo.transform.position = MontagemDeTeste.Origem + Vector3.right * 50f;
            var colisor = obstaculo.AddComponent<BoxCollider>();
            _investida.ParedeEnsanguentada = (superficie, ponto) => true;
            Assert.IsTrue(_investida.TentarIniciar());

            Assert.IsFalse(_investida.TentarRicochetear(-_jogador.transform.forward, colisor));
            Object.DestroyImmediate(obstaculo);
        }
    }
}
