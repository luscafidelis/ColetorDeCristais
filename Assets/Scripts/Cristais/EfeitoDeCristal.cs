using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Ponto de extensão para os efeitos de um cristal (ex.: velocidade, ímã, investida).
    /// Cada efeito é uma subclasse deste ScriptableObject, criada como asset e colocada na lista
    /// de efeitos da <see cref="DefinicaoCristal"/> (itens do chão) ou da
    /// <see cref="ColetorDeCristais.Evolucao.OpcaoDeEvolucao"/> (ofertas). Exemplo: <see cref="EfeitoDeVelocidade"/>.
    /// </summary>
    public abstract class EfeitoDeCristal : ScriptableObject
    {
        /// <summary>Aplica o efeito no jogador que coletou o cristal ou escolheu a oferta.</summary>
        /// <param name="coletor">Componente de coleta do jogador; a partir dele dá para chegar aos outros componentes.</param>
        public abstract void Aplicar(ColetorDoJogador coletor);

        /// <summary>
        /// Indica se uma oferta com este efeito pode aparecer agora (ex.: liberar algo já liberado não faria nada).
        /// Não muda a coleta no chão.
        /// </summary>
        /// <param name="coletor">O jogador que receberia o efeito.</param>
        public virtual bool PodeSerOferecido(ColetorDoJogador coletor) => true;
    }
}
