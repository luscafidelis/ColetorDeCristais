namespace ColetorDeCristais.Inimigos
{
    /// <summary>O que o toque entre o faxineiro e o Carniça faz.</summary>
    public enum ReacaoAoToque
    {
        /// <summary>Nada: não encostou, o Bote já tratou o contato ou o Carniça está num Bote.</summary>
        Nenhuma,

        /// <summary>O Carniça é grande o bastante e come o faxineiro.</summary>
        Comer,

        /// <summary>O faxineiro dá a batida fraca no Carniça.</summary>
        Bater,
    }
}
