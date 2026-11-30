using System;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Medidas dos cartazes das paredes, em C# puro, em metros e graus. O cartaz fica em pé, encostado na parede, reto ou
    /// torto.
    /// </summary>
    public static class MedidasDoCartazDeParede
    {
        /// <summary>Largura do desenho, em unidades do Canvas.</summary>
        public const float LarguraDoDesenho = 130f;

        /// <summary>Altura do desenho, em unidades do Canvas.</summary>
        public const float AlturaDoDesenho = 240f;

        /// <summary>Largura do cartaz.</summary>
        public const float Largura = 0.56f;

        /// <summary>Unidades do Canvas por metro.</summary>
        public const float UnidadesPorMetro = LarguraDoDesenho / Largura;

        /// <summary>Altura do cartaz, na proporção do desenho (cerca de 1,03 m).</summary>
        public const float Altura = AlturaDoDesenho / UnidadesPorMetro;

        /// <summary>Altura das paredes da Kenney.</summary>
        public const float AlturaDaParede = 1f;

        /// <summary>Espaço entre o cartaz e a parede, para um não atravessar o outro.</summary>
        public const float DistanciaDaParede = 0.06f;

        /// <summary>Espaço entre o ponto mais baixo do cartaz e o que está embaixo dele (o chão ou uma peça).</summary>
        public const float FolgaEmbaixo = 0.02f;

        /// <summary>
        /// Altura do meio da base para o ponto mais baixo do cartaz ficar na altura dada. Num cartaz torto, um dos cantos
        /// de baixo desce, e a base precisa subir o mesmo tanto.
        /// </summary>
        /// <param name="alturaMinima">Altura do ponto mais baixo.</param>
        /// <param name="inclinacao">Quanto o cartaz fica torto, em graus, entre -90 e 90 (sem chegar neles).</param>
        /// <param name="escala">Tamanho em relação ao normal (maior que zero).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static float AlturaDaBase(float alturaMinima, float inclinacao, float escala)
        {
            if (float.IsNaN(alturaMinima) || float.IsInfinity(alturaMinima))
            {
                throw new ArgumentException("A altura precisa ser finita.", nameof(alturaMinima));
            }

            return alturaMinima + Largura * escala * 0.5f * Math.Abs(Seno(inclinacao, escala));
        }

        /// <summary>
        /// Quanto o meio do cartaz fica para a direita do meio da base, para quem olha para ele. É zero num cartaz reto.
        /// </summary>
        /// <param name="inclinacao">Quanto o cartaz fica torto, em graus, entre -90 e 90 (sem chegar neles).</param>
        /// <param name="escala">Tamanho em relação ao normal (maior que zero).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static float DeslocamentoDoMeio(float inclinacao, float escala) =>
            Altura * escala * 0.5f * Seno(inclinacao, escala);

        /// <summary>
        /// Escala para um cartaz reto caber entre duas alturas: 1 se couber no tamanho normal, menos se não.
        /// </summary>
        /// <param name="baixo">A altura de baixo.</param>
        /// <param name="cima">A altura de cima, maior que a de baixo.</param>
        /// <exception cref="ArgumentException">Se não houver espaço entre as alturas ou se ele não for finito.</exception>
        public static float EscalaEntre(float baixo, float cima)
        {
            var espaco = cima - baixo;
            if (float.IsNaN(espaco) || float.IsInfinity(espaco) || espaco <= 0f)
            {
                throw new ArgumentException($"Não há espaço para o cartaz entre {baixo} e {cima}.", nameof(cima));
            }

            return Math.Min(1f, espaco / Altura);
        }

        private static float Seno(float inclinacao, float escala)
        {
            if (float.IsNaN(inclinacao) || inclinacao <= -90f || inclinacao >= 90f)
            {
                throw new ArgumentException("A inclinação precisa ficar entre -90 e 90 graus.", nameof(inclinacao));
            }

            if (float.IsNaN(escala) || float.IsInfinity(escala) || escala <= 0f)
            {
                throw new ArgumentException("A escala precisa ser finita e maior que zero.", nameof(escala));
            }

            return (float)Math.Sin(inclinacao * Math.PI / 180.0);
        }

        /// <summary>
        /// Centros, em x, de cartazes espalhados por igual num trecho de parede, com os das pontas encostados no começo e
        /// no fim dele. Um cartaz só fica no meio.
        /// </summary>
        /// <param name="inicio">Começo do trecho, em x.</param>
        /// <param name="fim">Fim do trecho, em x.</param>
        /// <param name="quantidade">Quantos cartazes (pelo menos 1).</param>
        /// <exception cref="ArgumentException">Se não houver cartazes ou se eles não couberem no trecho.</exception>
        public static float[] Espalhar(float inicio, float fim, int quantidade)
        {
            if (quantidade < 1)
            {
                throw new ArgumentException("O trecho precisa de pelo menos um cartaz.", nameof(quantidade));
            }

            var sobra = fim - inicio - quantidade * Largura;
            if (float.IsNaN(sobra) || float.IsInfinity(sobra) || sobra < 0f)
            {
                throw new ArgumentException($"{quantidade} cartazes não cabem de {inicio} a {fim}.", nameof(quantidade));
            }

            var centros = new float[quantidade];
            for (var i = 0; i < quantidade; i++)
            {
                centros[i] = quantidade == 1
                    ? (inicio + fim) * 0.5f
                    : Mathf.Lerp(inicio + Largura * 0.5f, fim - Largura * 0.5f, i / (quantidade - 1f));
            }

            return centros;
        }
    }
}
