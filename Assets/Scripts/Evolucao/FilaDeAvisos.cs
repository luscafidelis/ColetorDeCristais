using System;
using System.Collections.Generic;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Fila dos cartazes de item novo, em C# puro: mostra um de cada vez, em ordem, por <see cref="Duracao"/> segundos.
    /// Com outro esperando, o atual sai depois de <see cref="DuracaoComFila"/> segundos.
    /// </summary>
    public sealed class FilaDeAvisos
    {
        /// <summary>Segundos de cada cartaz na tela.</summary>
        public const float Duracao = 5f;

        /// <summary>Segundos de cada cartaz na tela, com outro esperando.</summary>
        public const float DuracaoComFila = 2.5f;

        private readonly Queue<OpcaoDeEvolucao> _esperando = new Queue<OpcaoDeEvolucao>();

        /// <summary>O cartaz na tela. Nulo se não houver nenhum.</summary>
        public OpcaoDeEvolucao Atual { get; private set; }

        /// <summary>Há quantos segundos o cartaz atual apareceu.</summary>
        public float Tempo { get; private set; }

        /// <summary>Quantos cartazes esperam a vez.</summary>
        public int Esperando => _esperando.Count;

        /// <summary>Põe um cartaz no fim da fila. Com a fila vazia, ele já aparece.</summary>
        /// <param name="cartaz">O cartaz.</param>
        /// <exception cref="ArgumentNullException">Se o cartaz for nulo.</exception>
        public void Adicionar(OpcaoDeEvolucao cartaz)
        {
            if (ReferenceEquals(cartaz, null))
            {
                throw new ArgumentNullException(nameof(cartaz));
            }

            _esperando.Enqueue(cartaz);
            if (ReferenceEquals(Atual, null))
            {
                Dispensar();
            }
        }

        /// <summary>Avança o tempo. Passa no máximo um cartaz por chamada, então nenhum é pulado.</summary>
        /// <param name="deltaTempo">Segundos desde a última chamada (zero ou mais).</param>
        /// <exception cref="ArgumentException">Se o tempo for negativo ou não finito.</exception>
        public void Atualizar(float deltaTempo)
        {
            if (float.IsNaN(deltaTempo) || float.IsInfinity(deltaTempo) || deltaTempo < 0f)
            {
                throw new ArgumentException("O tempo precisa ser finito e não negativo.", nameof(deltaTempo));
            }

            if (ReferenceEquals(Atual, null))
            {
                return;
            }

            Tempo += deltaTempo;
            if (Tempo >= (Esperando > 0 ? DuracaoComFila : Duracao))
            {
                Dispensar();
            }
        }

        /// <summary>Tira o cartaz atual e mostra o próximo, se houver.</summary>
        public void Dispensar()
        {
            Atual = Esperando > 0 ? _esperando.Dequeue() : null;
            Tempo = 0f;
        }
    }
}
