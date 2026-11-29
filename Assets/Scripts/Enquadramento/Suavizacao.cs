using System;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>Contas dos movimentos suaves da câmera, em C# puro.</summary>
    public static class Suavizacao
    {
        /// <summary>
        /// Quanto da distância até um alvo percorrer num quadro, de 0 a 1. Com o alvo parado, o resultado não depende da
        /// taxa de quadros: a cada <paramref name="tempo"/>, a distância cai para cerca de 37%.
        /// </summary>
        /// <param name="tempo">Tempo da aproximação, em segundos (zero ou menos: chega na hora).</param>
        /// <param name="deltaTempo">Segundos do quadro (zero ou menos: não anda).</param>
        public static float Fracao(float tempo, float deltaTempo)
        {
            if (deltaTempo <= 0f)
            {
                return 0f;
            }

            return tempo <= 0f ? 1f : 1f - (float)Math.Exp(-deltaTempo / tempo);
        }

        /// <summary>Anda o progresso de uma transição, de 0 (desligada) a 1 (ligada), em velocidade constante.</summary>
        /// <param name="progresso">O progresso atual.</param>
        /// <param name="ligada">Para onde ele anda: 1 se ligada, 0 se não.</param>
        /// <param name="duracao">Duração da transição inteira, em segundos (zero ou menos: muda na hora).</param>
        /// <param name="deltaTempo">Segundos do quadro (zero ou menos: não anda).</param>
        public static float Andar(float progresso, bool ligada, float duracao, float deltaTempo)
        {
            if (deltaTempo <= 0f)
            {
                return progresso;
            }

            var passo = duracao <= 0f ? 1f : deltaTempo / duracao;
            return Math.Max(0f, Math.Min(1f, progresso + (ligada ? passo : -passo)));
        }

        /// <summary>Curva de uma transição: começa e termina devagar.</summary>
        /// <param name="progresso">O progresso (valores fora de 0 a 1 contam como o mais próximo).</param>
        public static float Curva(float progresso)
        {
            var p = Math.Max(0f, Math.Min(1f, progresso));
            return p * p * (3f - 2f * p);
        }
    }
}
