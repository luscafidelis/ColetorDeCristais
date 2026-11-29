using System.Collections.Generic;
using ColetorDeCristais.Evolucao;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Dados de um tipo de cristal, guardados como asset (ScriptableObject).
    /// Vários cristais na cena podem apontar para a mesma definição: mudar o asset muda todos.
    /// Crie pelo menu <i>Assets &gt; Create &gt; Coletor de Cristais &gt; Definição de Cristal</i>.
    /// </summary>
    [CreateAssetMenu(fileName = "NovoCristal", menuName = "Coletor de Cristais/Definição de Cristal")]
    public class DefinicaoCristal : ScriptableObject
    {
        [Tooltip("Identificador único e estável do tipo de cristal (usado na contagem). Ex.: cristal-base")]
        [SerializeField] private string identificador = "cristal-base";

        [Tooltip("Nome legível do cristal.")]
        [SerializeField] private string nomeExibicao = "Cristal";

        [Tooltip("Efeitos aplicados ao jogador na coleta, em ordem (ex.: EfeitoDeVelocidade). Pode ficar vazio.")]
        [SerializeField] private List<EfeitoDeCristal> efeitos = new List<EfeitoDeCristal>();

        [Tooltip("Quanto o ímã do jogador puxa este cristal: Completa, Reduzida ou Nenhuma (valores na DefinicaoIma).")]
        [SerializeField] private AtracaoDoIma atracaoDoIma = AtracaoDoIma.Completa;

        [Tooltip("Pontos de experiência por coleta. Zero não dá experiência.")]
        [Min(0)]
        [SerializeField] private int experiencia;

        [Tooltip("Cartaz que explica o item na primeira coleta e na tela de pausa. Vazio: o item não é explicado.")]
        [SerializeField] private OpcaoDeEvolucao cartaz;

        /// <summary>Identificador único do tipo de cristal.</summary>
        public string Identificador => identificador;

        /// <summary>Nome legível do cristal.</summary>
        public string NomeExibicao => nomeExibicao;

        /// <summary>Efeitos aplicados ao jogador quando um cristal deste tipo é coletado.</summary>
        public IReadOnlyList<EfeitoDeCristal> Efeitos => efeitos;

        /// <summary>Quanto o ímã do jogador puxa este cristal.</summary>
        public AtracaoDoIma AtracaoDoIma => atracaoDoIma;

        /// <summary>Pontos de experiência por coleta (zero ou mais).</summary>
        public int Experiencia => Mathf.Max(0, experiencia);

        /// <summary>
        /// Cartaz que explica o item (nulo: sem explicação). Pode ser o mesmo da oferta do item ou um só de aviso.
        /// </summary>
        public OpcaoDeEvolucao Cartaz => cartaz;
    }
}
