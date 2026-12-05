using System.Linq;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes dos assets do chefe faxineiro, o chefe da onda 1 do Mercadinho: a variante do prefab (2× o tamanho, vida 3),
    /// a definição (4 carnes, sem drop aleatório, não pode ser comido) e a luta na partida do Mercadinho.
    /// </summary>
    public class PrefabDoChefeFaxineiroTestes
    {
        private const string CaminhoDoPrefab = "Assets/Prefabs/FaxineiroChefe.prefab";
        private const string CaminhoDaDefinicao = "Assets/Dados/Inimigos/FaxineiroChefe.asset";

        private static GameObject Prefab => MontagemDeTeste.Asset<GameObject>(CaminhoDoPrefab);

        [Test]
        public void Prefab_VarianteDoFaxineiro()
        {
            Assert.AreEqual(PrefabAssetType.Variant, PrefabUtility.GetPrefabAssetType(Prefab));
            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Faxineiro.prefab"),
                PrefabUtility.GetCorrespondingObjectFromSource(Prefab));
        }

        [Test]
        public void Prefab_DobroDoTamanho_VidaTres()
        {
            Assert.AreEqual(Vector3.one * 2f, Prefab.transform.localScale);
            var vida = Prefab.GetComponent<VidaDoInimigo>();
            Assert.AreEqual(3f, new SerializedObject(vida).FindProperty("vidaMaxima").floatValue);
            var capsula = Prefab.GetComponent<CapsuleCollider>();
            Assert.AreEqual(1.44f, capsula.height * Prefab.transform.localScale.y, 0.0001f, "cerca de 1,44 m");
        }

        [Test]
        public void Prefab_LigaADefinicaoDoChefe_EDerrubaItens()
        {
            var faxineiro = Prefab.GetComponent<Faxineiro>();

            Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoFaxineiro>(CaminhoDaDefinicao),
                new SerializedObject(faxineiro).FindProperty("definicao").objectReferenceValue);
            Assert.IsNotNull(Prefab.GetComponent<DropDoFaxineiro>());
        }

        [Test]
        public void Definicao_QuatroCarnes_SemDropAleatorio_NaoPodeSerComido()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoFaxineiro>(CaminhoDaDefinicao);

            Assert.AreEqual(4, definicao.Carnes);
            Assert.IsFalse(definicao.DropAleatorio);
            Assert.IsFalse(definicao.PodeSerComido);
            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Comida_Carne.prefab"), definicao.PrefabDaCarne);
        }

        [Test]
        public void Definicao_ORestoIgualAoFaxineiro()
        {
            var diferentes = new[] { "m_Name", "carnes", "dropAleatorio", "podeSerComido" };
            var chefe = new SerializedObject(MontagemDeTeste.Asset<DefinicaoFaxineiro>(CaminhoDaDefinicao));
            var comum = new SerializedObject(MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset"));
            var campo = chefe.GetIterator();
            var conferidos = 0;
            for (var entrar = true; campo.NextVisible(entrar); entrar = false)
            {
                if (diferentes.Contains(campo.name) || campo.name == "m_Script")
                {
                    continue;
                }

                Assert.IsTrue(SerializedProperty.DataEquals(campo, comum.FindProperty(campo.propertyPath)), campo.name);
                conferidos++;
            }

            Assert.Greater(conferidos, 15);
        }

        [Test]
        public void PartidaDoMercadinho_LutaNasOndasUmETres_ComApresentacaoDoChefeDaArena()
        {
            var parametros = MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaDoMercadinho.asset").Parametros;

            CollectionAssert.AreEqual(new[] { 1, 3 }, parametros.OndasComLuta);
            Assert.AreEqual(2.1f, parametros.TempoDeApresentacao, 1e-5f);
        }

        [TestCase("Partida")]
        [TestCase("PartidaTutorial")]
        public void OutrasPartidas_SemLuta(string nome)
        {
            var parametros = MontagemDeTeste.Asset<DefinicaoPartida>($"Assets/Dados/Partida/{nome}.asset").Parametros;

            Assert.IsEmpty(parametros.OndasComLuta);
        }
    }
}
