using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Efeito que muda, em segundos e de forma permanente, a recarga da investida
    /// (<see cref="InvestidaDoJogador.Recarga"/>) e a da barreira de gelo (<see cref="BarreiraDoJogador.Recarga"/>).
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Efeitos &gt; Recarga</i>.
    /// </summary>
    /// <remarks>
    /// O mesmo valor vai para as duas, mesmo antes do primeiro bloqueio da barreira, então a ordem dos itens não
    /// importa. Um jogador sem barreira recebe só a parte da investida. Uma recarga já em andamento não muda.
    /// </remarks>
    [CreateAssetMenu(fileName = "Recarga", menuName = "Coletor de Cristais/Efeitos/Recarga")]
    public class EfeitoNaRecarga : EfeitoDeCristal
    {
        [Tooltip("Segundos somados às recargas. Negativo deixa mais rápido.")]
        [SerializeField] private float segundos = -0.5f;

        [Tooltip("Para de ser oferecido quando a recarga da investida chega ao mínimo. Desligue se o item tiver outro efeito que ainda sirva.")]
        [SerializeField] private bool sairDaOfertaNoMinimo = true;

        /// <summary>Segundos somados às recargas.</summary>
        public float Segundos => segundos;

        /// <inheritdoc />
        public override void Aplicar(ColetorDoJogador coletor)
        {
            var investida = coletor != null ? coletor.GetComponent<InvestidaDoJogador>() : null;
            if (investida == null || investida.Recarga == null)
            {
                Debug.LogError($"{name}: o coletor não tem InvestidaDoJogador pronta; a recarga não mudou.", this);
                return;
            }

            investida.Recarga.AdicionarModificador(new Modificador(segundos, TipoModificador.Plano, origem: this));
            Debug.Log($"{name}: recarga da investida {investida.Recarga.ValorFinal:0.##} s.", coletor);

            var barreira = coletor.GetComponent<BarreiraDoJogador>();
            if (barreira != null && barreira.Recarga != null)
            {
                barreira.Recarga.AdicionarModificador(new Modificador(segundos, TipoModificador.Plano, origem: this));
                Debug.Log($"{name}: recarga da barreira {barreira.Recarga.ValorFinal:0.##} s.", coletor);
            }
        }

        /// <summary>Com <c>sairDaOfertaNoMinimo</c>, só pode ser oferecido se a recarga da investida ainda puder diminuir.</summary>
        public override bool PodeSerOferecido(ColetorDoJogador coletor)
        {
            if (!sairDaOfertaNoMinimo)
            {
                return true;
            }

            var investida = coletor != null ? coletor.GetComponent<InvestidaDoJogador>() : null;
            return investida != null && investida.Recarga != null
                && investida.Recarga.ValorFinal > investida.Recarga.ValorMinimo + 0.001f;
        }
    }
}
