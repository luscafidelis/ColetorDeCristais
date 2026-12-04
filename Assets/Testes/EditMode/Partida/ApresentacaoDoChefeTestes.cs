using ColetorDeCristais.Partida;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Partida
{
    /// <summary>
    /// Testes de quando o chefe aparece (<see cref="ApresentacaoDoChefe.DeveAparecer"/>), com a partida do mercado
    /// (1 onda de 120 s) e a de 3 ondas.
    /// </summary>
    public class ApresentacaoDoChefeTestes
    {
        private static readonly ParametrosDaPartida DoMercado = new ParametrosDaPartida(120f, 1);
        private static readonly ParametrosDaPartida DeTresOndas = new ParametrosDaPartida(120f, 3);

        [Test]
        public void SemPartida_NaoAparece()
        {
            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(null));
        }

        [Test]
        public void DuranteAOnda_NaoAparece()
        {
            var ciclo = new CicloDaPartida(DoMercado);
            ciclo.Atualizar(60f);

            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(ciclo));
        }

        [Test]
        public void FimDoTempoNoMercado_ApareceOChefeDaArena()
        {
            var ciclo = new CicloDaPartida(DoMercado);
            ciclo.Atualizar(120f);

            Assert.AreEqual(EstadoDaPartida.ChefeDaArena, ciclo.Estado);
            Assert.IsTrue(ApresentacaoDoChefe.DeveAparecer(ciclo));
        }

        [Test]
        public void FimAntecipado_Aparece()
        {
            var ciclo = new CicloDaPartida(DoMercado);
            ciclo.Atualizar(30f);
            Assert.IsTrue(ciclo.EncerrarOnda());

            Assert.IsTrue(ApresentacaoDoChefe.DeveAparecer(ciclo));
        }

        [Test]
        public void ChefeDerrotado_Some()
        {
            var ciclo = new CicloDaPartida(DoMercado);
            ciclo.Atualizar(120f);
            ciclo.DerrotarChefe();

            Assert.AreEqual(EstadoDaPartida.Vitoria, ciclo.Estado);
            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(ciclo));
        }

        [Test]
        public void Derrota_NaoAparece()
        {
            var ciclo = new CicloDaPartida(DoMercado);
            ciclo.DerrotarJogador();

            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(ciclo));
        }

        [Test]
        public void ChefeDaOnda_ApareceESomeNaProximaOnda()
        {
            var ciclo = new CicloDaPartida(DeTresOndas);
            ciclo.Atualizar(120f);
            Assert.AreEqual(EstadoDaPartida.ChefeDaOnda, ciclo.Estado);
            Assert.IsTrue(ApresentacaoDoChefe.DeveAparecer(ciclo));

            ciclo.DerrotarChefe();
            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(ciclo));
        }

        [Test]
        public void LutaComOChefe_NaoAparece()
        {
            var ciclo = new CicloDaPartida(new ParametrosDaPartida(120f, 3, new[] { 1 }));
            ciclo.Atualizar(120f);

            Assert.IsTrue(ciclo.EmLuta);
            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(ciclo));
            Assert.IsFalse(ApresentacaoDoChefe.CameraVaiAteOChefe(ciclo));
        }

        [Test]
        public void ChefeDaArenaQueLuta_ApareceNaApresentacaoENaLuta_ACameraSoVaiNaApresentacao()
        {
            var ciclo = new CicloDaPartida(new ParametrosDaPartida(120f, 1, new[] { 1 }, 2.1f));
            Assert.IsFalse(ApresentacaoDoChefe.CameraVaiAteOChefe(ciclo));
            ciclo.Atualizar(120f);

            Assert.IsTrue(ciclo.EmApresentacao);
            Assert.IsTrue(ApresentacaoDoChefe.DeveAparecer(ciclo));
            Assert.IsTrue(ApresentacaoDoChefe.CameraVaiAteOChefe(ciclo));

            ciclo.AvancarApresentacao(10f);
            Assert.IsTrue(ciclo.EmLutaDaArena);
            Assert.IsTrue(ApresentacaoDoChefe.DeveAparecer(ciclo), "na luta, ele continua em cena");
            Assert.IsFalse(ApresentacaoDoChefe.CameraVaiAteOChefe(ciclo), "na luta, a câmera segue o jogador");

            ciclo.DerrotarChefe();
            Assert.IsFalse(ApresentacaoDoChefe.DeveAparecer(ciclo), "vencido, some");
            Assert.IsFalse(ApresentacaoDoChefe.CameraVaiAteOChefe(null));
        }
    }
}
