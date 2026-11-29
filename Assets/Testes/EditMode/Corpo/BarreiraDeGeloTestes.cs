using System;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ColetorDeCristais.Testes.Corpo
{
    /// <summary>
    /// Testes da <see cref="BarreiraDeGelo"/>, do bloqueio no <see cref="DanoNoCorpo"/> e da
    /// <see cref="BarreiraDoJogador"/>, com os valores do jogo (recarga de 20 s, 1 s de invulnerabilidade).
    /// </summary>
    public class BarreiraDeGeloTestes
    {
        private const float Tolerancia = 0.001f;
        private static readonly ParametrosDeDano Jogo = new ParametrosDeDano(1f / 6f, 1f / 16f, 3f, 0.25f, 1f);

        private static BarreiraDeGelo Com(int total)
        {
            var barreira = new BarreiraDeGelo();
            barreira.DefinirTotal(total);
            return barreira;
        }

        [Test]
        public void Vazia_NaoBloqueia()
        {
            var barreira = new BarreiraDeGelo();
            Assert.IsFalse(barreira.Ativa);
            Assert.IsFalse(barreira.TentarBloquear(20f));
            barreira.Atualizar(100f, 20f);
            Assert.AreEqual(0, barreira.Prontos);
        }

        [Test]
        public void BloqueioGasto_VoltaEmVinteSegundos()
        {
            var barreira = Com(1);
            Assert.IsTrue(barreira.TentarBloquear(20f));
            Assert.IsFalse(barreira.Ativa);
            Assert.IsFalse(barreira.TentarBloquear(20f));
            barreira.Atualizar(19.9f, 20f);
            Assert.IsFalse(barreira.Ativa);
            barreira.Atualizar(0.2f, 20f);
            Assert.IsTrue(barreira.Ativa);
            Assert.AreEqual(0f, barreira.RecargaRestante);
        }

        [Test]
        public void VariosGastos_VoltaUmDeCadaVez()
        {
            var barreira = Com(3);
            barreira.TentarBloquear(20f);
            barreira.Atualizar(10f, 20f);
            barreira.TentarBloquear(20f);
            Assert.AreEqual(10f, barreira.RecargaRestante, Tolerancia, "o segundo gasto não reinicia a recarga");
            barreira.Atualizar(10f, 20f);
            Assert.AreEqual(2, barreira.Prontos);
            Assert.AreEqual(20f, barreira.RecargaRestante, Tolerancia);
            barreira.Atualizar(20f, 20f);
            Assert.AreEqual(3, barreira.Prontos);
        }

        [Test]
        public void QuadroLongo_ASobraContaParaOProximo()
        {
            var barreira = Com(3);
            for (var i = 0; i < 3; i++)
            {
                barreira.TentarBloquear(20f);
            }

            barreira.Atualizar(45f, 20f);
            Assert.AreEqual(2, barreira.Prontos);
            Assert.AreEqual(15f, barreira.RecargaRestante, Tolerancia);
        }

        [Test]
        public void RecargaEmAndamento_NaoMuda_AProximaUsaOValorNovo()
        {
            var barreira = Com(2);
            barreira.TentarBloquear(20f);
            barreira.TentarBloquear(20f);
            barreira.Atualizar(5f, 10f);
            Assert.AreEqual(15f, barreira.RecargaRestante, Tolerancia);
            barreira.Atualizar(15f, 10f);
            Assert.AreEqual(1, barreira.Prontos);
            Assert.AreEqual(10f, barreira.RecargaRestante, Tolerancia);
        }

        [Test]
        public void BloqueioNovo_ChegaPronto_SemMexerNaRecarga()
        {
            var barreira = Com(1);
            barreira.TentarBloquear(20f);
            barreira.Atualizar(5f, 20f);
            barreira.DefinirTotal(2);
            Assert.AreEqual(1, barreira.Prontos);
            Assert.AreEqual(15f, barreira.RecargaRestante, Tolerancia);
        }

        [Test]
        public void TotalMenor_LimitaOsProntos()
        {
            var barreira = Com(3);
            barreira.TentarBloquear(20f);
            barreira.DefinirTotal(1);
            Assert.AreEqual(1, barreira.Prontos);
            Assert.AreEqual(0f, barreira.RecargaRestante);
        }

        [Test]
        public void ValoresInvalidos_Erro()
        {
            var barreira = Com(1);
            Assert.Throws<ArgumentException>(() => barreira.DefinirTotal(-1));
            Assert.Throws<ArgumentException>(() => barreira.TentarBloquear(0f));
            Assert.Throws<ArgumentException>(() => barreira.Atualizar(-1f, 20f));
            Assert.Throws<ArgumentException>(() => barreira.Atualizar(1f, float.NaN));
        }

        [Test]
        public void BatidaBloqueada_SemDanoNemTranco_ComInvulnerabilidade()
        {
            var dano = new DanoNoCorpo();
            var tamanho = new Atributo(1f / 3f, valorMinimo: 0f);
            var barreira = Com(2);
            Func<bool> bloquear = () => barreira.TentarBloquear(20f);

            Assert.AreEqual(ResultadoDaBatida.Bloqueada, dano.ReceberBatida(tamanho, Vector2.up, Jogo, bloquear));
            Assert.AreEqual(1f / 3f, tamanho.ValorFinal, 1e-5f);
            Assert.IsFalse(dano.Tranco.EmAndamento);
            Assert.IsTrue(dano.Invulnerabilidade.Ativa);

            Assert.AreEqual(ResultadoDaBatida.Ignorada, dano.ReceberBatida(tamanho, Vector2.up, Jogo, bloquear));
            Assert.AreEqual(1, barreira.Prontos, "invulnerável, não gasta outro bloqueio");

            dano.Atualizar(0.9f);
            Assert.IsTrue(dano.Invulnerabilidade.Ativa);
            dano.Atualizar(0.2f);
            Assert.AreEqual(ResultadoDaBatida.Bloqueada, dano.ReceberBatida(tamanho, Vector2.up, Jogo, bloquear));
            dano.Atualizar(1.1f);
            Assert.AreEqual(ResultadoDaBatida.Dano, dano.ReceberBatida(tamanho, Vector2.up, Jogo, bloquear));
        }

        [Test]
        public void BarreiraDoJogador_LentidaoSoNoRaioComBloqueioPronto()
        {
            var jogador = MontagemDeTeste.CriarJogador();
            var barreira = jogador.GetComponent<BarreiraDoJogador>();
            var sorvete = MontagemDeTeste.Efeito("BarreiraSorvete");
            var coletor = jogador.GetComponent<ColetorDoJogador>();
            Assert.AreEqual(1f, barreira.FatorDeVelocidade(0f), "sem sorvete");
            Assert.IsFalse(barreira.TentarBloquear());

            sorvete.Aplicar(coletor);
            Assert.AreEqual(0.5f, barreira.FatorDeVelocidade(0f));
            Assert.AreEqual(0.5f, barreira.FatorDeVelocidade(2f));
            Assert.AreEqual(1f, barreira.FatorDeVelocidade(2.01f));

            sorvete.Aplicar(coletor);
            Assert.AreEqual(0.5f, barreira.FatorDeVelocidade(2.66f));
            Assert.AreEqual(1f, barreira.FatorDeVelocidade(2.68f));

            Assert.IsTrue(barreira.TentarBloquear());
            Assert.AreEqual(0.5f, barreira.FatorDeVelocidade(2.66f), "ainda há um pronto, e o raio não muda");
            Assert.IsTrue(barreira.TentarBloquear());
            Assert.AreEqual(1f, barreira.FatorDeVelocidade(0f), "sem bloqueio pronto");
            Assert.IsFalse(barreira.TentarBloquear());
            Object.DestroyImmediate(jogador);
        }

        [Test]
        public void BarreiraDoJogador_Desligada_NaoBloqueiaNemDeixaLento()
        {
            var jogador = MontagemDeTeste.CriarJogador();
            var barreira = jogador.GetComponent<BarreiraDoJogador>();
            MontagemDeTeste.Efeito("BarreiraSorvete").Aplicar(jogador.GetComponent<ColetorDoJogador>());
            barreira.enabled = false;
            Assert.IsFalse(barreira.TentarBloquear());
            Assert.AreEqual(1f, barreira.FatorDeVelocidade(0f));
            Object.DestroyImmediate(jogador);
        }
    }
}
