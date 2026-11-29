using System;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Valores da progressão de experiência: a primeira meta e o fator que multiplica a meta a cada nível.
    /// O construtor valida tudo.
    /// </summary>
    public readonly struct ParametrosDeExperiencia
    {
        /// <summary>Total de pontos para sair do nível 1.</summary>
        public int PrimeiraMeta { get; }

        /// <summary>Quanto a meta é multiplicada a cada nível (progressão geométrica).</summary>
        public int Fator { get; }

        /// <param name="primeiraMeta">Pelo menos 1.</param>
        /// <param name="fator">Pelo menos 2: com menos, a meta não cresceria.</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public ParametrosDeExperiencia(int primeiraMeta, int fator)
        {
            if (primeiraMeta < 1)
            {
                throw new ArgumentException("A primeira meta precisa ser pelo menos 1.", nameof(primeiraMeta));
            }

            if (fator < 2)
            {
                throw new ArgumentException("O fator precisa ser pelo menos 2.", nameof(fator));
            }

            PrimeiraMeta = primeiraMeta;
            Fator = fator;
        }
    }
}
