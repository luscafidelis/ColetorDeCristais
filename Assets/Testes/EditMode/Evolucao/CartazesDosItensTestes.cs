using System.Collections.Generic;
using System.IO;
using System.Linq;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Evolucao
{
    /// <summary>
    /// Testes dos cartazes dos itens com os assets do jogo: a ligação com cada item do chão, os valores dos textos, os
    /// caracteres da fonte e se tudo cabe no cartaz lateral, no da pausa, na célula da grade e no da parede.
    /// </summary>
    public class CartazesDosItensTestes
    {
        private const string CaminhoDaFonte = "Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf";

        // Cartazes só de aviso, que não são oferecidos, e o item de cada um.
        private static readonly Dictionary<string, string> SoDeAviso = new Dictionary<string, string>
        {
            { "Lata", "CartazLata" }, { "Garrafa", "CartazGarrafa" }, { "Biscoito", "CartazBiscoito" },
            { "Tomate", "CartazTomate" }, { "Picole", "CartazPicole" }, { "Experiencia", "CartazCristal" },
            { "CarneEstragada", "CartazCarneEstragada" },
        };

        private GameObject _pai;

        [SetUp]
        public void Preparar() => _pai = new GameObject("CartazesDeTeste");

        [TearDown]
        public void Limpar() => Object.DestroyImmediate(_pai);

        private static Font Fonte => MontagemDeTeste.Asset<Font>(CaminhoDaFonte);

        private static DefinicaoEvolucao Evolucao => MontagemDeTeste.Asset<DefinicaoEvolucao>("Assets/Dados/Evolucao/Evolucao.asset");

        private static DefinicaoCristal Item(string nome) =>
            MontagemDeTeste.Asset<DefinicaoCristal>($"Assets/Dados/Cristais/{nome}.asset");

        private static DefinicaoCristal[] ItensDoChao() =>
            AssetDatabase.FindAssets("t:DefinicaoCristal", new[] { "Assets/Dados/Cristais" })
                .Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<DefinicaoCristal>)
                .Where(item => item.name != "CristalBase").ToArray();

        private static OpcaoDeEvolucao[] TodosOsCartazes() =>
            ItensDoChao().Select(item => item.Cartaz).Concat(Evolucao.Opcoes).Distinct().ToArray();

        // --- Dados ---

        [Test]
        public void ItensDoChao_14ComCartazProprioDicaEImagem()
        {
            var itens = ItensDoChao();
            Assert.AreEqual(14, itens.Length);
            Assert.AreEqual(14, itens.Select(item => item.Cartaz).Distinct().Count(), "um cartaz para cada item");
            foreach (var item in itens)
            {
                Assert.IsNotNull(item.Cartaz, item.name);
                Assert.IsNotEmpty(item.Cartaz.Dica, item.name);
                Assert.IsNotNull(item.Cartaz.Imagem, item.name);
                foreach (var texto in new[] { item.Cartaz.Nome, item.Cartaz.Preco, item.Cartaz.Unidade, item.Cartaz.Explicacao, item.Cartaz.Observacao })
                {
                    Assert.IsNotEmpty(texto, item.name);
                }

                Assert.AreEqual(SoDeAviso.TryGetValue(item.name, out var aviso) ? aviso : $"Opcao{item.name}", item.Cartaz.name);
            }

            Assert.IsNull(Item("CristalBase").Cartaz);
        }

        [Test]
        public void SoDeAviso_ForaDasOfertasESemEfeitos()
        {
            foreach (var par in SoDeAviso)
            {
                var cartaz = Item(par.Key).Cartaz;
                CollectionAssert.DoesNotContain(Evolucao.Opcoes.ToList(), cartaz, par.Value);
                Assert.IsEmpty(cartaz.Efeitos, par.Value);
            }
        }

        [Test]
        public void SoDeAviso_OPrecoESoONumero()
        {
            foreach (var par in SoDeAviso)
            {
                StringAssert.IsMatch("^[0-9]+,[0-9]{2}$", Item(par.Key).Cartaz.Preco, par.Value);
            }
        }

        [Test]
        public void ItensQueSoDaoExperiencia_OTextoTemOsPontosDoItem()
        {
            foreach (var nome in new[] { "Lata", "Garrafa", "Biscoito", "Tomate", "Picole", "Experiencia" })
            {
                var item = Item(nome);
                Assert.IsEmpty(item.Efeitos, $"{nome}: o texto não fala de outro efeito");
                Assert.AreEqual($"Experiência +{item.Experiencia}", item.Cartaz.Explicacao, nome);
            }
        }

        [Test]
        public void Cristal_OFaroPuxaDeMaisLongeQueOsOutrosItens()
        {
            var cristal = Item("Experiencia");
            Assert.AreEqual("O Faro puxa de mais longe", cristal.Cartaz.Observacao);
            var ima = MontagemDeTeste.Asset<DefinicaoIma>("Assets/Dados/Habilidades/Ima.asset");
            Assert.IsTrue(ima.TentarObterParametros(cristal.AtracaoDoIma, out var doCristal));
            foreach (var item in ItensDoChao().Where(item => item != cristal))
            {
                var raio = ima.TentarObterParametros(item.AtracaoDoIma, out var parametros) ? parametros.Raio : 0f;
                Assert.Less(raio, doCristal.Raio, item.name);
            }
        }

        [Test]
        public void CarneEstragada_OTextoTemOTamanhoDoEfeitoENenhumPonto()
        {
            var item = Item("CarneEstragada");
            Assert.AreEqual(0, item.Experiencia);
            var efeito = (EfeitoDeTamanho)item.Efeitos.Single();
            Assert.AreEqual(1f / 12f, efeito.Valor, 0.0001f);
            Assert.AreEqual("Tamanho +1/12", item.Cartaz.Explicacao);
            StringAssert.Contains("Não dá experiência", item.Cartaz.Observacao);
        }

        [Test]
        public void Grade_TodosOsItensDeUmaPartidaCabem()
        {
            Assert.AreEqual(19, TodosOsCartazes().Length, "14 do chão e 5 só das ofertas");
            Assert.LessOrEqual(TodosOsCartazes().Length, MedidasDaPausa.Capacidade);
        }

        [Test]
        public void Imagens_ComMipmaps()
        {
            var imagens = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Icones" }).Select(AssetDatabase.GUIDToAssetPath).ToArray();
            Assert.AreEqual(19, imagens.Length);
            foreach (var caminho in imagens)
            {
                Assert.IsTrue(((TextureImporter)AssetImporter.GetAtPath(caminho)).mipmapEnabled, caminho);
            }
        }

        // --- Textos ---

        [Test]
        public void Fonte_TemTodosOsCaracteres()
        {
            var caracteres = CaracteresDaFonte.Ler(File.ReadAllBytes(CaminhoDaFonte));
            var textos = new List<string>
            {
                CartazDeOferta.TextoDaFaixa, CartazDeOferta.TextoDaMoeda, CartazDeOferta.TextoDoLembrete,
                PainelDeItens.TextoDoTitulo, PainelDeItens.TextoDoLembrete, PainelDeItens.TextoSemItens,
                CelulaDeItem.TextoDaQuantidade(1234567890),
            };
            foreach (var cartaz in TodosOsCartazes())
            {
                textos.AddRange(new[] { cartaz.Nome, cartaz.Preco, cartaz.Unidade, cartaz.Explicacao, cartaz.Observacao, cartaz.Dica });
            }

            foreach (var texto in textos)
            {
                var faltam = texto.Where(letra => letra != '\n' && !caracteres.Contains(letra)).ToArray();
                Assert.IsEmpty(faltam, $"\"{texto}\" usa caracteres que a fonte não tem: {string.Join(" ", faltam)}");
            }
        }

        [Test]
        public void Textos_CabemNoCartazLateralENoDaPausa()
        {
            var lateral = CartazDeOferta.CriarParaLeitura(_pai.transform, Fonte, ModoDoCartaz.Aviso);
            var detalhes = CartazDeOferta.CriarParaLeitura(_pai.transform, Fonte, ModoDoCartaz.Detalhes);
            var naoCabem = new List<string>();
            void Conferir(CartazDeOferta cartaz, OpcaoDeEvolucao item)
            {
                cartaz.Preencher(item);
                naoCabem.AddRange(cartaz.GetComponentsInChildren<UnityEngine.UI.Text>()
                    .Where(texto => !AjusteDoTexto.Cabe(texto)).Select(texto => $"{item.name}/{cartaz.name}/{texto.name}: \"{texto.text}\""));
            }

            foreach (var item in ItensDoChao())
            {
                Conferir(lateral, item.Cartaz);
            }

            foreach (var cartaz in TodosOsCartazes())
            {
                Conferir(detalhes, cartaz);
            }

            Assert.IsEmpty(naoCabem, string.Join("\n", naoCabem));
        }

        [Test]
        public void Textos_CabemNaTelaDePausa_ComAte999DeCadaItem()
        {
            var painel = PainelDeItens.Criar(_pai.transform, Fonte);
            var historico = new HistoricoDeItens();
            foreach (var cartaz in TodosOsCartazes())
            {
                historico.RegistrarColeta(cartaz);
            }

            painel.Mostrar(historico, null);
            foreach (var celula in painel.GetComponentsInChildren<CelulaDeItem>())
            {
                celula.Preencher(historico.Itens[0], 999);
            }

            foreach (var texto in painel.GetComponentsInChildren<UnityEngine.UI.Text>(true).Where(texto => texto.name != "Titulo"))
            {
                Assert.IsTrue(AjusteDoTexto.Cabe(texto), $"{texto.name}: \"{texto.text}\"");
            }
        }
    }
}
