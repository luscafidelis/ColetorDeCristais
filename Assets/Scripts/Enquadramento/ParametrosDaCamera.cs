using System;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>Valores da câmera que segue o personagem. Imutável e validado.</summary>
    public readonly struct ParametrosDaCamera
    {
        /// <summary>Cria os parâmetros.</summary>
        /// <param name="inclinacao">Quanto a câmera olha para baixo, em graus (mais que metade da lente e menos que 90).</param>
        /// <param name="lente">Campo de visão vertical, em graus (entre 0 e 180).</param>
        /// <param name="margens">Margens da área segura da tela.</param>
        /// <param name="zoom">Distância da câmera para cada tamanho.</param>
        /// <param name="tempoParaSeguir">Suavidade do movimento, em segundos (zero: sem suavidade).</param>
        /// <param name="tempoDoZoom">Suavidade do zoom, em segundos (zero: sem suavidade).</param>
        /// <param name="tempoAteOChefe">Duração da ida até o chefe e da volta, em segundos (zero: na hora).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public ParametrosDaCamera(float inclinacao, float lente, MargensDaTela margens, ZoomDaCamera zoom,
            float tempoParaSeguir, float tempoDoZoom, float tempoAteOChefe)
        {
            EnquadramentoDaCamera.ValidarAngulos(inclinacao, lente);
            if (!(zoom.DistanciaInicial > 0f))
            {
                throw new ArgumentException("O zoom precisa ser criado pelo construtor com valores.", nameof(zoom));
            }

            Inclinacao = inclinacao;
            Lente = lente;
            Margens = margens;
            Zoom = zoom;
            TempoParaSeguir = ValidarTempo(tempoParaSeguir, nameof(tempoParaSeguir));
            TempoDoZoom = ValidarTempo(tempoDoZoom, nameof(tempoDoZoom));
            TempoAteOChefe = ValidarTempo(tempoAteOChefe, nameof(tempoAteOChefe));
        }

        /// <summary>Quanto a câmera olha para baixo, em graus.</summary>
        public float Inclinacao { get; }

        /// <summary>Campo de visão vertical, em graus.</summary>
        public float Lente { get; }

        /// <summary>Margens da área segura da tela.</summary>
        public MargensDaTela Margens { get; }

        /// <summary>Distância da câmera para cada tamanho.</summary>
        public ZoomDaCamera Zoom { get; }

        /// <summary>Suavidade do movimento, em segundos (<see cref="Suavizacao.Fracao"/>).</summary>
        public float TempoParaSeguir { get; }

        /// <summary>Suavidade do zoom, em segundos (<see cref="Suavizacao.Fracao"/>).</summary>
        public float TempoDoZoom { get; }

        /// <summary>Duração da ida até o chefe e da volta, em segundos.</summary>
        public float TempoAteOChefe { get; }

        private static float ValidarTempo(float tempo, string nome)
        {
            if (!(tempo >= 0f) || float.IsInfinity(tempo))
            {
                throw new ArgumentException("O tempo precisa ser finito e não negativo.", nome);
            }

            return tempo;
        }
    }
}
