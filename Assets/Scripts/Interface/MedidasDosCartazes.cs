using System;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Medidas da tela de ofertas, em C# puro, em unidades de referência (tela de 1080 de altura).
    /// </summary>
    public static class MedidasDosCartazes
    {
        /// <summary>Altura da tela, em unidades de referência.</summary>
        public const float AlturaDaTela = 1080f;

        /// <summary>Altura da faixa do título, no topo da tela.</summary>
        public const float AlturaDoTitulo = 150f;

        /// <summary>Altura livre embaixo, para o nível e a barra de experiência da HUD continuarem visíveis.</summary>
        public const float AlturaDaHud = 136f;

        /// <summary>Menor espaço entre o cartaz selecionado e o título ou a HUD.</summary>
        public const float Folga = 10f;

        /// <summary>Posição y do centro da fileira, em relação ao meio da tela: o meio da área livre.</summary>
        public const float PosicaoY = (AlturaDaHud - AlturaDoTitulo) * 0.5f;

        /// <summary>Largura de um cartaz.</summary>
        public const float Largura = 410f;

        /// <summary>Altura de um cartaz.</summary>
        public const float Altura = 760f;

        /// <summary>Altura do cartaz da tela de pausa: o mesmo cartaz, sem a tecla.</summary>
        public const float AlturaDosDetalhes = 724f;

        /// <summary>Altura do cartaz lateral de item novo.</summary>
        public const float AlturaDoAviso = 704f;

        /// <summary>Espaço entre os cartazes.</summary>
        public const float Espaco = 45f;

        /// <summary>Menor espaço entre os cartazes e os lados da tela, com o cartaz da ponta selecionado.</summary>
        public const float Margem = 20f;

        /// <summary>Quanto o cartaz selecionado cresce (1,06 = 6% maior).</summary>
        public const float EscalaSelecionado = 1.06f;

        /// <summary>Inclinação do cartaz selecionado, em graus.</summary>
        public const float InclinacaoSelecionado = 2f;

        /// <summary>Largura da borda branca do cartaz selecionado.</summary>
        public const float Borda = 8f;

        /// <summary>Segundos, em tempo real, em que a tela ignora os comandos depois de aparecer.</summary>
        public const float EsperaDeEntrada = 0.4f;

        /// <summary>Posição x do centro de um cartaz, em relação ao meio da fileira.</summary>
        /// <param name="indice">Posição do cartaz, da esquerda para a direita, a partir de zero.</param>
        /// <param name="quantidade">Quantos cartazes a fileira tem.</param>
        /// <exception cref="ArgumentException">Se o índice não existir na fileira.</exception>
        public static float PosicaoX(int indice, int quantidade)
        {
            if (indice < 0 || indice >= quantidade)
            {
                throw new ArgumentException("O índice precisa estar na fileira.", nameof(indice));
            }

            return (indice - (quantidade - 1) * 0.5f) * (Largura + Espaco);
        }

        /// <summary>
        /// Metade da largura que um cartaz selecionado ocupa, com a borda, o crescimento e a inclinação.
        /// </summary>
        public static float MeiaLarguraSelecionado() => MetadeInclinada(Largura, Altura);

        /// <summary>Metade da altura que um cartaz selecionado ocupa, com a borda, o crescimento e a inclinação.</summary>
        public static float MeiaAlturaSelecionado() => MetadeInclinada(Altura, Largura);

        /// <summary>
        /// Escala da fileira para ela caber nos lados da tela e entre o título e a HUD, com qualquer cartaz selecionado:
        /// 1 se couber, menos se não.
        /// </summary>
        /// <param name="larguraDaTela">Largura da tela, em unidades de referência (maior que zero).</param>
        /// <param name="quantidade">Quantos cartazes a fileira tem (pelo menos 1).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static float Escala(float larguraDaTela, int quantidade)
        {
            if (float.IsNaN(larguraDaTela) || float.IsInfinity(larguraDaTela) || larguraDaTela <= 0f)
            {
                throw new ArgumentException("A largura da tela precisa ser finita e maior que zero.", nameof(larguraDaTela));
            }

            if (quantidade < 1)
            {
                throw new ArgumentException("A fileira precisa de pelo menos um cartaz.", nameof(quantidade));
            }

            var necessaria = 2f * (PosicaoX(quantidade - 1, quantidade) + MeiaLarguraSelecionado() + Margem);
            var pelaAltura = (AlturaDaTela - AlturaDoTitulo - AlturaDaHud - 2f * Folga) / (2f * MeiaAlturaSelecionado());
            return Math.Min(1f, Math.Min(pelaAltura, larguraDaTela / necessaria));
        }

        /// <summary>Indica se a tela já aceita comandos.</summary>
        /// <param name="mostradaEm">Quando ela apareceu, em segundos de tempo real.</param>
        /// <param name="agora">O tempo real de agora.</param>
        public static bool AceitaComandos(float mostradaEm, float agora) => agora - mostradaEm >= EsperaDeEntrada;

        // Metade de um lado do retângulo que envolve o cartaz selecionado, que está inclinado.
        private static float MetadeInclinada(float lado, float outroLado)
        {
            var angulo = InclinacaoSelecionado * Math.PI / 180.0;
            return (float)(((lado + 2f * Borda) * Math.Cos(angulo) + (outroLado + 2f * Borda) * Math.Sin(angulo))
                * EscalaSelecionado * 0.5);
        }
    }
}
