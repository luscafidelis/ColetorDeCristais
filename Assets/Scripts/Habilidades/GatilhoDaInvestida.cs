using System;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Decide, em C# puro, quando o botão dispara a investida e quanto ela está carregada.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Sem poder carregar, dispara ao apertar.</item>
    /// <item>Podendo carregar, apertar começa a carga, que cresce de 0 a 1 enquanto o botão fica apertado e para no
    /// máximo. A investida sai ao soltar.</item>
    /// <item>Com a entrada bloqueada (jogo pausado), nada muda: a carga fica guardada. Se o botão for solto durante o
    /// bloqueio, a carga é descartada depois, sem disparar.</item>
    /// </list>
    /// </remarks>
    public sealed class GatilhoDaInvestida
    {
        private bool _esteveBloqueado;

        /// <summary>Indica se o botão está sendo segurado para carregar.</summary>
        public bool Carregando { get; private set; }

        /// <summary>Quanto está carregado, de 0 a 1. Depois de um disparo, é a carga dele, até a próxima.</summary>
        public float Carga { get; private set; }

        /// <summary>
        /// Bônus da carga cheia, usado na distância e no dano: <c>1 - 1/(1 + quantidade)</c>. Com 1, 2 e 3 itens:
        /// +50%, +67% e +75%. Nunca chega a +100%.
        /// </summary>
        /// <param name="quantidade">Quantos itens de carga o personagem tem; zero ou menos não dá bônus.</param>
        public static float BonusMaximo(float quantidade) => quantidade > 0f ? 1f - 1f / (1f + quantidade) : 0f;

        /// <summary>
        /// Bônus de uma carga, usado na distância e no dano: a parte carregada do <see cref="BonusMaximo"/>.
        /// </summary>
        /// <param name="carga">Quanto está carregado; abaixo de 0 conta como 0, e acima de 1, como 1.</param>
        /// <param name="quantidade">Quantos itens de carga o personagem tem; zero ou menos não dá bônus.</param>
        public static float Bonus(float carga, float quantidade) =>
            Math.Max(0f, Math.Min(1f, carga)) * BonusMaximo(quantidade);

        /// <summary>Atualiza com o estado do botão neste quadro.</summary>
        /// <param name="apertou">Se o botão foi apertado neste quadro.</param>
        /// <param name="segurando">Se o botão está apertado agora.</param>
        /// <param name="bloqueado">Se a entrada está bloqueada.</param>
        /// <param name="podeCarregar">Se apertar agora começa uma carga, em vez de disparar.</param>
        /// <param name="deltaTempo">Segundos desde o último quadro (zero ou mais).</param>
        /// <param name="tempoDeCarga">Segundos até a carga cheia (zero ou menos carrega na hora).</param>
        /// <returns><c>true</c> se a investida deve sair agora, com a <see cref="Carga"/> atual.</returns>
        /// <exception cref="ArgumentException">Se o tempo do quadro for negativo ou se algum tempo não for finito.</exception>
        public bool Atualizar(bool apertou, bool segurando, bool bloqueado, bool podeCarregar, float deltaTempo, float tempoDeCarga)
        {
            if (!Finito(deltaTempo) || deltaTempo < 0f || !Finito(tempoDeCarga))
            {
                throw new ArgumentException("Os tempos precisam ser finitos, e o do quadro, não negativo.");
            }

            if (bloqueado)
            {
                _esteveBloqueado = true;
                return false;
            }

            var voltouAgora = _esteveBloqueado;
            _esteveBloqueado = false;
            if (Carregando)
            {
                if (segurando)
                {
                    Carga = tempoDeCarga > 0f ? Math.Min(1f, Carga + deltaTempo / tempoDeCarga) : 1f;
                    return false;
                }

                if (voltouAgora)
                {
                    Cancelar();
                    return false;
                }

                Carregando = false;
                return true;
            }

            if (!apertou)
            {
                return false;
            }

            Carga = 0f;
            Carregando = podeCarregar;
            return !podeCarregar;
        }

        /// <summary>Descarta a carga sem disparar (ex.: o personagem levou uma batida).</summary>
        public void Cancelar()
        {
            Carregando = false;
            Carga = 0f;
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
