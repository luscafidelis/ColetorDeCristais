using System.Linq;
using System.Reflection;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Cristais
{
    /// <summary>
    /// Testes das quedas em andamento (<see cref="QuedaDoItem.Caindo"/>) e de como elas entram na conta dos itens que
    /// faltam: pelo lugar onde o item vai parar.
    /// </summary>
    public class QuedaDoItemTestes
    {
        private static readonly Retangulo AreaBonus = new Retangulo(new Vector2(0f, 8.5f), new Vector2(20f, 3f));
        private static readonly Vector3 NoSalao = new Vector3(1f, 0.8f, 0f);
        private static readonly Vector3 NoBonus = new Vector3(1f, 0.8f, 8f);

        private GameObject _item;

        [SetUp]
        public void Preparar()
        {
            ChamarEstatico("ZerarContagem");
            _item = new GameObject("ItemDeTeste");
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_item);
            ChamarEstatico("ZerarContagem");
        }

        private static void ChamarEstatico(string metodo) =>
            typeof(QuedaDoItem).GetMethod(metodo, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);

        // Fora do Play Mode, a Unity não chama o OnDestroy deste componente.
        private static void ChamarOnDestroy(QuedaDoItem queda) =>
            typeof(QuedaDoItem).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(queda, null);

        private static int ItensQueFaltam() => RegraDoFimAntecipado.ItensQueFaltam(
            QuedaDoItem.Caindo.Select(queda => new Vector2(queda.Destino.x, queda.Destino.z)), 0, new[] { AreaBonus });

        [Test]
        public void Queda_EntraNaListaComODestino_ESaiAoAcabar()
        {
            var queda = QuedaDoItem.Derrubar(_item, Vector3.up, NoSalao, 0.4f, 0.3f);

            Assert.AreEqual(1, QuedaDoItem.EmQueda);
            Assert.AreSame(queda, QuedaDoItem.Caindo[0]);
            Assert.AreEqual(NoSalao, queda.Destino);

            ChamarOnDestroy(queda); // é o mesmo caminho quando o item chega e quando é destruído no meio da queda
            Assert.AreEqual(0, QuedaDoItem.EmQueda);

            ChamarOnDestroy(queda);
            Assert.AreEqual(0, QuedaDoItem.EmQueda, "sair de novo não muda nada");
        }

        [Test]
        public void SemDuracao_VaiDiretoParaOFim_ENaoEntraNaLista()
        {
            Assert.IsNull(QuedaDoItem.Derrubar(_item, Vector3.up, NoSalao, 0f, 0.3f));

            Assert.AreEqual(NoSalao, _item.transform.position);
            Assert.AreEqual(0, QuedaDoItem.EmQueda);
        }

        [Test]
        public void ItemCaindoNoSalao_Conta()
        {
            // Sai da área bônus, mas vai parar no salão.
            QuedaDoItem.Derrubar(_item, NoBonus, NoSalao, 0.4f, 0.3f);

            Assert.AreEqual(1, ItensQueFaltam());
        }

        [Test]
        public void ItemCaindoNaAreaBonus_NaoConta()
        {
            QuedaDoItem.Derrubar(_item, NoSalao, NoBonus, 0.4f, 0.3f);

            Assert.AreEqual(1, QuedaDoItem.EmQueda);
            Assert.AreEqual(0, ItensQueFaltam());
        }

        [Test]
        public void ZerarContagem_EsvaziaALista()
        {
            QuedaDoItem.Derrubar(_item, Vector3.up, NoSalao, 0.4f, 0.3f);

            ChamarEstatico("ZerarContagem");

            Assert.AreEqual(0, QuedaDoItem.EmQueda);
        }
    }
}
