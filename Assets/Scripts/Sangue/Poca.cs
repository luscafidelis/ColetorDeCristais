using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// Uma poça de sangue no chão (C# puro): onde está, o tamanho que vai ter, o tamanho de agora e o formato da borda.
    /// Quem muda os valores é o <see cref="CampoDeSangue"/>.
    /// </summary>
    public class Poca
    {
        internal Poca(Vector2 centro, float raioAlvo, Vector3 fases)
        {
            Centro = centro;
            RaioAlvo = raioAlvo;
            Fases = fases;
        }

        /// <summary>Centro da poça no chão (x e z do mundo).</summary>
        public Vector2 Centro { get; }

        /// <summary>Raio que a poça terá ao terminar de espalhar, em metros.</summary>
        public float RaioAlvo { get; internal set; }

        /// <summary>Raio de agora, em metros (cresce de zero até <see cref="RaioAlvo"/>).</summary>
        public float Raio { get; internal set; }

        /// <summary>Segundos desde que a poça apareceu (no tempo do jogo).</summary>
        public float Idade { get; internal set; }

        /// <summary>As três fases (em radianos) das ondas que formam a borda irregular.</summary>
        public Vector3 Fases { get; }
    }
}
