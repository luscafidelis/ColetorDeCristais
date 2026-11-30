using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Nivel
{
    /// <summary>
    /// Segredo das peças do mercado (prateleiras, geladeiras, freezers, bancadas...), em C# puro: uma investida contra
    /// a peça derruba um produto, uma vez só.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Só a investida derruba; encostar andando não faz nada.</item>
    /// <item>Cada peça derruba uma vez (<see cref="Derrubou"/>). Se não houver onde o produto cair, a peça não é gasta:
    /// <see cref="PodeDerrubar"/> só consulta, e <see cref="TentarDerrubar"/> vem depois de achar o lugar.</item>
    /// <item>O produto cai na frente da face que o personagem bateu, para o lado
    /// (<see cref="PosicaoDoProduto(Retangulo, float, Vector2, float, float)"/>), para não ser coletado na hora sem o
    /// jogador ver, e só num lugar livre (<see cref="TentarEscolherLugar"/>).</item>
    /// </list>
    /// </remarks>
    public class EstadoDaPrateleira
    {
        // Distâncias para o lado tentadas, em relação ao deslocamento do nível (com 1,5 m: 1,5, 1,2 e 0,9 m).
        private static readonly float[] MultiplicadoresDoDeslocamento = { 1f, 0.8f, 0.6f };

        /// <summary>Indica se a peça já derrubou o produto dela.</summary>
        public bool Derrubou { get; private set; }

        /// <summary>Indica se uma batida agora derrubaria o produto. Só consulta: não muda nada.</summary>
        /// <param name="emInvestida">Se a batida aconteceu durante uma investida.</param>
        public bool PodeDerrubar(bool emInvestida) => emInvestida && !Derrubou;

        /// <summary>Registra uma batida. Derruba só na primeira batida durante uma investida.</summary>
        /// <param name="emInvestida">Se a batida aconteceu durante uma investida.</param>
        /// <returns><c>true</c> se o produto deve cair agora.</returns>
        public bool TentarDerrubar(bool emInvestida)
        {
            if (!PodeDerrubar(emInvestida))
            {
                return false;
            }

            Derrubou = true;
            return true;
        }

        /// <summary>A altura de onde o produto sai: o alto da peça ou, sem a altura dela, o topo da colisão.</summary>
        /// <param name="baseDaColisao">Altura da base da colisão no mundo.</param>
        /// <param name="topoDaColisao">Altura do topo da colisão no mundo.</param>
        /// <param name="alturaDaPeca">Altura da peça, a partir da base. Com zero ou menos, vale o topo da colisão.</param>
        public static float AlturaDaSaida(float baseDaColisao, float topoDaColisao, float alturaDaPeca) =>
            alturaDaPeca > 0f ? Mathf.Min(baseDaColisao + alturaDaPeca, topoDaColisao) : topoDaColisao;

        /// <summary>A lista de produtos de uma peça: a dela ou, se estiver vazia (ou nula), a do nível.</summary>
        /// <param name="daPeca">Produtos próprios da peça (pode ser nula).</param>
        /// <param name="doNivel">Produtos do nível, usados pelas peças sem lista própria.</param>
        public static IReadOnlyList<T> ListaDeProdutos<T>(IReadOnlyList<T> daPeca, IReadOnlyList<T> doNivel) =>
            daPeca != null && daPeca.Count > 0 ? daPeca : doNivel;

        /// <summary>Sorteia qual produto cai.</summary>
        /// <param name="quantidadeDeOpcoes">Quantos produtos existem.</param>
        /// <param name="sorteio">Gerador de números aleatórios.</param>
        /// <returns>Índice do produto, ou -1 se não houver opções.</returns>
        public static int SortearProduto(int quantidadeDeOpcoes, Random sorteio)
        {
            if (sorteio == null)
            {
                throw new ArgumentNullException(nameof(sorteio));
            }

            return quantidadeDeOpcoes <= 0 ? -1 : sorteio.Next(quantidadeDeOpcoes);
        }

        /// <summary>
        /// Onde o produto cai: na frente da face da prateleira mais perto do personagem, afastado dela, e deslocado
        /// para o lado ao longo da face.
        /// </summary>
        /// <param name="prateleira">Base da prateleira.</param>
        /// <param name="personagem">Centro do personagem no chão (x, z).</param>
        /// <param name="afastamento">Distância da face até o produto (zero ou mais).</param>
        /// <param name="deslocamentoLateral">Deslocamento ao longo da face (o sinal escolhe o lado).</param>
        /// <exception cref="ArgumentException">Se algum valor não for finito ou o afastamento for negativo.</exception>
        public static Vector2 PosicaoDoProduto(Retangulo prateleira, Vector2 personagem, float afastamento, float deslocamentoLateral)
        {
            if (!Finito(personagem.x) || !Finito(personagem.y) || !Finito(deslocamentoLateral))
            {
                throw new ArgumentException("A posição e o deslocamento precisam ser finitos.");
            }

            if (!Finito(afastamento) || afastamento < 0f)
            {
                throw new ArgumentException("O afastamento precisa ser finito e não negativo.", nameof(afastamento));
            }

            var normal = NormalDaFace(prateleira, personagem);
            var lateral = new Vector2(-normal.y, normal.x);
            var naFace = prateleira.PontoMaisProximo(personagem);
            // Com o personagem dentro da prateleira (não deveria acontecer), parte da face pela normal escolhida.
            if (prateleira.Contem(personagem))
            {
                var meio = prateleira.Tamanho * 0.5f;
                naFace = new Vector2(
                    normal.x != 0f ? prateleira.Centro.x + normal.x * meio.x : personagem.x,
                    normal.y != 0f ? prateleira.Centro.y + normal.y * meio.y : personagem.y);
            }

            return naFace + normal * afastamento + lateral * deslocamentoLateral;
        }

        /// <summary>
        /// Onde o produto cai quando a peça está girada: a mesma conta de
        /// <see cref="PosicaoDoProduto(Retangulo, Vector2, float, float)"/>, feita nos eixos da peça. Com giro 0, o
        /// resultado é o mesmo.
        /// </summary>
        /// <param name="peca">Base da peça antes do giro (o centro no mundo e o tamanho nos eixos dela).</param>
        /// <param name="giro">Giro da peça em torno do Y, em graus, como na Unity (positivo no sentido horário visto de cima).</param>
        /// <param name="personagem">Centro do personagem no chão (x, z).</param>
        /// <param name="afastamento">Distância da face até o produto (zero ou mais).</param>
        /// <param name="deslocamentoLateral">Deslocamento ao longo da face (o sinal escolhe o lado).</param>
        /// <exception cref="ArgumentException">Se algum valor não for finito ou o afastamento for negativo.</exception>
        public static Vector2 PosicaoDoProduto(Retangulo peca, float giro, Vector2 personagem, float afastamento,
            float deslocamentoLateral)
        {
            if (!Finito(giro))
            {
                throw new ArgumentException("O giro precisa ser finito.", nameof(giro));
            }

            if (giro == 0f)
            {
                return PosicaoDoProduto(peca, personagem, afastamento, deslocamentoLateral);
            }

            var nosEixosDaPeca = peca.Centro + Girar(personagem - peca.Centro, -giro);
            var produto = PosicaoDoProduto(peca, nosEixosDaPeca, afastamento, deslocamentoLateral);
            return peca.Centro + Girar(produto - peca.Centro, giro);
        }

        /// <summary>
        /// Escolhe onde o produto cai: o primeiro lugar livre entre o lado sorteado e o outro lado, na distância cheia e
        /// depois em distâncias menores (80% e 60%).
        /// </summary>
        /// <param name="peca">Base da peça antes do giro.</param>
        /// <param name="giro">Giro da peça em torno do Y, em graus.</param>
        /// <param name="personagem">Centro do personagem no chão (x, z).</param>
        /// <param name="afastamento">Distância da face até o produto (zero ou mais).</param>
        /// <param name="deslocamentoLateral">
        /// Deslocamento ao longo da face na distância cheia; o sinal é o lado sorteado, tentado primeiro.
        /// </param>
        /// <param name="livre">Diz se um lugar está livre.</param>
        /// <param name="lugar">O lugar escolhido (só vale se o método devolver <c>true</c>).</param>
        /// <returns><c>false</c> se nenhum lugar estiver livre.</returns>
        /// <exception cref="ArgumentNullException">Se <paramref name="livre"/> for nulo.</exception>
        /// <exception cref="ArgumentException">Se algum valor não for finito ou o afastamento for negativo.</exception>
        public static bool TentarEscolherLugar(Retangulo peca, float giro, Vector2 personagem, float afastamento,
            float deslocamentoLateral, Func<Vector2, bool> livre, out Vector2 lugar)
        {
            if (livre == null)
            {
                throw new ArgumentNullException(nameof(livre));
            }

            foreach (var multiplicador in MultiplicadoresDoDeslocamento)
            {
                for (var lado = 1; lado >= -1; lado -= 2)
                {
                    lugar = PosicaoDoProduto(peca, giro, personagem, afastamento, deslocamentoLateral * multiplicador * lado);
                    if (livre(lugar))
                    {
                        return true;
                    }
                }
            }

            lugar = default;
            return false;
        }

        /// <summary>
        /// Normal (para fora) da face da prateleira virada para o personagem: o eixo em que ele está mais longe
        /// do centro, proporcionalmente ao tamanho.
        /// </summary>
        public static Vector2 NormalDaFace(Retangulo prateleira, Vector2 personagem)
        {
            var relativo = personagem - prateleira.Centro;
            var meio = prateleira.Tamanho * 0.5f;
            var emX = meio.x > 0f ? Mathf.Abs(relativo.x) / meio.x : float.PositiveInfinity;
            var emZ = meio.y > 0f ? Mathf.Abs(relativo.y) / meio.y : float.PositiveInfinity;
            return emX >= emZ
                ? new Vector2(relativo.x >= 0f ? 1f : -1f, 0f)
                : new Vector2(0f, relativo.y >= 0f ? 1f : -1f);
        }

        // Gira um vetor do chão (x, z) como a rotação em Y da Unity: 90 graus levam o norte (+z) para o leste (+x).
        private static Vector2 Girar(Vector2 vetor, float graus)
        {
            var radianos = graus * Mathf.Deg2Rad;
            var seno = Mathf.Sin(radianos);
            var cosseno = Mathf.Cos(radianos);
            return new Vector2(vetor.x * cosseno + vetor.y * seno, vetor.y * cosseno - vetor.x * seno);
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
