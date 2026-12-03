using System;
using ColetorDeCristais.Atributos;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// O efeito do sangue na recarga do Bote (C# puro): um modificador multiplicativo no ritmo da recarga, que faz ela
    /// passar mais rápido enquanto o Carniça está no sangue.
    /// </summary>
    /// <remarks>
    /// Estar numa poça ou em várias dá o mesmo efeito: quem usa põe um modificador só e o tira ao sair.
    /// </remarks>
    public static class RecargaNaPoca
    {
        /// <summary>
        /// Cria o modificador do ritmo da recarga no sangue.
        /// </summary>
        /// <param name="ritmo">Quantas vezes mais rápido a recarga passa (1 = sem efeito; maior que zero).</param>
        /// <param name="origem">Quem aplica o modificador.</param>
        /// <returns>Um modificador percentual multiplicativo que multiplica o ritmo por <paramref name="ritmo"/>.</returns>
        /// <exception cref="ArgumentException">Se o ritmo não for finito ou não for maior que zero.</exception>
        public static Modificador CriarModificador(float ritmo, object origem)
        {
            if (float.IsNaN(ritmo) || float.IsInfinity(ritmo) || ritmo <= 0f)
            {
                throw new ArgumentException("O ritmo da recarga no sangue precisa ser finito e maior que zero.",
                    nameof(ritmo));
            }

            return Modificador.PercentualMultiplicativo(ritmo - 1f, origem);
        }
    }
}
