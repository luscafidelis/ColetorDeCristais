using ColetorDeCristais.Combate;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Sangue;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do <see cref="SangueDoFaxineiro"/> num nível de teste com sangue no chão: a poça da morte, nos pés e com a
    /// escala do faxineiro.
    /// </summary>
    public class SangueDoFaxineiroTestes
    {
        private const float Tolerancia = 0.0001f;

        private GameObject _raiz;
        private SangueNoChao _sangue;
        private GameObject _objeto;
        private VidaDoInimigo _vida;
        private SangueDoFaxineiro _sangueDoFaxineiro;

        [SetUp]
        public void Preparar()
        {
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            _raiz.AddComponent<ControladorDoNivel>();
            var chao = new GameObject("Sangue");
            chao.transform.SetParent(_raiz.transform, false);
            _sangue = chao.AddComponent<SangueNoChao>();
            MontagemDeTeste.Ligar(_sangue, "definicao", MontagemDeTeste.Asset<DefinicaoSangue>("Assets/Dados/Sangue/Sangue.asset"));
            MontagemDeTeste.Chamar(_sangue, "Awake");

            _objeto = new GameObject("FaxineiroDeTeste");
            _objeto.transform.SetParent(_raiz.transform, false);
            _objeto.transform.localPosition = new Vector3(1.5f, 0f, -2f);
            _vida = _objeto.AddComponent<VidaDoInimigo>();
            _sangueDoFaxineiro = _objeto.AddComponent<SangueDoFaxineiro>();
            MontagemDeTeste.Chamar(_vida, "Awake");
            MontagemDeTeste.Chamar(_sangueDoFaxineiro, "Awake");
        }

        [TearDown]
        public void Limpar()
        {
            var malha = _sangue != null ? _sangue.GetComponent<MeshFilter>().sharedMesh : null;
            Object.DestroyImmediate(_raiz);
            if (malha != null)
            {
                Object.DestroyImmediate(malha);
            }
        }

        [Test]
        public void Morte_DeixaUmaPocaNosPes()
        {
            Assert.IsEmpty(_sangue.Campo.Pocas);

            _vida.ReceberDano(1f);

            Assert.AreEqual(1, _sangue.Campo.Pocas.Count);
            var poca = _sangue.Campo.Pocas[0];
            var pes = _objeto.transform.position;
            Assert.AreEqual(new Vector2(pes.x, pes.z), poca.Centro);
            Assert.AreEqual(0.6f, poca.RaioAlvo, Tolerancia);
            Assert.AreEqual(0f, poca.Raio, "começa a espalhar");
        }

        [Test]
        public void SemMorrer_NaoDeixaPoca()
        {
            _vida.ReceberDano(0.5f);

            Assert.IsEmpty(_sangue.Campo.Pocas);
        }

        [Test]
        public void Maior_DeixaUmaPocaMaior()
        {
            _objeto.transform.localScale = Vector3.one * 2f;

            _vida.ReceberDano(1f);

            Assert.AreEqual(1.2f, _sangue.Campo.Pocas[0].RaioAlvo, Tolerancia, "a do chefe tem o dobro da largura");
        }

        [Test]
        public void CadaMorte_UmFormatoSorteado()
        {
            var primeira = _sangueDoFaxineiro.Sangrar();
            var segunda = _sangueDoFaxineiro.Sangrar();

            Assert.AreNotEqual(primeira.Fases, segunda.Fases);
        }

        [Test]
        public void SemSangueNoNivel_NaoFazNada()
        {
            Object.DestroyImmediate(_sangue.GetComponent<MeshFilter>().sharedMesh);
            Object.DestroyImmediate(_sangue.gameObject);

            Assert.IsNull(_sangueDoFaxineiro.Sangrar());
            Assert.DoesNotThrow(() => _vida.ReceberDano(1f));
        }

        [Test]
        public void SemNivel_NaoFazNada()
        {
            _objeto.transform.SetParent(null, true);
            try
            {
                Assert.IsNull(_sangueDoFaxineiro.Sangrar());
            }
            finally
            {
                _objeto.transform.SetParent(_raiz.transform, true);
            }
        }

        [Test]
        public void Prefabs_DoFaxineiroEDoChefe_DeixamSangue()
        {
            Assert.IsNotNull(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Faxineiro.prefab").GetComponent<SangueDoFaxineiro>());
            Assert.IsNotNull(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/FaxineiroChefe.prefab").GetComponent<SangueDoFaxineiro>());
        }
    }
}
