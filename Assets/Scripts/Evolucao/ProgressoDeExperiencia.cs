using System;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Progresso de experiência do personagem numa partida, em C# puro: pontos, nível e escolhas a fazer.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Começa no nível 1, sem pontos. Os pontos e as metas são totais acumulados: com a primeira meta 3 e o
    /// fator 3, as metas são 3, 9, 27, 81...</item>
    /// <item>Ao completar a meta, o nível sobe, a meta é multiplicada pelo fator e fica mais uma escolha pendente.
    /// Os pontos não voltam a zero, então a barra do novo nível começa com a meta anterior (3/9, 9/27...).</item>
    /// <item>Um ganho pode subir mais de um nível; as escolhas ficam em fila.</item>
    /// <item>Os pontos e as metas param no maior inteiro, sem estourar.</item>
    /// </list>
    /// </remarks>
    public sealed class ProgressoDeExperiencia
    {
        private readonly int _fator;

        /// <param name="parametros">Primeira meta e fator.</param>
        /// <exception cref="ArgumentException">Se os parâmetros forem os padrões da struct (sem valores válidos).</exception>
        public ProgressoDeExperiencia(ParametrosDeExperiencia parametros)
        {
            // A struct padrão (default) não passa pelo construtor dela: valida de novo.
            var validos = new ParametrosDeExperiencia(parametros.PrimeiraMeta, parametros.Fator);
            Meta = validos.PrimeiraMeta;
            _fator = validos.Fator;
        }

        /// <summary>Nível atual (começa em 1).</summary>
        public int Nivel { get; private set; } = 1;

        /// <summary>Pontos ganhos na partida.</summary>
        public int Pontos { get; private set; }

        /// <summary>Total de pontos para o próximo nível.</summary>
        public int Meta { get; private set; }

        /// <summary>Quantas escolhas o jogador ainda precisa fazer.</summary>
        public int EscolhasPendentes { get; private set; }

        /// <summary>
        /// Nível da próxima escolha pendente: ao subir dois níveis de uma vez, a primeira escolha é a do nível mais
        /// baixo. Sem escolhas pendentes, é o nível atual.
        /// </summary>
        public int NivelDaEscolha => EscolhasPendentes > 0 ? Nivel - EscolhasPendentes + 1 : Nivel;

        /// <summary>Quanto da barra está cheio, de 0 a 1 (pontos ÷ meta).</summary>
        public float Preenchimento => Math.Min(1f, (float)((double)Pontos / Meta));

        /// <summary>Soma pontos e sobe os níveis que eles completarem.</summary>
        /// <param name="pontos">Pontos ganhos (zero não muda nada).</param>
        /// <returns>Quantos níveis subiu.</returns>
        /// <exception cref="ArgumentException">Se os pontos forem negativos.</exception>
        public int Ganhar(int pontos)
        {
            if (pontos < 0)
            {
                throw new ArgumentException("Os pontos não podem ser negativos.", nameof(pontos));
            }

            Pontos = (int)Math.Min((long)Pontos + pontos, int.MaxValue);
            var niveis = 0;
            // Na meta máxima não há próximo nível: sem isso, a meta pararia de crescer e o laço não acabaria.
            while (Pontos >= Meta && Meta < int.MaxValue)
            {
                Nivel++;
                niveis++;
                Meta = (int)Math.Min((long)Meta * _fator, int.MaxValue);
            }

            EscolhasPendentes += niveis;
            return niveis;
        }

        /// <summary>Desconta uma escolha pendente.</summary>
        /// <returns><c>false</c> se não havia escolha pendente.</returns>
        public bool ConcluirEscolha()
        {
            if (EscolhasPendentes == 0)
            {
                return false;
            }

            EscolhasPendentes--;
            return true;
        }
    }
}
