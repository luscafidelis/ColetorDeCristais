namespace ColetorDeCristais.Combate
{
    /// <summary>Alvo que pode receber dano (ex.: o <see cref="VidaDoInimigo"/>).</summary>
    public interface IRecebeDano
    {
        /// <summary>Indica se o alvo já morreu.</summary>
        bool Morto { get; }

        /// <summary>Tira vida do alvo.</summary>
        /// <param name="dano">Quanto tirar (finito e não negativo).</param>
        /// <returns>O que o dano fez.</returns>
        ResultadoDoDano ReceberDano(float dano);
    }
}
