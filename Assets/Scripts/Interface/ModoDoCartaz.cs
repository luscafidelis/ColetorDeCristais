namespace ColetorDeCristais.Interface
{
    /// <summary>O que um <see cref="CartazDeOferta"/> mostra embaixo do preço e se ele pode ser escolhido.</summary>
    public enum ModoDoCartaz
    {
        /// <summary>Tela de ofertas: o efeito, a observação e a tecla, com botão.</summary>
        Oferta,

        /// <summary>Tela de pausa: o efeito e a observação, sem tecla nem botão.</summary>
        Detalhes,

        /// <summary>Cartaz lateral de item novo: a dica e o lembrete da pausa, sem botão.</summary>
        Aviso,
    }
}
