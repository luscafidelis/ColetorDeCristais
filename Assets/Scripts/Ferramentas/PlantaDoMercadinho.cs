using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Planta do Mercadinho (cena <c>Mercadinho</c>), em C# puro: as medidas do salão, do vão,
    /// do fundo e de cada peça, calculadas a partir da largura dos corredores.
    /// </summary>
    /// <remarks>
    /// <para>Coordenadas no chão: <c>x</c> = X do mundo (leste), <c>y</c> = Z do mundo (norte). O sul fica embaixo,
    /// como na câmera do jogo.</para>
    /// <para>Do sul para o norte: a frente com os cantos chanfrados e a entrada (fechada) no meio; o salão, com o
    /// hortifrúti, as gôndolas, os caixas e a ilha de Ofertas (o início); o vão; e o fundo (açougue e frios, a área
    /// bônus). Na ponta oeste, o vão termina numa parede com uma porta fechada. O fundo é mais estreito que o salão:
    /// vai da parede oeste até a parede leste do fundo, e a leste dela o vão termina numa parede.</para>
    /// <para>As geladeiras e os balcões de freezers fecham o fundo: do salão, só se entra nele pelo vão, em frente ao
    /// corredor central. Do lado do salão, a ilha de Ofertas e as geladeiras fecham a borda do vão e deixam uma só
    /// abertura para o pulo, em frente a essa entrada.</para>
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

        /// <summary>Borda norte do vão (começo do fundo).</summary>
        public const float ZDoFimDoVao = 5f;

        /// <summary>Borda sul do vão (fim do salão).</summary>
        public const float ZDoInicioDoVao = 2f;

        /// <summary>Frente do salão nas paredes leste e oeste, onde começam os chanfros.</summary>
        public const float ZDaFrenteNasLaterais = -11f;

        /// <summary>Frente do salão no meio, na entrada.</summary>
        public const float ZDaEntrada = -13f;

        /// <summary>Metade da largura da entrada.</summary>
        public const float MetadeDaEntrada = 3.5f;

        /// <summary>Espessura das paredes de fora, para o lado de fora do mercado.</summary>
        public const float EspessuraDaParede = 0.6f;

        /// <summary>Onde o vão começa, a oeste; entre a parede oeste e aqui, uma parede com a porta fechada.</summary>
        public const float XDoInicioDoVao = -8f;

        /// <summary>Profundidade de uma gôndola: uma peça de prateleira do Mini Shop em escala ×1,6.</summary>
        public const float ProfundidadeDaGondola = 1.12f;

        /// <summary>Comprimento de uma peça de prateleira em escala ×1,6.</summary>
        public const float ComprimentoDaPeca = 1.28f;

        /// <summary>Peças de prateleira em cada gôndola.</summary>
        public const int PecasPorGondola = 4;

        /// <summary>
        /// Folga mínima, em metros, entre um item novo de onda e as paredes, as peças e o vão: o raio da coleta do item.
        /// </summary>
        public const float FolgaDosItensNovos = 0.5f;

        /// <summary>Base do carrinho de compras em escala ×2 (largura em x, comprimento em z).</summary>
        public static readonly Vector2 BaseDoCarrinho = new Vector2(0.7f, 1.0667f);

        /// <summary>
        /// Folga mínima, de cada lado, entre um balcão do fundo e o caminho do Bote saindo do corredor central.
        /// </summary>
        public const float FolgaDoPouso = 0.6f;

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

        /// <summary>Largura da coluna (<c>column</c>), que é quadrada.</summary>
        public const float LarguraDaColuna = 0.726f;

        /// <summary>
        /// Altura da colisão das paredes e das peças, mais altas que os modelos. Sem gravidade, um personagem grande subia
        /// nas colisões baixas, ficava no alto e podia passar por cima das paredes.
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
        private const float ZDoTopoDasGondolasDaDireita = -0.5f;
        private const float FolgaDoCarrinho = 0.3f;

        // Cartazes das paredes. Os da nordeste ficam espalhados por igual entre estes dois pontos, em x. Os da norte têm
        // lugares próprios, à esquerda das geladeiras, e só o primeiro é torto.
        private const float XDoInicioDosCartazesDoNordeste = 4.87f;
        private const float XDoFimDosCartazesDoNordeste = 10.13f;
        private const float InclinacaoDoCartazTorto = 20f;
        private const float ZDoCartazDaParedeLeste = 7.6f;
        private static readonly float[] XDosCartazesDoNorte = { -9.94f, -8.57f, -7.81f, -7.01f, -6.1f };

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
        private readonly List<Retangulo> _paredesDoVao = new List<Retangulo>();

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

            // Ilha de Ofertas: dois balcões de 6 × 1 m, o do norte encostado no vão, com um corredor entre eles (o início).
            var zDoBalcaoNorte = ZDoInicioDoVao - 1f;
            _balcoesDeOfertas.Add(Retangulo.PelosCantos(new Vector2(-8f, zDoBalcaoNorte), new Vector2(-2f, ZDoInicioDoVao)));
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

            // Vão, fundo (área bônus) e os balcões do açougue.
            Vao = Retangulo.PelosCantos(new Vector2(XDoInicioDoVao, ZDoInicioDoVao), new Vector2(MetadeDaLargura, ZDoFimDoVao));
            AreaBonus = Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ZDoFimDoVao),
                new Vector2(XDaParedeLesteDoFundo, ZDaParedeNorte));
            AtrasDaPorta = Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ZDoInicioDoVao),
                new Vector2(XDoInicioDoVao, ZDoFimDoVao));

            // Geladeiras: 4 na parede oeste do salão, entre o hortifrúti e a parede da porta fechada, 5 na parede norte
            // do fundo e 6 na borda sul do vão, da abertura para o pulo até a parede leste.
            var geladeira = TamanhoDaGeladeira;
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(-MetadeDaLargura, ZDoTopoDoHortifruti),
                new Vector2(-MetadeDaLargura + geladeira.y, ZDoTopoDoHortifruti + 4f * geladeira.x)));

            // Balcões de freezers, com um número inteiro de freezers cada: 3 e 8 atrás das paredes da borda norte do vão
            // (a leste e a oeste da entrada) e 4 na parede leste do fundo, até o canto, onde o balcão dos 3 encosta neles.
            // A entrada (2,4 m) fica em frente ao corredor central, para o Bote saindo dele atravessar o vão sem bater
            // numa parede e cair.
            var f = ProfundidadeDoFreezer;
            var zDosFreezers = ZDoFimDoVao + EspessuraDaParede;
            var xDaEntradaOeste = -1.6f;
            var xDaEntradaLeste = xDaEntradaOeste + 3f * ComprimentoDoFreezer;
            var xDaParedeLeste = XDaParedeLesteDoFundo;
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(xDaParedeLeste - f - 5f * geladeira.x, ZDaParedeNorte - geladeira.y),
                new Vector2(xDaParedeLeste - f, ZDaParedeNorte)));
            _balcoesDoAcougue.Add(Retangulo.PelosCantos(new Vector2(xDaEntradaLeste, zDosFreezers),
                new Vector2(xDaParedeLeste - f, zDosFreezers + f)));
            _balcoesDoAcougue.Add(Retangulo.PelosCantos(new Vector2(XDoInicioDoVao, zDosFreezers),
                new Vector2(xDaEntradaOeste, zDosFreezers + f)));
            _balcoesDoAcougue.Add(Retangulo.PelosCantos(new Vector2(xDaParedeLeste - f, zDosFreezers),
                new Vector2(xDaParedeLeste, ZDaParedeNorte)));
            EntradaDoFundo = new Vector2(xDaEntradaOeste, xDaEntradaLeste);
            _geladeiras.Add(Retangulo.PelosCantos(new Vector2(xDaEntradaLeste, ZDoInicioDoVao - geladeira.y),
                new Vector2(MetadeDaLargura, ZDoInicioDoVao)));
            AberturaDoSalao = new Vector2(_balcoesDeOfertas[0].Maximo.x, xDaEntradaLeste);

            // Paredes das bordas do vão. As do sul ficam sobre o vão, alinhadas com a da porta fechada. As do norte ficam
            // depois dele, alinhadas com a parede nordeste. As pontas na abertura e na entrada, e a que fica atrás da
            // porta, têm uma coluna dentro do comprimento da parede, para não estreitar a passagem.
            Retangulo DoVao(float inicio, float fim, float z) =>
                Retangulo.PelosCantos(new Vector2(inicio, z), new Vector2(fim, z + EspessuraDaParede));
            _paredesDoVao.Add(DoVao(XDoInicioDoVao, AberturaDoSalao.x, ZDoInicioDoVao));
            _paredesDoVao.Add(DoVao(AberturaDoSalao.y, MetadeDaLargura, ZDoInicioDoVao));
            _paredesDoVao.Add(DoVao(XDoInicioDoVao, EntradaDoFundo.x, ZDoFimDoVao));
            _paredesDoVao.Add(DoVao(EntradaDoFundo.y, xDaParedeLeste, ZDoFimDoVao));
            Vector2 NaPonta(Retangulo parede, bool leste) => new Vector2(
                leste ? parede.Maximo.x - LarguraDaColuna * 0.5f : parede.Minimo.x + LarguraDaColuna * 0.5f, parede.Centro.y);
            ColunasDoVao = new[]
            {
                NaPonta(_paredesDoVao[0], true), NaPonta(_paredesDoVao[1], false),
                NaPonta(_paredesDoVao[2], false), NaPonta(_paredesDoVao[2], true), NaPonta(_paredesDoVao[3], false),
            };

            // Corredores com carrinho, de oeste para leste.
            var metadeDoCarrinho = BaseDoCarrinho.y * 0.5f;
            var fimDaEsquerda = _balcoesDeOfertas[1].Minimo.y - FolgaDoCarrinho - metadeDoCarrinho;
            var esquerda0 = _gondolasDaEsquerda[0];
            var esquerda1 = _gondolasDaEsquerda[1];
            _corredores.Add(new Corredor("Hortifruti", (xDoHortifruti + esquerda0.Minimo.x) * 0.5f,
                esquerda0.Minimo.x - xDoHortifruti, -9.6f, fimDaEsquerda));
            _corredores.Add(new Corredor("Esquerda", (esquerda0.Maximo.x + esquerda1.Minimo.x) * 0.5f, c, -9.6f, fimDaEsquerda));
            _corredores.Add(new Corredor("Central", (esquerda1.Maximo.x + _gondolasDaDireita[0].Minimo.x) * 0.5f,
                LarguraDoCorredorCentral, -10.5f, ZDoInicioDoVao - 2f - metadeDoCarrinho));
            var fimDaDireita = ZDoTopoDasGondolasDaDireita - FolgaDoCarrinho - metadeDoCarrinho - 0.3f;
            _corredores.Add(new Corredor("Direita1", (_gondolasDaDireita[0].Maximo.x + _gondolasDaDireita[1].Minimo.x) * 0.5f, c, -9.6f, fimDaDireita));
            _corredores.Add(new Corredor("Direita2", (_gondolasDaDireita[1].Maximo.x + _gondolasDaDireita[2].Minimo.x) * 0.5f, c, -9.6f, fimDaDireita));
            _corredores.Add(new Corredor("Direita3", (_gondolasDaDireita[2].Maximo.x + PrateleiraDaParede.Minimo.x) * 0.5f, c, -9.6f, fimDaDireita));

            // O café fica no fim do corredor do meio dos três da direita, antes do vão.
            Cafe = new Vector2(_corredores[4].X, ZDoTopoDasGondolasDaDireita + 0.8f);

            Contorno = new[]
            {
                new Vector2(-MetadeDaLargura, ZDaParedeNorte),
                new Vector2(XDaParedeLesteDoFundo, ZDaParedeNorte),
                new Vector2(XDaParedeLesteDoFundo, ZDoFimDoVao),
                new Vector2(MetadeDaLargura, ZDoFimDoVao),
                new Vector2(MetadeDaLargura, ZDaFrenteNasLaterais),
                new Vector2(MetadeDaEntrada, ZDaEntrada),
                new Vector2(-MetadeDaEntrada, ZDaEntrada),
                new Vector2(-MetadeDaLargura, ZDaFrenteNasLaterais),
            };

            CartazesDaParedeNordeste = Cartazes(
                MedidasDoCartazDeParede.Espalhar(XDoInicioDosCartazesDoNordeste, XDoFimDosCartazesDoNordeste, 4), ZDoFimDoVao);
            CartazesDaParedeNorte = Cartazes(XDosCartazesDoNorte, ZDaParedeNorte, InclinacaoDoCartazTorto);

            // Na parede leste do fundo, o cartaz é menor, para caber entre os freezers e o topo da parede.
            var acimaDosFreezers = AlturaDoFreezer + MedidasDoCartazDeParede.FolgaEmbaixo;
            CartazesDaParedeLeste = new[]
            {
                new LugarDoCartaz(new Vector2(xDaParedeLeste, ZDoCartazDaParedeLeste), Vector2.left, acimaDosFreezers,
                    escala: MedidasDoCartazDeParede.EscalaEntre(acimaDosFreezers, MedidasDoCartazDeParede.AlturaDaParede)),
            };
        }

        // Cartazes numa parede voltada para o sul, com o meio de cada um no x dado. Só o primeiro pode ser torto.
        private static LugarDoCartaz[] Cartazes(IEnumerable<float> xDosMeios, float zDaParede, float inclinacaoDoPrimeiro = 0f) =>
            xDosMeios.Select((x, i) => new LugarDoCartaz(new Vector2(x, zDaParede), Vector2.down,
                MedidasDoCartazDeParede.FolgaEmbaixo, i == 0 ? inclinacaoDoPrimeiro : 0f)).ToArray();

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
        /// Os balcões de freezers do fundo: o que fica atrás da parede do vão a leste da entrada (3 freezers), o que fica
        /// atrás da parede a oeste dela (8) e o da parede leste do fundo (4).
        /// </summary>
        public IReadOnlyList<Retangulo> BalcoesDoAcougue => _balcoesDoAcougue;

        /// <summary>
        /// As fileiras de geladeiras: a da parede oeste do salão (4), a da parede norte do fundo (5) e a da borda sul do
        /// vão (6).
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
        /// As paredes das bordas do vão: no sul, a oeste e a leste da <see cref="AberturaDoSalao"/>; no norte, a oeste e a
        /// leste da <see cref="EntradaDoFundo"/>. Não entram nos <see cref="Obstaculos"/>, porque as do sul ficam sobre o
        /// vão.
        /// </summary>
        public IReadOnlyList<Retangulo> ParedesDoVao => _paredesDoVao;

        /// <summary>
        /// O centro das colunas das <see cref="ParedesDoVao"/>: nas pontas da abertura e da entrada e na ponta oeste do
        /// lado norte. Elas ficam dentro do comprimento das paredes.
        /// </summary>
        public IReadOnlyList<Vector2> ColunasDoVao { get; }

        /// <summary>Os cartazes da parede nordeste, depois do vão e a leste do fundo, de oeste para leste.</summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaParedeNordeste { get; }

        /// <summary>
        /// Os cartazes da parede norte do fundo, à esquerda das geladeiras, de oeste para leste. O primeiro é torto.
        /// </summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaParedeNorte { get; }

        /// <summary>
        /// O cartaz da parede leste do fundo, menor, entre os freezers e o topo da parede. As <see cref="ParedesDoVao"/>
        /// não têm cartazes.
        /// </summary>
        public IReadOnlyList<LugarDoCartaz> CartazesDaParedeLeste { get; }

        /// <summary>O vão, da parede da porta fechada até a parede leste.</summary>
        public Retangulo Vao { get; }

        /// <summary>O fundo depois do vão: açougue e frios, a área bônus.</summary>
        public Retangulo AreaBonus { get; }

        /// <summary>
        /// O piso atrás da porta fechada, a oeste do vão. Do salão, só se chega a ele pelo fundo, então os itens dele
        /// também não contam para o fim antecipado da onda (<see cref="AreasForaDoFimAntecipado"/>).
        /// </summary>
        public Retangulo AtrasDaPorta { get; }

        /// <summary>Todo o piso do outro lado do vão: o fundo e o trecho atrás da porta fechada.</summary>
        public IReadOnlyList<Retangulo> AreasForaDoFimAntecipado => new[] { AreaBonus, AtrasDaPorta };

        /// <summary>A entrada do fundo pela borda norte do vão: <c>x</c> = começo (oeste), <c>y</c> = fim (leste).</summary>
        public Vector2 EntradaDoFundo { get; }

        /// <summary>
        /// A abertura para o pulo na borda sul do vão, entre a ilha de Ofertas e as geladeiras: <c>x</c> = começo (oeste),
        /// <c>y</c> = fim (leste).
        /// </summary>
        public Vector2 AberturaDoSalao { get; }

        /// <summary>Os seis corredores com carrinho, de oeste para leste.</summary>
        public IReadOnlyList<Corredor> Corredores => _corredores;

        /// <summary>Onde o Carniça começa: no corredor entre os balcões de Ofertas.</summary>
        public Vector2 Inicio { get; }

        /// <summary>Onde fica o café.</summary>
        public Vector2 Cafe { get; }

        /// <summary>
        /// As peças sólidas alinhadas aos eixos, no salão e no fundo (hortifrúti, gôndolas e pontas, balcões, caixas e o
        /// que fica em frente a eles, geladeiras e prateleira da parede). As bancadas de pães são giradas e ficam em
        /// <see cref="BancadasDePaes"/>.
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
            }
        }

        /// <summary>
        /// Onde os itens novos de cada onda são sorteados: o salão, com a folga das paredes e do vão. A faixa estreita em
        /// frente à entrada e todo o piso do outro lado do vão ficam de fora.
        /// </summary>
        public Retangulo AreaDosItensNovos => Retangulo.PelosCantos(
            new Vector2(-MetadeDaLargura + FolgaDosItensNovos, ZDaFrenteNasLaterais + FolgaDosItensNovos),
            new Vector2(MetadeDaLargura - FolgaDosItensNovos, ZDoInicioDoVao - FolgaDosItensNovos));

        /// <summary>
        /// Áreas sem itens novos, além do vão: as peças e a área bônus. As bancadas de pães são giradas: entra o
        /// retângulo que envolve cada uma.
        /// </summary>
        public IReadOnlyList<Retangulo> AreasSemItensNovos
        {
            get
            {
                var areas = new List<Retangulo>(Obstaculos);
                foreach (var paes in _bancadasDePaes) areas.Add(paes.Envolvente);
                areas.Add(AreaBonus);
                return areas;
            }
        }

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
            // O contorno não é convexo (o fundo é mais estreito que o salão): a distância é a do lado mais próximo, e o
            // sinal vem do teste do raio (quantas vezes uma semirreta para leste cruza o contorno).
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

        /// <summary>Indica se há piso no ponto: dentro das paredes e fora do vão.</summary>
        public bool TemPiso(Vector2 ponto) => DentroDasParedes(ponto) && !Vao.Contem(ponto);
    }
}
