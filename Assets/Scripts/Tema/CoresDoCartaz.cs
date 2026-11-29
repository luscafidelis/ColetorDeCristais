using UnityEngine;

namespace ColetorDeCristais.Tema
{
    /// <summary>
    /// Cores dos cartazes de oferta. Imitam um cartaz de mercado e se destacam de propósito do tema sombrio, como os
    /// modelos coloridos do mercado; por isso, ficam separadas da <see cref="PaletaDoTema"/>.
    /// </summary>
    public static class CoresDoCartaz
    {
        /// <summary>Amarelo-ouro: o fundo do cartaz.</summary>
        public static readonly Color Fundo = new Color32(0xFF, 0xD2, 0x1F, 0xFF);

        /// <summary>Vermelho: a moldura, a faixa e o preço.</summary>
        public static readonly Color Vermelho = new Color32(0xD8, 0x1E, 0x1E, 0xFF);

        /// <summary>Creme: o fundo da observação.</summary>
        public static readonly Color Creme = new Color32(0xFF, 0xF3, 0xD6, 0xFF);

        /// <summary>Preto: o nome, o efeito e as sombras.</summary>
        public static readonly Color Preto = new Color32(0x1A, 0x12, 0x0E, 0xFF);

        /// <summary>Branco: o texto da faixa e a borda do cartaz selecionado.</summary>
        public static readonly Color Branco = Color.white;

        /// <summary>Véu sobre os cartazes que não estão selecionados.</summary>
        public static readonly Color Veu = new Color(0f, 0f, 0f, 0.35f);

        /// <summary>Véu sobre o jogo, atrás dos cartazes.</summary>
        public static readonly Color VeuDoJogo = new Color(0f, 0f, 0f, 0.7f);
    }
}
