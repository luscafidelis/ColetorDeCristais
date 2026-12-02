using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Planta do Mercadinho (cena <c>Mercadinho</c>), em C# puro: as medidas do salão, do
    /// fundo, das áreas menores e de cada peça, calculadas a partir da largura dos corredores.
    /// </summary>
    /// <remarks>
    /// <para>Coordenadas no chão: <c>x</c> = X do mundo (leste), <c>y</c> = Z do mundo (norte). O sul fica embaixo,
    /// como na câmera do jogo.</para>
    /// <para>Do sul para o norte: a frente com os cantos chanfrados e a entrada (fechada) no meio; o salão, com o
    /// hortifrúti, as gôndolas, os caixas, a ilha de Ofertas (o início) e a ilha de geladeiras; e o fundo (açougue e
    /// frios). A leste do fundo ficam o banheiro e a limpeza, cada um com uma porta aberta para o salão. A área dos
    /// funcionários fica a oeste, atrás de uma porta fechada.</para>
    /// <para>O fundo tem duas entradas: uma em frente ao corredor central, entre as <see cref="ParedesInternas"/>, e
    /// outra pela área dos funcionários, aberta para o salão a leste e para o fundo ao norte. Assim, dá para dar a volta
    /// por elas. Todo o piso dentro das paredes é contínuo: não há onde cair.</para>
    /// <para>Só a largura dos corredores muda; o corredor central, entre as gôndolas da esquerda e as da direita, fica
    /// com o que sobra, e o do hortifrúti tem 1,6 m a mais que os outros.</para>
    /// </remarks>
    public sealed class PlantaDoMercadinho
    {
        /// <summary>Largura padrão dos corredores, em metros.</summary>
        public const float LarguraDoCorredorPadrao = 2.1f;

        /// <summary>Menor largura aceita para um corredor (o carrinho tem 0,7 m de largura).</summary>
        public const float LarguraMinimaDoCorredor = 1.2f;

        /// <summary>Metade da largura do salão: as paredes leste e oeste ficam em x = ±11.</summary>
        public const float MetadeDaLargura = 11f;

        /// <summary>Parede norte, no fim do fundo.</summary>
        public const float ZDaParedeNorte = 9f;

        /// <summary>Parede leste do fundo: o fundo vai da parede oeste até aqui.</summary>
        public const float XDaParedeLesteDoFundo = 4f;

        /// <summary>Começo do fundo, do banheiro e da limpeza: a face sul das paredes que os separam do salão.</summary>
        public const float ZDoFundo = 5f;

        /// <summary>
        /// A face sul da parede da porta fechada. O balcão norte das Ofertas termina no mesmo z.
        /// </summary>
        public const float ZDaParedeDaPorta = 2f;

        /// <summary>Frente do salão nas paredes leste e oeste, onde começam os chanfros.</summary>
        public const float ZDaFrenteNasLaterais = -11f;

        /// <summary>Frente do salão no meio, na entrada.</summary>
        public const float ZDaEntrada = -13f;

        /// <summary>Metade da largura da entrada.</summary>
        public const float MetadeDaEntrada = 3.5f;

        /// <summary>Espessura das paredes de fora, para o lado de fora do mercado.</summary>
        public const float EspessuraDaParede = 0.6f;

        /// <summary>O lado leste da área dos funcionários, que vai da parede oeste até aqui.</summary>
        public const float XDaAreaDosFuncionarios = -8f;

        /// <summary>Largura da porta aberta do banheiro e da limpeza.</summary>
        public const float LarguraDaPortaDaSala = 2.1f;

        /// <summary>Maior profundidade de um móvel do banheiro, da limpeza e da área dos funcionários.</summary>
        public const float ProfundidadeMaximaDoMovel = 0.9f;

        /// <summary>Profundidade de uma gôndola: uma peça de prateleira do Mini Shop em escala ×1,6.</summary>
        public const float ProfundidadeDaGondola = 1.12f;

        /// <summary>Comprimento de uma peça de prateleira em escala ×1,6.</summary>
        public const float ComprimentoDaPeca = 1.28f;

        /// <summary>Peças de prateleira em cada gôndola.</summary>
        public const int PecasPorGondola = 4;

        /// <summary>
        /// Folga mínima, em metros, entre um item novo de onda e as paredes, as peças e as áreas sem itens
        /// novos: o raio da coleta do item.
        /// </summary>
        public const float FolgaDosItensNovos = 0.5f;

        /// <summary>Base do carrinho de compras em escala ×2 (largura em x, comprimento em z).</summary>
        public static readonly Vector2 BaseDoCarrinho = new Vector2(0.7f, 1.0667f);

        /// <summary>Comprimento de um freezer do Mini Shop (escala ×1).</summary>
        public const float ComprimentoDoFreezer = 0.8f;

        /// <summary>Profundidade de um freezer do Mini Shop (escala ×1).</summary>
        public const float ProfundidadeDoFreezer = 0.6f;

        /// <summary>Geladeira de parede (<c>freezers-standing</c> em escala ×1,6): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaGeladeira = new Vector2(1.6f, 0.768f);

        /// <summary>Fundo da ponta de gôndola com bebidas (<c>shelf-end</c> em escala ×1,4).</summary>
        public const float FundoDaPontaDeGondola = 0.56f;

        /// <summary>Máquina de chiclete (<c>gacha-machine</c> em escala ×1,6): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDoChiclete = new Vector2(0.688f, 0.72f);

        /// <summary>Display pequeno do caixa (<c>display-small</c> em escala ×1,6): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDoDisplayDoCaixa = new Vector2(0.624f, 0.448f);

        /// <summary>Bancada de verduras (<c>display-fruit</c> em escala ×2): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaBancadaDeVerduras = new Vector2(1.2f, 1.2f);

        /// <summary>Pilha de latas das Ofertas (<c>display-cans</c> em escala ×1,25): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaPilhaDeLatas = new Vector2(1f, 1f);

        /// <summary>Bancada de pães (<c>display-bread</c> em escala ×1,6): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaBancadaDePaes = new Vector2(1.12f, 0.96f);

        /// <summary>Armário da área dos funcionários (<c>kitchenCabinet</c> em escala ×0,2): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDoArmario = new Vector2(0.86f, 0.9f);

        /// <summary>Cabideiro da área dos funcionários (<c>coatRackStanding</c> em escala ×0,2): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDoCabideiro = new Vector2(0.546f, 0.546f);

        /// <summary>Caixa de papelão (<c>cardboardBoxClosed</c> em escala ×0,2): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaCaixaDePapelao = new Vector2(0.425f, 0.425f);

        /// <summary>Vaso do banheiro (<c>toilet</c> em escala ×0,17): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDoVaso = new Vector2(0.531f, 0.811f);

        /// <summary>Pia do banheiro (<c>bathroomSink</c> em escala ×0,14): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaPia = new Vector2(0.476f, 0.406f);

        /// <summary>Lixeira do banheiro (<c>trashcan</c> em escala ×0,13): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaLixeira = new Vector2(0.27f, 0.304f);

        /// <summary>Lavadora da limpeza (<c>washer</c> em escala ×0,2): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaLavadora = new Vector2(0.78f, 0.78f);

        /// <summary>Secadora da limpeza (<c>dryer</c> em escala ×0,2): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaSecadora = new Vector2(0.78f, 0.76f);

        /// <summary>Estante da limpeza (<c>shelf-boxes</c> em escala ×1): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDaEstante = new Vector2(0.8f, 0.7f);

        /// <summary>Carrinho de carga da limpeza (<c>hand-truck</c> em escala ×1): largura e fundo.</summary>
        public static readonly Vector2 TamanhoDoCarrinhoDeCarga = new Vector2(0.373f, 0.368f);

        /// <summary>Largura da coluna (<c>column</c>), que é quadrada.</summary>
        public const float LarguraDaColuna = 0.726f;

        /// <summary>
        /// Altura da colisão das paredes, das peças e dos carrinhos, mais altas que os modelos. Sem gravidade, um
        /// personagem grande subia nas colisões baixas, ficava no alto e podia passar por cima das paredes.
        /// </summary>
        public const float AlturaDaColisao = 6f;

        /// <summary>Altura do modelo do freezer (<c>freezer</c>).</summary>
        public const float AlturaDoFreezer = 0.34f;

        /// <summary>
        /// Fundo da prateleira de parede (<c>shelf-end</c> em escala ×1,6). A largura dela é <see cref="ComprimentoDaPeca"/>.
        /// </summary>
        public const float FundoDaPrateleiraDeParede = 0.64f;

        private const float ZDoTopoDoHortifruti = -5f;
        private const float XDoInicioDasGondolasDaEsquerda = -8.2f;
        private const float XDoMeioDosPaes = -5.3f;
        private const float ZDoTopoDasGondolasDaDireita = -0.64f;
        private const float FolgaDoCarrinho = 0.3f;

        // A ilha de geladeiras tem 4,1 m livres até as Ofertas e 2,1 m até a parede leste. Ela fica no meio do espaço
        // entre as gôndolas da direita e as geladeiras da parede, com 2,05 m de cada lado.
        private const float XDoInicioDaIlha = 2.1f;
        private const float XDoFimDaIlha = 8.9f;
        private const float ZDoNorteDaIlha = 2.18f;

        // Cartaz da parede leste do fundo, acima dos freezers.
        private const float ZDoCartazDaParedeLeste = 7.6f;
        private const float InclinacaoDoCartazDaParedeLeste = 4f;

        private readonly List<Retangulo> _gondolasDaEsquerda = new List<Retangulo>();
        private readonly List<Retangulo> _gondolasDaDireita = new List<Retangulo>();
        private readonly List<Retangulo> _balcoesDeOfertas = new List<Retangulo>();
        private readonly List<Retangulo> _caixas = new List<Retangulo>();
        private readonly List<Retangulo> _balcoesDoAcougue = new List<Retangulo>();
        private readonly List<Retangulo> _geladeiras = new List<Retangulo>();
        private readonly List<Retangulo> _pontasDasGondolas = new List<Retangulo>();
        private readonly List<Retangulo> _chicletes = new List<Retangulo>();
        private readonly List<Retangulo> _displaysDosCaixas = new List<Retangulo>();
        private readonly List<PecaGirada> _bancadasDePaes = new List<PecaGirada>();
        private readonly List<Corredor> _corredores = new List<Corredor>();
        private readonly List<Retangulo> _paredesInternas = new List<Retangulo>();
        private readonly List<Retangulo> _moveisDosFuncionarios = new List<Retangulo>();
        private readonly List<Retangulo> _moveisDoBanheiro = new List<Retangulo>();
        private readonly List<Retangulo> _moveisDaLimpeza = new List<Retangulo>();

        /// <summary>Um corredor com carrinho: o centro em x e o percurso do centro do carrinho em z.</summary>
        public readonly struct Corredor
        {
            /// <summary>Cria o corredor.</summary>
            public Corredor(string nome, float x, float largura, float zDoInicio, float zDoFim)
            {
                Nome = nome;
                X = x;
                Largura = largura;
                ZDoInicio = zDoInicio;
                ZDoFim = zDoFim;
            }

            /// <summary>Nome do corredor (usado no nome do carrinho).</summary>
            public string Nome { get; }

            /// <summary>Centro do corredor em x.</summary>
            public float X { get; }

            /// <summary>Largura livre do corredor.</summary>
            public float Largura { get; }

            /// <summary>Onde o centro do carrinho começa (o ponto mais ao sul do percurso).</summary>
            public float ZDoInicio { get; }

            /// <summary>Onde o centro do carrinho volta (o ponto mais ao norte do percurso).</summary>
            public float ZDoFim { get; }

            /// <summary>Base do carrinho numa posição do percurso.</summary>
            public Retangulo BaseDoCarrinhoEm(float z) => new Retangulo(new Vector2(X, z), BaseDoCarrinho);
        }

        /// <summary>Calcula a planta.</summary>
        /// <param name="larguraDoCorredor">Largura dos corredores entre as peças, em metros (padrão 2,1).</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Se a largura não for finita, for menor que <see cref="LarguraMinimaDoCorredor"/> ou não deixar espaço para o
        /// corredor central.
        /// </exception>
        public PlantaDoMercadinho(float larguraDoCorredor = LarguraDoCorredorPadrao)
        {
            if (float.IsNaN(larguraDoCorredor) || float.IsInfinity(larguraDoCorredor)
                || larguraDoCorredor < LarguraMinimaDoCorredor)
            {
                throw new ArgumentOutOfRangeException(nameof(larguraDoCorredor),
                    $"A largura do corredor precisa ser de pelo menos {LarguraMinimaDoCorredor} m.");
            }

            LarguraDoCorredor = larguraDoCorredor;
            var c = larguraDoCorredor;
            var comprimentoDaGondola = ComprimentoDaPeca * PecasPorGondola;

            // Ilha de Ofertas: dois balcões de 6 × 1 m, com um corredor entre eles (o início). O do norte termina no z da
            // parede da porta fechada.
            var zDoBalcaoNorte = ZDaParedeDaPorta - 1f;
            _balcoesDeOfertas.Add(Retangulo.PelosCantos(new Vector2(-8f, zDoBalcaoNorte), new Vector2(-2f, ZDaParedeDaPorta)));
            _balcoesDeOfertas.Add(Retangulo.PelosCantos(new Vector2(-8f, zDoBalcaoNorte - c - 1f),
                new Vector2(-2f, zDoBalcaoNorte - c)));
            Inicio = new Vector2(-5f, zDoBalcaoNorte - c * 0.5f);

            // Hortifrúti: uma fileira na parede oeste, das geladeiras até a parede diagonal da frente. O lado leste
            // encosta nela, e o canto sudoeste entra na espessura da parede, para não sobrar um canto vazio atrás.
            var cantoDaFrente = new Vector2(-MetadeDaLargura, ZDaFrenteNasLaterais);
            var cantoDaEntrada = new Vector2(-MetadeDaEntrada, ZDaEntrada);
            var aoLongoDoChanfro = (cantoDaEntrada - cantoDaFrente).normalized;
            var xDoHortifruti = -MetadeDaLargura + TamanhoDaBancadaDeVerduras.x;
            var zDoChanfro = cantoDaFrente.y + aoLongoDoChanfro.y * (TamanhoDaBancadaDeVerduras.x / aoLongoDoChanfro.x);
            Hortifruti = Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, zDoChanfro),
                new Vector2(xDoHortifruti, ZDoTopoDoHortifruti));

            // As duas gôndolas da esquerda, ao sul da ilha. O corredor do hortifrúti fica mais largo que os outros.
            var topoDaEsquerda = _balcoesDeOfertas[1].Minimo.y - c;
            var baseDaEsquerda = topoDaEsquerda - comprimentoDaGondola;
            var x = XDoInicioDasGondolasDaEsquerda;
            for (var i = 0; i < 2; i++)
            {
                x += c;
                _gondolasDaEsquerda.Add(Retangulo.PelosCantos(new Vector2(x, baseDaEsquerda),
                    new Vector2(x + ProfundidadeDaGondola, topoDaEsquerda)));
                x += ProfundidadeDaGondola;
            }

            // Prateleira na parede leste, ao lado das gôndolas da direita. A partir dela, as três gôndolas da direita e
            // um caixa embaixo de cada uma.
            var baseDaDireita = ZDoTopoDasGondolasDaDireita - comprimentoDaGondola;
            PrateleiraDaParede = Retangulo.PelosCantos(new Vector2(MetadeDaLargura - FundoDaPrateleiraDeParede, baseDaDireita),
                new Vector2(MetadeDaLargura, ZDoTopoDasGondolasDaDireita));
            var xDaDireita = PrateleiraDaParede.Minimo.x;
            for (var i = 0; i < 3; i++)
            {
                xDaDireita -= c;
                _gondolasDaDireita.Insert(0, Retangulo.PelosCantos(
                    new Vector2(xDaDireita - ProfundidadeDaGondola, baseDaDireita),
                    new Vector2(xDaDireita, ZDoTopoDasGondolasDaDireita)));
                xDaDireita -= ProfundidadeDaGondola;
            }

            LarguraDoCorredorCentral = _gondolasDaDireita[0].Minimo.x - _gondolasDaEsquerda[1].Maximo.x;
            if (LarguraDoCorredorCentral < LarguraMinimaDoCorredor)
            {
                throw new ArgumentOutOfRangeException(nameof(larguraDoCorredor),
                    $"Com corredores de {c} m, o corredor central fica com {LarguraDoCorredorCentral:0.00} m.");
            }

            foreach (var gondola in _gondolasDaDireita)
            {
                _caixas.Add(new Retangulo(new Vector2(gondola.Centro.x, -9.15f), new Vector2(1.44f, 1.36f)));
            }

            // Bebidas na ponta sul de cada gôndola, com a largura dela.
            foreach (var gondola in _gondolasDaEsquerda.Concat(_gondolasDaDireita))
            {
                _pontasDasGondolas.Add(Retangulo.PelosCantos(new Vector2(gondola.Minimo.x, gondola.Minimo.y - FundoDaPontaDeGondola),
                    new Vector2(gondola.Maximo.x, gondola.Minimo.y)));
            }

            // Em frente (ao sul) de cada caixa, a 0,1 m dele: a máquina de chiclete a oeste e o display pequeno a leste,
            // os dois dentro da largura do caixa, para não estreitar os corredores.
            foreach (var caixa in _caixas)
            {
                var zDaFrente = caixa.Minimo.y - 0.1f;
                _chicletes.Add(Retangulo.PelosCantos(new Vector2(caixa.Minimo.x, zDaFrente - TamanhoDoChiclete.y),
                    new Vector2(caixa.Minimo.x + TamanhoDoChiclete.x, zDaFrente)));
                _displaysDosCaixas.Add(Retangulo.PelosCantos(
                    new Vector2(caixa.Maximo.x - TamanhoDoDisplayDoCaixa.x, zDaFrente - TamanhoDoDisplayDoCaixa.y),
                    new Vector2(caixa.Maximo.x, zDaFrente)));
            }

            // Pães na frente, à esquerda da entrada: de costas para a parede diagonal, encostados nela e um no outro,
            // para não sobrar passagem atrás nem entre eles.
            var paraDentro = new Vector2(-aoLongoDoChanfro.y, aoLongoDoChanfro.x);
            var giroDosPaes = Mathf.Atan2(paraDentro.x, paraDentro.y) * Mathf.Rad2Deg;
            var meioDosPaes = (XDoMeioDosPaes - cantoDaFrente.x - paraDentro.x * TamanhoDaBancadaDePaes.y * 0.5f)
                              / aoLongoDoChanfro.x;
            for (var i = 0; i < 2; i++)
            {
                var noChanfro = cantoDaFrente + aoLongoDoChanfro * (meioDosPaes + (i - 0.5f) * TamanhoDaBancadaDePaes.x);
                _bancadasDePaes.Add(new PecaGirada(noChanfro + paraDentro * (TamanhoDaBancadaDePaes.y * 0.5f),
                    TamanhoDaBancadaDePaes, giroDosPaes));
            }

            // O fundo e as três áreas menores. O banheiro e a limpeza dividem por igual o espaço entre a parede leste do
            // fundo e a parede leste, com uma divisória entre eles. As portas ficam encostadas nela.
            Fundo = Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ZDoFundo),
                new Vector2(XDaParedeLesteDoFundo, ZDaParedeNorte));
            ParedeDaPorta = Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ZDaParedeDaPorta),
                new Vector2(XDaAreaDosFuncionarios, ZDaParedeDaPorta + EspessuraDaParede));
            AreaDosFuncionarios = Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ParedeDaPorta.Maximo.y),
                new Vector2(XDaAreaDosFuncionarios, ZDoFundo));
            var zDasSalas = ZDoFundo + EspessuraDaParede;
            var xDoBanheiro = XDaParedeLesteDoFundo + EspessuraDaParede;
            var larguraDaSala = (MetadeDaLargura - xDoBanheiro - EspessuraDaParede) * 0.5f;
            Banheiro = Retangulo.PelosCantos(new Vector2(xDoBanheiro, zDasSalas),
                new Vector2(xDoBanheiro + larguraDaSala, ZDaParedeNorte));
            Limpeza = Retangulo.PelosCantos(new Vector2(MetadeDaLargura - larguraDaSala, zDasSalas),
                new Vector2(MetadeDaLargura, ZDaParedeNorte));
            PortaDoBanheiro = new Vector2(Banheiro.Maximo.x - LarguraDaPortaDaSala, Banheiro.Maximo.x);
            PortaDaLimpeza = new Vector2(Limpeza.Minimo.x, Limpeza.Minimo.x + LarguraDaPortaDaSala);

            // Geladeiras: 4 na parede oeste do salão, entre o hortifrúti e a parede da porta fechada, 5 na parede norte
            // do fundo, 4 numa ilha ao norte das gôndolas da direita e 2 na parede a leste da entrada do fundo.
            var geladeira = TamanhoDaGeladeira;
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ZDoTopoDoHortifruti),
                new Vector2(-MetadeDaLargura + geladeira.y, ZDoTopoDoHortifruti + 4f * geladeira.x)));

            // Balcões de freezers, com um número inteiro de freezers cada: 3 e 8 atrás das paredes a leste e a oeste da
            // entrada do fundo e 4 na parede leste dele, até o canto, onde o balcão dos 3 encosta neles. A entrada
            // (2,4 m) fica em frente ao corredor central.
            var f = ProfundidadeDoFreezer;
            var zDosFreezers = ZDoFundo + EspessuraDaParede;
            var xDaEntradaOeste = -1.6f;
            var xDaEntradaLeste = xDaEntradaOeste + 3f * ComprimentoDoFreezer;
            var xDaParedeLeste = XDaParedeLesteDoFundo;
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(xDaParedeLeste - f - 5f * geladeira.x, ZDaParedeNorte - geladeira.y),
                new Vector2(xDaParedeLeste - f, ZDaParedeNorte)));
            _balcoesDoAcougue.Add(Retangulo.PelosCantos(new Vector2(xDaEntradaLeste, zDosFreezers),
                new Vector2(xDaParedeLeste - f, zDosFreezers + f)));
            _balcoesDoAcougue.Add(Retangulo.PelosCantos(new Vector2(XDaAreaDosFuncionarios, zDosFreezers),
                new Vector2(xDaEntradaOeste, zDosFreezers + f)));
            _balcoesDoAcougue.Add(Retangulo.PelosCantos(new Vector2(xDaParedeLeste - f, zDosFreezers),
                new Vector2(xDaParedeLeste, ZDaParedeNorte)));
            EntradaDoFundo = new Vector2(xDaEntradaOeste, xDaEntradaLeste);
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(XDoInicioDaIlha, ZDoNorteDaIlha - geladeira.y),
                new Vector2(XDoFimDaIlha, ZDoNorteDaIlha)));
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(xDaEntradaLeste, ZDoFundo - geladeira.y),
                new Vector2(xDaEntradaLeste + 2f * geladeira.x, ZDoFundo)));

            // Paredes internas, sem se sobrepor: quatro entre o salão e o fundo, o banheiro e a limpeza, a leste do fundo
            // e a divisória das salas. As pontas livres têm uma coluna dentro do comprimento da parede, para não
            // estreitar a passagem. Outra cobre o encontro com a parede leste do fundo.
            Retangulo AoSul(float inicio, float fim) =>
                Retangulo.PelosCantos(new Vector2(inicio, ZDoFundo), new Vector2(fim, zDasSalas));
            _paredesInternas.Add(AoSul(XDaAreaDosFuncionarios, EntradaDoFundo.x));
            _paredesInternas.Add(AoSul(EntradaDoFundo.y, xDaParedeLeste));
            _paredesInternas.Add(AoSul(xDaParedeLeste, PortaDoBanheiro.x));
            _paredesInternas.Add(AoSul(PortaDaLimpeza.y, MetadeDaLargura));
            _paredesInternas.Add(Retangulo.PelosCantos(new Vector2(xDaParedeLeste, zDasSalas),
                new Vector2(xDoBanheiro, ZDaParedeNorte)));
            _paredesInternas.Add(Retangulo.PelosCantos(new Vector2(PortaDoBanheiro.y, ZDoFundo),
                new Vector2(PortaDaLimpeza.x, ZDaParedeNorte)));
            var divisoria = _paredesInternas[5];
            Vector2 NaPonta(Retangulo parede, bool leste) => new Vector2(
                leste ? parede.Maximo.x - LarguraDaColuna * 0.5f : parede.Minimo.x + LarguraDaColuna * 0.5f, parede.Centro.y);
            ColunasInternas = new[]
            {
                NaPonta(ParedeDaPorta, true), NaPonta(_paredesInternas[0], false), NaPonta(_paredesInternas[0], true),
                NaPonta(_paredesInternas[1], false), NaPonta(_paredesInternas[2], true), NaPonta(_paredesInternas[3], false),
                new Vector2(divisoria.Centro.x, divisoria.Minimo.y + LarguraDaColuna * 0.5f),
                new Vector2(_paredesInternas[4].Centro.x, _paredesInternas[2].Centro.y),
            };

            // Móveis: na parede oeste da área dos funcionários (do sul para o norte) e na parede norte das salas (de
            // oeste para leste).
            _moveisDosFuncionarios.AddRange(Enfileirar(AreaDosFuncionarios.Minimo,
                new Vector2(AreaDosFuncionarios.Minimo.x, AreaDosFuncionarios.Maximo.y), Vector2.right,
                TamanhoDoArmario, TamanhoDoCabideiro, TamanhoDaCaixaDePapelao));
            _moveisDoBanheiro.AddRange(Enfileirar(new Vector2(Banheiro.Minimo.x, Banheiro.Maximo.y), Banheiro.Maximo,
                Vector2.down, TamanhoDoVaso, TamanhoDoVaso, TamanhoDaPia, TamanhoDaLixeira));
            _moveisDaLimpeza.AddRange(Enfileirar(new Vector2(Limpeza.Minimo.x, Limpeza.Maximo.y), Limpeza.Maximo,
                Vector2.down, TamanhoDaLavadora, TamanhoDaSecadora, TamanhoDaEstante, TamanhoDoCarrinhoDeCarga));

            // Corredores com carrinho, de oeste para leste.
            var metadeDoCarrinho = BaseDoCarrinho.y * 0.5f;
            var fimDaEsquerda = _balcoesDeOfertas[1].Minimo.y - FolgaDoCarrinho - metadeDoCarrinho;
            var esquerda0 = _gondolasDaEsquerda[0];
            var esquerda1 = _gondolasDaEsquerda[1];
            _corredores.Add(new Corredor("Hortifruti", (xDoHortifruti + esquerda0.Minimo.x) * 0.5f,
                esquerda0.Minimo.x - xDoHortifruti, -9.6f, fimDaEsquerda));
            _corredores.Add(new Corredor("Esquerda", (esquerda0.Maximo.x + esquerda1.Minimo.x) * 0.5f, c, -9.6f, fimDaEsquerda));
            _corredores.Add(new Corredor("Central", (esquerda1.Maximo.x + _gondolasDaDireita[0].Minimo.x) * 0.5f,
                LarguraDoCorredorCentral, -10.5f, ZDaParedeDaPorta - 2f - metadeDoCarrinho));
            var fimDaDireita = ZDoTopoDasGondolasDaDireita - FolgaDoCarrinho - metadeDoCarrinho - 0.3f;
            _corredores.Add(new Corredor("Direita1", (_gondolasDaDireita[0].Maximo.x + _gondolasDaDireita[1].Minimo.x) * 0.5f, c, -9.6f, fimDaDireita));
            _corredores.Add(new Corredor("Direita2", (_gondolasDaDireita[1].Maximo.x + _gondolasDaDireita[2].Minimo.x) * 0.5f, c, -9.6f, fimDaDireita));
            _corredores.Add(new Corredor("Direita3", (_gondolasDaDireita[2].Maximo.x + PrateleiraDaParede.Minimo.x) * 0.5f, c, -9.6f, fimDaDireita));

            // O café fica no meio da área dos funcionários, entre os móveis e o lado leste dela.
            Cafe = new Vector2((AreaDosFuncionarios.Minimo.x + TamanhoDoArmario.y + XDaAreaDosFuncionarios) * 0.5f,
                AreaDosFuncionarios.Centro.y);

            Contorno = new[]
            {
                new Vector2(-MetadeDaLargura, ZDaParedeNorte),
                new Vector2(MetadeDaLargura, ZDaParedeNorte),
                new Vector2(MetadeDaLargura, ZDaFrenteNasLaterais),
                new Vector2(MetadeDaEntrada, ZDaEntrada),
                new Vector2(-MetadeDaEntrada, ZDaEntrada),
                new Vector2(-MetadeDaLargura, ZDaFrenteNasLaterais),
            };

            // Cartazes: tortos, com alturas, tamanhos e espaços diferentes. Em cada dupla, só as pontas de cima se
            // encontram, e o segundo fica na frente, sem cobrir o preço nem a imagem do primeiro.
            CartazesDaParedeNordeste = new[]
            {
                ParaOSul(4.42f, ZDoFundo, 0.16f, 8f, 0.9f),
                ParaOSul(4.9f, ZDoFundo, 0.15f, -10f, 0.88f, 1),
            };
            CartazesDaParedeNorte = new[]
            {
                ParaOSul(-10.15f, ZDaParedeNorte, 0.14f, 12f, 0.93f),
                ParaOSul(-9.05f, ZDaParedeNorte, 0.16f, -5f, 0.96f),
                ParaOSul(-7.72f, ZDaParedeNorte, 0.15f, 9f, 0.95f),
                ParaOSul(-7.22f, ZDaParedeNorte, 0.16f, -11f, 0.92f, 1),
                ParaOSul(-5.55f, ZDaParedeNorte, 0.17f, 6f, 0.9f),
            };
            CartazesDaEntradaDoFundo = new[]
            {
                ParaOSul(-6.35f, ZDoFundo, 0.14f, -13f, 0.92f),
                ParaOSul(-3.45f, ZDoFundo, 0.13f, 4f, 1f),
            };

            // Na parede leste do fundo, o cartaz é menor, para caber entre os freezers e o topo da parede.
            var acimaDosFreezers = AlturaDoFreezer + MedidasDoCartazDeParede.FolgaEmbaixo;
            CartazesDaParedeLeste = new[]
            {
                new LugarDoCartaz(new Vector2(xDaParedeLeste, ZDoCartazDaParedeLeste), Vector2.left, acimaDosFreezers,
                    InclinacaoDoCartazDaParedeLeste, MedidasDoCartazDeParede.EscalaEntre(acimaDosFreezers,
                        MedidasDoCartazDeParede.AlturaDaParede, InclinacaoDoCartazDaParedeLeste)),
            };
        }

        // Um cartaz numa parede voltada para o sul, com o meio no x dado.
        private static LugarDoCartaz ParaOSul(float x, float zDaParede, float alturaMinima, float inclinacao, float escala,
            int camada = 0) =>
            new LugarDoCartaz(new Vector2(x, zDaParede), Vector2.down, alturaMinima, inclinacao, escala, camada);

        /// <summary>
        /// Coloca móveis em fila, encostados numa parede, com o mesmo espaço entre eles e até as pontas do trecho.
        /// </summary>
        /// <param name="inicio">Começo do trecho da parede.</param>
        /// <param name="fim">Fim do trecho, no mesmo x ou no mesmo z do começo.</param>
        /// <param name="paraDentro">Para onde os móveis avançam a partir da parede (direção de tamanho 1, num dos eixos).</param>
        /// <param name="tamanhos">A largura (ao longo da parede) e o fundo de cada móvel, na ordem do começo ao fim.</param>
        /// <exception cref="ArgumentException">Se não houver móveis ou se eles não couberem no trecho.</exception>
        public static IReadOnlyList<Retangulo> Enfileirar(Vector2 inicio, Vector2 fim, Vector2 paraDentro,
            params Vector2[] tamanhos)
        {
            var comprimento = Vector2.Distance(inicio, fim);
            var sobra = comprimento - tamanhos.Sum(tamanho => tamanho.x);
            if (tamanhos.Length == 0 || !(sobra >= 0f))
            {
                throw new ArgumentException($"{tamanhos.Length} móveis não cabem em {comprimento} m.", nameof(tamanhos));
            }

            var direcao = (fim - inicio) / comprimento;
            var espaco = sobra / (tamanhos.Length + 1);
            var ponto = inicio;
            var moveis = new List<Retangulo>(tamanhos.Length);
            foreach (var tamanho in tamanhos)
            {
                ponto += direcao * espaco;
                var oposto = ponto + direcao * tamanho.x + paraDentro * tamanho.y;
                moveis.Add(Retangulo.PelosCantos(Vector2.Min(ponto, oposto), Vector2.Max(ponto, oposto)));
                ponto += direcao * tamanho.x;
            }

            return moveis;
        }

        /// <summary>
        /// Largura dos corredores entre as peças. O central (<see cref="LarguraDoCorredorCentral"/>) e o do hortifrúti
        /// (1,6 m mais largo) são exceções.
        /// </summary>
        public float LarguraDoCorredor { get; }

        /// <summary>Largura do corredor central (o que sobra entre as gôndolas da esquerda e as da direita).</summary>
        public float LarguraDoCorredorCentral { get; }

        /// <summary>Contorno das paredes externas, no sentido horário a partir do canto noroeste.</summary>
        public IReadOnlyList<Vector2> Contorno { get; }

        /// <summary>Limites da câmera: o retângulo que contém o mercado, com a espessura das paredes.</summary>
        public Retangulo LimitesDaCamera => Retangulo.PelosCantos(
            new Vector2(Contorno.Min(p => p.x) - EspessuraDaParede, Contorno.Min(p => p.y) - EspessuraDaParede),
            new Vector2(Contorno.Max(p => p.x) + EspessuraDaParede, Contorno.Max(p => p.y) + EspessuraDaParede));

        /// <summary>
        /// Hortifrúti: uma fileira de bancadas de verduras na parede oeste, das geladeiras até a parede diagonal da
        /// frente. O canto sudoeste entra na espessura dessa parede.
        /// </summary>
        public Retangulo Hortifruti { get; }

        /// <summary>As duas gôndolas da esquerda, de oeste para leste.</summary>
        public IReadOnlyList<Retangulo> GondolasDaEsquerda => _gondolasDaEsquerda;

        /// <summary>As três gôndolas da direita, de oeste para leste.</summary>
        public IReadOnlyList<Retangulo> GondolasDaDireita => _gondolasDaDireita;

        /// <summary>Os dois balcões da ilha de Ofertas (norte e sul).</summary>
        public IReadOnlyList<Retangulo> BalcoesDeOfertas => _balcoesDeOfertas;

        /// <summary>Os três caixas, um ao sul de cada gôndola da direita.</summary>
        public IReadOnlyList<Retangulo> Caixas => _caixas;

        /// <summary>
        /// Os balcões de freezers do fundo: o que fica atrás da parede a leste da entrada (3 freezers), o que fica atrás
        /// da parede a oeste dela (8) e o da parede leste do fundo (4).
        /// </summary>
        public IReadOnlyList<Retangulo> BalcoesDoAcougue => _balcoesDoAcougue;

        /// <summary>
        /// As fileiras de geladeiras: a da parede oeste do salão (4), a da parede norte do fundo (5), a ilha ao norte das
        /// gôndolas da direita (4) e a da parede a leste da entrada do fundo (2).
        /// </summary>
        public IReadOnlyList<Retangulo> Geladeiras => _geladeiras;

        /// <summary>As pontas de gôndola com bebidas, na ponta sul de cada gôndola (as da esquerda e depois as da direita).</summary>
        public IReadOnlyList<Retangulo> PontasDasGondolas => _pontasDasGondolas;

        /// <summary>As máquinas de chiclete, uma em frente a cada caixa.</summary>
        public IReadOnlyList<Retangulo> Chicletes => _chicletes;

        /// <summary>Os displays pequenos, um em frente a cada caixa.</summary>
        public IReadOnlyList<Retangulo> DisplaysDosCaixas => _displaysDosCaixas;

        /// <summary>
        /// As duas bancadas de pães, na frente, à esquerda da entrada: giradas, de costas para a parede diagonal,
        /// encostadas nela e uma na outra.
        /// </summary>
        public IReadOnlyList<PecaGirada> BancadasDePaes => _bancadasDePaes;

        /// <summary>A prateleira de bebidas na parede leste, ao lado das gôndolas da direita.</summary>
        public Retangulo PrateleiraDaParede { get; }

        /// <summary>
        /// As paredes dentro do mercado, sem a <see cref="ParedeDaPorta"/>. Ao sul do fundo e das salas, de oeste para
        /// leste: a oeste e a leste da <see cref="EntradaDoFundo"/>, a oeste da <see cref="PortaDoBanheiro"/> e a leste da
        /// <see cref="PortaDaLimpeza"/>. Depois, a parede leste do fundo e a divisória entre o banheiro e a limpeza.
        /// </summary>
        public IReadOnlyList<Retangulo> ParedesInternas => _paredesInternas;

        /// <summary>A parede da porta fechada, ao sul da área dos funcionários.</summary>
        public Retangulo ParedeDaPorta { get; }

        /// <summary>
        /// O centro das colunas das <see cref="ParedesInternas"/> e da <see cref="ParedeDaPorta"/>. A última fica no
        /// encontro com a parede leste do fundo; as outras ficam nas pontas livres, dentro do comprimento da parede.
        /// </summary>
        public IReadOnlyList<Vector2> ColunasInternas { get; }

        /// <summary>
        /// Os cartazes da parede nordeste, ao lado da porta do banheiro: uma dupla, com o segundo na frente.
        /// </summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaParedeNordeste { get; }

        /// <summary>
        /// Os cartazes da parede norte do fundo, à esquerda das geladeiras, de oeste para leste. O terceiro e o quarto
        /// formam uma dupla, com o quarto na frente.
        /// </summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaParedeNorte { get; }

        /// <summary>O cartaz da parede leste do fundo, menor, entre os freezers e o topo da parede.</summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaParedeLeste { get; }

        /// <summary>Os cartazes da parede a oeste da <see cref="EntradaDoFundo"/>, de oeste para leste.</summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaEntradaDoFundo { get; }

        /// <summary>O fundo, com açougue e frios, e o trecho de paredes ao sul dele.</summary>
        public Retangulo Fundo { get; }

        /// <summary>
        /// A área dos funcionários, atrás da porta fechada: aberta para o salão a leste e para o fundo ao norte.
        /// </summary>
        public Retangulo AreaDosFuncionarios { get; }

        /// <summary>O espaço interno do banheiro.</summary>
        public Retangulo Banheiro { get; }

        /// <summary>O espaço interno da limpeza.</summary>
        public Retangulo Limpeza { get; }

        /// <summary>A porta aberta do banheiro: <c>x</c> = começo (oeste), <c>y</c> = fim (leste).</summary>
        public Vector2 PortaDoBanheiro { get; }

        /// <summary>A porta aberta da limpeza: <c>x</c> = começo (oeste), <c>y</c> = fim (leste).</summary>
        public Vector2 PortaDaLimpeza { get; }

        /// <summary>Móveis da área dos funcionários, do sul para o norte: armário, cabideiro e caixas.</summary>
        public IReadOnlyList<Retangulo> MoveisDosFuncionarios => _moveisDosFuncionarios;

        /// <summary>Móveis do banheiro, de oeste para leste: dois vasos, pia e lixeira.</summary>
        public IReadOnlyList<Retangulo> MoveisDoBanheiro => _moveisDoBanheiro;

        /// <summary>Móveis da limpeza, de oeste para leste: lavadora, secadora, estante e carrinho de carga.</summary>
        public IReadOnlyList<Retangulo> MoveisDaLimpeza => _moveisDaLimpeza;

        /// <summary>
        /// Áreas cujos itens não contam para o fim antecipado da onda: nenhuma, porque dá para andar até todas.
        /// </summary>
        public IReadOnlyList<Retangulo> AreasForaDoFimAntecipado => Array.Empty<Retangulo>();

        /// <summary>
        /// A entrada do fundo em frente ao corredor central: <c>x</c> = começo (oeste), <c>y</c> = fim (leste).
        /// </summary>
        public Vector2 EntradaDoFundo { get; }

        /// <summary>Os seis corredores com carrinho, de oeste para leste.</summary>
        public IReadOnlyList<Corredor> Corredores => _corredores;

        /// <summary>Onde o Carniça começa: no corredor entre os balcões de Ofertas.</summary>
        public Vector2 Inicio { get; }

        /// <summary>Onde fica o café, na área dos funcionários.</summary>
        public Vector2 Cafe { get; }

        /// <summary>
        /// As peças sólidas alinhadas aos eixos: hortifrúti, gôndolas e pontas, balcões, caixas e o que fica em frente a
        /// eles, geladeiras, prateleira da parede e os móveis das três áreas menores. As bancadas de pães são giradas e
        /// ficam em <see cref="BancadasDePaes"/>, e as paredes, em <see cref="ParedesInternas"/> e
        /// <see cref="ParedeDaPorta"/>.
        /// </summary>
        public IEnumerable<Retangulo> Obstaculos
        {
            get
            {
                yield return Hortifruti;
                foreach (var peca in _gondolasDaEsquerda) yield return peca;
                foreach (var peca in _gondolasDaDireita) yield return peca;
                foreach (var peca in _balcoesDeOfertas) yield return peca;
                foreach (var peca in _caixas) yield return peca;
                foreach (var peca in _balcoesDoAcougue) yield return peca;
                foreach (var peca in _geladeiras) yield return peca;
                foreach (var peca in _pontasDasGondolas) yield return peca;
                foreach (var peca in _chicletes) yield return peca;
                foreach (var peca in _displaysDosCaixas) yield return peca;
                yield return PrateleiraDaParede;
                foreach (var movel in _moveisDosFuncionarios) yield return movel;
                foreach (var movel in _moveisDoBanheiro) yield return movel;
                foreach (var movel in _moveisDaLimpeza) yield return movel;
            }
        }

        /// <summary>
        /// Onde os itens novos de cada onda são sorteados: da frente do salão até a parede norte, com a folga das paredes.
        /// A faixa estreita em frente à entrada fica de fora. As <see cref="AreasSemItensNovos"/> tiram deste retângulo o
        /// fundo e as portas das salas. Sobram o salão, a área dos funcionários, o banheiro e a limpeza.
        /// </summary>
        public Retangulo AreaDosItensNovos => Retangulo.PelosCantos(
            new Vector2(-MetadeDaLargura + FolgaDosItensNovos, ZDaFrenteNasLaterais + FolgaDosItensNovos),
            new Vector2(MetadeDaLargura - FolgaDosItensNovos, ZDaParedeNorte - FolgaDosItensNovos));

        /// <summary>
        /// Áreas sem itens novos: as peças e os móveis, as paredes de dentro, o fundo e as portas do banheiro e da limpeza.
        /// As bancadas de pães são giradas: entra o retângulo que envolve cada uma.
        /// </summary>
        public IReadOnlyList<Retangulo> AreasSemItensNovos
        {
            get
            {
                var areas = new List<Retangulo>(Obstaculos);
                foreach (var paes in _bancadasDePaes) areas.Add(paes.Envolvente);
                areas.AddRange(_paredesInternas);
                areas.Add(ParedeDaPorta);
                areas.Add(Fundo);
                areas.Add(Passagem(PortaDoBanheiro, Banheiro));
                areas.Add(Passagem(PortaDaLimpeza, Limpeza));
                return areas;
            }
        }

        /// <summary>O chão da porta de uma sala, na espessura da parede ao sul dela.</summary>
        private static Retangulo Passagem(Vector2 porta, Retangulo sala) =>
            Retangulo.PelosCantos(new Vector2(porta.x, ZDoFundo), new Vector2(porta.y, sala.Minimo.y));

        /// <summary>
        /// Divide uma área em peças iguais: quantas peças do tamanho dado cabem em cada eixo (pelo menos uma), esticadas
        /// para cobrir a área inteira, sem vão entre elas.
        /// </summary>
        /// <param name="area">Área a dividir.</param>
        /// <param name="tamanhoDaPeca">Tamanho da peça em x e em z (já com o giro dela).</param>
        /// <exception cref="ArgumentException">Se a área for inválida ou o tamanho não for finito e maior que zero.</exception>
        public static IReadOnlyList<Retangulo> Dividir(Retangulo area, Vector2 tamanhoDaPeca)
        {
            if (!area.Valido)
            {
                throw new ArgumentException("A área precisa ser válida.", nameof(area));
            }

            var peca = new Retangulo(Vector2.zero, tamanhoDaPeca).Tamanho; // confere o tamanho

            // A folga de 0,01 evita perder uma peça por arredondamento.
            var colunas = Mathf.Max(1, Mathf.FloorToInt(area.Tamanho.x / peca.x + 0.01f));
            var linhas = Mathf.Max(1, Mathf.FloorToInt(area.Tamanho.y / peca.y + 0.01f));
            var tamanho = new Vector2(area.Tamanho.x / colunas, area.Tamanho.y / linhas);
            var pecas = new List<Retangulo>(colunas * linhas);
            for (var i = 0; i < colunas; i++)
            {
                for (var j = 0; j < linhas; j++)
                {
                    pecas.Add(new Retangulo(area.Minimo + new Vector2((i + 0.5f) * tamanho.x, (j + 0.5f) * tamanho.y), tamanho));
                }
            }

            return pecas;
        }

        /// <summary>Indica se o ponto fica dentro das paredes externas (a borda conta como dentro).</summary>
        public bool DentroDasParedes(Vector2 ponto) => DistanciaParaFora(ponto) <= 1e-4f;

        /// <summary>
        /// Quanto o ponto está além da parede externa mais próxima, em metros: positivo fora, negativo (ou zero) dentro.
        /// </summary>
        public float DistanciaParaFora(Vector2 ponto)
        {
            // A distância é a do lado mais próximo, e o sinal vem do teste do raio, que também vale para um contorno não
            // convexo (quantas vezes uma semirreta para leste cruza o contorno).
            var menor = float.PositiveInfinity;
            var dentro = false;
            for (var i = 0; i < Contorno.Count; i++)
            {
                var a = Contorno[i];
                var b = Contorno[(i + 1) % Contorno.Count];
                menor = Mathf.Min(menor, DistanciaAoSegmento(ponto, a, b));
                if ((a.y > ponto.y) != (b.y > ponto.y)
                    && ponto.x < a.x + (ponto.y - a.y) * (b.x - a.x) / (b.y - a.y))
                {
                    dentro = !dentro;
                }
            }

            return dentro ? -menor : menor;
        }

        private static float DistanciaAoSegmento(Vector2 ponto, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            var t = Mathf.Clamp01(Vector2.Dot(ponto - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(ponto, a + ab * t);
        }

        /// <summary>Quanto o piso entra embaixo das paredes externas, a partir da face de dentro: até o meio delas.</summary>
        public const float PisoEmbaixoDaParede = EspessuraDaParede * 0.5f;

        /// <summary>Uma placa de 1 m do piso.</summary>
        public readonly struct PlacaDoPiso
        {
            /// <summary>Cria a placa.</summary>
            public PlacaDoPiso(Vector2 centro, CorteDoPiso.Situacao situacao)
            {
                Centro = centro;
                Situacao = situacao;
            }

            /// <summary>Centro da placa no chão.</summary>
            public Vector2 Centro { get; }

            /// <summary>Se a placa fica inteira ou é cortada no meio da parede.</summary>
            public CorteDoPiso.Situacao Situacao { get; }

            /// <summary>Se a placa é branca (<see cref="PisoBranco"/>) ou de madeira.</summary>
            public bool Branca => PisoBranco(Centro);

            /// <summary>A placa vista de cima.</summary>
            public Retangulo Area => new Retangulo(Centro, Vector2.one);
        }

        /// <summary>
        /// Os semiplanos das paredes externas para o corte do piso: o piso vai até <see cref="PisoEmbaixoDaParede"/> além
        /// de cada uma.
        /// </summary>
        public IReadOnlyList<CorteDoPiso.Semiplano> SemiplanosDoPiso => CorteDoPiso.Semiplanos(Contorno, PisoEmbaixoDaParede);

        /// <summary>
        /// As placas de 1 m do piso, numa grade com os cantos em metros inteiros, de oeste para leste e, em cada coluna,
        /// de sul para norte. Entram as que ficam ao menos em parte dentro das paredes externas. Nas paredes chanfradas da
        /// frente, as que passam do meio da parede são cortadas nele (<see cref="CorteDoPiso"/>), e o piso não tem buracos.
        /// </summary>
        public IReadOnlyList<PlacaDoPiso> PlacasDoPiso()
        {
            var semiplanos = SemiplanosDoPiso;
            var placas = new List<PlacaDoPiso>();
            for (var x = -MetadeDaLargura + 0.5f; x < MetadeDaLargura; x += 1f)
            {
                for (var z = ZDaEntrada + 0.5f; z < ZDaParedeNorte; z += 1f)
                {
                    var centro = new Vector2(x, z);
                    var situacao = CorteDoPiso.Classificar(new Retangulo(centro, Vector2.one), semiplanos);
                    if (situacao != CorteDoPiso.Situacao.Fora)
                    {
                        placas.Add(new PlacaDoPiso(centro, situacao));
                    }
                }
            }

            return placas;
        }

        /// <summary>
        /// Indica se o piso é branco no ponto: no fundo, no banheiro, na limpeza e na área dos funcionários, até as portas
        /// e debaixo das paredes deles. No resto do mercado, o piso é de madeira.
        /// </summary>
        public static bool PisoBranco(Vector2 ponto) =>
            ponto.y > ZDoFundo || (ponto.x < XDaAreaDosFuncionarios && ponto.y > ZDaParedeDaPorta);
    }
}
