namespace ColetorDeCristais.Habilidades
{
    /// <summary>O que a <see cref="Investida"/> faz ao tocar num inimigo.</summary>
    public enum ReacaoAoInimigo
    {
        /// <summary>O contato não conta: não há investida, ou ela não vai contra o inimigo.</summary>
        Ignora,

        /// <summary>O inimigo está morto: a investida passa por ele, sem gastar ricochete nem mudar de direção.</summary>
        Atravessa,

        /// <summary>O inimigo continua vivo, e a investida ricocheteou nele, gastando um ricochete.</summary>
        Ricocheteia,

        /// <summary>
        /// O inimigo continua vivo e segura a investida como uma parede, sem ricochete: de frente, ela para; de lado,
        /// desliza.
        /// </summary>
        Segura
    }
}
