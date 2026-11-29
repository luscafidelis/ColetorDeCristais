using ColetorDeCristais.Atributos;
using ColetorDeCristais.Corpo;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Efeito que dá um bloqueio à barreira de gelo (<see cref="BarreiraDoJogador"/>), de forma permanente. A partir
    /// do segundo, também aumenta o raio da lentidão numa fração do raio base.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Efeitos &gt; Barreira</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "Barreira", menuName = "Coletor de Cristais/Efeitos/Barreira")]
    public class EfeitoDeBarreira : EfeitoDeCristal
    {
        [Tooltip("Parte do raio base somada a cada item depois do primeiro (1/3: 2 m, 2,67 m, 3,33 m...).")]
        [Min(0f)]
        [SerializeField] private float aumentoDoRaio = 1f / 3f;

        /// <inheritdoc />
        public override void Aplicar(ColetorDoJogador coletor)
        {
            var barreira = coletor != null ? coletor.GetComponent<BarreiraDoJogador>() : null;
            if (barreira == null || barreira.Raio == null)
            {
                Debug.LogError($"{name}: o coletor não tem BarreiraDoJogador pronta; a barreira não mudou.", this);
                return;
            }

            if (barreira.Bloqueios.ValorFinal >= 1f)
            {
                barreira.Raio.AdicionarModificador(new Modificador(aumentoDoRaio, TipoModificador.PercentualAditivo, origem: this));
            }

            barreira.Bloqueios.AdicionarModificador(new Modificador(1f, TipoModificador.Plano, origem: this));
            barreira.AtualizarTotal();
            Debug.Log($"{name}: {barreira.Barreira.Total} bloqueio(s), raio {barreira.Raio.ValorFinal:0.##} m.", coletor);
        }
    }
}
