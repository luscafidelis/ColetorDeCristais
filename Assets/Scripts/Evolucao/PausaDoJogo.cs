using UnityEngine;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Pausa o jogo com <c>Time.timeScale = 0</c> e depois devolve a velocidade que havia antes.
    /// </summary>
    /// <remarks>
    /// Não desliga os controles do jogador: isso cancelaria uma investida em andamento. Ao entrar em Play Mode, a
    /// velocidade volta a 1, mesmo sem recarregar o domínio.
    /// </remarks>
    public sealed class PausaDoJogo
    {
        private float _velocidadeAnterior;

        /// <summary>Indica se esta pausa está valendo.</summary>
        public bool Ativa { get; private set; }

        /// <summary>Para o jogo. Chamar de novo não muda nada.</summary>
        public void Pausar()
        {
            if (Ativa)
            {
                return;
            }

            _velocidadeAnterior = Time.timeScale;
            Time.timeScale = 0f;
            Ativa = true;
        }

        /// <summary>Devolve a velocidade anterior. Sem pausa, não muda nada.</summary>
        public void Retomar()
        {
            if (!Ativa)
            {
                return;
            }

            Time.timeScale = _velocidadeAnterior;
            Ativa = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RestaurarVelocidade() => Time.timeScale = 1f;
    }
}
