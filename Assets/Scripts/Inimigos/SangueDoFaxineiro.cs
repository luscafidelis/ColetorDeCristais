using ColetorDeCristais.Combate;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Sangue;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Deixa uma poça de sangue no chão quando o faxineiro morre, seja pelo Bote, seja comido.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A poça nasce nos pés dele e cresce no <see cref="SangueNoChao"/> do nível (o primeiro nos filhos do
    /// <see cref="ControladorDoNivel"/> no pai). Sem nível ou sem sangue no nível, nada acontece.</item>
    /// <item>O tamanho acompanha a escala do faxineiro: a do chefe, com escala 2, tem o dobro da largura.</item>
    /// <item>O formato da borda é sorteado pelo <see cref="ControladorDoNivel.Sorteio"/>.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(VidaDoInimigo))]
    public class SangueDoFaxineiro : MonoBehaviour
    {
        private VidaDoInimigo _vida;

        private void Awake()
        {
            _vida = GetComponent<VidaDoInimigo>();
            _vida.Morreu += AoMorrer;
        }

        private void OnDestroy()
        {
            if (_vida != null)
            {
                _vida.Morreu -= AoMorrer;
            }
        }

        private void AoMorrer() => Sangrar();

        /// <summary>
        /// Deixa a poça agora (chamado na morte; público para testes pela CLI).
        /// </summary>
        /// <returns>A poça criada, ou nulo sem nível ou sem sangue no nível.</returns>
        public Poca Sangrar()
        {
            var nivel = GetComponentInParent<ControladorDoNivel>();
            var sangue = nivel != null ? nivel.GetComponentInChildren<SangueNoChao>() : null;
            return sangue != null
                ? sangue.CriarPoca(transform.position, transform.lossyScale.x, nivel.Sorteio.Next())
                : null;
        }
    }
}
