using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Efeito que dá ricochetes à investida (<see cref="InvestidaDoJogador.Ricochetes"/>), de forma permanente: o
    /// primeiro dá 1 e cada um dos seguintes dobra (1, 2, 4, 8...).
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Efeitos &gt; Ricochete</i>.
    /// </summary>
    /// <remarks>
    /// O primeiro é um modificador <see cref="TipoModificador.Plano"/> de +1; os outros são
    /// <see cref="TipoModificador.PercentualMultiplicativo"/> de +100%. Não libera a investida: use junto com o
    /// <see cref="EfeitoLiberarInvestida"/>.
    /// </remarks>
    [CreateAssetMenu(fileName = "Ricochete", menuName = "Coletor de Cristais/Efeitos/Ricochete")]
    public class EfeitoDeRicochete : EfeitoDeCristal
    {
        /// <inheritdoc />
        public override void Aplicar(ColetorDoJogador coletor)
        {
            var investida = coletor != null ? coletor.GetComponent<InvestidaDoJogador>() : null;
            if (investida == null)
            {
                Debug.LogError($"{name}: o coletor não tem InvestidaDoJogador; o ricochete não foi aplicado.", this);
                return;
            }

            var tipo = investida.Ricochetes.ValorFinal < 1f ? TipoModificador.Plano : TipoModificador.PercentualMultiplicativo;
            investida.Ricochetes.AdicionarModificador(new Modificador(1f, tipo, origem: this));
            Debug.Log($"{name}: {investida.Ricochetes.ValorFinal:0} ricochete(s) por investida.", coletor);
        }
    }
}
