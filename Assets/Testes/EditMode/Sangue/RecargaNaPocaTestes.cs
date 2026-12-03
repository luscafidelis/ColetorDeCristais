using System;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Sangue;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Sangue
{
    /// <summary>
    /// Testes da <see cref="RecargaNaPoca"/>: o modificador que acelera a recarga no sangue.
    /// </summary>
    public class RecargaNaPocaTestes
    {
        private const float Tolerancia = 0.0001f;

        [Test]
        public void Ritmo4_MultiplicaORitmoPor4()
        {
            var origem = new object();
            var ritmo = new Atributo(1f, valorMinimo: 0f);
            var modificador = RecargaNaPoca.CriarModificador(4f, origem);

            ritmo.AdicionarModificador(modificador);

            Assert.AreEqual(4f, ritmo.ValorFinal, Tolerancia);
            Assert.AreEqual(TipoModificador.PercentualMultiplicativo, modificador.Tipo);
            Assert.AreSame(origem, modificador.Origem);
            Assert.IsFalse(modificador.EhTemporario);
        }

        [Test]
        public void JuntoDeOutroModificador_Multiplica()
        {
            var ritmo = new Atributo(1f, valorMinimo: 0f);
            ritmo.AdicionarModificador(Modificador.PercentualAditivo(0.5f));

            ritmo.AdicionarModificador(RecargaNaPoca.CriarModificador(4f, null));

            Assert.AreEqual(6f, ritmo.ValorFinal, Tolerancia);
        }

        [Test]
        public void RitmoMenorQue1_Desacelera()
        {
            var ritmo = new Atributo(1f, valorMinimo: 0f);

            ritmo.AdicionarModificador(RecargaNaPoca.CriarModificador(0.5f, null));

            Assert.AreEqual(0.5f, ritmo.ValorFinal, Tolerancia);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void RitmoInvalido_LancaExcecao(float ritmo)
        {
            Assert.Throws<ArgumentException>(() => RecargaNaPoca.CriarModificador(ritmo, null));
        }
    }
}
