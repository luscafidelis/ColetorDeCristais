using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>
    /// Testes dos itens com os assets do jogo: a experiência de cada coletável, as ofertas disponíveis e os efeitos,
    /// tanto nas ofertas quanto no chão.
    /// </summary>
    public class ItensDaEvolucaoTestes
    {
        private const float Tolerancia = 0.0001f;

        private static readonly string[] SempreDisponiveis =
            { "Carne crua", "Coxa", "Chocolate", "Pão", "Café", "Bacon", "Peixe", "Sorvete", "Refrigerante" };

        private GameObject _jogador;
        private ColetorDoJogador _coletor;
        private InvestidaDoJogador _investida;
        private ImaDoJogador _ima;
        private BarreiraDoJogador _barreira;
        private MovimentoDoJogador _movimento;
        private CorpoDoJogador _corpo;
        private ExperienciaDoJogador _experiencia;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _coletor = _jogador.GetComponent<ColetorDoJogador>();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _ima = _jogador.GetComponent<ImaDoJogador>();
            _barreira = _jogador.GetComponent<BarreiraDoJogador>();
            _movimento = _jogador.GetComponent<MovimentoDoJogador>();
            _corpo = _jogador.GetComponent<CorpoDoJogador>();
            _experiencia = _jogador.GetComponent<ExperienciaDoJogador>();
        }

        [TearDown]
        public void Limpar() => Object.DestroyImmediate(_jogador);

        private void Escolher(string nome) => _coletor.AplicarEfeitos(MontagemDeTeste.Opcao(nome).Efeitos);

        private static DefinicaoCristal Item(string nome) =>
            MontagemDeTeste.Asset<DefinicaoCristal>($"Assets/Dados/Cristais/{nome}.asset");

        private static DefinicaoEvolucao Definicao() =>
            MontagemDeTeste.Asset<DefinicaoEvolucao>("Assets/Dados/Evolucao/Evolucao.asset");

        private string[] Disponiveis() => Definicao().Disponiveis(_coletor).Select(opcao => opcao.Nome).ToArray();

        // ---------- Experiência

        [Test]
        public void Experiencia_CristalUm_MembroDoChefeQuatro_OutrosItensDois_CarneEstragadaEDefinicaoPadraoZero()
        {
            var excecoes = new Dictionary<string, int>
            {
                { "Experiencia", 1 }, { "MembroDoChefe", 4 }, { "CarneEstragada", 0 }, { "CristalBase", 0 },
            };
            var itens = AssetDatabase.FindAssets("t:DefinicaoCristal", new[] { "Assets/Dados/Cristais" })
                .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<DefinicaoCristal>).ToArray();
            Assert.AreEqual(16, itens.Length, "15 itens e a definição padrão");
            foreach (var item in itens)
            {
                Assert.AreEqual(excecoes.TryGetValue(item.name, out var pontos) ? pontos : 2, item.Experiencia, item.name);
            }
        }

        [Test]
        public void Coleta_DaOsPontosUmaVezEContaAColeta()
        {
            _coletor.Registrar(Item("Lata"));
            Assert.AreEqual(2, _experiencia.Progresso.Pontos);
            Assert.AreEqual(1, _coletor.Contador.Total);
            _coletor.Registrar(Item("CarneEstragada"));
            Assert.AreEqual(2, _experiencia.Progresso.Pontos);
            Assert.AreEqual(2, _coletor.Contador.Total);
            _coletor.Registrar(Item("Garrafa"));
            Assert.AreEqual(4, _experiencia.Progresso.Pontos, "o ponto que passa da meta de 3 continua valendo");
            Assert.AreEqual(1, _experiencia.Progresso.EscolhasPendentes);
            Assert.AreEqual(9, _experiencia.Progresso.Meta);
        }

        [Test]
        public void Coleta_RosquinhaQueCompletaONivel_JaSaiDasOfertas()
        {
            _coletor.Registrar(Item("Experiencia"));
            Assert.AreEqual(0, _experiencia.Progresso.EscolhasPendentes);
            _coletor.Registrar(Item("Rosquinha"));
            Assert.AreEqual(1, _experiencia.Progresso.EscolhasPendentes);
            CollectionAssert.DoesNotContain(Disponiveis(), "Rosquinha");
            CollectionAssert.Contains(Disponiveis(), "Queijo");
        }

        [Test]
        public void Refrigerante_AntesDoCafe_GuardaACargaSemLiberarOBote()
        {
            Escolher("Refrigerante");
            Assert.AreEqual(1f, _investida.ItensDeCarga.ValorFinal, Tolerancia);
            Assert.IsFalse(_investida.Investida.Pronta, "sem o Bote, apertar o botão não começa a carga");
            Escolher("Cafe");
            Assert.IsTrue(_investida.Investida.Pronta);
            Assert.AreEqual(1f, _investida.ItensDeCarga.ValorFinal, Tolerancia);
        }

        [Test]
        public void Coleta_SemExperienciaDoJogador_FuncionaIgual()
        {
            Object.DestroyImmediate(_experiencia);
            _coletor.Registrar(Item("Pao"));
            Assert.AreEqual(1, _coletor.Contador.Total);
            Assert.AreEqual(1f / 3f + 0.125f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Escolha_AplicaOEfeitoSemContarNemDarPontos()
        {
            Escolher("Pao");
            Assert.AreEqual(1f / 3f + 0.125f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.AreEqual(0, _coletor.Contador.Total);
            Assert.AreEqual(0, _experiencia.Progresso.Pontos);
        }

        [Test]
        public void AplicarEfeitos_UmErroNaoImpedeOsOutros()
        {
            var comErro = ScriptableObject.CreateInstance<EfeitoComErro>();
            LogAssert.Expect(LogType.Exception, new Regex("efeito de teste"));
            _coletor.AplicarEfeitos(new[] { null, comErro, MontagemDeTeste.Efeito("EfeitoTamanhoPao") });
            Assert.AreEqual(1f / 3f + 0.125f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Object.DestroyImmediate(comErro);
        }

        // ---------- Ofertas disponíveis

        [Test]
        public void Ofertas_FaroBloqueado_RosquinhaSemQueijo() =>
            CollectionAssert.AreEquivalent(SempreDisponiveis.Concat(new[] { "Pimenta", "Rosquinha" }), Disponiveis());

        [Test]
        public void Ofertas_FaroLiberado_QueijoSemRosquinha()
        {
            Escolher("Rosquinha");
            Assert.IsTrue(_ima.Ima.Liberada);
            CollectionAssert.AreEquivalent(SempreDisponiveis.Concat(new[] { "Pimenta", "Queijo" }), Disponiveis());
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Ofertas_RecargaNoMinimo_SemPimentaMasComPeixe(bool faro)
        {
            if (faro)
            {
                _ima.Liberar();
            }

            for (var i = 0; i < 9; i++)
            {
                CollectionAssert.Contains(Disponiveis(), "Pimenta");
                Escolher("Pimenta");
            }

            Assert.AreEqual(0.5f, _investida.Recarga.ValorFinal, Tolerancia);
            CollectionAssert.AreEquivalent(SempreDisponiveis.Concat(new[] { faro ? "Queijo" : "Rosquinha" }), Disponiveis());
            Assert.GreaterOrEqual(Disponiveis().Length, Definicao().OpcoesPorEscolha);
        }

        [Test]
        public void Ofertas_DefinicaoDoJogo_TresOpcoesMetaTresFatorTres()
        {
            var definicao = Definicao();
            Assert.AreEqual(12, definicao.Opcoes.Count);
            Assert.AreEqual(12, definicao.Opcoes.Distinct().Count());
            Assert.AreEqual(3, definicao.OpcoesPorEscolha);
            Assert.AreEqual(3, definicao.Parametros.PrimeiraMeta);
            Assert.AreEqual(3, definicao.Parametros.Fator);
        }

        [Test]
        public void Ofertas_OpcaoSemEfeito_AvisaENaoAparece()
        {
            var definicao = ScriptableObject.CreateInstance<DefinicaoEvolucao>();
            var vazia = ScriptableObject.CreateInstance<OpcaoDeEvolucao>();
            vazia.name = "Vazia";
            var pao = MontagemDeTeste.Opcao("Pao");
            var serializado = new SerializedObject(definicao);
            var lista = serializado.FindProperty("opcoes");
            var opcoes = new Object[] { vazia, null, pao, pao };
            lista.arraySize = opcoes.Length;
            for (var i = 0; i < opcoes.Length; i++)
            {
                lista.GetArrayElementAtIndex(i).objectReferenceValue = opcoes[i];
            }

            serializado.ApplyModifiedPropertiesWithoutUndo();
            LogAssert.Expect(LogType.Warning, new Regex("Vazia não tem efeitos"));
            CollectionAssert.AreEqual(new[] { pao }, definicao.Disponiveis(_coletor));
            Object.DestroyImmediate(definicao);
            Object.DestroyImmediate(vazia);
        }

        [TestCase("Carne", "6,66", "KG")]
        [TestCase("Coxa", "5,30", "PAR")]
        [TestCase("Pimenta", "0,50", "UN")]
        [TestCase("Chocolate", "10,10", "BARRA")]
        [TestCase("Rosquinha", "0,00", "UN")]
        [TestCase("Queijo", "1,50", "FATIA")]
        [TestCase("Pao", "1,80", "UN")]
        [TestCase("Cafe", "1,24", "DOSE")]
        [TestCase("Bacon", "3,20", "FATIA")]
        [TestCase("Peixe", "0,25", "KG")]
        [TestCase("Sorvete", "20,00", "BOLA")]
        [TestCase("Refrigerante", "0,99", "LATA")]
        public void Ofertas_CartazCompletoComOPrecoCerto(string nome, string preco, string unidade)
        {
            var opcao = MontagemDeTeste.Opcao(nome);
            Assert.AreEqual(preco, opcao.Preco);
            Assert.AreEqual(unidade, opcao.Unidade);
            Assert.IsNotEmpty(opcao.Nome);
            Assert.IsNotEmpty(opcao.Explicacao);
            Assert.IsNotNull(opcao.Imagem);
            Assert.IsTrue(opcao.TemEfeito);
            Assert.IsTrue(opcao.Efeitos.All(efeito => efeito != null));
        }

        // ---------- Efeitos

        [Test]
        public void Pimenta_TiraMeioSegundoDoBoteEDaBarreira_ComMinimo()
        {
            Escolher("Pimenta");
            Assert.AreEqual(4.5f, _investida.Recarga.ValorFinal, Tolerancia);
            Assert.AreEqual(19.5f, _barreira.Recarga.ValorFinal, Tolerancia);
            Escolher("Pimenta");
            Assert.AreEqual(4f, _investida.Recarga.ValorFinal, Tolerancia);
            for (var i = 0; i < 50; i++)
            {
                Escolher("Pimenta");
            }

            Assert.AreEqual(0.5f, _investida.Recarga.ValorFinal, Tolerancia);
            Assert.AreEqual(0.5f, _barreira.Recarga.ValorFinal, Tolerancia);
        }

        [Test]
        public void Recarga_SemBarreira_MudaSoOBote()
        {
            Object.DestroyImmediate(_barreira);
            Escolher("Peixe");
            Assert.AreEqual(4.75f, _investida.Recarga.ValorFinal, Tolerancia);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Peixe_VelocidadeERecarga_NaOfertaENoChao(bool noChao)
        {
            if (noChao)
            {
                _coletor.Registrar(Item("Peixe"));
            }
            else
            {
                Escolher("Peixe");
            }

            Assert.AreEqual(3.7f, _movimento.Velocidade.ValorFinal, Tolerancia);
            Assert.AreEqual(4.75f, _investida.Recarga.ValorFinal, Tolerancia);
            Assert.AreEqual(19.75f, _barreira.Recarga.ValorFinal, Tolerancia);
            _movimento.Velocidade.Atualizar(1000f);
            Assert.AreEqual(3.7f, _movimento.Velocidade.ValorFinal, Tolerancia, "permanente");
        }

        [Test]
        public void Peixe_PrefabUsaADefinicaoPropria_EAPadraoNaoTemEfeitos()
        {
            var prefab = MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Comida_Peixe.prefab");
            Assert.AreSame(Item("Peixe"), prefab.GetComponent<CristalColetavel>().Definicao);
            Assert.AreEqual(AtracaoDoIma.Reduzida, Item("Peixe").AtracaoDoIma);
            Assert.AreEqual(0, Item("CristalBase").Efeitos.Count);
        }

        [Test]
        public void Chocolate_DezPorCentoDaBase()
        {
            foreach (var esperada in new[] { 4.375f, 4.8125f, 5.25f })
            {
                Assert.AreEqual(esperada, _investida.CalcularParametros(0f).Distancia(3.5f), Tolerancia);
                Escolher("Chocolate");
            }
        }

        [Test]
        public void Queijo_SoAumentaOAlcanceReduzido()
        {
            Assert.AreEqual(1f, _ima.ParametrosReduzidos.Raio, Tolerancia);
            Escolher("Queijo");
            Assert.AreEqual(1.5f, _ima.ParametrosReduzidos.Raio, Tolerancia);
            var definicao = MontagemDeTeste.Asset<DefinicaoIma>("Assets/Dados/Habilidades/Ima.asset");
            Assert.AreEqual(3f, definicao.ParametrosCompletos.Raio, Tolerancia);
            Assert.AreEqual(1f, definicao.ParametrosReduzidos.Raio, Tolerancia, "o asset não muda");
        }

        [Test]
        public void Bacon_CresceEPerdeVelocidade_Multiplicando()
        {
            Escolher("Bacon");
            Assert.AreEqual(2f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.AreEqual(3.5f * 0.8f, _movimento.Velocidade.ValorFinal, Tolerancia);
            Escolher("Bacon");
            Assert.AreEqual(1f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.AreEqual(3.5f * 0.64f, _movimento.Velocidade.ValorFinal, Tolerancia);
        }

        [Test]
        public void CarneECoxa_EfeitosDosItensDoChao()
        {
            CollectionAssert.AreEqual(Item("Carne").Efeitos, MontagemDeTeste.Opcao("Carne").Efeitos);
            CollectionAssert.AreEqual(Item("Coxa").Efeitos, MontagemDeTeste.Opcao("Coxa").Efeitos);
        }

        [TestCase("Pao")]
        [TestCase("Cafe")]
        [TestCase("Peixe")]
        [TestCase("Refrigerante")]
        public void MesmosEfeitos_NaOfertaENoChao(string nome)
        {
            Assert.IsNotEmpty(Item(nome).Efeitos);
            CollectionAssert.AreEqual(Item(nome).Efeitos, MontagemDeTeste.Opcao(nome).Efeitos);
        }

        [Test]
        public void Cafe_OPrimeiroLiberaEDaUmRicochete_OsOutrosDobram()
        {
            _coletor.Registrar(Item("Cafe"));
            Assert.IsTrue(_investida.Investida.Liberada);
            Assert.AreEqual(1f, _investida.Ricochetes.ValorFinal);
            foreach (var esperado in new[] { 2f, 4f, 8f })
            {
                Escolher("Cafe");
                Assert.AreEqual(esperado, _investida.Ricochetes.ValorFinal);
            }
        }

        [Test]
        public void Cafe_MuitosCafes_OBoteAindaComeca()
        {
            for (var i = 0; i < 60; i++)
            {
                Escolher("Cafe");
            }

            Assert.IsTrue(_investida.TentarIniciar());
            Assert.Greater(_investida.Investida.RicochetesRestantes, 0);
        }

        [Test]
        public void Refrigerante_CadaLataAumentaACarga()
        {
            foreach (var bonus in new[] { 0.5f, 2f / 3f, 0.75f })
            {
                Escolher("Refrigerante");
                Assert.AreEqual(4.375f * (1f + bonus), _investida.CalcularParametros(1f).Distancia(3.5f), Tolerancia);
            }
        }

        [Test]
        public void Sorvete_BloqueiosProntosERaio()
        {
            var raios = new[] { 2f, 2f + 2f / 3f, 2f + 4f / 3f };
            for (var i = 0; i < raios.Length; i++)
            {
                Escolher("Sorvete");
                Assert.AreEqual(i + 1, _barreira.Barreira.Total);
                Assert.AreEqual(i + 1, _barreira.Barreira.Prontos);
                Assert.AreEqual(raios[i], _barreira.Raio.ValorFinal, Tolerancia);
            }
        }

        [Test]
        public void Sorvete_ReducaoAntesOuDepois_DaNoMesmo()
        {
            Escolher("Pimenta");
            Escolher("Sorvete");
            Escolher("Peixe");
            Assert.AreEqual(19.25f, _barreira.Recarga.ValorFinal, Tolerancia);
        }

        private sealed class EfeitoComErro : EfeitoDeCristal
        {
            public override void Aplicar(ColetorDoJogador coletor) =>
                throw new System.InvalidOperationException("efeito de teste");
        }
    }
}
