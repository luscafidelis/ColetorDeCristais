using System;
using ColetorDeCristais.Interface;
using UnityEngine;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// O lugar de um cartaz de parede na planta, em C# puro: em pé, na frente de uma parede, reto ou torto. Quando dois
    /// se sobrepõem, a camada diz qual fica na frente. As medidas ficam em <see cref="MedidasDoCartazDeParede"/>.
    /// </summary>
    public readonly struct LugarDoCartaz
    {
        /// <summary>Calcula o lugar de um cartaz.</summary>
        /// <param name="naParede">O ponto da parede, no chão, na direção do meio do cartaz.</param>
        /// <param name="frente">Para onde o cartaz fica virado, no chão: o lado de dentro da parede.</param>
        /// <param name="alturaMinima">Altura do ponto mais baixo do cartaz.</param>
        /// <param name="inclinacao">
        /// Quanto o cartaz fica torto, em graus. Positivo, o topo vai para a direita de quem olha para ele.
        /// </param>
        /// <param name="escala">Tamanho em relação aos outros cartazes (1 = o normal).</param>
        /// <param name="camada">0 para o mais perto da parede; a camada 1 fica na frente dele.</param>
        /// <exception cref="ArgumentException">
        /// Se a direção for zero, se a camada for negativa ou se a inclinação ou a escala estiver fora da faixa.
        /// </exception>
        public LugarDoCartaz(Vector2 naParede, Vector2 frente, float alturaMinima, float inclinacao = 0f, float escala = 1f,
            int camada = 0)
        {
            if (!(frente.sqrMagnitude > 0f))
            {
                throw new ArgumentException("O cartaz precisa ficar virado para algum lado.", nameof(frente));
            }

            var paraDentro = frente.normalized;
            var direita = new Vector2(-paraDentro.y, paraDentro.x);
            var noChao = naParede + paraDentro * MedidasDoCartazDeParede.DistanciaDaCamada(camada)
                - direita * MedidasDoCartazDeParede.DeslocamentoDoMeio(inclinacao, escala);
            Posicao = new Vector3(noChao.x, MedidasDoCartazDeParede.AlturaDaBase(alturaMinima, inclinacao, escala), noChao.y);

            // Sem giro, a frente do cartaz fica para o sul (-Z).
            Giro = Mathf.Atan2(-paraDentro.x, -paraDentro.y) * Mathf.Rad2Deg;
            Inclinacao = inclinacao;
            Escala = escala;
            Camada = camada;
        }

        /// <summary>O meio da base do cartaz.</summary>
        public Vector3 Posicao { get; }

        /// <summary>O giro em Y, em graus: com 0, o cartaz fica virado para o sul.</summary>
        public float Giro { get; }

        /// <summary>Quanto o cartaz fica torto, em graus.</summary>
        public float Inclinacao { get; }

        /// <summary>Tamanho em relação aos outros cartazes.</summary>
        public float Escala { get; }

        /// <summary>A camada: 0 para o mais perto da parede; a camada 1 fica na frente dele.</summary>
        public int Camada { get; }

        /// <summary>A rotação do cartaz.</summary>
        public Quaternion Rotacao => Quaternion.Euler(0f, Giro, -Inclinacao);

        /// <summary>Os 4 cantos do cartaz: os dois de baixo e os dois de cima.</summary>
        public Vector3[] Cantos()
        {
            var paraOLado = Rotacao * Vector3.right * (MedidasDoCartazDeParede.Largura * Escala * 0.5f);
            var paraCima = Rotacao * Vector3.up * (MedidasDoCartazDeParede.Altura * Escala);
            return new[]
            {
                Posicao - paraOLado, Posicao + paraOLado, Posicao + paraOLado + paraCima, Posicao - paraOLado + paraCima,
            };
        }
    }
}
