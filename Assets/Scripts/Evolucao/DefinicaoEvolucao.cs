using System.Collections.Generic;
using ColetorDeCristais.Cristais;
using UnityEngine;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Valores da evolução (experiência, níveis e escolhas), guardados como asset e ajustáveis no Inspector.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Evolução &gt; Definição</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Evolucao", menuName = "Coletor de Cristais/Evolução/Definição")]
    public class DefinicaoEvolucao : ScriptableObject
    {
        [Tooltip("Total de pontos para sair do nível 1.")]
        [Min(1)]
        [SerializeField] private int primeiraMeta = 3;

        [Tooltip("Quanto a meta é multiplicada a cada nível. As metas são totais acumulados: 3, 9, 27...")]
        [Min(2)]
        [SerializeField] private int fator = 3;

        [Tooltip("Quantas opções aparecem em cada escolha.")]
        [Min(1)]
        [SerializeField] private int opcoesPorEscolha = 3;

        [Tooltip("Itens que podem ser oferecidos, todos com a mesma chance.")]
        [SerializeField] private List<OpcaoDeEvolucao> opcoes = new List<OpcaoDeEvolucao>();

        /// <summary>Primeira meta e fator.</summary>
        /// <exception cref="System.ArgumentException">Se algum valor for inválido.</exception>
        public ParametrosDeExperiencia Parametros => new ParametrosDeExperiencia(primeiraMeta, fator);

        /// <summary>Quantas opções aparecem em cada escolha.</summary>
        public int OpcoesPorEscolha => opcoesPorEscolha;

        /// <summary>Itens que podem ser oferecidos.</summary>
        public IReadOnlyList<OpcaoDeEvolucao> Opcoes => opcoes;

        /// <summary>As opções que podem ser oferecidas agora, sem nulos nem repetições.</summary>
        /// <param name="coletor">O jogador que receberia os efeitos.</param>
        public List<OpcaoDeEvolucao> Disponiveis(ColetorDoJogador coletor)
        {
            var disponiveis = new List<OpcaoDeEvolucao>();
            foreach (var opcao in opcoes)
            {
                if (opcao == null || disponiveis.Contains(opcao))
                {
                    continue;
                }

                if (!opcao.TemEfeito)
                {
                    Debug.LogWarning($"{name}: a opção {opcao.name} não tem efeitos e não será oferecida.", opcao);
                }
                else if (opcao.PodeSerOferecida(coletor))
                {
                    disponiveis.Add(opcao);
                }
            }

            return disponiveis;
        }
    }
}
