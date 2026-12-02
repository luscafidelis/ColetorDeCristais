using System;
using System.Collections.Generic;
using ColetorDeCristais.Nivel;
using UnityEngine;
using Random = System.Random;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Quando um faxineiro novo entra, em C# puro: a partir da onda <see cref="PrimeiraOnda"/>, um a cada
    /// <see cref="Intervalo"/> segundos de onda, se houver menos de <see cref="MaximoDeVivos"/> vivos.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Quem chama passa só o tempo de onda (fora das ondas, o relógio não anda). A primeira chamada é no primeiro
    /// quadro da <see cref="PrimeiraOnda"/>; as outras, a cada intervalo. O relógio continua de uma onda para a outra.</item>
    /// <item>Se, na hora da chamada, já houver o máximo de vivos, ela é perdida: a próxima só vem no intervalo seguinte.</item>
    /// <item>Uma chamada fica pendente (<see cref="Pendente"/>) até quem chama criar o faxineiro e
    /// <see cref="Confirmar"/>, por exemplo enquanto não há um lugar fora da tela. Chamadas que vencem nesse meio-tempo
    /// não se somam.</item>
    /// </list>
    /// </remarks>
    public class RegraDoReaparecimento
    {
        private bool _comecou;
        private float _tempo;

        /// <summary>Cria a regra.</summary>
        /// <param name="primeiraOnda">A primeira onda com reaparecimento (1 ou mais).</param>
        /// <param name="intervalo">Segundos de onda entre as chamadas (finito e maior que zero).</param>
        /// <param name="maximoDeVivos">Quantos vivos ao mesmo tempo, no máximo (1 ou mais).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public RegraDoReaparecimento(int primeiraOnda, float intervalo, int maximoDeVivos)
        {
            if (primeiraOnda < 1)
            {
                throw new ArgumentException("A primeira onda precisa ser 1 ou mais.", nameof(primeiraOnda));
            }

            if (!Finito(intervalo) || intervalo <= 0f)
            {
                throw new ArgumentException("O intervalo precisa ser finito e maior que zero.", nameof(intervalo));
            }

            if (maximoDeVivos < 1)
            {
                throw new ArgumentException("O máximo de vivos precisa ser 1 ou mais.", nameof(maximoDeVivos));
            }

            PrimeiraOnda = primeiraOnda;
            Intervalo = intervalo;
            MaximoDeVivos = maximoDeVivos;
        }

        /// <summary>A primeira onda com reaparecimento.</summary>
        public int PrimeiraOnda { get; }

        /// <summary>Segundos de onda entre as chamadas.</summary>
        public float Intervalo { get; }

        /// <summary>Quantos vivos ao mesmo tempo, no máximo.</summary>
        public int MaximoDeVivos { get; }

        /// <summary>Quantas vezes chegou a hora de um faxineiro novo (com ou sem vaga).</summary>
        public int Chamadas { get; private set; }

        /// <summary>Quantos faxineiros foram criados (<see cref="Confirmar"/>).</summary>
        public int Criados { get; private set; }

        /// <summary>Indica se há uma chamada esperando o faxineiro ser criado.</summary>
        public bool Pendente { get; private set; }

        /// <summary>Anda o relógio pelo tempo de onda dado.</summary>
        /// <param name="segundos">Tempo de onda desde a última chamada (zero ou mais, finito).</param>
        /// <param name="onda">A onda atual.</param>
        /// <param name="vivos">Quantos faxineiros vivos há agora (zero ou mais).</param>
        /// <returns>Se um faxineiro novo deve ser criado agora (<see cref="Pendente"/>).</returns>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public bool Atualizar(float segundos, int onda, int vivos)
        {
            if (!Finito(segundos) || segundos < 0f)
            {
                throw new ArgumentException("O tempo precisa ser finito e não negativo.", nameof(segundos));
            }

            if (vivos < 0)
            {
                throw new ArgumentException("Os vivos não podem ser negativos.", nameof(vivos));
            }

            if (onda < PrimeiraOnda)
            {
                return false;
            }

            if (!_comecou)
            {
                _comecou = true;
                Chamar(vivos);
            }
            else
            {
                _tempo += segundos;
                while (_tempo >= Intervalo)
                {
                    _tempo -= Intervalo;
                    Chamar(vivos);
                }
            }

            if (vivos >= MaximoDeVivos)
            {
                Pendente = false;
            }

            return Pendente;
        }

        /// <summary>Registra que o faxineiro da chamada pendente foi criado.</summary>
        /// <exception cref="InvalidOperationException">Se não houver chamada pendente.</exception>
        public void Confirmar()
        {
            if (!Pendente)
            {
                throw new InvalidOperationException("Não há chamada pendente.");
            }

            Pendente = false;
            Criados++;
        }

        /// <summary>
        /// Sorteia um lugar no chão (x = X, y = Z do mundo) dentro da área, fora das áreas proibidas e aceito pelo teste de
        /// quem chama (ex.: fora da tela e sem nada sólido).
        /// </summary>
        /// <param name="area">Onde sortear (precisa ser válida).</param>
        /// <param name="proibidas">Áreas onde ele não entra (nulo: nenhuma). Retângulos inválidos são ignorados.</param>
        /// <param name="sorteio">Gerador de números aleatórios.</param>
        /// <param name="aceita">Teste de quem chama para cada lugar sorteado (nulo: todos valem).</param>
        /// <param name="tentativas">Quantos lugares tentar antes de desistir (1 ou mais).</param>
        /// <param name="lugar">O lugar achado (zero se nenhum).</param>
        /// <returns>Se achou um lugar.</returns>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static bool Sortear(Retangulo area, IReadOnlyList<Retangulo> proibidas, Random sorteio,
            Func<Vector2, bool> aceita, int tentativas, out Vector2 lugar)
        {
            if (!area.Valido)
            {
                throw new ArgumentException("A área precisa ser válida.", nameof(area));
            }

            if (sorteio == null)
            {
                throw new ArgumentException("É preciso um gerador de números aleatórios.", nameof(sorteio));
            }

            if (tentativas < 1)
            {
                throw new ArgumentException("É preciso pelo menos uma tentativa.", nameof(tentativas));
            }

            for (var i = 0; i < tentativas; i++)
            {
                var candidato = area.Minimo + Vector2.Scale(area.Tamanho,
                    new Vector2((float)sorteio.NextDouble(), (float)sorteio.NextDouble()));
                if (Proibido(candidato, proibidas) || (aceita != null && !aceita(candidato)))
                {
                    continue;
                }

                lugar = candidato;
                return true;
            }

            lugar = Vector2.zero;
            return false;
        }

        private void Chamar(int vivos)
        {
            Chamadas++;
            Pendente = vivos < MaximoDeVivos;
        }

        private static bool Proibido(Vector2 ponto, IReadOnlyList<Retangulo> proibidas)
        {
            if (proibidas == null)
            {
                return false;
            }

            foreach (var proibida in proibidas)
            {
                if (proibida.Valido && proibida.Contem(ponto))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
