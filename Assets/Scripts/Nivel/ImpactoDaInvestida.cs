using ColetorDeCristais.Habilidades;
using UnityEngine;

namespace ColetorDeCristais.Nivel
{
    /// <summary>
    /// No jogador: avisa a <see cref="PrateleiraSecreta"/> que o personagem bateu nela durante uma investida.
    /// </summary>
    /// <remarks>
    /// Só recebe as batidas do deslocamento da investida (<see cref="InvestidaDoJogador.Bateu"/>), não as do andar nem
    /// as de um passo descartado.
    /// </remarks>
    [RequireComponent(typeof(CharacterController), typeof(InvestidaDoJogador))]
    public class ImpactoDaInvestida : MonoBehaviour
    {
        private InvestidaDoJogador _investida;

        private void OnEnable()
        {
            _investida = GetComponent<InvestidaDoJogador>();
            _investida.Bateu += Avisar;
        }

        private void OnDisable() => _investida.Bateu -= Avisar;

        private static void Avisar(Collider colisor, Vector3 personagem)
        {
            var prateleira = colisor.GetComponent<PrateleiraSecreta>();
            if (prateleira != null)
            {
                prateleira.ReceberBatida(personagem, true);
            }
        }
    }
}
