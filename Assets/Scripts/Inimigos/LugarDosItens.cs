using ColetorDeCristais.Combate;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Confere se um item que um inimigo derruba pode cair num lugar do chão (comum ao faxineiro e ao chefe da arena).
    /// </summary>
    /// <remarks>
    /// Um lugar serve se ficar fora dos vãos do nível, com linha reta livre a partir de onde o item sai e espaço em volta,
    /// como os produtos das prateleiras. O Carniça, os carrinhos e os inimigos se movem e não seguram um item.
    /// </remarks>
    public static class LugarDosItens
    {
        /// <summary>Espaço livre em volta do item no chão, em metros, como o dos produtos das prateleiras.</summary>
        public const float RaioLivre = 0.4f;

        private static readonly RaycastHit[] _batidasDoRaio = new RaycastHit[16];
        private static readonly Collider[] _colisoresEmVolta = new Collider[16];

        /// <summary>
        /// Indica se o item pode cair no lugar dado.
        /// </summary>
        /// <param name="centro">De onde o item sai, no chão (x = X, y = Z do mundo).</param>
        /// <param name="lugar">Onde ele cairia, no chão.</param>
        /// <param name="altura">A altura do item no lugar (Y do mundo).</param>
        /// <param name="alturaDoItem">A altura do item acima do chão: a esfera do espaço em volta fica abaixo dela, para
        /// não alcançar o chão.</param>
        /// <param name="nivel">O nível (os vãos e o Carniça).</param>
        public static bool Livre(Vector2 centro, Vector2 lugar, float altura, float alturaDoItem, ControladorDoNivel nivel)
        {
            if (nivel.Definicao != null)
            {
                foreach (var vao in nivel.Definicao.Vaos)
                {
                    if (vao.Valido && vao.Contem(lugar))
                    {
                        return false;
                    }
                }
            }

            var origem = new Vector3(centro.x, altura, centro.y);
            var destino = new Vector3(lugar.x, altura, lugar.y);
            var caminho = destino - origem;
            var batidas = caminho.sqrMagnitude > 0f
                ? Physics.RaycastNonAlloc(origem, caminho.normalized, _batidasDoRaio, caminho.magnitude,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                : 0;
            for (var i = 0; i < batidas; i++)
            {
                if (EhObstaculo(_batidasDoRaio[i].collider, nivel))
                {
                    return false;
                }
            }

            // A esfera fica na altura do item e não alcança o chão.
            var raio = Mathf.Min(RaioLivre, Mathf.Max(0.01f, alturaDoItem * 0.9f));
            var emVolta = Physics.OverlapSphereNonAlloc(destino, raio, _colisoresEmVolta,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < emVolta; i++)
            {
                if (EhObstaculo(_colisoresEmVolta[i], nivel))
                {
                    return false;
                }
            }

            // Com uma lista cheia, pode haver um obstáculo que não coube nela: o lugar não é usado.
            return batidas < _batidasDoRaio.Length && emVolta < _colisoresEmVolta.Length;
        }

        // O Carniça, os carrinhos e os inimigos se movem: não seguram um item.
        private static bool EhObstaculo(Collider colisor, ControladorDoNivel nivel)
        {
            var jogador = nivel.ControleDoJogador;
            return (jogador == null || !colisor.transform.IsChildOf(jogador.transform))
                   && colisor.GetComponentInParent<CarrinhoVaiEVem>() == null
                   && colisor.GetComponentInParent<VidaDoInimigo>() == null;
        }
    }
}
