using ColetorDeCristais.Atributos;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Testes.Apoio;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Inimigos
{
    /// <summary>
    /// Testes do <see cref="ChefeDaArena"/> com o Carniça de verdade, num nível de teste: a perseguição (em linha reta e
    /// pela malha), a batida forte (nunca é comido), a barreira de gelo, o Bote, os membros que caem e a morte, que leva à
    /// vitória na luta da última onda depois de ele tombar e sumir. O chefe fica no centro, olhando para o norte, com os
    /// ossos dos membros do asset (braço esquerdo a oeste, braço direito a leste e cabeça no alto), e o Carniça, a leste
    /// dele.
    /// </summary>
    public class ChefeDaArenaTestes
    {
        private const float RaioDoChefe = 0.9f;
        private const float Tolerancia = 0.0001f;

        private GameObject _jogador;
        private GameObject _raiz;
        private ControladorDoNivel _nivel;
        private ChefeDaArena _chefe;
        private CorpoDoJogador _corpo;
        private InvestidaDoJogador _investida;
        private DefinicaoCorpo _definicaoDoCorpo;
        private DefinicaoNivel _definicaoDoNivel;
        private DefinicaoChefeDaArena _definicao;
        private GameObject _objetoDaPartida;
        private DefinicaoPartida _definicaoDaPartida;
        private GameObject _obstaculos;
        private NavMeshData _malha;
        private NavMeshDataInstance _instanciaDaMalha;
        private Transform _itens;
        private readonly System.Collections.Generic.List<CristalColetavel> _carnesRegistradas =
            new System.Collections.Generic.List<CristalColetavel>();
        private Transform[] _ossos;
        private MeshRenderer _desenho;

        [SetUp]
        public void Preparar()
        {
            ZerarQuedas();
            _jogador = MontagemDeTeste.CriarJogador();
            _corpo = _jogador.GetComponent<CorpoDoJogador>();
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            _investida.Liberar();
            // Sem o sorteio da carne estragada, que criaria um item na cena aberta.
            _definicaoDoCorpo = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset"));
            MontagemDeTeste.Definir(_definicaoDoCorpo, "chanceDeCarneEstragada", 0f);
            MontagemDeTeste.Ligar(_corpo, "definicao", _definicaoDoCorpo);
            MontagemDeTeste.Chamar(_corpo, "LateUpdate");

            _definicaoDoNivel = ScriptableObject.CreateInstance<DefinicaoNivel>();
            _raiz = new GameObject("NivelDeTeste");
            _raiz.transform.position = MontagemDeTeste.Origem;
            _nivel = _raiz.AddComponent<ControladorDoNivel>();
            _itens = new GameObject("Itens").transform;
            _itens.SetParent(_raiz.transform, false);
            MontagemDeTeste.Ligar(_nivel, "grupoDeItens", _itens);
            MontagemDeTeste.Ligar(_nivel, "definicao", _definicaoDoNivel);
            MontagemDeTeste.Ligar(_nivel, "jogador", _jogador);
            MontagemDeTeste.Chamar(_nivel, "Awake");

            _definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoChefeDaArena>("Assets/Dados/Inimigos/ChefeDaArena.asset"));
            var objeto = new GameObject("ChefeDeTeste");
            objeto.transform.position = MontagemDeTeste.Origem;
            var capsula = objeto.AddComponent<CapsuleCollider>();
            capsula.radius = RaioDoChefe;
            capsula.height = 3f;
            capsula.center = new Vector3(0f, 1.55f, 0f);
            var modelo = new GameObject("Modelo");
            modelo.transform.SetParent(objeto.transform, false);
            _desenho = modelo.AddComponent<MeshRenderer>();
            var lugares = new[] { new Vector3(-1f, 2f, 0f), new Vector3(1f, 2f, 0f), new Vector3(0f, 2.8f, 0f) };
            _ossos = _definicao.Membros.Select((membro, i) =>
            {
                var osso = new GameObject(membro.Osso).transform;
                osso.SetParent(modelo.transform, false);
                osso.localPosition = lugares[i];
                return osso;
            }).ToArray();
            var vida = objeto.AddComponent<VidaDoInimigo>();
            MontagemDeTeste.Definir(vida, "vidaMaxima", 3f);
            _chefe = objeto.AddComponent<ChefeDaArena>();
            MontagemDeTeste.Ligar(_chefe, "definicao", _definicao);
            MontagemDeTeste.Ligar(_chefe, "nivel", _nivel);
            MontagemDeTeste.Chamar(vida, "Awake");
            MontagemDeTeste.Chamar(_chefe, "Awake");
            Physics.SyncTransforms();
        }

        [TearDown]
        public void Limpar()
        {
            if (_chefe != null)
            {
                Object.DestroyImmediate(_chefe.gameObject);
            }

            Object.DestroyImmediate(_raiz);
            Object.DestroyImmediate(_jogador);
            Object.DestroyImmediate(_definicaoDoCorpo);
            Object.DestroyImmediate(_definicaoDoNivel);
            Object.DestroyImmediate(_definicao);
            Object.DestroyImmediate(_objetoDaPartida);
            Object.DestroyImmediate(_definicaoDaPartida);
            if (_instanciaDaMalha.valid)
            {
                _instanciaDaMalha.Remove();
            }

            Object.DestroyImmediate(_malha);
            Object.DestroyImmediate(_obstaculos);
            ZerarQuedas();
            // Fora do Play Mode, a Unity não chama o OnDisable do item, que o tiraria da lista dos ativos.
            var ativos = (System.Collections.Generic.List<CristalColetavel>)typeof(CristalColetavel)
                .GetField("_ativos", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            ativos.RemoveAll(item => item == null || _carnesRegistradas.Contains(item));
            _carnesRegistradas.Clear();
        }

        // Põe no chão um item do prefab dado, ao norte do chefe, e o registra entre os ativos, como no jogo.
        private CristalColetavel PorItem(string prefab, float norte)
        {
            var item = (GameObject)PrefabUtility.InstantiatePrefab(MontagemDeTeste.Asset<GameObject>($"Assets/Prefabs/{prefab}.prefab"));
            item.transform.SetParent(_itens, false);
            item.transform.position = MontagemDeTeste.Origem + new Vector3(0f, 0.8f, norte);
            var coletavel = item.GetComponent<CristalColetavel>();
            MontagemDeTeste.Chamar(coletavel, "OnEnable");
            _carnesRegistradas.Add(coletavel);
            return coletavel;
        }

        // Fora do Play Mode, a Unity não chama o OnDestroy da queda, que a tiraria da lista.
        private static void ZerarQuedas() =>
            typeof(QuedaDoItem).GetMethod("ZerarContagem", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);

        private GameObject[] Itens(string prefixo) =>
            _itens.Cast<Transform>().Select(item => item.gameObject).Where(item => item.name.StartsWith(prefixo)).ToArray();

        private static Vector2 NoChao(Vector3 ponto) => new Vector2(ponto.x, ponto.z);

        // Um piso de 20 m e uma parede de 6 m de comprido a meio caminho, de norte a sul, com a malha do chefe deles.
        private BoxCollider PorParedeComMalha(float xDaParede)
        {
            _obstaculos = new GameObject("ObstaculosDeTeste");
            _obstaculos.transform.position = MontagemDeTeste.Origem;
            var piso = new GameObject("Piso").AddComponent<BoxCollider>();
            piso.transform.SetParent(_obstaculos.transform, false);
            piso.size = new Vector3(20f, 0.2f, 20f);
            piso.center = new Vector3(0f, -0.1f, 0f);
            var parede = new GameObject("Parede").AddComponent<BoxCollider>();
            parede.transform.SetParent(_obstaculos.transform, false);
            parede.transform.localPosition = new Vector3(xDaParede, 1f, 0f);
            parede.size = new Vector3(0.4f, 2f, 6f);
            Physics.SyncTransforms();

            var fontes = new System.Collections.Generic.List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources(_obstaculos.transform, ~0, NavMeshCollectGeometry.PhysicsColliders, 0,
                new System.Collections.Generic.List<NavMeshBuildMarkup>(), fontes);
            var ajustes = NavMesh.GetSettingsByID(ColetorDeCristais.Nivel.MalhaDeNavegacao.TipoDoAgente);
            ajustes.agentRadius = RaioDoChefe + ColetorDeCristais.Ferramentas.MontadorDoMercadinho.MargemDaNavegacao;
            ajustes.agentHeight = 3f;
            ajustes.overrideVoxelSize = true;
            ajustes.voxelSize = ColetorDeCristais.Ferramentas.MontadorDoMercadinho.CelulaDaNavegacao;
            _malha = NavMeshBuilder.BuildNavMeshData(ajustes, fontes,
                new Bounds(MontagemDeTeste.Origem + Vector3.up, new Vector3(22f, 4f, 22f)), Vector3.zero, Quaternion.identity);
            _instanciaDaMalha = NavMesh.AddNavMeshData(_malha);
            return parede;
        }

        private float RaioDoJogador => 0.5f * _jogador.transform.lossyScale.x;

        private float Espaco => _jogador.transform.position.x - _chefe.transform.position.x - RaioDoChefe - RaioDoJogador;

        // Põe o Carniça a leste, com o espaço dado entre as bordas.
        private void PorJogador(float folga)
        {
            var x = _chefe.transform.position.x + RaioDoChefe + RaioDoJogador + folga;
            _jogador.transform.position = new Vector3(x, _jogador.transform.position.y, _chefe.transform.position.z);
            Physics.SyncTransforms();
        }

        private void Tamanho(float tamanho)
        {
            _corpo.Tamanho.AdicionarModificador(new Modificador(tamanho - _corpo.Tamanho.ValorFinal, TipoModificador.Plano));
            MontagemDeTeste.Chamar(_corpo, "LateUpdate");
        }

        private void Sorvete() => MontagemDeTeste.Efeito("BarreiraSorvete").Aplicar(_jogador.GetComponent<ColetorDoJogador>());

        [Test]
        public void Longe_NaoToca()
        {
            PorJogador(0.5f);

            Assert.AreEqual(ReacaoAoToque.Nenhuma, _chefe.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Encostado_LevaABatidaForte_E3MDeTranco()
        {
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
            Assert.AreEqual(1f / 3f - 1f / 4f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsTrue(_corpo.EmTranco);
            Assert.IsTrue(_corpo.Invulneravel);
        }

        [Test]
        public void AteOAlcanceDoToque_Conta()
        {
            PorJogador(0.145f);
            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
        }

        [Test]
        public void Grande_NuncaComeOChefe()
        {
            Tamanho(5f);
            PorJogador(0.05f);

            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
            Assert.IsFalse(_chefe.Morto);
            Assert.AreEqual(5f - 1f / 4f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void ComBarreira_BloqueiaABatida()
        {
            Sorvete();
            PorJogador(0.1f);

            Assert.AreEqual(ReacaoAoToque.Bater, _chefe.Tocar());
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
            Assert.IsFalse(_corpo.EmTranco);
        }

        [Test]
        public void ComBarreira_FicaMaisLentoPerto()
        {
            PorJogador(1f);
            var semBarreira = (float)MontagemDeTeste.Chamar(_chefe, "FatorDaBarreira");
            Sorvete();
            var comBarreira = (float)MontagemDeTeste.Chamar(_chefe, "FatorDaBarreira");

            Assert.AreEqual(1f, semBarreira);
            Assert.Less(comBarreira, 1f);
        }

        [Test]
        public void Mover_AndaAteOCarnica_AVelocidadeDaDefinicao_EVirado()
        {
            PorJogador(5f);
            var antes = _chefe.transform.position;

            Assert.IsTrue(_chefe.Mover(0.5f));

            Assert.AreEqual(1f, _chefe.transform.position.x - antes.x, Tolerancia, "2 m/s por 0,5 s");
            Assert.AreEqual(antes.z, _chefe.transform.position.z, Tolerancia);
            Assert.AreEqual(1f, _chefe.transform.forward.x, Tolerancia);
        }

        [Test]
        public void Mover_ParaPertoDoCarnica_SemEntrarNele_EAlcancaOToque()
        {
            PorJogador(2f);
            for (var i = 0; i < 120; i++)
            {
                _chefe.Mover(1f / 60f);
                Physics.SyncTransforms();
            }

            // O Carniça pequeno fica abaixo da base arredondada da cápsula, então a sobreposição é conferida em 3D.
            var controle = _jogador.GetComponent<CharacterController>();
            var capsula = _chefe.GetComponent<CapsuleCollider>();
            var sobrepostos = Physics.ComputePenetration(capsula, capsula.transform.position, capsula.transform.rotation,
                controle, controle.transform.position, controle.transform.rotation, out _, out var profundidade);
            Assert.IsFalse(sobrepostos && profundidade > 0.001f, $"não entra no Carniça (entrou {profundidade:F3} m)");
            Assert.GreaterOrEqual(Espaco, _definicao.Parametros.Folga - 0.001f, "para na folga, medida no chão");
            Assert.LessOrEqual(Espaco, _definicao.Parametros.AlcanceDoToque, "fica ao alcance do toque");
            Assert.IsFalse(_chefe.Mover(1f / 60f), "parado na folga");
        }

        [Test]
        public void Mover_ComUmaParedeNoMeio_ContornaPelaMalhaEAlcancaOCarnica()
        {
            var parede = PorParedeComMalha(3f);
            PorJogador(6f - RaioDoChefe - RaioDoJogador);
            var capsula = _chefe.GetComponent<CapsuleCollider>();
            var maiorDesvio = 0f;
            var maisCantos = 0;
            for (var i = 0; i < 60 * 8 && Espaco > _definicao.Parametros.AlcanceDoToque; i++)
            {
                _chefe.Mover(1f / 60f);
                Physics.SyncTransforms();
                maiorDesvio = Mathf.Max(maiorDesvio, Mathf.Abs(_chefe.transform.position.z - MontagemDeTeste.Origem.z));
                maisCantos = Mathf.Max(maisCantos, _chefe.Cantos.Count);
                Assert.IsFalse(Physics.ComputePenetration(capsula, capsula.transform.position, capsula.transform.rotation,
                    parede, parede.transform.position, parede.transform.rotation, out _, out var dentro) && dentro > 0.001f,
                    $"passo {i}: não entra na parede");
            }

            Assert.Greater(maisCantos, 2, "o caminho teve cantos");
            Assert.Greater(maiorDesvio, 3f, "deu a volta pela ponta da parede");
            Assert.LessOrEqual(Espaco, _definicao.Parametros.AlcanceDoToque, "alcançou o Carniça");
        }

        [Test]
        public void Mover_ComOCarnicaGrandeEAlto_AindaAchaOCaminhoPelaMalha()
        {
            PorParedeComMalha(3f);
            PorJogador(6f - RaioDoChefe - RaioDoJogador);
            var posicao = _jogador.transform.position;
            _jogador.transform.position = new Vector3(posicao.x, MontagemDeTeste.Origem.y + 3.2f, posicao.z);

            _chefe.Mover(1f / 60f);

            Assert.Greater(_chefe.Cantos.Count, 2, "o centro alto do Carniça é procurado na altura do chão");
        }

        [Test]
        public void Mover_SemMalha_VaiEmLinhaReta()
        {
            PorJogador(5f);

            _chefe.Mover(0.5f);

            Assert.AreEqual(0, _chefe.Cantos.Count);
            Assert.AreEqual(MontagemDeTeste.Origem.z, _chefe.transform.position.z, Tolerancia);
        }

        [Test]
        public void Mover_SemOCarnicaLigado_FicaParado()
        {
            PorJogador(5f);
            _jogador.GetComponent<CharacterController>().gameObject.SetActive(false);

            Assert.IsFalse(_chefe.Mover(0.5f));
            Assert.AreEqual(Vector2.zero, _chefe.UltimoPasso);
        }

        [Test]
        public void AndandoAteOCarnicaNumBoteContraEle_PerdeVida_ENaoMachuca()
        {
            _jogador.transform.rotation = Quaternion.Euler(0f, 270f, 0f);
            PorJogador(0.14f);
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.IsTrue(_chefe.Mover(1f / 60f), "ainda há espaço para um passo");

            _chefe.Tocar();

            Assert.Less(_chefe.Vida.Atual, 3f);
            Assert.AreEqual(1f / 3f, _corpo.Tamanho.ValorFinal, Tolerancia);
        }

        [Test]
        public void Morto_NaoTocaNemAnda_EDesligaOColisor()
        {
            _chefe.Vida.ReceberDano(3f);
            PorJogador(0.05f);

            Assert.IsTrue(_chefe.Morto);
            Assert.IsFalse(_chefe.GetComponent<CapsuleCollider>().enabled);
            Assert.AreEqual(ReacaoAoToque.Nenhuma, _chefe.Tocar());
            PorJogador(5f);
            Assert.IsFalse(_chefe.Mover(0.5f));
        }

        [Test]
        public void SemPartida_LutaComONivelEmJogo()
        {
            Assert.IsTrue(_chefe.EmLuta);
        }

        [Test]
        public void ComPartida_SoLutaNaLutaDaArena()
        {
            var partida = CriarPartida();
            Assert.IsFalse(_chefe.EmLuta, "na onda 1");

            ChegarALutaDaArena(partida);

            Assert.IsTrue(_chefe.EmLuta);
        }

        private ControladorDaPartida CriarPartida()
        {
            _jogador.transform.position = MontagemDeTeste.Origem + new Vector3(30f, 0f, 0f);
            _definicaoDaPartida = Object.Instantiate(
                MontagemDeTeste.Asset<DefinicaoPartida>("Assets/Dados/Partida/PartidaDoMercadinho.asset"));
            _objetoDaPartida = new GameObject("PartidaDeTeste");
            var itens = new GameObject("Itens").transform;
            itens.SetParent(_objetoDaPartida.transform, false);
            var partida = _objetoDaPartida.AddComponent<ControladorDaPartida>();
            MontagemDeTeste.Ligar(partida, "definicao", _definicaoDaPartida);
            MontagemDeTeste.Ligar(partida, "jogador", _jogador);
            MontagemDeTeste.Ligar(partida, "grupoDeItens", itens);
            MontagemDeTeste.Chamar(partida, "Awake");
            MontagemDeTeste.Ligar(_nivel, "partida", partida);
            return partida;
        }

        // Vence a luta da onda 1, passa pelo chefe da onda 2 e pela apresentação do chefe da arena.
        private static void ChegarALutaDaArena(ControladorDaPartida partida)
        {
            partida.Ciclo.Atualizar(1000f);
            Assert.IsTrue(partida.VencerLuta());
            partida.Ciclo.Atualizar(1000f);
            MontagemDeTeste.Chamar(partida, "Update");
            partida.Continuar();
            partida.Ciclo.Atualizar(1000f, segurarOFim: true);
            MontagemDeTeste.Chamar(partida, "Update");
            Assert.IsTrue(partida.Ciclo.EmApresentacao);
            Assert.IsFalse(partida.Ciclo.EmLutaDaArena);
            partida.Ciclo.AvancarApresentacao(10f);
            Assert.IsTrue(partida.Ciclo.EmLutaDaArena);
        }

        [Test]
        public void Morrer_NaLutaDaArena_TombaFicaNoChaoESome_EDepoisVemAVitoria()
        {
            var partida = CriarPartida();
            ChegarALutaDaArena(partida);

            _chefe.Vida.ReceberDano(3f);
            Assert.IsTrue(partida.Ciclo.EmLutaDaArena, "ainda caindo");

            _chefe.AvancarMorte(0.25f);
            Assert.AreEqual(45f, Vector3.Angle(Vector3.up, _chefe.transform.up), 0.01f, "metade do tombo");
            Assert.Less(_chefe.transform.up.z, 0f, "tomba para trás (o sul)");

            _chefe.AvancarMorte(1.2f);
            Assert.AreEqual(90f, Vector3.Angle(Vector3.up, _chefe.transform.up), 0.01f, "deitado");
            Assert.IsFalse(_chefe.Sumiu);
            Assert.IsTrue(_desenho.enabled);
            Assert.IsTrue(partida.Ciclo.EmLutaDaArena, "ainda no chão");

            _chefe.AvancarMorte(0.05f);
            Assert.IsTrue(_chefe.Sumiu);
            Assert.IsFalse(_desenho.enabled, "o desenho some");
            Assert.AreEqual(EstadoDaPartida.Vitoria, partida.Ciclo.Estado);
        }

        [Test]
        public void CarnePerto_VaiAteElaAntesDoCarnica()
        {
            PorJogador(3f);
            var carne = PorItem("Comida_Carne", 5f);

            Assert.IsTrue(_chefe.Mover(0.5f));

            Assert.AreEqual(carne, _chefe.CarneAlvo);
            Assert.AreEqual(MontagemDeTeste.Origem.x, _chefe.transform.position.x, Tolerancia);
            Assert.AreEqual(MontagemDeTeste.Origem.z + 1f, _chefe.transform.position.z, Tolerancia, "1 m para o norte");
        }

        [Test]
        public void CarneAlemDoAlcance_PersegueOCarnica()
        {
            PorJogador(3f);
            PorItem("Comida_Carne", RaioDoChefe + _definicao.AlcanceDaCarne + 0.1f);

            _chefe.Mover(0.5f);

            Assert.IsNull(_chefe.CarneAlvo);
            Assert.Greater(_chefe.transform.position.x, MontagemDeTeste.Origem.x, "para o leste, até o Carniça");
        }

        [Test]
        public void CarneEstragadaOuEmQueda_NaoConta()
        {
            PorJogador(3f);
            PorItem("Comida_CarneEstragada", 2f);
            var caindo = PorItem("Comida_Carne", 3f);
            QuedaDoItem.Derrubar(caindo.gameObject, caindo.transform.position, caindo.transform.position, 1f, 0f);

            _chefe.Mover(0.1f);

            Assert.IsNull(_chefe.CarneAlvo);
        }

        [Test]
        public void CarneColetadaNoCaminho_VoltaAoCarnicaNoMesmoPasso()
        {
            PorJogador(3f);
            var carne = PorItem("Comida_Carne", 5f);
            _chefe.Mover(0.1f);
            Assert.AreEqual(carne, _chefe.CarneAlvo);

            Object.DestroyImmediate(carne.gameObject);
            _chefe.Mover(0.1f);

            Assert.IsNull(_chefe.CarneAlvo);
        }

        [Test]
        public void EncostandoNaCarne_ComeRecuperaVidaEOBracoVolta()
        {
            PorJogador(3f);
            _chefe.Vida.ReceberDano(1f);
            Assert.AreEqual(Vector3.zero, _ossos[0].localScale);
            var carne = PorItem("Comida_Carne", RaioDoChefe + 0.4f);
            _chefe.Mover(0.1f);
            Assert.IsFalse(_chefe.Comer(), "ainda a 0,2 m");

            _chefe.Mover(0.1f);
            Assert.IsTrue(_chefe.Comer());

            Assert.IsTrue(carne == null, "a carne some");
            Assert.AreEqual(3f, _chefe.Vida.Atual);
            Assert.AreEqual(0, _chefe.Membros.Faltando);
            Assert.AreEqual(Vector3.one, _ossos[0].localScale, "o braço volta");
            Assert.IsNull(_chefe.CarneAlvo);
        }

        [Test]
        public void ComendoComDoisMembrosAMenos_VoltaSoOUltimoQueCaiu()
        {
            PorJogador(3f);
            _chefe.Vida.ReceberDano(2f);
            PorItem("Comida_Carne", RaioDoChefe);
            _chefe.Mover(0.01f);

            Assert.IsTrue(_chefe.Comer());

            Assert.AreEqual(2f, _chefe.Vida.Atual);
            Assert.AreEqual(Vector3.zero, _ossos[0].localScale);
            Assert.AreEqual(Vector3.one, _ossos[1].localScale, "o braço direito, o último que caiu");
        }

        [Test]
        public void Comer_SemCarneAlvo_NaoFazNada()
        {
            Assert.IsFalse(_chefe.Comer());
        }

        [Test]
        public void AvancarMorte_Vivo_NaoFazNada()
        {
            _chefe.AvancarMorte(5f);

            Assert.AreEqual(Quaternion.identity, _chefe.transform.rotation);
            Assert.IsFalse(_chefe.Sumiu);
        }

        [Test]
        public void DanoDeUmPonto_CaiOBracoEsquerdo_QueSomeDoDesenhoEVoaParaOOeste()
        {
            _chefe.Vida.ReceberDano(1f);

            var pedacos = Itens("Membro_");
            Assert.AreEqual(1, pedacos.Length);
            Assert.AreEqual("Membro_BracoEsquerdo(Clone)", pedacos[0].name);
            Assert.AreEqual(Vector3.zero, _ossos[0].localScale);
            Assert.AreEqual(Vector3.one, _ossos[1].localScale);
            var destino = NoChao(pedacos[0].GetComponent<QuedaDoItem>().Destino) - NoChao(_chefe.transform.position);
            Assert.AreEqual(RaioDoChefe + _definicao.DistanciaDoPedaco, destino.magnitude, 0.001f, "além da borda");
            Assert.Less(destino.x, -1f, "para o lado do braço esquerdo");
            Assert.AreEqual(1, _chefe.Membros.Faltando);
        }

        [Test]
        public void DanoMenorQueUmPonto_NaoDerrubaNada()
        {
            _chefe.Vida.ReceberDano(0.9f);

            Assert.IsEmpty(Itens("Membro_"));
            Assert.AreEqual(Vector3.one, _ossos[0].localScale);
        }

        [Test]
        public void UmAcertoGrande_DerrubaOsDoisBracos()
        {
            _chefe.Vida.ReceberDano(2.76f);

            Assert.AreEqual(2, Itens("Membro_").Length);
            Assert.AreEqual(1, Itens("Membro_BracoDireito").Length);
            Assert.AreEqual(Vector3.zero, _ossos[0].localScale);
            Assert.AreEqual(Vector3.zero, _ossos[1].localScale);
            Assert.AreEqual(Vector3.one, _ossos[2].localScale);
        }

        [Test]
        public void AplicarMembros_DepoisDaAnimacao_OOssoContinuaSumido()
        {
            _chefe.Vida.ReceberDano(1f);
            _ossos[0].localScale = Vector3.one;

            _chefe.AplicarMembros();

            Assert.AreEqual(Vector3.zero, _ossos[0].localScale);
        }

        [Test]
        public void Morte_CaiACabecaEQuatroCarnesEmVolta()
        {
            _chefe.Vida.ReceberDano(3f);

            Assert.AreEqual(3, Itens("Membro_").Length);
            Assert.AreEqual(Vector3.zero, _ossos[2].localScale, "a cabeça é o golpe final");
            var carnes = Itens("Comida_Carne");
            Assert.AreEqual(4, carnes.Length);
            foreach (var carne in carnes)
            {
                var destino = NoChao(carne.GetComponent<QuedaDoItem>().Destino) - NoChao(_chefe.transform.position);
                Assert.AreEqual(_definicao.RaioDasCarnes, destino.magnitude, 0.001f);
            }
        }

        [Test]
        public void SemNivel_RegistraErroESeDesliga()
        {
            var objeto = new GameObject("ChefeSemNivel");
            objeto.AddComponent<CapsuleCollider>();
            var chefe = objeto.AddComponent<ChefeDaArena>();
            MontagemDeTeste.Ligar(chefe, "definicao", _definicao);
            MontagemDeTeste.Chamar(objeto.GetComponent<VidaDoInimigo>(), "Awake");
            LogAssert.Expect(LogType.Error, "ChefeSemNivel: o chefe da arena precisa da definição e do nível; ele não vai lutar.");

            MontagemDeTeste.Chamar(chefe, "Awake");

            Assert.IsFalse(chefe.enabled);
            Assert.AreEqual(ReacaoAoToque.Nenhuma, chefe.Tocar());
            Object.DestroyImmediate(objeto);
        }
    }
}
