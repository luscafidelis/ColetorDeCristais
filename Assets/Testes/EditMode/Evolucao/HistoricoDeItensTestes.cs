using System;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>Testes do <see cref="HistoricoDeItens"/>: ordem, quantidades e primeira coleta.</summary>
    public class HistoricoDeItensTestes
    {
        private static OpcaoDeEvolucao Coxa => MontagemDeTeste.Opcao("Coxa");

        private static OpcaoDeEvolucao Bacon => MontagemDeTeste.Opcao("Bacon");

        [Test]
        public void Novo_Vazio()
        {
            var historico = new HistoricoDeItens();
            Assert.IsEmpty(historico.Itens);
            Assert.IsNull(historico.Ultimo);
            Assert.AreEqual(0, historico.Quantidade(Coxa));
            Assert.AreEqual(0, historico.Quantidade(null));
        }

        [Test]
        public void Coleta_SoAPrimeiraENova()
        {
            var historico = new HistoricoDeItens();
            Assert.IsTrue(historico.RegistrarColeta(Coxa));
            Assert.IsFalse(historico.RegistrarColeta(Coxa));
            Assert.AreEqual(2, historico.Quantidade(Coxa));
        }

        [Test]
        public void Oferta_ContaJunto_MasAPrimeiraColetaContinuaNova()
        {
            var historico = new HistoricoDeItens();
            historico.RegistrarOferta(Coxa);
            historico.RegistrarOferta(Coxa);
            Assert.IsTrue(historico.RegistrarColeta(Coxa));
            Assert.AreEqual(3, historico.Quantidade(Coxa));
            Assert.AreEqual(1, historico.Itens.Count);
        }

        [Test]
        public void Itens_NaOrdemEmQueForamObtidos_UltimoEOMaisRecente()
        {
            var historico = new HistoricoDeItens();
            historico.RegistrarColeta(Coxa);
            historico.RegistrarOferta(Bacon);
            historico.RegistrarColeta(Coxa);
            CollectionAssert.AreEqual(new[] { Coxa, Bacon }, historico.Itens);
            Assert.AreSame(Coxa, historico.Ultimo);
        }

        [Test]
        public void Nulo_Excecao()
        {
            var historico = new HistoricoDeItens();
            Assert.Throws<ArgumentNullException>(() => historico.RegistrarColeta(null));
            Assert.Throws<ArgumentNullException>(() => historico.RegistrarOferta(null));
            Assert.IsEmpty(historico.Itens);
        }
    }
}
