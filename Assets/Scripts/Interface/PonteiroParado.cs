using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Diz se o ponteiro (ex.: o mouse) ainda está parado no mesmo lugar desde que uma tela abriu. Uma tela que aparece
    /// embaixo dele recebe os mesmos avisos de quando ele entra nela, e assim pode ignorá-los.
    /// </summary>
    /// <remarks>
    /// Compara posições porque a Unity também pode indicar movimento com o ponteiro parado, no primeiro evento depois de
    /// o <c>EventSystem</c> ser criado.
    /// </remarks>
    public class PonteiroParado
    {
        private Vector2? _posicao;

        /// <summary>Indica se o ponteiro ainda não se moveu desde a abertura.</summary>
        public bool Parado => _posicao.HasValue;

        /// <summary>Começa de novo, quando a tela abre.</summary>
        /// <param name="posicao">Onde o ponteiro está, em pixels. Nula (sem ponteiro), qualquer evento já vale.</param>
        public void Comecar(Vector2? posicao) => _posicao = posicao;

        /// <summary>Confere a posição de um evento. Depois do primeiro movimento, o ponteiro não volta a estar parado.</summary>
        /// <param name="posicao">A posição do evento, em pixels.</param>
        /// <returns><c>true</c> só no primeiro movimento.</returns>
        public bool ComecouAMover(Vector2 posicao)
        {
            if (!_posicao.HasValue || _posicao.Value == posicao)
            {
                return false;
            }

            _posicao = null;
            return true;
        }
    }
}
