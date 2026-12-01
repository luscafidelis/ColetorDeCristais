using System.Collections.Generic;
using System.Text.RegularExpressions;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace ColetorDeCristais.Testes.Habilidades
{
    /// <summary>
    /// Testes da <see cref="InvestidaDoJogador"/> contra inimigos, com o <c>CharacterController</c> de verdade. O
    /// <c>runInEditMode</c> faz o componente receber as batidas fora do Play Mode. Inimigos em movimento só podem ser
    /// conferidos em jogo.
    /// </summary>
    /// <remarks>
    /// Os objetos não podem usar <c>HideAndDontSave</c>: com essa marcação, o <c>Physics.IgnoreCollision</c> não funciona.
    /// </remarks>
    public class InvestidaEmInimigosTestes
    {
        private const float Tolerancia = 0.005f;
        private const float Trecho = 4.375f;
        private const float Quadro = 1f / 60f;

        private readonly List<Object> _criados = new List<Object>();
        private GameObject _jogador;
        private InvestidaDoJogador _investida;
        private Vector3 _inicio;

        private float Raio => 0.5f * _jogador.transform.localScale.x;

        [SetUp]
        public void Preparar()
        {
            _jogador = MontagemDeTeste.CriarJogador();
            _criados.Add(_jogador);
            _investida = _jogador.GetComponent<InvestidaDoJogador>();
            // Uma ação só do teste, para o componente não ligar a do projeto.
            var acoes = ScriptableObject.CreateInstance<InputActionAsset>();
            _criados.Add(acoes);
            var acao = InputActionReference.Create(acoes.AddActionMap("Teste").AddAction("Investida"));
            _criados.Add(acao);
            MontagemDeTeste.Ligar(_investida, "acaoInvestida", acao);
            _investida.runInEditMode = true;
            _investida.Liberar();
            _jogador.transform.rotation = Quaternion.identity;
            Physics.SyncTransforms();
            _inicio = _jogador.transform.position;
        }

        [TearDown]
        public void Limpar()
        {
            foreach (var criado in _criados)
            {
                if (criado != null)
                {
                    Object.DestroyImmediate(criado);
                }
            }

            _criados.Clear();
        }

        // Um bloco alto à frente (z) do ponto de partida. A distância vai do centro do personagem até a face mais perto.
        private BoxCollider CriarBloco(string nome, float distancia, float desvio = 0f, float espessura = 0.5f)
        {
            var objeto = new GameObject(nome);
            _criados.Add(objeto);
            var sentido = distancia >= 0f ? 1f : -1f;
            objeto.transform.position = _inicio + new Vector3(desvio, 0f, distancia + sentido * espessura * 0.5f);
            var colisor = objeto.AddComponent<BoxCollider>();
            colisor.size = new Vector3(1f, 6f, espessura);
            Physics.SyncTransforms();
            return colisor;
        }

        private VidaDoInimigo CriarInimigo(float vida, float distancia, float desvio = 0f) =>
            DarVida(CriarBloco("InimigoDeTeste", distancia, desvio).gameObject, vida);

        private static VidaDoInimigo DarVida(GameObject objeto, float vida)
        {
            var inimigo = objeto.AddComponent<VidaDoInimigo>();
            MontagemDeTeste.Definir(inimigo, "vidaMaxima", vida);
            MontagemDeTeste.Chamar(inimigo, "Awake");
            return inimigo;
        }

        private void DarRicochetes(int quantidade)
        {
            if (quantidade > 0)
            {
                _investida.Ricochetes.AdicionarModificador(new Modificador(quantidade, TipoModificador.Plano));
            }
        }

        private void Avancar(float tempo) => MontagemDeTeste.Chamar(_investida, "Avancar", tempo);

        private void FazerInvestida(float quadro = Quadro, float carga = 0f)
        {
            Assert.IsTrue(_investida.TentarIniciar(carga));
            Terminar(quadro);
        }

        private void Terminar(float quadro = Quadro)
        {
            for (var i = 0; _investida.EmInvestida && i < 5000; i++)
            {
                Avancar(quadro);
            }

            Assert.IsFalse(_investida.EmInvestida, "a investida precisa acabar");
        }

        private void ZerarRecarga()
        {
            Avancar(10f);
            Assert.IsTrue(_investida.Investida.Pronta);
        }

        private void AssertAndou(float frente, float lado = 0f, float tolerancia = Tolerancia)
        {
            var andou = _jogador.transform.position - _inicio;
            Assert.AreEqual(frente, andou.z, tolerancia, "para a frente");
            Assert.AreEqual(lado, andou.x, tolerancia, "para o lado");
        }

        [Test]
        public void SemInimigos_PercorreADistanciaInteira()
        {
            FazerInvestida();
            AssertAndou(Trecho);
        }

        [Test]
        public void InimigoMorto_EAtravessadoSemPerderDistancia(
            [Values(0, 2)] int ricochetes, [Values(1f / 120f, 1f / 60f, 1f / 30f, 0.1f, 0.5f)] float quadro)
        {
            DarRicochetes(ricochetes);
            var inimigo = CriarInimigo(1f, 1.5f);

            FazerInvestida(quadro);

            Assert.IsTrue(inimigo.Morto);
            AssertAndou(Trecho);
            Assert.AreEqual(ricochetes, _investida.Investida.RicochetesRestantes);
            Assert.AreEqual(0, _investida.Investida.RicochetesUsados);
        }

        [TestCase(0.55f)]
        [TestCase(-0.55f)]
        [TestCase(0.64f)]
        public void InimigoMortoDeLado_NaoDesviaAInvestida(float desvio)
        {
            var inimigo = CriarInimigo(1f, 1.5f, desvio);

            FazerInvestida(1f / 30f);

            Assert.IsTrue(inimigo.Morto);
            AssertAndou(Trecho);
        }

        // Abaixo do 0,15, o CharacterController não pode ser criado, mas um que já existe pode encolher.
        [TestCase(1f / 12f)]
        [TestCase(1f)]
        [TestCase(2f)]
        public void OutrosTamanhos_AtravessaOInimigoMorto(float tamanho)
        {
            var corpo = _jogador.GetComponent<CorpoDoJogador>();
            corpo.Tamanho.AdicionarModificador(new Modificador(tamanho - corpo.Tamanho.ValorFinal, TipoModificador.Plano));
            MontagemDeTeste.Chamar(corpo, "AplicarTamanho");
            Physics.SyncTransforms();
            _inicio = _jogador.transform.position;
            Assert.AreEqual(tamanho, _jogador.transform.localScale.x, 0.001f);
            var inimigo = CriarInimigo(0.5f, 2f);

            FazerInvestida();

            Assert.IsTrue(inimigo.Morto);
            AssertAndou(Trecho);
        }

        [Test]
        public void DepoisDaInvestida_ContinuaPassandoPeloMorto()
        {
            CriarInimigo(1f, 1.5f);
            FazerInvestida();

            _jogador.transform.position = _inicio;
            Physics.SyncTransforms();
            _jogador.GetComponent<CharacterController>().Move(Vector3.forward * 3f);

            AssertAndou(3f);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void JaMortoAntes_EAtravessado(int ricochetes)
        {
            DarRicochetes(ricochetes);
            CriarInimigo(1f, 1.5f).ReceberDano(1f);

            FazerInvestida();

            AssertAndou(Trecho);
        }

        [TestCase(1f / 60f)]
        [TestCase(1f / 30f)]
        [TestCase(0.5f)]
        public void Sobrevivente_SemRicochetes_LevaUmAcertoEParaAInvestida(float quadro)
        {
            var inimigo = CriarInimigo(3f, 1.5f);

            FazerInvestida(quadro);

            Assert.AreEqual(2f, inimigo.Atual, Tolerancia);
            AssertAndou(1.5f - Raio, tolerancia: 0.1f);
            Assert.Less(_jogador.transform.position.z - _inicio.z, 1.5f - Raio + 0.001f, "não entra no inimigo");
        }

        [Test]
        public void Sobrevivente_ComRicochete_VoltaVirado_ERecomecaADistancia()
        {
            DarRicochetes(1);
            var inimigo = CriarInimigo(3f, 1.5f);
            Assert.IsTrue(_investida.TentarIniciar());
            for (var i = 0; _investida.Investida.RicochetesUsados == 0 && i < 100; i++)
            {
                Avancar(Quadro);
            }

            Assert.AreEqual(2f, inimigo.Atual, Tolerancia);
            Assert.IsTrue(_investida.RicocheteouEm(inimigo.GetComponent<Collider>()));
            Assert.Less(Vector3.Angle(Vector3.back, _jogador.transform.forward), 0.1f);
            Terminar();

            Assert.AreEqual(2f, inimigo.Atual, Tolerancia, "um acerto só");
            AssertAndou(1.5f - Raio - Trecho, tolerancia: 0.2f);
        }

        // Cada trecho tem até 2 m, então a distância sempre chega.
        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(4, 3)]
        [TestCase(8, 5)]
        public void InimigoParadoEParedeAtras_OsRicochetesSeDividem(int ricochetes, int acertos)
        {
            DarRicochetes(ricochetes);
            var inimigo = CriarInimigo(100f, 1f);
            CriarBloco("ParedeDeTeste", -1f);

            FazerInvestida();

            Assert.AreEqual(100f - acertos, inimigo.Atual, 0.01f);
            Assert.AreEqual(0, _investida.Investida.RicochetesRestantes);
        }

        [Test]
        public void EntreDoisInimigos_AcabaEDivideOsAcertos()
        {
            DarRicochetes(4);
            var frente = CriarInimigo(100f, 1f);
            var tras = CriarInimigo(100f, -1f);

            FazerInvestida();

            Assert.AreEqual(97f, frente.Atual, 0.01f);
            Assert.AreEqual(98f, tras.Atual, 0.01f);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void VariosInimigos_MataOsFracosEAcertaOForte(int ricochetes)
        {
            DarRicochetes(ricochetes);
            // Os dois primeiros ficam colados, para os dois entrarem no mesmo passo.
            var fracos = new[] { CriarInimigo(1f, 1f), CriarInimigo(1f, 1.5f), CriarInimigo(1f, 2.2f) };
            var forte = CriarInimigo(3f, 3.2f);

            FazerInvestida(0.1f);

            foreach (var fraco in fracos)
            {
                Assert.IsTrue(fraco.Morto);
            }

            Assert.AreEqual(2f, forte.Atual, Tolerancia);
            Assert.AreEqual(ricochetes, _investida.Investida.RicochetesUsados);
        }

        [Test]
        public void DoisInimigosLadoALado_SemDesviarNoMorto()
        {
            var esquerda = CriarInimigo(1f, 1.5f, -0.5f);
            var direita = CriarInimigo(1f, 1.5f, 0.5f);

            FazerInvestida(1f / 30f);

            Assert.IsTrue(esquerda.Morto || direita.Morto);
            AssertAndou(Trecho);
        }

        [Test]
        public void ColisoresDoInimigo_LevamUmAcertoJuntos_ESaemDoCaminhoJuntos()
        {
            var raiz = new GameObject("InimigoDeTeste");
            _criados.Add(raiz);
            var partes = new[] { CriarBloco("Frente", 1.5f), CriarBloco("Meio", 2.2f), CriarBloco("Fim", 3f) };
            var gatilho = CriarBloco("Gatilho", 2f);
            gatilho.isTrigger = true;
            gatilho.transform.SetParent(raiz.transform);
            foreach (var parte in partes)
            {
                parte.transform.SetParent(raiz.transform);
            }

            var inimigo = DarVida(raiz, 1f);
            var avisos = 0;
            inimigo.LevouDano += _ => avisos++;

            FazerInvestida();

            AssertAndou(Trecho);
            Assert.AreEqual(1, avisos);
            var controlador = _jogador.GetComponent<CharacterController>();
            foreach (var parte in partes)
            {
                Assert.IsTrue(Physics.GetIgnoreCollision(controlador, parte), parte.name);
            }

            Assert.IsFalse(Physics.GetIgnoreCollision(controlador, gatilho), "os gatilhos continuam valendo");
        }

        [Test]
        public void FilhoComAPropriaVida_EOutroInimigo()
        {
            var raiz = CriarInimigo(1f, 1.5f);
            var membro = CriarInimigo(3f, 2.5f);
            membro.transform.SetParent(raiz.transform);

            FazerInvestida();

            Assert.IsTrue(raiz.Morto);
            Assert.AreEqual(2f, membro.Atual, Tolerancia, "o membro leva o próprio acerto e segura a investida");
            AssertAndou(2.5f - Raio, tolerancia: 0.1f);
        }

        [TestCase("desligar o objeto")]
        [TestCase("desligar o colisor")]
        [TestCase("destruir a vida")]
        [TestCase("destruir")]
        public void QuemEscutaAMorte_PodeTirarOInimigoNaHora(string acao)
        {
            var inimigo = CriarInimigo(1f, 1.5f);
            var mortes = 0;
            inimigo.Morreu += () =>
            {
                mortes++;
                switch (acao)
                {
                    case "desligar o objeto":
                        inimigo.gameObject.SetActive(false);
                        break;
                    case "desligar o colisor":
                        inimigo.GetComponent<Collider>().enabled = false;
                        break;
                    case "destruir a vida":
                        Object.DestroyImmediate(inimigo);
                        break;
                    default:
                        Object.DestroyImmediate(inimigo.gameObject);
                        break;
                }
            };

            FazerInvestida();

            Assert.AreEqual(1, mortes);
            AssertAndou(Trecho);
        }

        [Test]
        public void BatidasDoPassoDescartado_NaoSaoAvisadas()
        {
            // Sem a repetição, o personagem deslizaria pelo inimigo girado até a parede ao lado.
            var inimigo = CriarInimigo(1f, 1f);
            inimigo.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
            var parede = CriarBloco("ParedeDeTeste", 0.5f, desvio: -0.9f, espessura: 6f);
            var batidas = new List<Collider>();
            _investida.Bateu += (colisor, _) => batidas.Add(colisor);
            inimigo.enabled = false;
            FazerInvestida(0.5f);
            Assert.Contains(parede, batidas, "com o inimigo valendo como parede, ele chega à parede ao lado");

            ZerarRecarga();
            batidas.Clear();
            inimigo.enabled = true;
            _jogador.transform.SetPositionAndRotation(_inicio, Quaternion.identity);
            Physics.SyncTransforms();
            FazerInvestida(0.5f);

            Assert.IsTrue(inimigo.Morto);
            AssertAndou(Trecho);
            Assert.IsEmpty(batidas);
        }

        [Test]
        public void Bateu_AvisaAParedeComAPosicao_SoDuranteAInvestida()
        {
            var parede = CriarBloco("ParedeDeTeste", 1.5f);
            var batidas = new List<(Collider Colisor, Vector3 Posicao)>();
            _investida.Bateu += (colisor, posicao) => batidas.Add((colisor, posicao));

            _jogador.GetComponent<CharacterController>().Move(Vector3.forward * 3f);
            Assert.IsEmpty(batidas, "andando");

            FazerInvestida();
            Assert.IsNotEmpty(batidas);
            foreach (var batida in batidas)
            {
                Assert.AreSame(parede, batida.Colisor);
                Assert.Less(Vector3.Distance(_jogador.transform.position, batida.Posicao), 0.1f);
            }
        }

        [Test]
        public void QuemEscutaAMorte_PodeCancelarAInvestida_EElaParaAli()
        {
            var inimigo = CriarInimigo(1f, 1.5f);
            inimigo.Morreu += _investida.Investida.Cancelar;

            FazerInvestida();
            Avancar(0.5f);

            Assert.IsTrue(inimigo.Morto);
            AssertAndou(1.5f - Raio, tolerancia: 0.1f);
        }

        [Test]
        public void SemInvestida_EncostarNaoCausaDano()
        {
            var inimigo = CriarInimigo(1f, 1.5f);

            _jogador.GetComponent<CharacterController>().Move(Vector3.forward * 3f);

            Assert.AreEqual(1f, inimigo.Atual);
            AssertAndou(1.5f - Raio, tolerancia: 0.1f);
        }

        [Test]
        public void DepoisQueAInvestidaAcaba_EncostarNaoCausaDano()
        {
            var inimigo = CriarInimigo(3f, 1.5f);
            FazerInvestida();

            _jogador.GetComponent<CharacterController>().Move(Vector3.forward);
            Avancar(Quadro);

            Assert.AreEqual(2f, inimigo.Atual, Tolerancia);
        }

        [Test]
        public void TempoParado_NaoAndaNemAcertaDeNovo()
        {
            DarRicochetes(1);
            var inimigo = CriarInimigo(100f, 1f);
            CriarBloco("ParedeDeTeste", -1f);
            Assert.IsTrue(_investida.TentarIniciar());
            Avancar(0.03f);
            var posicao = _jogador.transform.position;
            var vida = inimigo.Atual;

            for (var i = 0; i < 20; i++)
            {
                Avancar(0f);
            }

            Assert.AreEqual(posicao, _jogador.transform.position);
            Assert.AreEqual(vida, inimigo.Atual);
            Assert.IsTrue(_investida.EmInvestida);
            Terminar();
            Assert.AreEqual(99f, inimigo.Atual, 0.01f);
        }

        [TestCase(0)]
        [TestCase(1)]
        public void VidaDesligada_OInimigoValeComoParede(int ricochetes)
        {
            DarRicochetes(ricochetes);
            var inimigo = CriarInimigo(1f, 1.5f);
            inimigo.enabled = false;

            FazerInvestida();

            Assert.AreEqual(1f, inimigo.Atual);
            Assert.AreEqual(ricochetes, _investida.Investida.RicochetesUsados);
            AssertAndou(1.5f - Raio - (ricochetes > 0 ? Trecho : 0f), tolerancia: 0.2f);
        }

        [Test]
        public void Parede_ContinuaRicocheteando()
        {
            DarRicochetes(1);
            var parede = CriarBloco("ParedeDeTeste", 1.5f);

            FazerInvestida();

            Assert.AreEqual(1, _investida.Investida.RicochetesUsados);
            AssertAndou(1.5f - Raio - Trecho, tolerancia: 0.2f);
            Assert.IsFalse(Physics.GetIgnoreCollision(_jogador.GetComponent<CharacterController>(), parede));
        }

        [Test]
        public void TresInvestidas_DerrubamVidaTres_EATerceiraAtravessa()
        {
            var inimigo = CriarInimigo(3f, 1.5f);
            for (var i = 1; i <= 3; i++)
            {
                _jogador.transform.position = _inicio;
                Physics.SyncTransforms();
                FazerInvestida();
                Assert.AreEqual(3f - i, inimigo.Atual, Tolerancia, $"investida {i}");
                ZerarRecarga();
            }

            Assert.IsTrue(inimigo.Morto);
            AssertAndou(Trecho);
        }

        [Test]
        public void Dano_UsaAVelocidadeDoInicioEOTamanhoDoAcerto()
        {
            Assert.AreEqual(0f, _investida.CalcularDano(), "antes da primeira investida");
            var velocidade = _jogador.GetComponent<MovimentoDoJogador>().Velocidade;
            var tamanho = _jogador.GetComponent<CorpoDoJogador>().Tamanho;
            velocidade.AdicionarModificador(new Modificador(0.3f, TipoModificador.PercentualAditivo));
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.AreEqual(1.3f, _investida.CalcularDano(), Tolerancia, "com o bônus de velocidade");

            velocidade.AdicionarModificador(new Modificador(10f, TipoModificador.Plano));
            Assert.AreEqual(1.3f, _investida.CalcularDano(), Tolerancia, "a velocidade fica a do início");

            tamanho.AdicionarModificador(new Modificador(1f, TipoModificador.Plano));
            Assert.AreEqual(2.6f, _investida.CalcularDano(), Tolerancia, "quatro vezes o tamanho, o dobro do dano");
        }

        [TestCase(0f, 1f)]
        [TestCase(0.5f, 1.25f)]
        [TestCase(1f, 1.5f)]
        public void Dano_UsaACargaDaInvestida(float carga, float esperado)
        {
            _investida.ItensDeCarga.AdicionarModificador(new Modificador(1f, TipoModificador.Plano));
            var inimigo = CriarInimigo(10f, 1.5f);

            FazerInvestida(carga: carga);

            Assert.AreEqual(10f - esperado, inimigo.Atual, Tolerancia);
            _investida.ItensDeCarga.AdicionarModificador(new Modificador(2f, TipoModificador.Plano));
            Assert.AreEqual(esperado, _investida.CalcularDano(), Tolerancia, "itens novos valem na próxima");

            ZerarRecarga();
            Assert.IsTrue(_investida.TentarIniciar());
            Assert.AreEqual(1f, _investida.CalcularDano(), Tolerancia, "a carga não passa para a próxima");
        }

        [Test]
        public void Dano_ValoresInvalidosNoAsset_AvisaENaoCausaDano()
        {
            var definicao = Object.Instantiate(MontagemDeTeste.Asset<DefinicaoInvestida>("Assets/Dados/Habilidades/Investida.asset"));
            _criados.Add(definicao);
            MontagemDeTeste.Definir(definicao, "tamanhoDeReferencia", 0f);
            MontagemDeTeste.Ligar(_investida, "definicao", definicao);
            LogAssert.Expect(LogType.Error, new Regex("JogadorDeTeste: valores inválidos para o dano"));

            Assert.AreEqual(0f, _investida.CalcularDano());
        }

        [Test]
        public void TocarInimigo_FazAsRegrasValeremParaQuemAndaAteOPersonagem()
        {
            DarRicochetes(1);
            // Longe do caminho: só os contatos informados contam.
            var forte = CriarInimigo(3f, 20f);
            var fraco = CriarInimigo(1f, 30f);
            var colisorDoForte = forte.GetComponent<Collider>();
            var colisorDoFraco = fraco.GetComponent<Collider>();
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _investida.TocarInimigo(forte, Vector3.back, colisorDoForte), "sem investida");

            Assert.IsTrue(_investida.TentarIniciar());
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _investida.TocarInimigo(forte, Vector3.forward, colisorDoForte), "por trás");
            Assert.AreEqual(3f, forte.Atual);
            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _investida.TocarInimigo(forte, Vector3.back, colisorDoForte));
            Assert.AreEqual(2f, forte.Atual, Tolerancia);
            Assert.IsTrue(_investida.RicocheteouEm(colisorDoForte));
            Assert.Less(Vector3.Angle(Vector3.back, _jogador.transform.forward), 0.1f);

            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _investida.TocarInimigo(fraco, Vector3.forward, colisorDoFraco));
            Assert.IsTrue(fraco.Morto);
            var controlador = _jogador.GetComponent<CharacterController>();
            Assert.IsTrue(Physics.GetIgnoreCollision(controlador, colisorDoFraco));
            Assert.IsFalse(Physics.GetIgnoreCollision(controlador, colisorDoForte));

            var semColisor = CriarInimigo(1f, 40f);
            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _investida.TocarInimigo(semColisor, Vector3.forward, null));
            Assert.IsTrue(Physics.GetIgnoreCollision(controlador, semColisor.GetComponent<Collider>()), "colisor não informado");
        }
    }
}
