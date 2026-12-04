using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// Uma mancha de sangue numa parede ou num móvel (C# puro): em que superfície está, onde, para que lado a superfície
    /// aponta, o tamanho e o formato da borda. Quem cria é o <see cref="ManchasDeSangue"/>.
    /// </summary>
    /// <remarks>
    /// A mancha fica no plano da superfície. Nesse plano, <see cref="Tangente"/> (horizontal) e <see cref="Bitangente"/>
    /// (para cima, ao longo da superfície) medem o ângulo da borda irregular, o mesmo que o desenho usa.
    /// </remarks>
    public class ManchaDeSangue
    {
        internal ManchaDeSangue(object superficie, Vector3 ponto, Vector3 normal, float raio, Vector3 fases, int ordem = 0)
        {
            Ordem = ordem;
            Superficie = superficie;
            Ponto = ponto;
            Normal = normal;
            Raio = raio;
            Fases = fases;
            var (tangente, bitangente) = ManchasDeSangue.Base(normal);
            Tangente = tangente;
            Bitangente = bitangente;
        }

        /// <summary>
        /// Em que ordem a mancha foi criada, a partir de zero (ver <see cref="ManchasDeSangue.Criadas"/>). Não muda quando
        /// as mais antigas saem.
        /// </summary>
        public int Ordem { get; }

        /// <summary>A superfície manchada (no jogo, o <see cref="Collider"/> da parede ou do móvel).</summary>
        public object Superficie { get; }

        /// <summary>Centro da mancha, no mundo, na superfície.</summary>
        public Vector3 Ponto { get; }

        /// <summary>Para onde a superfície aponta (para fora dela), de comprimento 1.</summary>
        public Vector3 Normal { get; }

        /// <summary>Raio da mancha, em metros, sem a borda irregular.</summary>
        public float Raio { get; }

        /// <summary>As três fases (em radianos) das ondas que formam a borda irregular.</summary>
        public Vector3 Fases { get; }

        /// <summary>Direção horizontal no plano da mancha, de comprimento 1.</summary>
        public Vector3 Tangente { get; }

        /// <summary>Direção no plano da mancha, perpendicular à <see cref="Tangente"/>, de comprimento 1.</summary>
        public Vector3 Bitangente { get; }
    }
}
