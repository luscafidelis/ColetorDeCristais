using System;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>
    /// Margens que separam a área segura das bordas da tela, em frações da largura (laterais) e da altura (cima e
    /// baixo). Imutável e validada.
    /// </summary>
    public readonly struct MargensDaTela
    {
        /// <summary>Cria as margens.</summary>
        /// <param name="laterais">Fração da largura em cada lado (de 0 a menos que 0,5).</param>
        /// <param name="cima">Fração da altura em cima (de 0 a menos que 0,5).</param>
        /// <param name="baixo">Fração da altura embaixo (de 0 a menos que 0,5).</param>
        /// <exception cref="ArgumentException">Se alguma margem estiver fora da faixa.</exception>
        public MargensDaTela(float laterais, float cima, float baixo)
        {
            Laterais = Validar(laterais, nameof(laterais));
            Cima = Validar(cima, nameof(cima));
            Baixo = Validar(baixo, nameof(baixo));
        }

        /// <summary>Fração da largura em cada lado.</summary>
        public float Laterais { get; }

        /// <summary>Fração da altura em cima.</summary>
        public float Cima { get; }

        /// <summary>Fração da altura embaixo.</summary>
        public float Baixo { get; }

        private static float Validar(float margem, string nome)
        {
            if (float.IsNaN(margem) || margem < 0f || margem >= 0.5f)
            {
                throw new ArgumentException("A margem precisa ir de 0 a menos que 0,5.", nome);
            }

            return margem;
        }
    }
}
