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
        public const float Largura = 0.45f;

        /// <summary>Unidades do Canvas por metro.</summary>
        public const float UnidadesPorMetro = LarguraDoDesenho / Largura;

        /// <summary>Altura do cartaz, na proporção do desenho (cerca de 0,83 m).</summary>
        public const float Altura = AlturaDoDesenho / UnidadesPorMetro;

        /// <summary>Altura das paredes da Kenney.</summary>
        public const float AlturaDaParede = 1f;

        /// <summary>
        /// Espaço entre a parede e o cartaz mais perto dela. É maior que os 6,3 cm que as colunas avançam, para o cartaz
        /// poder passar na frente de uma.
        /// </summary>
        public const float DistanciaDaParede = 0.08f;

        /// <summary>Espaço entre as camadas, para um cartaz ficar na frente do outro sem atravessá-lo.</summary>
        public const float DistanciaEntreCamadas = 0.02f;

        /// <summary>Espaço entre o ponto mais baixo do cartaz e a peça que está embaixo dele.</summary>
        public const float FolgaEmbaixo = 0.05f;

        /// <summary>Distância entre a parede e um cartaz da camada dada.</summary>
        /// <param name="camada">0 para o mais perto da parede; a camada 1 fica na frente dele.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se a camada for negativa.</exception>
        public static float DistanciaDaCamada(int camada)
        {
            if (camada < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(camada), "A camada não pode ser negativa.");
            }

            return DistanciaDaParede + DistanciaEntreCamadas * camada;
        }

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
        /// Altura que o cartaz ocupa na parede, do canto mais baixo ao mais alto. Num cartaz torto, a largura também conta.
        /// </summary>
        /// <param name="inclinacao">Quanto o cartaz fica torto, em graus, entre -90 e 90 (sem chegar neles).</param>
        /// <param name="escala">Tamanho em relação ao normal (maior que zero).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static float AlturaOcupada(float inclinacao, float escala)
        {
            var seno = Math.Abs(Seno(inclinacao, escala));
            return escala * (Altura * (float)Math.Cos(inclinacao * Math.PI / 180.0) + Largura * seno);
        }

        /// <summary>
        /// Escala para um cartaz caber entre duas alturas: 1 se couber no tamanho normal, menos se não.
        /// </summary>
        /// <param name="baixo">A altura de baixo.</param>
        /// <param name="cima">A altura de cima, maior que a de baixo.</param>
        /// <param name="inclinacao">Quanto o cartaz fica torto, em graus, entre -90 e 90 (sem chegar neles).</param>
        /// <exception cref="ArgumentException">
        /// Se não houver espaço entre as alturas, se ele não for finito ou se a inclinação estiver fora da faixa.
        /// </exception>
        public static float EscalaEntre(float baixo, float cima, float inclinacao = 0f)
        {
            var espaco = cima - baixo;
            if (float.IsNaN(espaco) || float.IsInfinity(espaco) || espaco <= 0f)
            {
                throw new ArgumentException($"Não há espaço para o cartaz entre {baixo} e {cima}.", nameof(cima));
            }

            return Math.Min(1f, espaco / AlturaOcupada(inclinacao, 1f));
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
