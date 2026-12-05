using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Mede, com um <c>CapsuleCast</c> do próprio <see cref="CapsuleCollider"/>, quanto um inimigo que anda pelo
    /// <c>transform</c> pode andar até algo sólido. Usada pelo <see cref="Faxineiro"/> e pelo <see cref="ChefeDaArena"/>.
    /// </summary>
    /// <remarks>
    /// Ignora os gatilhos, os colisores do próprio inimigo e dos filhos, as superfícies viradas para cima (o piso) e, se
    /// dado, um objeto com os filhos. A cápsula da medida é um pouco mais fina, para não contar o que só encosta de lado.
    /// </remarks>
    public static class MedidaDaCapsula
    {
        // A cápsula da medida é um pouco mais fina, para não contar o que só encosta de lado.
        private const float FolgaDaMedida = 0.01f;

        // Superfícies viradas para cima (o piso) não seguram.
        private const float ChaoMinimo = 0.7f;

        // Reaproveitado, para a medida não criar lixo na memória.
        private static readonly RaycastHit[] Acertos = new RaycastHit[16];

        /// <summary>O raio da cápsula no mundo, com a escala do objeto.</summary>
        /// <param name="colisor">A cápsula.</param>
        public static float Raio(CapsuleCollider colisor)
        {
            var escala = colisor.transform.lossyScale;
            return colisor.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
        }

        /// <summary>
        /// Quanto a cápsula pode andar na direção dada até algo que a segure, olhando até o alcance (infinito se não houver
        /// nada).
        /// </summary>
        /// <param name="colisor">A cápsula do inimigo (o dono é o objeto dela).</param>
        /// <param name="direcao">Direção do movimento, de comprimento 1.</param>
        /// <param name="alcance">Até onde olhar, em metros.</param>
        /// <param name="ignorar">Um objeto que não segura (com os filhos), como o Carniça ao medir o caminho até ele.</param>
        public static float EspacoLivre(CapsuleCollider colisor, Vector3 direcao, float alcance, Transform ignorar = null)
        {
            var dono = colisor.transform;
            var raio = Raio(colisor);
            var altura = Mathf.Max(colisor.height * Mathf.Abs(dono.lossyScale.y), 2f * raio);
            var meia = altura * 0.5f - raio;
            var centro = dono.TransformPoint(colisor.center);
            var quantos = Physics.CapsuleCastNonAlloc(centro + Vector3.down * meia, centro + Vector3.up * meia,
                Mathf.Max(raio - FolgaDaMedida, 0.001f), direcao, Acertos, alcance + FolgaDaMedida, Physics.AllLayers,
                QueryTriggerInteraction.Ignore);
            if (quantos == Acertos.Length)
            {
                // Lista cheia: o mais perto pode ter ficado de fora.
                return 0f;
            }

            var menor = float.PositiveInfinity;
            for (var i = 0; i < quantos; i++)
            {
                var acerto = Acertos[i];
                if (acerto.collider.transform.IsChildOf(dono) || acerto.normal.y > ChaoMinimo
                    || (ignorar != null && acerto.collider.transform.IsChildOf(ignorar)))
                {
                    continue;
                }

                menor = Mathf.Min(menor, Mathf.Max(acerto.distance - FolgaDaMedida, 0f));
            }

            return menor;
        }
    }
}
