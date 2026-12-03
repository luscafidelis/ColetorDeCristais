using System.Linq;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes dos assets do faxineiro: o prefab (vida, colisão, modelo e ligações), a definição do jogo e o Animator.
    /// </summary>
    public class PrefabDoFaxineiroTestes
    {
        private const string CaminhoDoPrefab = "Assets/Prefabs/Faxineiro.prefab";
        private const string CaminhoDoModelo = "Assets/Terceiros/Kenney/MiniShop/character-employee.fbx";

        private static GameObject Prefab => MontagemDeTeste.Asset<GameObject>(CaminhoDoPrefab);

        private static T Campo<T>(Object componente, string nome) where T : Object =>
            new SerializedObject(componente).FindProperty(nome).objectReferenceValue as T;

        [Test]
        public void Prefab_VidaUm()
        {
            var vida = Prefab.GetComponent<VidaDoInimigo>();

            Assert.IsNotNull(vida);
            Assert.AreEqual(1f, new SerializedObject(vida).FindProperty("vidaMaxima").floatValue);
        }

        [Test]
        public void Prefab_CapsulaSolidaUmPoucoAcimaDoChao()
        {
            var capsula = Prefab.GetComponent<CapsuleCollider>();

            Assert.IsNotNull(capsula);
            Assert.IsFalse(capsula.isTrigger);
            Assert.AreEqual(0.22f, capsula.radius, 0.0001f);
            var base_ = capsula.center.y - capsula.height * 0.5f;
            Assert.That(base_, Is.InRange(0.01f, 0.1f), "a base fica acima do piso, para a medida não contar o chão");
            Assert.AreEqual(Vector3.one, Prefab.transform.localScale);
        }

        [Test]
        public void Prefab_RigidbodyCinematico()
        {
            var corpo = Prefab.GetComponent<Rigidbody>();

            Assert.IsNotNull(corpo);
            Assert.IsTrue(corpo.isKinematic);
        }

        [Test]
        public void Prefab_LigaADefinicaoDoJogoOAnimatorEAMorte()
        {
            var faxineiro = Prefab.GetComponent<Faxineiro>();

            Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset"),
                Campo<DefinicaoFaxineiro>(faxineiro, "definicao"));
            var animador = Campo<Animator>(faxineiro, "animador");
            Assert.IsNotNull(animador);
            Assert.AreEqual("Modelo", animador.name);
            Assert.IsFalse(animador.applyRootMotion);
            Assert.AreEqual("die", Campo<AnimationClip>(faxineiro, "animacaoDeMorrer").name);
        }

        [Test]
        public void Prefab_DerrubaItensEDeixaSangueNaMorte()
        {
            Assert.IsNotNull(Prefab.GetComponent<DropDoFaxineiro>());
            Assert.IsNotNull(Prefab.GetComponent<SangueDoFaxineiro>());
        }

        [Test]
        public void Definicao_DoJogo_ItensDaMorte()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset");

            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Comida_Carne.prefab"), definicao.PrefabDaCarne);
            Assert.AreEqual(1, definicao.Carnes);
            Assert.IsTrue(definicao.DropAleatorio);
            Assert.AreEqual(0.5f, definicao.ChanceDeProduto);
            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Cristal_Experiencia.prefab"), definicao.PrefabDoCristal);
            Assert.AreEqual(2, definicao.CristaisNoDrop);
            CollectionAssert.AreEquivalent(
                new[] { "Produto_Lata", "Produto_Refrigerante", "Produto_Garrafa", "Produto_Biscoito", "Produto_Pao", "Produto_Tomate", "Produto_Picole" },
                definicao.Produtos.Select(produto => produto != null ? produto.name : "nulo"));
            Assert.AreEqual(0.5f, definicao.RaioDosItens);
            Assert.AreEqual(0.8f, definicao.AlturaDosItens);
            Assert.AreEqual(0.4f, definicao.DuracaoDaQuedaDosItens);
            Assert.AreEqual(0.6f, definicao.AlturaDoArcoDosItens);
        }

        [Test]
        public void Prefab_ModeloEmployeeDoMiniShop()
        {
            var modelo = Prefab.transform.Find("Modelo");

            Assert.IsNotNull(modelo);
            Assert.AreEqual(CaminhoDoModelo,
                AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromSource(modelo.gameObject)));
            Assert.AreEqual(Vector3.one, modelo.localScale);
            Assert.AreEqual(Vector3.zero, modelo.localPosition);
        }

        [Test]
        public void Definicao_DoJogo()
        {
            var definicao = MontagemDeTeste.Asset<DefinicaoFaxineiro>("Assets/Dados/Inimigos/Faxineiro.asset");

            Assert.AreEqual(1.5f, definicao.Velocidade);
            Assert.AreEqual(0.1f, definicao.FolgaParaVirar);
            Assert.AreEqual(1f, definicao.TempoCaido);
            Assert.AreEqual(0.15f, definicao.AlcanceDoToque);
            Assert.AreEqual(1f / 12f, definicao.DanoDoToque);
            Assert.AreEqual(1.5f, definicao.DistanciaDoTranco);
            Assert.AreEqual(1.5f, definicao.TamanhoParaComer);
            Assert.IsTrue(definicao.PodeSerComido);
            Assert.AreEqual(3f, definicao.DistanciaParaPerseguir);
            Assert.AreEqual(5f, definicao.DistanciaParaDesistir);
        }

        [Test]
        public void Animator_ParadoAndandoEMorrendo()
        {
            var animador = Campo<Animator>(Prefab.GetComponent<Faxineiro>(), "animador");
            var controle = (AnimatorController)animador.runtimeAnimatorController;
            var maquina = controle.layers[0].stateMachine;
            var estados = maquina.states.ToDictionary(e => e.state.name, e => e.state);

            CollectionAssert.AreEquivalent(new[] { "Parado", "Andando", "Morrendo" }, estados.Keys);
            Assert.AreEqual("Parado", maquina.defaultState.name);
            Assert.AreEqual("idle", estados["Parado"].motion.name);
            Assert.AreEqual("walk", estados["Andando"].motion.name);
            Assert.AreEqual("die", estados["Morrendo"].motion.name);
            Assert.IsTrue(controle.parameters.Any(p => p.name == "Andando" && p.type == AnimatorControllerParameterType.Bool));
            Assert.IsTrue(controle.parameters.Any(p => p.name == "Morrer" && p.type == AnimatorControllerParameterType.Trigger));
            Assert.IsTrue(maquina.anyStateTransitions.Any(t => t.destinationState == estados["Morrendo"]));
        }

        [Test]
        public void Animacoes_AndarEParadoEmLoop_MorrerNao()
        {
            var clipes = AssetDatabase.LoadAllAssetsAtPath(CaminhoDoModelo).OfType<AnimationClip>().ToDictionary(c => c.name);

            Assert.IsTrue(clipes["walk"].isLooping);
            Assert.IsTrue(clipes["idle"].isLooping);
            Assert.IsFalse(clipes["die"].isLooping);
        }
    }
}
