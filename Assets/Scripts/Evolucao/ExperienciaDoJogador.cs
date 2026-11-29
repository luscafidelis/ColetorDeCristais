using System;
using UnityEngine;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Experiência do jogador: recebe os pontos das coletas (do <c>ColetorDoJogador</c>) e guarda o
    /// <see cref="ProgressoDeExperiencia"/>. Sem este componente, as coletas não dão pontos.
    /// </summary>
    /// <remarks>O progresso vale por uma partida: recarregar a cena volta ao nível 1.</remarks>
    public class ExperienciaDoJogador : MonoBehaviour
    {
        [Tooltip("Valores da evolução (asset DefinicaoEvolucao).")]
        [SerializeField] private DefinicaoEvolucao definicao;

        /// <summary>Valores da evolução.</summary>
        public DefinicaoEvolucao Definicao => definicao;

        /// <summary>Pontos, nível e escolhas pendentes. Nulo se a definição faltar ou for inválida.</summary>
        public ProgressoDeExperiencia Progresso { get; private set; }

        private void Awake()
        {
            if (definicao == null)
            {
                Debug.LogError($"{name}: a experiência não tem DefinicaoEvolucao; ela não vai funcionar.", this);
                return;
            }

            try
            {
                Progresso = new ProgressoDeExperiencia(definicao.Parametros);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos em {definicao.name} ({erro.Message}); a experiência não vai funcionar.", this);
            }
        }

        /// <summary>Soma os pontos de uma coleta. Público também para testes pela CLI.</summary>
        /// <param name="pontos">Pontos do item (zero não muda nada).</param>
        public void Ganhar(int pontos)
        {
            if (Progresso == null || pontos <= 0)
            {
                return;
            }

            var niveis = Progresso.Ganhar(pontos);
            Debug.Log($"Experiência: {Progresso.Pontos}/{Progresso.Meta} (nível {Progresso.Nivel}"
                + (niveis > 0 ? ", subiu de nível)." : ")."), this);
        }
    }
}
