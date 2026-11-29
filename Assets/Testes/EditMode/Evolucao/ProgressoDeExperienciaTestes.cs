using System;
using ColetorDeCristais.Evolucao;
using NUnit.Framework;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>Testes do <see cref="ProgressoDeExperiencia"/> e dos <see cref="ParametrosDeExperiencia"/>.</summary>
    public class ProgressoDeExperienciaTestes
    {
        private static ProgressoDeExperiencia Novo() => new ProgressoDeExperiencia(new ParametrosDeExperiencia(3, 3));

        [Test]
        public void Inicio_NivelUmSemPontos()
        {
            var progresso = Novo();
            Assert.AreEqual(1, progresso.Nivel);
            Assert.AreEqual(0, progresso.Pontos);
            Assert.AreEqual(3, progresso.Meta);
            Assert.AreEqual(0f, progresso.Preenchimento);
            Assert.AreEqual(0, progresso.EscolhasPendentes);
        }

        [Test]
        public void DoisPontos_NaoSobem_TresSobem()
        {
            var progresso = Novo();
            Assert.AreEqual(0, progresso.Ganhar(2));
            Assert.AreEqual(1, progresso.Nivel);
            Assert.AreEqual(1, progresso.Ganhar(1));
            Assert.AreEqual(2, progresso.Nivel);
            Assert.AreEqual(1, progresso.EscolhasPendentes);
        }

        [TestCase(3, 2, 9)]
        [TestCase(9, 3, 27)]
        [TestCase(27, 4, 81)]
        [TestCase(81, 5, 243)]
        public void UmPontoDeCadaVez_MetasAcumuladas_BarraNovaComecaEmUmTerco(int pontos, int nivel, int meta)
        {
            var progresso = Novo();
            for (var i = 0; i < pontos; i++)
            {
                progresso.Ganhar(1);
            }

            Assert.AreEqual(nivel, progresso.Nivel);
            Assert.AreEqual(pontos, progresso.Pontos);
            Assert.AreEqual(meta, progresso.Meta);
            Assert.AreEqual(1f / 3f, progresso.Preenchimento, 0.0001f);
            Assert.AreEqual(nivel - 1, progresso.EscolhasPendentes);
        }

        [Test]
        public void PontosQueSobram_ContinuamValendo()
        {
            var progresso = Novo();
            progresso.Ganhar(2);
            progresso.Ganhar(3);
            Assert.AreEqual(5, progresso.Pontos);
            Assert.AreEqual(9, progresso.Meta);
            Assert.AreEqual(5f / 9f, progresso.Preenchimento, 0.0001f);
        }

        [Test]
        public void VariosNiveisDeUmaVez_EscolhasEmFilaDoNivelMaisBaixo()
        {
            var progresso = Novo();
            Assert.AreEqual(3, progresso.Ganhar(30));
            Assert.AreEqual(4, progresso.Nivel);
            Assert.AreEqual(3, progresso.EscolhasPendentes);
            Assert.AreEqual(2, progresso.NivelDaEscolha);
            Assert.IsTrue(progresso.ConcluirEscolha());
            Assert.AreEqual(3, progresso.NivelDaEscolha);
            Assert.IsTrue(progresso.ConcluirEscolha());
            Assert.AreEqual(4, progresso.NivelDaEscolha);
            Assert.IsTrue(progresso.ConcluirEscolha());
            Assert.IsFalse(progresso.ConcluirEscolha());
            Assert.AreEqual(0, progresso.EscolhasPendentes);
            Assert.AreEqual(4, progresso.NivelDaEscolha);
        }

        [Test]
        public void Zero_NaoMuda_Negativo_Erro()
        {
            var progresso = Novo();
            Assert.AreEqual(0, progresso.Ganhar(0));
            Assert.AreEqual(0, progresso.Pontos);
            Assert.Throws<ArgumentException>(() => progresso.Ganhar(-1));
        }

        [Test]
        public void ValoresMuitoAltos_NaoEstouramNemTravam()
        {
            var progresso = Novo();
            progresso.Ganhar(int.MaxValue);
            progresso.Ganhar(int.MaxValue);
            Assert.AreEqual(int.MaxValue, progresso.Pontos);
            Assert.AreEqual(int.MaxValue, progresso.Meta);
            Assert.AreEqual(1f, progresso.Preenchimento);
            Assert.AreEqual(progresso.Nivel - 1, progresso.EscolhasPendentes);
        }

        [TestCase(0, 3)]
        [TestCase(-1, 3)]
        [TestCase(3, 1)]
        [TestCase(3, 0)]
        public void ParametrosInvalidos_Erro(int primeiraMeta, int fator) =>
            Assert.Throws<ArgumentException>(() => new ParametrosDeExperiencia(primeiraMeta, fator));

        [Test]
        public void ParametrosPadraoDaStruct_Erro() =>
            Assert.Throws<ArgumentException>(() => new ProgressoDeExperiencia(default));
    }
}
