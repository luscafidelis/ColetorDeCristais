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
    /// escala do faxineiro, e a limpeza das poças que tocam o corpo dele enquanto ele está vivo.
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

        // Uma poça pronta de outro faxineiro, sob este.
        private Poca PocaPronta(Vector3 deslocamento)
        {
            var poca = _sangue.CriarPoca(_objeto.transform.position + deslocamento, 1f, 9);
            _sangue.Campo.Atualizar(1f);
            return poca;
        }

        [Test]
        public void Vivo_LimpaAPocaSobOCentro()
        {
            var poca = PocaPronta(new Vector3(0.2f, 0f, 0f));

            Assert.IsTrue(_sangueDoFaxineiro.Limpar(1f));

            Assert.AreEqual(Mathf.PI * 0.36f - 0.5f, Mathf.PI * poca.Raio * poca.Raio, Tolerancia);
        }

        [Test]
        public void Vivo_AoLongoDoTempo_APocaSome()
        {
            PocaPronta(Vector3.zero);

            for (var i = 0; i < 120; i++)
            {
                _sangueDoFaxineiro.Limpar(0.02f);
            }

            Assert.IsEmpty(_sangue.Campo.Pocas, "cerca de 2,3 s para a poça comum");
        }

        // Põe no faxineiro de teste o colisor do prefab (raio 0,22) e chama o Awake de novo para ele o achar.
        private void ComColisor()
        {
            _objeto.AddComponent<CapsuleCollider>().radius = 0.22f;
            MontagemDeTeste.Chamar(_sangueDoFaxineiro, "Awake");
        }

        [Test]
        public void Alcance_EORaioDoColisorComAEscala()
        {
            Assert.AreEqual(0f, _sangueDoFaxineiro.Alcance, "sem colisor, só o centro");

            ComColisor();
            Assert.AreEqual(0.22f, _sangueDoFaxineiro.Alcance, Tolerancia);

            _objeto.transform.localScale = Vector3.one * 2f;
            Assert.AreEqual(0.44f, _sangueDoFaxineiro.Alcance, Tolerancia, "o chefe, com escala 2");
        }

        [Test]
        public void ComColisor_LimpaAPocaQueTocaOCorpo()
        {
            ComColisor();
            var poca = PocaPronta(new Vector3(0.7f, 0f, 0f));

            Assert.IsTrue(_sangueDoFaxineiro.Limpar(1f), "a borda da poça está sob o corpo, não sob o centro");

            Assert.AreEqual(Mathf.PI * 0.36f - 0.5f, Mathf.PI * poca.Raio * poca.Raio, Tolerancia);
        }

        [Test]
        public void ComColisor_ParadoForaDoCentro_APocaSome()
        {
            ComColisor();
            PocaPronta(new Vector3(0.18f, 0f, 0f));

            for (var i = 0; i < 150; i++)
            {
                _sangueDoFaxineiro.Limpar(0.02f);
            }

            Assert.IsEmpty(_sangue.Campo.Pocas, "não sobra resto ao lado do faxineiro");
        }

        [Test]
        public void Vivo_LongeDaPoca_NaoLimpa()
        {
            var poca = PocaPronta(new Vector3(2f, 0f, 0f));

            Assert.IsFalse(_sangueDoFaxineiro.Limpar(1f));

            Assert.AreEqual(0.6f, poca.Raio, Tolerancia);
        }

        [Test]
        public void Morto_NaoLimpa()
        {
            _vida.ReceberDano(1f);
            _sangue.Campo.Atualizar(1f);
            var propria = _sangue.Campo.Pocas[0];

            Assert.IsFalse(_sangueDoFaxineiro.Limpar(1f));

            Assert.AreEqual(0.6f, propria.Raio, Tolerancia, "o corpo não limpa a própria poça");
        }

        [Test]
        public void SemNivel_NaoLimpa()
        {
            var solto = new GameObject("FaxineiroSolto");
            try
            {
                solto.transform.position = _objeto.transform.position;
                var vida = solto.AddComponent<VidaDoInimigo>();
                var sangue = solto.AddComponent<SangueDoFaxineiro>();
                MontagemDeTeste.Chamar(vida, "Awake");
                MontagemDeTeste.Chamar(sangue, "Awake");
                var poca = PocaPronta(Vector3.zero);

                Assert.IsFalse(sangue.Limpar(1f));
                Assert.AreEqual(0.6f, poca.Raio, Tolerancia);
            }
            finally
            {
                Object.DestroyImmediate(solto);
            }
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
