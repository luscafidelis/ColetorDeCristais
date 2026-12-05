using ColetorDeCristais.Combate;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes dos assets do chefe da arena: a variante do prefab do desenho (cápsula, vida 3, definição e animador), os
    /// valores da definição e o uso no Mercadinho.
    /// </summary>
    public class PrefabDoChefeDaArenaTestes
    {
        private const string CaminhoDoPrefab = "Assets/Prefabs/ChefeTutorial.prefab";
        private const string CaminhoDaDefinicao = "Assets/Dados/Inimigos/ChefeDaArena.asset";

        private static GameObject Prefab => MontagemDeTeste.Asset<GameObject>(CaminhoDoPrefab);

        [Test]
        public void Prefab_VarianteDoDesenho()
        {
            Assert.AreEqual(PrefabAssetType.Variant, PrefabUtility.GetPrefabAssetType(Prefab));
            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/VisualChefeTutorial.prefab"),
                PrefabUtility.GetCorrespondingObjectFromSource(Prefab));
        }

        [Test]
        public void Prefab_CapsulaDe1Virgula8MDeLarguraE3MDeAltura_VidaTres()
        {
            var capsula = Prefab.GetComponent<CapsuleCollider>();
            Assert.AreEqual(0.9f, capsula.radius, 0.0001f);
            Assert.AreEqual(3f, capsula.height, 0.0001f);
            Assert.AreEqual(Vector3.one, Prefab.transform.localScale);
            Assert.IsTrue(Prefab.GetComponent<Rigidbody>().isKinematic);
            var vida = Prefab.GetComponent<VidaDoInimigo>();
            Assert.AreEqual(3f, new SerializedObject(vida).FindProperty("vidaMaxima").floatValue);
        }

        [Test]
        public void Prefab_LigaADefinicaoEOAnimadorDoModelo()
        {
            var chefe = new SerializedObject(Prefab.GetComponent<ChefeDaArena>());

            Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoChefeDaArena>(CaminhoDaDefinicao),
                chefe.FindProperty("definicao").objectReferenceValue);
            Assert.AreEqual(Prefab.GetComponentInChildren<Animator>(), chefe.FindProperty("animador").objectReferenceValue);
            Assert.IsNotNull(Prefab.GetComponentInChildren<Animator>());
        }

        [Test]
        public void Animador_TrocaParadoEAndandoPeloBoolAndando()
        {
            var controlador = MontagemDeTeste.Asset<UnityEditor.Animations.AnimatorController>(
                "Assets/Animacoes/ChefeTutorial.controller");
            var maquina = controlador.layers[0].stateMachine;

            Assert.AreEqual(1, controlador.parameters.Length);
            Assert.AreEqual("Andando", controlador.parameters[0].name);
            Assert.AreEqual(AnimatorControllerParameterType.Bool, controlador.parameters[0].type);
            Assert.AreEqual("Parado", maquina.defaultState.name);
            foreach (var estado in maquina.states)
            {
                var transicoes = estado.state.transitions;
                Assert.AreEqual(1, transicoes.Length, estado.state.name);
                Assert.AreEqual("Andando", transicoes[0].conditions[0].parameter);
                Assert.IsFalse(transicoes[0].hasExitTime, estado.state.name);
                var esperado = estado.state.name == "Parado"
                    ? UnityEditor.Animations.AnimatorConditionMode.If
                    : UnityEditor.Animations.AnimatorConditionMode.IfNot;
                Assert.AreEqual(esperado, transicoes[0].conditions[0].mode, estado.state.name);
            }
        }

        [Test]
        public void Definicao_ValoresIniciais()
        {
            var parametros = MontagemDeTeste.Asset<DefinicaoChefeDaArena>(CaminhoDaDefinicao).Parametros;

            Assert.AreEqual(2f, parametros.Velocidade);
            Assert.AreEqual(0.1f, parametros.Folga, 0.0001f);
            Assert.AreEqual(0.15f, parametros.AlcanceDoToque, 0.0001f);
            Assert.AreEqual(0.25f, parametros.DanoDoToque, 0.0001f);
            Assert.AreEqual(3f, parametros.DistanciaDoTranco);
        }

        [Test]
        public void Mercadinho_UsaOPrefabDoChefeDaArena()
        {
            var dependencias = AssetDatabase.GetDependencies(MontadorDoMercadinho.CaminhoDaCena, false);

            CollectionAssert.Contains(dependencias, CaminhoDoPrefab);
            CollectionAssert.DoesNotContain(dependencias, "Assets/Prefabs/VisualChefeTutorial.prefab");
        }
    }
}
