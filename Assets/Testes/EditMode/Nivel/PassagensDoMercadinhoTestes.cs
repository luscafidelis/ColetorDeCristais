using System.Linq;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes das passagens do Mercadinho montado: o <see cref="CharacterController"/> do jogador anda pelas colisões da
    /// cena, a 60 quadros por segundo e sem os carrinhos. Os testes de caminho da planta não usam a física.
    /// </summary>
    /// <remarks>
    /// Com os efeitos atuais, todo tamanho é um múltiplo de 1/24, então os casos são em 24 avos. A cena abre à parte, com
    /// a própria física, e fecha sem salvar.
    /// </remarks>
    public class PassagensDoMercadinhoTestes
    {
        private const float PassoPorQuadro = 3.5f / 60f;

        // Um pouco mais que a pele do controlador (0,08 m), que ele mantém até a parede ao andar contra ela.
        private const float DistanciaDaChegada = 0.1f;

        private const float ZAoSulDasPortas = 3.4f;
        private const float ZDentroDasSalas = 6.8f;

        /// <summary>Quanto o jogador começa para o lado do meio da porta, em metros.</summary>
        private static readonly float[] Desvios = { 0f, 0.03f, -0.03f, 0.1f, -0.1f };

        private readonly PlantaDoMercadinho _planta = new PlantaDoMercadinho();
        private Scene _cena;
        private CharacterController _jogador;
        private float _alturaNaEscalaUm;

        private Vector2 Posicao => new Vector2(_jogador.transform.position.x, _jogador.transform.position.z);

        [OneTimeSetUp]
        public void AbrirCena()
        {
            _cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            var raizes = _cena.GetRootGameObjects();
            foreach (var carrinho in raizes.SelectMany(raiz => raiz.GetComponentsInChildren<CarrinhoVaiEVem>(true)))
            {
                carrinho.gameObject.SetActive(false);
            }

            _jogador = raizes.SelectMany(raiz => raiz.GetComponentsInChildren<CharacterController>(true)).Single();
            _alturaNaEscalaUm = _jogador.transform.position.y / _jogador.transform.localScale.y;
        }

        [OneTimeTearDown]
        public void FecharCena()
        {
            if (_cena.IsValid()) EditorSceneManager.ClosePreviewScene(_cena);
        }

        /// <summary>Põe o jogador no ponto, com o tamanho dado em 24 avos, sem desligar o controlador.</summary>
        private void Colocar(Vector2 ponto, int tamanhoEm24Avos)
        {
            var tamanho = tamanhoEm24Avos / 24f;
            _jogador.transform.localScale = Vector3.one * tamanho;
            _jogador.transform.position =
                new Vector3(ponto.x, RegraDeTamanho.AlturaDoCentro(_alturaNaEscalaUm, tamanho), ponto.y);
            Physics.SyncTransforms();
        }

        /// <summary>Anda até o ponto por no máximo <paramref name="quadros"/> quadros e diz se chegou.</summary>
        private bool Andar(Vector2 alvo, int quadros = 240)
        {
            for (var i = 0; i < quadros; i++)
            {
                var falta = alvo - Posicao;
                if (falta.magnitude < DistanciaDaChegada) return true;

                var passo = Vector2.ClampMagnitude(falta, PassoPorQuadro);
                _jogador.Move(new Vector3(passo.x, 0f, passo.y));
            }

            return (alvo - Posicao).magnitude < DistanciaDaChegada;
        }

        /// <summary>Anda em linha reta por <paramref name="quadros"/> quadros, escorregando pelo que encontrar.</summary>
        private void Empurrar(Vector2 direcao, int quadros)
        {
            for (var i = 0; i < quadros; i++) _jogador.Move(new Vector3(direcao.x, 0f, direcao.y) * PassoPorQuadro);
        }

        private (Vector2 Porta, Retangulo Area) Sala(string nome) =>
            nome == "banheiro" ? (_planta.PortaDoBanheiro, _planta.Banheiro) : (_planta.PortaDaLimpeza, _planta.Limpeza);

        /// <summary>
        /// Tenta sair da sala reto, pelo meio da porta e com pequenos desvios. Diz se o centro do jogador ficou ao sul da
        /// parede da porta.
        /// </summary>
        private bool Sai(float xDaPorta)
        {
            foreach (var desvio in Desvios)
            {
                Andar(new Vector2(xDaPorta + desvio, ZDentroDasSalas));
                Empurrar(Vector2.down, 120);
                if (Posicao.y < PlantaDoMercadinho.ZDoFundo - 0.5f) return true;
            }

            return false;
        }

        [Test]
        public void Salas_AteOTamanho50De24_EntraESai(
            [Values("banheiro", "limpeza")] string nome, [Values(24, 47, 48, 49, 50)] int tamanhoEm24Avos)
        {
            var (porta, area) = Sala(nome);
            var x = (porta.x + porta.y) * 0.5f;

            foreach (var desvio in Desvios)
            {
                Colocar(new Vector2(x + desvio, ZAoSulDasPortas), tamanhoEm24Avos);
                Empurrar(Vector2.up, 120);
                Andar(new Vector2(area.Centro.x, ZDentroDasSalas), 60);

                Assert.Greater(Posicao.y, area.Minimo.y, $"entra, com desvio de {desvio} m");
                Assert.IsTrue(Sai(x), $"sai, com desvio de {desvio} m");
            }
        }

        [Test]
        public void Salas_APartirDe51De24_NaoEntra_ENaoSaiSeCrescerLaDentro(
            [Values("banheiro", "limpeza")] string nome, [Values(51, 53, 58)] int tamanhoEm24Avos)
        {
            var (porta, area) = Sala(nome);
            var x = (porta.x + porta.y) * 0.5f;

            foreach (var desvio in Desvios)
            {
                Colocar(new Vector2(x + desvio, ZAoSulDasPortas), tamanhoEm24Avos);
                Empurrar(Vector2.up, 120);
                Assert.Less(Posicao.y, PlantaDoMercadinho.ZDoFundo, $"não entra, com desvio de {desvio} m");
            }

            Colocar(new Vector2(area.Centro.x, ZDentroDasSalas), tamanhoEm24Avos);
            Assert.IsFalse(Sai(x), "não sai");
        }

        [Test]
        public void Salas_DoInicioAteASala_EDeVolta(
            [Values("banheiro", "limpeza")] string nome, [Values(8, 24, 48, 49)] int tamanhoEm24Avos)
        {
            var (porta, area) = Sala(nome);
            var x = (porta.x + porta.y) * 0.5f;
            // O início fica entre os balcões de Ofertas: a saída é pelo leste, até o corredor central.
            var aLesteDasOfertas = new Vector2(_planta.Corredores[2].X, _planta.Inicio.y);
            var aoNorteDoCorredor = new Vector2(_planta.Corredores[2].X, ZAoSulDasPortas);
            var emFrenteAPorta = new Vector2(x, ZAoSulDasPortas);
            var dentro = new Vector2(x, area.Minimo.y + 1.1f);

            Colocar(_planta.Inicio, tamanhoEm24Avos);

            Assert.IsTrue(Andar(aLesteDasOfertas, 600), "leste das Ofertas");
            Assert.IsTrue(Andar(aoNorteDoCorredor, 600), "norte do salão");
            Assert.IsTrue(Andar(emFrenteAPorta, 600), "em frente à porta");
            Assert.IsTrue(Andar(dentro, 600), "dentro da sala");
            Assert.IsTrue(Andar(emFrenteAPorta, 600), "saída da sala");
            Assert.IsTrue(Andar(aoNorteDoCorredor, 600), "norte do salão, na volta");
            Assert.IsTrue(Andar(aLesteDasOfertas, 600), "leste das Ofertas, na volta");
            Assert.IsTrue(Andar(_planta.Inicio, 600), "início, na volta");
        }

        /// <summary>Os cantos da volta na ilha de geladeiras, pelo meio das passagens, no sentido sul, leste e norte.</summary>
        private Vector2[] CantosDaVoltaNaIlha()
        {
            var ilha = _planta.Geladeiras[2];
            var zAoSul = (_planta.GondolasDaDireita[0].Maximo.y + ilha.Minimo.y) * 0.5f;
            var zAoNorte = (ilha.Maximo.y + _planta.Geladeiras[3].Minimo.y) * 0.5f;
            var xALeste = (ilha.Maximo.x + PlantaDoMercadinho.MetadeDaLargura) * 0.5f;
            return new[]
            {
                new Vector2(0f, zAoSul), new Vector2(xALeste, zAoSul),
                new Vector2(xALeste, zAoNorte), new Vector2(0f, zAoNorte),
            };
        }

        [Test]
        public void Ilha_AteOTamanho49De24_VoltaCompletaNosDoisSentidos(
            [Values(8, 24, 41, 42, 48, 49)] int tamanhoEm24Avos, [Values] bool inverso)
        {
            var cantos = CantosDaVoltaNaIlha();
            if (inverso) System.Array.Reverse(cantos);
            Colocar(cantos[0], tamanhoEm24Avos);

            foreach (var canto in cantos.Skip(1).Append(cantos[0]))
            {
                Assert.IsTrue(Andar(canto, 600), $"até {canto}, parou em {Posicao}");
            }
        }

        [Test]
        public void Ilha_APartirDe50De24_NaoPassaAoSulNemAoNorte([Values(50, 51, 53)] int tamanhoEm24Avos)
        {
            var cantos = CantosDaVoltaNaIlha();

            Colocar(cantos[0], tamanhoEm24Avos);
            Assert.IsFalse(Andar(cantos[1], 600), "ao sul da ilha");

            Colocar(cantos[3], tamanhoEm24Avos);
            Assert.IsFalse(Andar(cantos[2], 600), "ao norte da ilha");
        }

        /// <summary>O meio da passagem entre as bebidas das gôndolas da direita e os caixas.</summary>
        private float ZDaPassagemDosCaixas =>
            (_planta.PontasDasGondolas[2].Minimo.y + _planta.Caixas[0].Maximo.y) * 0.5f;

        [Test]
        public void Salas_PeloUltimoCorredorDaDireita_ChegaEVoltaAteOTamanho50De24(
            [Values("banheiro", "limpeza")] string nome, [Values(24, 50, 51)] int tamanhoEm24Avos)
        {
            var (porta, area) = Sala(nome);
            var x = (porta.x + porta.y) * 0.5f;
            var aLesteDaIlha = CantosDaVoltaNaIlha()[1];
            var ultimoCorredor = _planta.Corredores[5].X;
            var caminho = new[]
            {
                _planta.Inicio,
                new Vector2(_planta.Corredores[2].X, _planta.Inicio.y),
                new Vector2(_planta.Corredores[2].X, ZDaPassagemDosCaixas),
                new Vector2(ultimoCorredor, ZDaPassagemDosCaixas),
                new Vector2(ultimoCorredor, aLesteDaIlha.y),
                // Um pouco ao norte do meio da passagem, longe da ponta da prateleira da parede.
                new Vector2(aLesteDaIlha.x, aLesteDaIlha.y + 0.15f),
                new Vector2(aLesteDaIlha.x, ZAoSulDasPortas),
                new Vector2(x, ZAoSulDasPortas),
                new Vector2(x, area.Minimo.y + 1.1f),
            };

            Colocar(caminho[0], tamanhoEm24Avos);

            var completou = caminho.Skip(1).Concat(caminho.Reverse().Skip(1)).All(ponto => Andar(ponto, 600));
            Assert.AreEqual(tamanhoEm24Avos <= 50, completou, $"parou em {Posicao}");
        }

        [Test]
        public void Caixas_PassagemAteOTamanho51De24([Values(24, 50, 51, 52, 53)] int tamanhoEm24Avos)
        {
            var aOeste = new Vector2(_planta.Corredores[2].X, ZDaPassagemDosCaixas);
            var aLeste = new Vector2(_planta.Corredores[5].X, ZDaPassagemDosCaixas);

            Colocar(aOeste, tamanhoEm24Avos);

            Assert.AreEqual(tamanhoEm24Avos <= 51, Andar(aLeste, 600) && Andar(aOeste, 600), $"parou em {Posicao}");
        }
    }
}
