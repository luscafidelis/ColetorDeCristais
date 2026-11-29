using System;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>
    /// Distância da câmera para cada tamanho do personagem, em C# puro: cresce por igual do tamanho inicial ao final e
    /// não muda fora dessa faixa. Imutável e validada.
    /// </summary>
    public readonly struct ZoomDaCamera
    {
        /// <summary>Cria o zoom.</summary>
        /// <param name="distanciaInicial">Distância até o tamanho inicial, em metros (maior que zero).</param>
        /// <param name="distanciaMaxima">Distância a partir do tamanho final, em metros (pelo menos a inicial).</param>
        /// <param name="tamanhoInicial">Tamanho em que a câmera começa a se afastar (zero ou mais).</param>
        /// <param name="tamanhoFinal">Tamanho em que ela para de se afastar (maior que o inicial).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public ZoomDaCamera(float distanciaInicial, float distanciaMaxima, float tamanhoInicial, float tamanhoFinal)
        {
            if (!(distanciaInicial > 0f) || float.IsInfinity(distanciaInicial))
            {
                throw new ArgumentException("A distância inicial precisa ser finita e maior que zero.", nameof(distanciaInicial));
            }

            if (!(distanciaMaxima >= distanciaInicial) || float.IsInfinity(distanciaMaxima))
            {
                throw new ArgumentException("A distância máxima precisa ser finita e pelo menos igual à inicial.", nameof(distanciaMaxima));
            }

            if (!(tamanhoInicial >= 0f) || float.IsInfinity(tamanhoInicial))
            {
                throw new ArgumentException("O tamanho inicial precisa ser finito e não negativo.", nameof(tamanhoInicial));
            }

            if (!(tamanhoFinal > tamanhoInicial) || float.IsInfinity(tamanhoFinal))
            {
                throw new ArgumentException("O tamanho final precisa ser finito e maior que o inicial.", nameof(tamanhoFinal));
            }

            DistanciaInicial = distanciaInicial;
            DistanciaMaxima = distanciaMaxima;
            TamanhoInicial = tamanhoInicial;
            TamanhoFinal = tamanhoFinal;
        }

        /// <summary>Distância até o tamanho inicial.</summary>
        public float DistanciaInicial { get; }

        /// <summary>Distância a partir do tamanho final.</summary>
        public float DistanciaMaxima { get; }

        /// <summary>Tamanho em que a câmera começa a se afastar.</summary>
        public float TamanhoInicial { get; }

        /// <summary>Tamanho em que ela para de se afastar.</summary>
        public float TamanhoFinal { get; }

        /// <summary>Distância da câmera, em metros, para um tamanho do personagem.</summary>
        /// <param name="tamanho">O tamanho.</param>
        public float Distancia(float tamanho)
        {
            var fracao = (tamanho - TamanhoInicial) / (TamanhoFinal - TamanhoInicial);
            return DistanciaInicial + (DistanciaMaxima - DistanciaInicial) * Math.Max(0f, Math.Min(1f, fracao));
        }
    }
}
