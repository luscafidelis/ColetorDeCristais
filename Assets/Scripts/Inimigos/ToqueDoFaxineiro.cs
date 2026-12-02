using System;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// As regras do toque entre o faxineiro e o Carniça, em C# puro: quando encostam, para onde o Carniça é jogado e o que
    /// acontece.
    /// </summary>
    /// <remarks>
    /// As distâncias são medidas no chão (x = X, y = Z do mundo), entre as bordas das duas cápsulas.
    /// </remarks>
    public static class ToqueDoFaxineiro
    {
        /// <summary>
        /// Tolerância na comparação com o tamanho para comer: as somas de frações (1/6, 1/8...) podem ficar um pouco
        /// abaixo do valor exato.
        /// </summary>
        public const float ToleranciaDoTamanho = 0.0001f;

        /// <summary>Espaço entre as bordas das duas cápsulas, no chão (negativo se uma entrou na outra).</summary>
        /// <exception cref="ArgumentException">Se um raio for negativo ou algum valor não for finito.</exception>
        public static float Folga(Vector2 faxineiro, float raioDoFaxineiro, Vector2 jogador, float raioDoJogador)
        {
            ConferirPonto(faxineiro, nameof(faxineiro));
            ConferirPonto(jogador, nameof(jogador));
            ConferirNaoNegativo(raioDoFaxineiro, nameof(raioDoFaxineiro));
            ConferirNaoNegativo(raioDoJogador, nameof(raioDoJogador));
            return Vector2.Distance(faxineiro, jogador) - raioDoFaxineiro - raioDoJogador;
        }

        /// <summary>Indica se a folga já conta como toque.</summary>
        /// <param name="folga">Espaço entre as bordas (de <see cref="Folga"/>).</param>
        /// <param name="alcance">Maior folga que ainda conta como toque (finito e não negativo).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static bool Encostou(float folga, float alcance)
        {
            if (float.IsNaN(folga) || float.IsInfinity(folga))
            {
                throw new ArgumentException("A folga precisa ser finita.", nameof(folga));
            }

            ConferirNaoNegativo(alcance, nameof(alcance));
            return folga <= alcance;
        }

        /// <summary>
        /// Para onde o Carniça é jogado: para longe do faxineiro, no chão. Com os dois no mesmo ponto, vai no sentido da
        /// ronda.
        /// </summary>
        /// <param name="faxineiro">Centro do faxineiro no chão.</param>
        /// <param name="jogador">Centro do Carniça no chão.</param>
        /// <param name="sentido">Sentido da ronda (+1 leste, −1 oeste).</param>
        /// <returns>Uma direção de comprimento 1.</returns>
        public static Vector2 DirecaoDoTranco(Vector2 faxineiro, Vector2 jogador, int sentido)
        {
            ConferirPonto(faxineiro, nameof(faxineiro));
            ConferirPonto(jogador, nameof(jogador));
            var diferenca = jogador - faxineiro;
            return diferenca.sqrMagnitude > 1e-8f ? diferenca.normalized : new Vector2(sentido >= 0 ? 1f : -1f, 0f);
        }

        /// <summary>
        /// Indica se o faxineiro está andando na direção do Carniça: só então o contato vai para as regras do Bote como um
        /// inimigo que anda até o personagem. Os contatos do próprio avanço do Bote já são tratados por ele.
        /// </summary>
        /// <param name="deslocamento">Quanto ele andou em x neste quadro (com sinal).</param>
        /// <param name="faxineiro">Centro do faxineiro no chão.</param>
        /// <param name="jogador">Centro do Carniça no chão.</param>
        public static bool AndaParaOJogador(float deslocamento, Vector2 faxineiro, Vector2 jogador) =>
            deslocamento * (jogador.x - faxineiro.x) > 0f;

        /// <summary>Escolhe o que o toque faz.</summary>
        /// <param name="encostou">Se encostaram (de <see cref="Encostou"/>).</param>
        /// <param name="emBote">Se o Carniça está num Bote.</param>
        /// <param name="tratadoPeloBote">Se as regras do Bote já trataram o contato (o Bote acertou, ricocheteou ou foi
        /// segurado).</param>
        /// <param name="tamanhoDoJogador">Tamanho atual do Carniça.</param>
        /// <param name="tamanhoParaComer">Menor tamanho que come o faxineiro só de encostar (maior que zero; infinito
        /// nunca come).</param>
        /// <returns><see cref="ReacaoAoToque.Comer"/> se o Carniça for grande o bastante, mesmo num Bote;
        /// <see cref="ReacaoAoToque.Bater"/> fora de um Bote; senão, <see cref="ReacaoAoToque.Nenhuma"/>.</returns>
        /// <exception cref="ArgumentException">Se um tamanho estiver fora da faixa.</exception>
        public static ReacaoAoToque Escolher(bool encostou, bool emBote, bool tratadoPeloBote, float tamanhoDoJogador,
            float tamanhoParaComer)
        {
            if (float.IsNaN(tamanhoDoJogador) || float.IsInfinity(tamanhoDoJogador) || tamanhoDoJogador < 0f)
            {
                throw new ArgumentException("O tamanho do jogador precisa ser finito e não negativo.", nameof(tamanhoDoJogador));
            }

            if (float.IsNaN(tamanhoParaComer) || tamanhoParaComer <= 0f)
            {
                throw new ArgumentException("O tamanho para comer precisa ser maior que zero.", nameof(tamanhoParaComer));
            }

            if (!encostou || tratadoPeloBote)
            {
                return ReacaoAoToque.Nenhuma;
            }

            if (tamanhoDoJogador + ToleranciaDoTamanho >= tamanhoParaComer)
            {
                return ReacaoAoToque.Comer;
            }

            return emBote ? ReacaoAoToque.Nenhuma : ReacaoAoToque.Bater;
        }

        private static void ConferirPonto(Vector2 ponto, string nome)
        {
            if (float.IsNaN(ponto.x) || float.IsInfinity(ponto.x) || float.IsNaN(ponto.y) || float.IsInfinity(ponto.y))
            {
                throw new ArgumentException("O ponto precisa ser finito.", nome);
            }
        }

        private static void ConferirNaoNegativo(float valor, string nome)
        {
            if (float.IsNaN(valor) || float.IsInfinity(valor) || valor < 0f)
            {
                throw new ArgumentException("O valor precisa ser finito e não negativo.", nome);
            }
        }
    }
}
