using System;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>Testes da <see cref="FilaDeAvisos"/>: ordem e tempo de cada cartaz.</summary>
    public class FilaDeAvisosTestes
    {
        private FilaDeAvisos _fila;

        private static OpcaoDeEvolucao Coxa => MontagemDeTeste.Opcao("Coxa");

        private static OpcaoDeEvolucao Cafe => MontagemDeTeste.Opcao("Cafe");

        private static OpcaoDeEvolucao Pao => MontagemDeTeste.Opcao("Pao");

        [SetUp]
        public void Preparar() => _fila = new FilaDeAvisos();

        [Test]
        public void Vazia_NadaAtual()
        {
            _fila.Atualizar(10f);
            _fila.Dispensar();
            Assert.IsNull(_fila.Atual);
            Assert.AreEqual(0f, _fila.Tempo);
            Assert.AreEqual(0, _fila.Esperando);
        }

        [Test]
        public void Sozinho_FicaCincoSegundos()
        {
            _fila.Adicionar(Coxa);
            Assert.AreSame(Coxa, _fila.Atual, "entra na hora");
            _fila.Atualizar(4.9f);
            Assert.AreSame(Coxa, _fila.Atual);
            _fila.Atualizar(0.2f);
            Assert.IsNull(_fila.Atual);
        }

        [Test]
        public void ComOutroEsperando_FicaDoisSegundosEMeio_EOSeguinteComecaDoZero()
        {
            _fila.Adicionar(Coxa);
            _fila.Adicionar(Cafe);
            _fila.Atualizar(2.4f);
            Assert.AreSame(Coxa, _fila.Atual);
            _fila.Atualizar(0.2f);
            Assert.AreSame(Cafe, _fila.Atual);
            Assert.AreEqual(0f, _fila.Tempo);
            _fila.Atualizar(4.9f);
            Assert.AreSame(Cafe, _fila.Atual, "o último fica o tempo inteiro");
        }

        [Test]
        public void OutroChegaDepoisDeDoisSegundosEMeio_OAtualSaiNaAtualizacaoSeguinte()
        {
            _fila.Adicionar(Coxa);
            _fila.Atualizar(4f);
            _fila.Adicionar(Cafe);
            Assert.AreSame(Coxa, _fila.Atual);
            _fila.Atualizar(0f);
            Assert.AreSame(Cafe, _fila.Atual);
        }

        [Test]
        public void SaltoDeTempo_PassaUmCartazPorVez()
        {
            _fila.Adicionar(Coxa);
            _fila.Adicionar(Cafe);
            _fila.Adicionar(Pao);
            _fila.Atualizar(100f);
            Assert.AreSame(Cafe, _fila.Atual, "nenhum cartaz é pulado");
            Assert.AreEqual(1, _fila.Esperando);
        }

        [Test]
        public void TempoParado_OCartazFica()
        {
            _fila.Adicionar(Coxa);
            for (var i = 0; i < 100; i++)
            {
                _fila.Atualizar(0f);
            }

            Assert.AreSame(Coxa, _fila.Atual);
            Assert.AreEqual(0f, _fila.Tempo);
        }

        [Test]
        public void Dispensar_PassaParaOProximo()
        {
            _fila.Adicionar(Coxa);
            _fila.Adicionar(Cafe);
            _fila.Atualizar(1f);
            _fila.Dispensar();
            Assert.AreSame(Cafe, _fila.Atual);
            Assert.AreEqual(0f, _fila.Tempo);
            _fila.Dispensar();
            Assert.IsNull(_fila.Atual);
        }

        [Test]
        public void ValoresInvalidos_Excecao()
        {
            Assert.Throws<ArgumentNullException>(() => _fila.Adicionar(null));
            Assert.Throws<ArgumentException>(() => _fila.Atualizar(-0.1f));
            Assert.Throws<ArgumentException>(() => _fila.Atualizar(float.NaN));
            Assert.Throws<ArgumentException>(() => _fila.Atualizar(float.PositiveInfinity));
        }
    }
}
