namespace ColetorDeCristais.Combate
{
    /// <summary>O que um dano fez em quem tem <see cref="Vida"/>.</summary>
    public enum ResultadoDoDano
    {
        /// <summary>Nada mudou (ex.: já estava morto ou o dano era zero).</summary>
        Ignorado,

        /// <summary>Perdeu vida e continua vivo.</summary>
        Dano,

        /// <summary>Este dano acabou com a vida.</summary>
        Morte
    }
}
