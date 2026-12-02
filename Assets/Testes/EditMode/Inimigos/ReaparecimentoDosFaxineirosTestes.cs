using System.Collections.Generic;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do <see cref="ReaparecimentoDosFaxineiros"/> num nível de teste: a área é um retângulo de 20 × 10 m em volta
    /// da origem do nível, e a câmera, olhando de cima para a metade oeste, vê de x ≈ -10,8 a 0,8 (em relação à origem).
    /// Também a entrada do chefe faxineiro na luta com o chefe.
    /// </summary>
    public class ReaparecimentoDosFaxineirosTestes
    {
        private const float RaioDoFaxineiro = 0.22f;

        private GameObject _jogador;
        private GameObject _raiz;
        private Transform _grupo;
        private Camera _camera;
        private DefinicaoNivel _definicaoDoNivel;
        private DefinicaoReaparecimento _definicao;
        private ReaparecimentoDosFaxineiros _reaparecimento;

        private static Vector3 Origem => MontagemDeTeste.Origem;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _jogador.transform.position = Origem + new Vector3(0f, _jogador.transform.position.y, -40f);

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            MontagemDeTeste.Definir(_definicaoDoNivel, "areaDosItensNovos",
                new Retangulo(new Vector2(Origem.x, Origem.z), new Vector2(20f, 10f)));
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = Origem;
            var nivel = _raiz.AddComponent<ControladorDoNivel>();
            MontagemDeTeste.Ligar(nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(nivel, "Awake");

            _grupo = new GameObject("Faxineiros").transform;
            _grupo.SetParent(_raiz.transform, false);
            _camera = new GameObject("CameraDeTeste").AddComponent<Camera>();
            _camera.transform.SetParent(_raiz.transform, false);
            _camera.transform.localPosition = new Vector3(-5f, 10f, 0f);
            _camera.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _camera.fieldOfView = 60f;
            _camera.aspect = 1f;

            _definicao = Object.Instantiate(
                MontagemDeTeste.Asset<DefinicaoReaparecimento>("Assets/Dados/Inimigos/ReaparecimentoDosFaxineiros.asset"));
            _reaparecimento = _raiz.AddComponent<ReaparecimentoDosFaxineiros>();
            MontagemDeTeste.Ligar(_reaparecimento, "definicao", _definicao);
            MontagemDeTeste.Ligar(_reaparecimento, "cameraDoJogo", _camera);
            MontagemDeTeste.Ligar(_reaparecimento, "grupo", _grupo);
            MontagemDeTeste.Chamar(_reaparecimento, "Start");
        }

        [TearDown]
        public void Limpar()
        {
            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicaoDoNivel);
            Object.DestroyImmediate(_definicao);
        }

        private BoxCollider Parede(Vector2 centroLocal, Vector2 tamanho)
        {
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_raiz.transform, false);
            parede.transform.localPosition = new Vector3(centroLocal.x, 1f, centroLocal.y);
            parede.size = new Vector3(tamanho.x, 2f, tamanho.y);
            Physics.SyncTransforms();
            return parede;
        }

        private static Vector2 Local(Faxineiro faxineiro)
        {
            var p = faxineiro.transform.position - Origem;
            return new Vector2(p.x, p.z);
        }

        // Prepara a vida e a morte do faxineiro criado, como no Awake do jogo, sem o Animator (que em EditMode não toca).
        private static VidaDoInimigo Acordar(Faxineiro faxineiro)
        {
            MontagemDeTeste.Ligar(faxineiro, "animador", null);
            var vida = faxineiro.GetComponent<VidaDoInimigo>();
            MontagemDeTeste.Chamar(vida, "Awake");
            MontagemDeTeste.Chamar(faxineiro, "Awake");
            return vida;
        }

        // Uma partida do Mercadinho (luta na onda 1) ligada ao nível de teste, com os itens novos dentro dele.
        private ControladorDaPartida CriarPartida()
        {
            var objeto = new GameObject("PartidaDeTeste");
            objeto.transform.SetParent(_raiz.transform, false);
            var itens = new GameObject("Itens").transform;
            itens.SetParent(objeto.transform, false);
            var partida = objeto.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(partida, "definicao",
                MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaDoMercadinho.asset"));
            MontagemDeTeste.Ligar(partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(partida, "grupoDeItens", itens);
            MontagemDeTeste.Chamar(partida, "Awake");
            MontagemDeTeste.Ligar(_raiz.GetComponent<ControladorDoNivel>(), "partida", partida);
            return partida;
        }

        // Cria os faxineiros das chamadas dadas: a primeira no começo da onda 2, as outras a cada 20 s.
        private List<Faxineiro> Criar(int chamadas)
        {
            var criados = new List<Faxineiro>();
            for (var i = 0; i < chamadas; i++)
            {
                var faxineiro = _reaparecimento.Atualizar(i == 0 ? 0f : 20f, 2);
                if (faxineiro != null)
                {
                    criados.Add(faxineiro);
                }
            }

            return criados;
        }

        [Test]
        public void NaOndaUm_NinguemReaparece()
        {
            Assert.IsNull(_reaparecimento.Atualizar(0f, 1));
            Assert.IsNull(_reaparecimento.Atualizar(30f, 1));
            Assert.AreEqual(0, _grupo.childCount);
        }

        [Test]
        public void NoComecoDaOndaDois_UmNoGrupoDoNivel()
        {
            var faxineiro = _reaparecimento.Atualizar(0f, 2);

            Assert.IsNotNull(faxineiro);
            Assert.AreEqual(_grupo, faxineiro.transform.parent);
            Assert.AreEqual(_raiz.GetComponent<ControladorDoNivel>(), faxineiro.GetComponentInParent<ControladorDoNivel>());
            Assert.AreEqual("Faxineiro_1", faxineiro.name);
            Assert.AreEqual(Origem.y, faxineiro.transform.position.y, 0.0001f, "no chão do nível");
            Assert.AreEqual(Quaternion.identity, faxineiro.transform.rotation);
            Assert.AreEqual(1, _reaparecimento.Vivos);
        }

        [Test]
        public void SempreForaDaTela_DentroDaArea()
        {
            for (var i = 0; i < 30; i++)
            {
                var faxineiro = _reaparecimento.Atualizar(i == 0 ? 0f : 20f, 2);
                Assert.IsNotNull(faxineiro, $"chamada {i}");
                var lugar = Local(faxineiro);
                Assert.That(lugar.x, Is.InRange(-10f, 10f));
                Assert.That(lugar.y, Is.InRange(-5f, 5f));
                Assert.Greater(lugar.x, 0.8f + RaioDoFaxineiro + _definicao.MargemDaTela - 0.05f, "a câmera vê até x ≈ 0,8");
                var vista = _camera.WorldToViewportPoint(faxineiro.transform.position + Vector3.up * 0.4f);
                Assert.IsTrue(vista.x < 0f || vista.x > 1f || vista.y < 0f || vista.y > 1f, "fora da vista");
                Object.DestroyImmediate(faxineiro.gameObject);
            }
        }

        [Test]
        public void ForaDaTela_ComAMargem()
        {
            Assert.IsFalse(_reaparecimento.ForaDaTela(new Vector2(Origem.x - 5f, Origem.z)), "no meio da vista");
            Assert.IsFalse(_reaparecimento.ForaDaTela(new Vector2(Origem.x + 1.5f, Origem.z)), "dentro da margem");
            Assert.IsTrue(_reaparecimento.ForaDaTela(new Vector2(Origem.x + 3f, Origem.z)));
        }

        [Test]
        public void NuncaDentroDeAlgoSolido()
        {
            var parede = Parede(new Vector2(5f, 0f), new Vector2(6f, 10f));

            for (var i = 0; i < 20; i++)
            {
                var faxineiro = _reaparecimento.Atualizar(i == 0 ? 0f : 20f, 2);
                Assert.IsNotNull(faxineiro, $"chamada {i}");
                var lugar = Local(faxineiro);
                Assert.IsTrue(lugar.x < 2f - RaioDoFaxineiro - _definicao.FolgaEmVolta + 0.001f
                              || lugar.x > 8f + RaioDoFaxineiro + _definicao.FolgaEmVolta - 0.001f,
                    $"fora da parede (x = {lugar.x:0.00})");
                Object.DestroyImmediate(faxineiro.gameObject);
            }

            Assert.IsFalse(_reaparecimento.Livre(new Vector2(Origem.x + 5f, Origem.z)));
            Assert.IsFalse(_reaparecimento.Livre(new Vector2(Origem.x + 8.25f, Origem.z)), "dentro da folga");
            Assert.IsTrue(_reaparecimento.Livre(new Vector2(Origem.x + 9f, Origem.z)));
            Object.DestroyImmediate(parede.gameObject);
        }

        [Test]
        public void Livre_OPisoNaoConta()
        {
            var piso = new GameObject("Piso").AddComponent<BoxCollider>();
            piso.transform.SetParent(_raiz.transform, false);
            piso.transform.localPosition = new Vector3(5f, -0.5f, 0f);
            piso.size = new Vector3(30f, 1f, 30f);
            Physics.SyncTransforms();

            Assert.IsTrue(_reaparecimento.Livre(new Vector2(Origem.x + 5f, Origem.z)));
        }

        [Test]
        public void ZonaSemItensNovos_NaoReaparece()
        {
            MontagemDeTeste.Definir(_definicaoDoNivel, "areasSemItensNovos", new List<Retangulo>
            {
                new Retangulo(new Vector2(Origem.x + 5f, Origem.z), new Vector2(6f, 10f)),
            });

            for (var i = 0; i < 20; i++)
            {
                var faxineiro = _reaparecimento.Atualizar(i == 0 ? 0f : 20f, 2);
                Assert.IsNotNull(faxineiro);
                var x = Local(faxineiro).x;
                Assert.IsTrue(x < 2f || x > 8f, $"fora da zona (x = {x:0.00})");
                Object.DestroyImmediate(faxineiro.gameObject);
            }
        }

        [Test]
        public void NoMaximoTresVivos_UmMortoAbreVaga()
        {
            var criados = Criar(4);
            Assert.AreEqual(3, criados.Count, "a quarta chamada se perde");
            Assert.AreEqual(3, _reaparecimento.Vivos);

            // Sem o Animator, que em EditMode não toca.
            MontagemDeTeste.Ligar(criados[0], "animador", null);
            var vida = criados[0].GetComponent<VidaDoInimigo>();
            MontagemDeTeste.Chamar(vida, "Awake");
            MontagemDeTeste.Chamar(criados[0], "Awake");
            vida.ReceberDano(vida.Maxima);
            Assert.IsTrue(criados[0].Morto);
            Assert.AreEqual(2, _reaparecimento.Vivos);

            Assert.IsNotNull(_reaparecimento.Atualizar(20f, 2));
            Assert.AreEqual(3, _reaparecimento.Vivos);
        }

        [Test]
        public void DestruidoNaoConta()
        {
            var faxineiro = _reaparecimento.Atualizar(0f, 2);

            Object.DestroyImmediate(faxineiro.gameObject);

            Assert.AreEqual(0, _reaparecimento.Vivos);
        }

        [Test]
        public void SemLugarFora_TentaDeNovoNoProximoQuadro()
        {
            // A câmera vê a área inteira.
            _camera.transform.localPosition = new Vector3(0f, 40f, 0f);

            Assert.IsNull(_reaparecimento.Atualizar(0f, 2));
            Assert.IsTrue(_reaparecimento.Regra.Pendente);

            _camera.transform.localPosition = new Vector3(-5f, 10f, 0f);
            Assert.IsNotNull(_reaparecimento.Atualizar(1f / 60f, 2));
            Assert.AreEqual(1, _reaparecimento.Regra.Criados);
        }

        [Test]
        public void NivelSemArea_AvisaUmaVez()
        {
            MontagemDeTeste.Definir(_definicaoDoNivel, "areaDosItensNovos", default(Retangulo));
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("área dos itens novos"));

            Assert.IsNull(_reaparecimento.Atualizar(0f, 2));
            Assert.IsNull(_reaparecimento.Atualizar(1f, 2));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void SemDefinicao_RegistraErroENaoFazNada()
        {
            var outro = new GameObject("OutroNivel");
            outro.transform.SetParent(_raiz.transform, false);
            var nivel = outro.AddComponent<ControladorDoNivel>();
            var reaparecimento = outro.AddComponent<ReaparecimentoDosFaxineiros>();
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("prefab do faxineiro"));

            MontagemDeTeste.Chamar(reaparecimento, "Start");

            Assert.IsNull(reaparecimento.Regra);
            Assert.IsFalse(reaparecimento.enabled);
            Assert.IsNull(reaparecimento.Atualizar(0f, 2));
            Assert.AreEqual(nivel, outro.GetComponent<ControladorDoNivel>());
        }

        // --- Chefe ---

        [Test]
        public void TrazerChefe_ForaDaTela_NoGrupo_ComODobroDoTamanho()
        {
            var chefe = _reaparecimento.TrazerChefe();

            Assert.IsNotNull(chefe);
            Assert.AreEqual(chefe, _reaparecimento.Chefe);
            Assert.AreEqual(_grupo, chefe.transform.parent);
            Assert.AreEqual("FaxineiroChefe", chefe.name);
            Assert.AreEqual(Vector3.one * 2f, chefe.transform.localScale);
            Assert.AreEqual(Origem.y, chefe.transform.position.y, 0.0001f, "no chão do nível");
            Assert.AreEqual(0, _reaparecimento.Vivos, "o chefe não conta para o reaparecimento");
            var lugar = Local(chefe);
            Assert.That(lugar.x, Is.InRange(-10f, 10f));
            Assert.That(lugar.y, Is.InRange(-5f, 5f));
            Assert.Greater(lugar.x, 0.8f + 2f * RaioDoFaxineiro + _definicao.MargemDaTela - 0.05f);
            var vista = _camera.WorldToViewportPoint(chefe.transform.position + Vector3.up * 0.8f);
            Assert.IsTrue(vista.x < 0f || vista.x > 1f || vista.y < 0f || vista.y > 1f, "fora da vista");
        }

        [Test]
        public void TrazerChefe_ComUmEmCena_NaoTrazOutro()
        {
            Assert.IsNotNull(_reaparecimento.TrazerChefe());

            Assert.IsNull(_reaparecimento.TrazerChefe());
            Assert.AreEqual(1, _grupo.childCount);
        }

        [Test]
        public void Chefe_ForaDaTelaELivre_ContamACapsulaMaior()
        {
            // A 2,65 m da origem, só a caixa do faxineiro comum já está fora da vista.
            var perto = new Vector2(Origem.x + 2.65f, Origem.z);
            Assert.IsTrue(_reaparecimento.ForaDaTela(perto));
            Assert.IsFalse(_reaparecimento.ChefeForaDaTela(perto));
            Assert.IsTrue(_reaparecimento.ChefeForaDaTela(new Vector2(Origem.x + 3.5f, Origem.z)));

            // Uma parede de x = 2 a 8: o raio do chefe mais a folga é 0,54 m, e o do comum, 0,32 m.
            var parede = Parede(new Vector2(5f, 0f), new Vector2(6f, 10f));
            Assert.IsTrue(_reaparecimento.Livre(new Vector2(Origem.x + 8.4f, Origem.z)));
            Assert.IsFalse(_reaparecimento.LivreParaOChefe(new Vector2(Origem.x + 8.4f, Origem.z)));
            Assert.IsTrue(_reaparecimento.LivreParaOChefe(new Vector2(Origem.x + 8.6f, Origem.z)));
            Object.DestroyImmediate(parede.gameObject);
        }

        [Test]
        public void Chefe_MorreNoTerceiroDano_ESaiDeCena()
        {
            var chefe = _reaparecimento.TrazerChefe();
            var vida = Acordar(chefe);

            vida.ReceberDano(1f);
            vida.ReceberDano(1f);
            Assert.IsFalse(chefe.Morto);
            Assert.AreEqual(chefe, _reaparecimento.Chefe);

            vida.ReceberDano(1f);
            Assert.IsTrue(chefe.Morto);
            Assert.IsNull(_reaparecimento.Chefe);
        }

        [Test]
        public void NaLuta_OChefeEntra_EAoMorrerComecaAOndaDois()
        {
            var partida = CriarPartida();
            MontagemDeTeste.Chamar(_reaparecimento, "Update");
            Assert.IsNull(_reaparecimento.Chefe, "durante a onda 1, ele não entra");

            Assert.IsTrue(partida.Ciclo.EncerrarOnda());
            Assert.IsTrue(partida.Ciclo.EmLuta);
            MontagemDeTeste.Chamar(_reaparecimento, "Update");
            var chefe = _reaparecimento.Chefe;
            Assert.IsNotNull(chefe);
            MontagemDeTeste.Chamar(_reaparecimento, "Update");
            Assert.AreEqual(chefe, _reaparecimento.Chefe, "só um chefe");
            Assert.AreEqual(1, _grupo.childCount, "nenhum faxineiro comum na luta");

            var vida = Acordar(chefe);
            vida.ReceberDano(vida.Maxima);

            Assert.AreEqual(2, partida.Ciclo.Onda);
            Assert.IsTrue(partida.Ciclo.EmOnda);
            Assert.IsNull(_reaparecimento.Chefe);
        }

        [Test]
        public void NaLuta_SemPrefabDoChefe_RegistraErroEAcabaALuta()
        {
            MontagemDeTeste.Definir(_definicao, "prefabDoChefe", null);
            MontagemDeTeste.Chamar(_reaparecimento, "Start");
            var partida = CriarPartida();
            partida.Ciclo.EncerrarOnda();
            LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("prefab do chefe"));

            MontagemDeTeste.Chamar(_reaparecimento, "Update");

            Assert.IsNull(_reaparecimento.TrazerChefe());
            Assert.AreEqual(2, partida.Ciclo.Onda);
            Assert.IsTrue(partida.Ciclo.EmOnda);
        }

        [Test]
        public void AssetDoMercadinho_ComOsValoresDoJogo()
        {
            var asset = MontagemDeTeste.Asset<DefinicaoReaparecimento>("Assets/Dados/Inimigos/ReaparecimentoDosFaxineiros.asset");

            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/Faxineiro.prefab"), asset.Prefab);
            Assert.AreEqual(MontagemDeTeste.Asset<GameObject>("Assets/Prefabs/FaxineiroChefe.prefab"), asset.PrefabDoChefe);
            Assert.AreEqual(2, asset.PrimeiraOnda);
            Assert.AreEqual(20f, asset.Intervalo);
            Assert.AreEqual(3, asset.MaximoDeVivos);
            Assert.AreEqual(1f, asset.MargemDaTela);
            Assert.AreEqual(0.1f, asset.FolgaEmVolta);
        }
    }
}
