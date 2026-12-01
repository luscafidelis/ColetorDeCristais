using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Efeito que deixa o jogador carregar a investida, de forma permanente: soma 1 aos
    /// <see cref="InvestidaDoJogador.ItensDeCarga"/>. Com n itens, a carga cheia aumenta a distância e o dano em
    /// <c>1 - 1/(1 + n)</c> (<see cref="GatilhoDaInvestida.BonusMaximo"/>).
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Efeitos &gt; Carga da Investida</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "CargaDaInvestida", menuName = "Coletor de Cristais/Efeitos/Carga da Investida")]
    public class EfeitoDeCarga : EfeitoDeCristal
    {
        /// <inheritdoc />
        public override void Aplicar(ColetorDoJogador coletor)
        {
            var investida = coletor != null ? coletor.GetComponent<InvestidaDoJogador>() : null;
            if (investida == null)
            {
                Debug.LogError($"{name}: o coletor não tem InvestidaDoJogador; a carga não foi aplicada.", this);
                return;
            }

            investida.ItensDeCarga.AdicionarModificador(new Modificador(1f, TipoModificador.Plano, origem: this));
            var bonus = GatilhoDaInvestida.BonusMaximo(investida.ItensDeCarga.ValorFinal);
            Debug.Log($"{name}: a carga cheia aumenta a distância e o dano em {bonus:P0}.", coletor);
        }
    }
}
