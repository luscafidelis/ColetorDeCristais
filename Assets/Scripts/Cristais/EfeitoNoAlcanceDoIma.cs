using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Efeito que muda de forma permanente o raio da atração reduzida do ímã, a das comidas e dos produtos
    /// (<see cref="ImaDoJogador.RaioReduzido"/>). O raio dos cristais (atração completa) não muda.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Efeitos &gt; Alcance do Ímã</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "AlcanceDoIma", menuName = "Coletor de Cristais/Efeitos/Alcance do Ímã")]
    public class EfeitoNoAlcanceDoIma : EfeitoDeCristal
    {
        [Tooltip("Metros somados ao raio da atração reduzida.")]
        [SerializeField] private float metros = 0.5f;

        /// <inheritdoc />
        public override void Aplicar(ColetorDoJogador coletor)
        {
            var ima = coletor != null ? coletor.GetComponent<ImaDoJogador>() : null;
            if (ima == null || ima.RaioReduzido == null)
            {
                Debug.LogError($"{name}: o coletor não tem ImaDoJogador pronto; o alcance não mudou.", this);
                return;
            }

            ima.RaioReduzido.AdicionarModificador(new Modificador(metros, TipoModificador.Plano, origem: this));
            Debug.Log($"{name}: alcance para comidas e produtos {ima.RaioReduzido.ValorFinal:0.##} m.", coletor);
        }

        /// <summary>Só pode ser oferecido com o ímã já liberado.</summary>
        public override bool PodeSerOferecido(ColetorDoJogador coletor)
        {
            var ima = coletor != null ? coletor.GetComponent<ImaDoJogador>() : null;
            return ima != null && ima.Ima.Liberada;
        }
    }
}
