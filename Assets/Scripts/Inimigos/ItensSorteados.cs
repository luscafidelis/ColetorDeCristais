namespace ColetorDeCristais.Inimigos
{
    /// <summary>Os itens que um faxineiro derruba ao morrer, sorteados por <see cref="ItensDoFaxineiro"/>.</summary>
    public readonly struct ItensSorteados
    {
        /// <summary>Cria o resultado de um sorteio.</summary>
        /// <param name="carnes">Quantas carnes caem.</param>
        /// <param name="produto">Índice do produto sorteado na lista, ou −1 sem produto.</param>
        /// <param name="cristais">Quantos cristais de experiência caem.</param>
        public ItensSorteados(int carnes, int produto, int cristais)
        {
            Carnes = carnes;
            Produto = produto;
            Cristais = cristais;
        }

        /// <summary>Quantas carnes caem.</summary>
        public int Carnes { get; }

        /// <summary>Índice do produto sorteado na lista, ou −1 sem produto.</summary>
        public int Produto { get; }

        /// <summary>Quantos cristais de experiência caem.</summary>
        public int Cristais { get; }

        /// <summary>Indica se caiu um produto.</summary>
        public bool TemProduto => Produto >= 0;

        /// <summary>Quantos itens caem ao todo.</summary>
        public int Total => Carnes + (TemProduto ? 1 : 0) + Cristais;
    }
}
