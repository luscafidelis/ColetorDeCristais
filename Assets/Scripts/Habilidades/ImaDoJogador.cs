using ColetorDeCristais.Atributos;
using ColetorDeCristais.Cristais;
using UnityEngine;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Ímã do jogador (habilidade passiva): depois de liberado, puxa a cada quadro os cristais
    /// dentro do raio na direção do jogador. A coleta continua sendo a normal (trigger do cristal).
    /// Começa bloqueado; um item coletável o libera (<see cref="Liberar"/>).
    /// </summary>
    /// <remarks>
    /// Os cálculos ficam no <see cref="Ima"/>. O raio e a velocidade dependem da
    /// <see cref="DefinicaoCristal.AtracaoDoIma"/> de cada cristal e dos valores da <see cref="DefinicaoIma"/>.
    /// Um cristal só é puxado se nada sólido estiver entre ele e o jogador (ex.: uma parede), então ele
    /// nunca atravessa obstáculos.
    /// O raio da atração reduzida é um <see cref="Atributo"/> (<see cref="RaioReduzido"/>): os itens aplicam
    /// modificadores nele. O raio da atração completa (cristais) não tem bônus.
    /// </remarks>
    public class ImaDoJogador : MonoBehaviour
    {
        [Tooltip("Valores do ímã (asset DefinicaoIma).")]
        [SerializeField] private DefinicaoIma definicao;

        /// <summary>Estado da habilidade (liberada ou não).</summary>
        public Ima Ima { get; } = new Ima();

        /// <summary>
        /// Raio, em metros, da atração reduzida (comidas e produtos). A base vem da definição. Nulo se ela faltar.
        /// </summary>
        public Atributo RaioReduzido { get; private set; }

        /// <summary>
        /// Valores da atração reduzida, com os bônus do <see cref="RaioReduzido"/>. Só use com a definição presente.
        /// </summary>
        public ParametrosDeIma ParametrosReduzidos
        {
            get
            {
                // A base é lida de novo, para um ajuste do asset no Inspector valer na hora.
                var daDefinicao = definicao.ParametrosReduzidos;
                RaioReduzido.ValorBase = daDefinicao.Raio;
                return new ParametrosDeIma(RaioReduzido.ValorFinal, daDefinicao.VelocidadeMaxima, daDefinicao.FracaoNaBorda);
            }
        }

        /// <summary>Libera o ímã (chamado pelo efeito do item coletável).</summary>
        public void Liberar() => Ima.Liberar();

        private void Awake()
        {
            if (definicao == null)
            {
                Debug.LogError($"{name}: o ímã não tem DefinicaoIma; ele não vai funcionar.", this);
                return;
            }

            RaioReduzido = new Atributo(definicao.ParametrosReduzidos.Raio, valorMinimo: 0.01f);
        }

        private void Update()
        {
            if (!Ima.Liberada || RaioReduzido == null)
            {
                return;
            }

            var jogador = transform.position;
            var deltaTempo = Time.deltaTime;
            var completa = definicao.ParametrosCompletos;
            var reduzida = ParametrosReduzidos;
            var cristais = CristalColetavel.Ativos;
            for (var i = 0; i < cristais.Count; i++)
            {
                var cristal = cristais[i];
                var atracao = cristal.Definicao != null ? cristal.Definicao.AtracaoDoIma : (AtracaoDoIma?)null;
                var posicao = cristal.transform.position;
                if (Ima.TentarCalcularPuxao(cristal.Coletado, atracao, completa, reduzida, posicao, jogador, deltaTempo, out var novaPosicao)
                    && CaminhoLivre(posicao, jogador))
                {
                    cristal.transform.position = novaPosicao;
                }
            }
        }

        // Verifica, na altura do cristal, se algum collider sólido (não trigger) que não seja o próprio
        // jogador fica entre o cristal e o jogador.
        private bool CaminhoLivre(Vector3 cristal, Vector3 jogador)
        {
            var alvo = new Vector3(jogador.x, cristal.y, jogador.z);
            if (!Physics.Linecast(cristal, alvo, out var acerto, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return true;
            }

            return acerto.collider.transform.IsChildOf(transform);
        }
    }
}
