using System;
using System.Collections.Generic;
using ColetorDeCristais.Combate;
using UnityEngine;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Regras dos contatos de uma <see cref="Investida"/> com inimigos, em C# puro: quando ela causa dano, ricocheteia,
    /// atravessa ou é segurada.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Cada inimigo pode levar um acerto. Depois dele, só um novo ricochete, em qualquer coisa, libera outro no
    /// mesmo inimigo. Com N ricochetes, são no máximo N + 1 acertos em cada um. Ricochetes de antes do último acerto não
    /// se acumulam, então continuar encostado num inimigo não causa mais dano.</item>
    /// <item>O acerto vale em qualquer ângulo, desde que a investida vá contra o inimigo. Se ele morre, ela atravessa. Se
    /// sobrevive, ela ricocheteia, mesmo de raspão, gastando um ricochete. Sem ricochetes, o acerto vale, e o inimigo
    /// segura a investida.</item>
    /// <item>Sem acerto liberado, ou se o dano for ignorado, o inimigo vale como uma parede, com as regras de
    /// <see cref="Investida.TentarRicochetear"/>.</item>
    /// <item>Chame <see cref="Reiniciar"/> sempre que uma investida começar.</item>
    /// </list>
    /// </remarks>
    public sealed class AcertosDaInvestida
    {
        private readonly Investida _investida;

        // Para cada inimigo acertado, quantos ricochetes a investida já tinha usado no último acerto.
        private readonly Dictionary<IRecebeDano, int> _ricochetesNoAcerto = new Dictionary<IRecebeDano, int>();

        /// <param name="investida">A investida que toca nos inimigos.</param>
        /// <exception cref="ArgumentNullException">Se a investida for nula.</exception>
        public AcertosDaInvestida(Investida investida)
        {
            _investida = investida ?? throw new ArgumentNullException(nameof(investida));
        }

        /// <summary>Esquece os acertos anteriores. Chame sempre que uma investida começar.</summary>
        public void Reiniciar() => _ricochetesNoAcerto.Clear();

        /// <summary>
        /// Indica se há um acerto liberado neste inimigo. Não considera se há uma investida em andamento nem se o inimigo
        /// pode receber dano.
        /// </summary>
        /// <exception cref="ArgumentNullException">Se o inimigo for nulo.</exception>
        public bool TemAcertoLiberado(IRecebeDano inimigo)
        {
            if (inimigo == null)
            {
                throw new ArgumentNullException(nameof(inimigo));
            }

            return !_ricochetesNoAcerto.TryGetValue(inimigo, out var ricochetes)
                || _investida.RicochetesUsados > ricochetes;
        }

        /// <summary>
        /// Trata um contato da investida com um inimigo: causa o dano, se puder, e ricocheteia, se for o caso.
        /// </summary>
        /// <param name="inimigo">O inimigo tocado.</param>
        /// <param name="normal">Para onde a superfície do inimigo aponta (para fora dele).</param>
        /// <param name="dano">O dano de um acerto agora (finito e não negativo).</param>
        /// <returns>O que a investida faz.</returns>
        /// <exception cref="ArgumentNullException">Se o inimigo for nulo.</exception>
        /// <exception cref="ArgumentException">Se a normal não for finita, ou se o dano for negativo ou não finito.</exception>
        public ReacaoAoInimigo Tocar(IRecebeDano inimigo, Vector3 normal, float dano)
        {
            if (float.IsNaN(dano) || float.IsInfinity(dano) || dano < 0f)
            {
                throw new ArgumentException("O dano precisa ser finito e não negativo.", nameof(dano));
            }

            var liberado = TemAcertoLiberado(inimigo);
            var vaiContra = _investida.VaiContra(normal);
            if (!_investida.PodeBater)
            {
                return ReacaoAoInimigo.Ignora;
            }

            if (inimigo.Morto)
            {
                return ReacaoAoInimigo.Atravessa;
            }

            if (!vaiContra)
            {
                return ReacaoAoInimigo.Ignora;
            }

            var acertou = false;
            if (liberado)
            {
                switch (Acertar(inimigo, dano))
                {
                    case ResultadoDoDano.Morte:
                        return ReacaoAoInimigo.Atravessa;
                    case ResultadoDoDano.Dano:
                        acertou = true;
                        break;
                }
            }

            var ricocheteou = acertou
                ? _investida.TentarRicochetearNoAcerto(normal)
                : _investida.TentarRicochetear(normal);
            return ricocheteou ? ReacaoAoInimigo.Ricocheteia : ReacaoAoInimigo.Segura;
        }

        // O acerto é registrado antes do dano, para um contato tratado durante os avisos não acertar de novo. Se o dano
        // for ignorado, o registro volta a ser o que era.
        private ResultadoDoDano Acertar(IRecebeDano inimigo, float dano)
        {
            var jaTinhaAcertado = _ricochetesNoAcerto.TryGetValue(inimigo, out var anterior);
            _ricochetesNoAcerto[inimigo] = _investida.RicochetesUsados;
            var resultado = inimigo.ReceberDano(dano);
            if (resultado != ResultadoDoDano.Ignorado)
            {
                return resultado;
            }

            if (jaTinhaAcertado)
            {
                _ricochetesNoAcerto[inimigo] = anterior;
            }
            else
            {
                _ricochetesNoAcerto.Remove(inimigo);
            }

            return resultado;
        }
    }
}
