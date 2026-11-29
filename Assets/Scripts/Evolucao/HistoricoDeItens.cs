using System;
using System.Collections.Generic;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Itens obtidos numa partida, em C# puro: os coletados no chão e os escolhidos nas ofertas, na ordem em que cada um
    /// apareceu pela primeira vez. Cada item é identificado pelo cartaz dele (<see cref="OpcaoDeEvolucao"/>), então a
    /// coleta e a oferta do mesmo item contam juntas.
    /// </summary>
    public sealed class HistoricoDeItens
    {
        private readonly List<OpcaoDeEvolucao> _itens = new List<OpcaoDeEvolucao>();
        private readonly Dictionary<OpcaoDeEvolucao, int> _quantidades = new Dictionary<OpcaoDeEvolucao, int>();
        private readonly HashSet<OpcaoDeEvolucao> _coletados = new HashSet<OpcaoDeEvolucao>();

        /// <summary>Os itens, sem repetição, na ordem em que foram obtidos pela primeira vez.</summary>
        public IReadOnlyList<OpcaoDeEvolucao> Itens => _itens;

        /// <summary>O último item obtido, novo ou repetido. Nulo se não houver nenhum.</summary>
        public OpcaoDeEvolucao Ultimo { get; private set; }

        /// <summary>Registra uma coleta do chão.</summary>
        /// <param name="cartaz">O cartaz do item.</param>
        /// <returns>
        /// <c>true</c> na primeira coleta do item, mesmo que ele já tenha sido escolhido numa oferta.
        /// </returns>
        /// <exception cref="ArgumentNullException">Se o cartaz for nulo.</exception>
        public bool RegistrarColeta(OpcaoDeEvolucao cartaz)
        {
            Somar(cartaz);
            return _coletados.Add(cartaz);
        }

        /// <summary>Registra uma oferta escolhida.</summary>
        /// <param name="cartaz">A oferta.</param>
        /// <exception cref="ArgumentNullException">Se a oferta for nula.</exception>
        public void RegistrarOferta(OpcaoDeEvolucao cartaz) => Somar(cartaz);

        /// <summary>Quantas vezes o item foi obtido, somando coletas e ofertas (0 se for nulo ou desconhecido).</summary>
        public int Quantidade(OpcaoDeEvolucao cartaz) =>
            !ReferenceEquals(cartaz, null) && _quantidades.TryGetValue(cartaz, out var quantidade) ? quantidade : 0;

        private void Somar(OpcaoDeEvolucao cartaz)
        {
            if (ReferenceEquals(cartaz, null))
            {
                throw new ArgumentNullException(nameof(cartaz));
            }

            if (!_quantidades.TryGetValue(cartaz, out var quantidade))
            {
                _itens.Add(cartaz);
            }

            _quantidades[cartaz] = quantidade + 1;
            Ultimo = cartaz;
        }
    }
}
