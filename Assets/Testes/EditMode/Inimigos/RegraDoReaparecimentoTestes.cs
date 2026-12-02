using System;
using System.Collections.Generic;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes da <see cref="RegraDoReaparecimento"/>: a partir da onda 2, um a cada 20 s de onda, se houver menos de 3
    /// vivos, e o sorteio do lugar.
    /// </summary>
    public class RegraDoReaparecimentoTestes
    {
        // Exato em binário, para as somas de quadros não acumularem erro.
        private const float Quadro = 1f / 64f;

        private static RegraDoReaparecimento Nova() => new RegraDoReaparecimento(2, 20f, 3);

        // Anda o tempo dado em quadros, sem vivos e sempre criando quando pede. Devolve quantos criou.
        private static int Andar(RegraDoReaparecimento regra, float segundos, int onda)
        {
            var criados = 0;
            for (var i = 0; i < Mathf.RoundToInt(segundos / Quadro); i++)
            {
                if (regra.Atualizar(Quadro, onda, 0))
                {
                    regra.Confirmar();
                    criados++;
                }
            }

            return criados;
        }

        [Test]
        public void NaOndaUm_NinguemReaparece()
        {
            var regra = Nova();

            Assert.AreEqual(0, Andar(regra, 150f, 1));
            Assert.AreEqual(0, regra.Chamadas);
        }

        [Test]
        public void NoComecoDaOndaDois_UmNaHora()
        {
            var regra = Nova();

            Assert.IsTrue(regra.Atualizar(0f, 2, 0));
        }

        [Test]
        public void ProximoSoDepoisDeVinteSegundos()
        {
            var regra = Nova();
            regra.Atualizar(0f, 2, 0);
            regra.Confirmar();

            Assert.IsFalse(regra.Atualizar(19.5f, 2, 1));
            Assert.IsTrue(regra.Atualizar(0.5f, 2, 1));
        }

        [Test]
        public void ComTresVivos_AChamadaSePerde()
        {
            var regra = Nova();

            Assert.IsFalse(regra.Atualizar(0f, 2, 3));
            Assert.IsFalse(regra.Atualizar(10f, 2, 2), "um morreu, mas a chamada já passou");
            Assert.IsTrue(regra.Atualizar(10f, 2, 2), "a próxima chamada");
            Assert.AreEqual(2, regra.Chamadas);
        }

        [Test]
        public void Pendente_ContinuaAteConfirmar_SemSomarChamadas()
        {
            var regra = Nova();
            regra.Atualizar(0f, 2, 0);

            Assert.IsTrue(regra.Atualizar(30f, 2, 0), "sem lugar, continua pendente");
            Assert.IsTrue(regra.Atualizar(15f, 2, 0));
            regra.Confirmar();

            Assert.IsFalse(regra.Atualizar(0f, 2, 1));
            Assert.AreEqual(1, regra.Criados);
            Assert.AreEqual(3, regra.Chamadas);
        }

        [Test]
        public void Pendente_ChegandoATresVivos_Cancela()
        {
            var regra = Nova();
            regra.Atualizar(0f, 2, 2);

            Assert.IsFalse(regra.Atualizar(1f, 2, 3));
            Assert.IsFalse(regra.Pendente);
        }

        [Test]
        public void RelogioContinuaNaOndaTres()
        {
            var regra = Nova();
            Assert.IsTrue(regra.Atualizar(0f, 2, 0));
            regra.Confirmar();
            for (var i = 1; i <= 7; i++)
            {
                Assert.IsTrue(regra.Atualizar(20f, 2, 0), $"{20 * i} s");
                regra.Confirmar();
            }

            Assert.IsFalse(regra.Atualizar(10f, 2, 0), "fim da onda 2, aos 150 s");
            Assert.IsFalse(regra.Atualizar(9.5f, 3, 0));
            Assert.IsTrue(regra.Atualizar(0.5f, 3, 0), "10 s depois do começo da onda 3");
        }

        [Test]
        public void SemMorrerNinguem_DuasOndas_NoMaximoTres()
        {
            var regra = Nova();
            var vivos = 0;

            for (var onda = 2; onda <= 3; onda++)
            {
                for (var i = 0; i < Mathf.RoundToInt(150f / Quadro); i++)
                {
                    if (regra.Atualizar(Quadro, onda, vivos))
                    {
                        regra.Confirmar();
                        vivos++;
                    }
                }
            }

            Assert.AreEqual(3, vivos);
            Assert.AreEqual(15, regra.Chamadas);
        }

        [Test]
        public void MorrendoTodos_DuasOndas_Quinze()
        {
            var regra = Nova();

            var criados = Andar(regra, 150f, 2) + Andar(regra, 150f, 3);

            Assert.AreEqual(15, criados);
            Assert.AreEqual(15, regra.Criados);
        }

        [Test]
        public void Confirmar_SemPendente_LancaErro()
        {
            Assert.Throws<InvalidOperationException>(() => Nova().Confirmar());
        }

        [Test]
        public void ValoresInvalidos_LancamErro()
        {
            Assert.Throws<ArgumentException>(() => new RegraDoReaparecimento(0, 20f, 3));
            Assert.Throws<ArgumentException>(() => new RegraDoReaparecimento(2, 0f, 3));
            Assert.Throws<ArgumentException>(() => new RegraDoReaparecimento(2, float.PositiveInfinity, 3));
            Assert.Throws<ArgumentException>(() => new RegraDoReaparecimento(2, float.NaN, 3));
            Assert.Throws<ArgumentException>(() => new RegraDoReaparecimento(2, 20f, 0));
            Assert.Throws<ArgumentException>(() => Nova().Atualizar(-1f, 2, 0));
            Assert.Throws<ArgumentException>(() => Nova().Atualizar(float.NaN, 2, 0));
            Assert.Throws<ArgumentException>(() => Nova().Atualizar(1f, 2, -1));
        }

        [Test]
        public void Sortear_DentroDaArea_ForaDasProibidas()
        {
            var area = new Retangulo(Vector2.zero, new Vector2(10f, 4f));
            var proibidas = new List<Retangulo> { new Retangulo(new Vector2(-2.5f, 0f), new Vector2(5f, 4f)) };
            var sorteio = new Random(7);

            for (var i = 0; i < 200; i++)
            {
                Assert.IsTrue(RegraDoReaparecimento.Sortear(area, proibidas, sorteio, null, 100, out var lugar));
                Assert.IsTrue(area.Contem(lugar));
                Assert.GreaterOrEqual(lugar.x, 0f, "a metade oeste é proibida");
            }
        }

        [Test]
        public void Sortear_SoOQueOTesteAceita()
        {
            var area = new Retangulo(Vector2.zero, new Vector2(10f, 10f));
            var sorteio = new Random(3);

            for (var i = 0; i < 100; i++)
            {
                Assert.IsTrue(RegraDoReaparecimento.Sortear(area, null, sorteio, p => p.y > 3f, 200, out var lugar));
                Assert.Greater(lugar.y, 3f);
            }
        }

        [Test]
        public void Sortear_SemLugar_DesisteDepoisDasTentativas()
        {
            var area = new Retangulo(Vector2.zero, Vector2.one);
            var tentativas = 0;

            Assert.IsFalse(RegraDoReaparecimento.Sortear(area, null, new Random(1), _ => { tentativas++; return false; }, 25,
                out var lugar));
            Assert.AreEqual(25, tentativas);
            Assert.AreEqual(Vector2.zero, lugar);
        }

        [Test]
        public void Sortear_ProibidaInvalida_Ignorada()
        {
            var area = new Retangulo(Vector2.zero, Vector2.one);
            var proibidas = new List<Retangulo> { default };

            Assert.IsTrue(RegraDoReaparecimento.Sortear(area, proibidas, new Random(1), null, 1, out _));
        }

        [Test]
        public void Sortear_ValoresInvalidos_LancamErro()
        {
            var area = new Retangulo(Vector2.zero, Vector2.one);

            Assert.Throws<ArgumentException>(() =>
                RegraDoReaparecimento.Sortear(new Retangulo(Vector2.zero, Vector2.zero), null, new Random(1), null, 1, out _));
            Assert.Throws<ArgumentException>(() => RegraDoReaparecimento.Sortear(area, null, null, null, 1, out _));
            Assert.Throws<ArgumentException>(() => RegraDoReaparecimento.Sortear(area, null, new Random(1), null, 0, out _));
        }
    }
}
