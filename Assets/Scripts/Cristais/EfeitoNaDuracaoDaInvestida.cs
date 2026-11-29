using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Efeito que muda de forma permanente a duração da investida (<see cref="InvestidaDoJogador.Duracao"/>) e, com
    /// ela, a distância, que é velocidade × duração.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Efeitos &gt; Duração da Investida</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "DuracaoDaInvestida", menuName = "Coletor de Cristais/Efeitos/Duração da Investida")]
    public class EfeitoNaDuracaoDaInvestida : EfeitoDeCristal
    {
        [Tooltip("Forma de aplicação do bônus.")]
        [SerializeField] private TipoModificador tipo = TipoModificador.PercentualAditivo;

        [Tooltip("Valor do bônus. Nos percentuais é fração: 0,1 = +10%. No Plano, em segundos.")]
        [SerializeField] private float valor = 0.1f;

        /// <inheritdoc />
        public override void Aplicar(ColetorDoJogador coletor)
        {
            var investida = coletor != null ? coletor.GetComponent<InvestidaDoJogador>() : null;
            if (investida == null || investida.Duracao == null)
            {
                Debug.LogError($"{name}: o coletor não tem InvestidaDoJogador pronta; a duração não mudou.", this);
                return;
            }

            investida.Duracao.AdicionarModificador(new Modificador(valor, tipo, origem: this));
            Debug.Log($"{name}: duração da investida {investida.Duracao.ValorFinal:0.###} s.", coletor);
        }
    }
}
