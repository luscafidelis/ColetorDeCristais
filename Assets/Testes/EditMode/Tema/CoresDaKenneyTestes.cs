using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Tema
{
    /// <summary>
    /// Testes das cores do mundo: os modelos da Kenney usam o material <c>colormap</c> do próprio FBX, com a textura
    /// original do kit, sem material remapeado no importador.
    /// </summary>
    public class CoresDaKenneyTestes
    {
        private const string PastaDaKenney = "Assets/Terceiros/Kenney/";

        [TestCase("MiniShop")]
        [TestCase("FoodKit")]
        public void Modelos_NaoTemMaterialRemapeado(string kit)
        {
            var remapeados = CaminhosDosModelos(kit)
                .Where(caminho => ((ModelImporter)AssetImporter.GetAtPath(caminho)).GetExternalObjectMap().Count > 0)
                .ToArray();

            CollectionAssert.IsEmpty(remapeados);
        }

        [TestCase("MiniShop")]
        [TestCase("FoodKit")]
        public void Modelos_UsamATexturaOriginalDoKit(string kit)
        {
            var original = AssetDatabase.LoadAssetAtPath<Texture2D>($"{PastaDaKenney}{kit}/Textures/colormap.png");
            Assert.IsNotNull(original, "a textura original do kit existe");

            foreach (var caminho in CaminhosDosModelos(kit))
            {
                var materiais = AssetDatabase.LoadAssetAtPath<GameObject>(caminho)
                    .GetComponentsInChildren<Renderer>(true)
                    .SelectMany(desenho => desenho.sharedMaterials)
                    .ToArray();

                CollectionAssert.IsNotEmpty(materiais, caminho);
                CollectionAssert.AllItemsAreNotNull(materiais, caminho);
                foreach (var material in materiais)
                {
                    Assert.AreEqual(caminho, AssetDatabase.GetAssetPath(material), "o material vem do próprio FBX");
                    if (material.name == "colormap")
                    {
                        Assert.AreSame(original, material.mainTexture, caminho);
                    }
                }
            }
        }

        /// <summary>Caminhos dos modelos do kit. Falha se não achar nenhum, para o teste não passar sem conferir nada.</summary>
        private static string[] CaminhosDosModelos(string kit)
        {
            var caminhos = AssetDatabase.FindAssets("t:Model", new[] { PastaDaKenney + kit })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToArray();
            CollectionAssert.IsNotEmpty(caminhos, $"nenhum modelo em {PastaDaKenney}{kit}");
            return caminhos;
        }
    }
}
