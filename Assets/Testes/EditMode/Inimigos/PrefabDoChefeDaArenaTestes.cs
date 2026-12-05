using System.Linq;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Cristais;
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
    /// valores da definição (inclusive os membros, a morte e as carnes), os itens dos membros e o uso no Mercadinho.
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
        public void Definicao_MembrosNaOrdem_BracoEsquerdoBracoDireitoECabeca_ComOssosDoModelo()
        {
            var membros = MontagemDeTeste.Asset<DefinicaoChefeDaArena>(CaminhoDaDefinicao).Membros;
            var ossos = Prefab.GetComponentsInChildren<Transform>(true).Select(osso => osso.name).ToList();

            CollectionAssert.AreEqual(new[] { "l.arm.1", "r.arm", "head" }, membros.Select(membro => membro.Osso).ToArray());
            CollectionAssert.AreEqual(new[] { "Membro_BracoEsquerdo", "Membro_BracoDireito", "Membro_Cabeca" },
                membros.Select(membro => membro.Pedaco.name).ToArray());
            foreach (var membro in membros)
            {
                CollectionAssert.Contains(ossos, membro.Osso);
            }
        }

        [Test]
        public void Pedacos_ItensDoMembroDoChefe_ComOPedacoRecortadoNoLugarDaGema()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoCristal>(CortadorDeMembros.CaminhoDaDefinicao);
            foreach (var (nome, _) in CortadorDeMembros.Membros)
            {
                var pedaco = MontagemDeTeste.Asset<GameObject>(CortadorDeMembros.CaminhoDoPedaco(nome));
                Assert.AreEqual(PrefabAssetType.Variant, PrefabUtility.GetPrefabAssetType(pedaco), nome);
                Assert.AreEqual(definicao, pedaco.GetComponent<CristalColetavel>().Definicao, nome);
                Assert.IsFalse(pedaco.GetComponentsInChildren<Transform>(true).Single(filho => filho.name == "Gema").gameObject.activeSelf, nome);
                var membro = pedaco.transform.Find("Visual/Membro");
                var malha = membro.GetComponent<MeshFilter>().sharedMesh;
                Assert.AreEqual(CortadorDeMembros.CaminhoDaMalha(nome), AssetDatabase.GetAssetPath(malha), nome);
                Assert.Greater(malha.triangles.Length, 0, nome);
                Assert.AreEqual(malha.subMeshCount, membro.GetComponent<MeshRenderer>().sharedMaterials.Length, nome);
                var lado = Vector3.Scale(malha.bounds.size, membro.localScale);
                Assert.AreEqual(CortadorDeMembros.MaiorLado, Mathf.Max(lado.x, lado.y, lado.z), 0.001f, nome);
            }
        }

        [Test]
        public void Definicao_ComeACarneCrua_AteSeisMetros_UmDeVida()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoChefeDaArena>(CaminhoDaDefinicao);

            Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoCristal>("Assets/Dados/Cristais/Carne.asset"), definicao.Carne);
            Assert.AreEqual(6f, definicao.AlcanceDaCarne);
            Assert.AreEqual(1f, definicao.VidaPorCarne);
        }

        [Test]
        public void Definicao_MorteCom4CarnesEOsTemposDaQueda()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoChefeDaArena>(CaminhoDaDefinicao);

            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Comida_Carne.prefab"), definicao.PrefabDaCarne);
            Assert.AreEqual(4, definicao.Carnes);
            Assert.AreEqual(1.2f, definicao.RaioDasCarnes, 0.0001f);
            Assert.AreEqual(0.6f, definicao.DistanciaDoPedaco, 0.0001f);
            Assert.AreEqual(0.5f, definicao.Morte.TempoTombando, 0.0001f);
            Assert.AreEqual(1f, definicao.Morte.TempoCaido, 0.0001f);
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
