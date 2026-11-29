using ColetorDeCristais.Atributos;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ColetorDeCristais.Movimento
{
    /// <summary>
    /// Move o personagem no chão da arena a partir da ação "Move" do Input System.
    /// É só a ponte com a Unity: lê a entrada, pede os cálculos à <see cref="CalculadoraDeMovimento"/>
    /// e aplica o resultado no <see cref="CharacterController"/> e na rotação.
    /// </summary>
    /// <remarks>
    /// A velocidade é um <see cref="Atributo"/> (valor base <see cref="velocidadeBase"/>, mínimo 0),
    /// para que itens possam aplicar modificadores sobre ela. Os modificadores temporários
    /// perdem tempo aqui, uma vez por quadro.
    /// O personagem não pula nem cai: o deslocamento é sempre horizontal (chão plano).
    /// </remarks>
    [RequireComponent(typeof(CharacterController))]
    public class MovimentoDoJogador : MonoBehaviour
    {
        [Tooltip("Ação de movimento (Vector2). No projeto: InputSystem_Actions > Player/Move.")]
        [SerializeField] private InputActionReference acaoMover;

        [Tooltip("Velocidade base em metros por segundo, antes dos modificadores.")]
        [Min(0f)]
        [SerializeField] private float velocidadeBase = 3.5f;

        [Tooltip("Velocidade do giro em direção ao movimento, em graus por segundo.")]
        [Min(0f)]
        [SerializeField] private float velocidadeDeGiro = 720f;

        private CharacterController _controlador;

        /// <summary>Velocidade do personagem em m/s. Aplique modificadores aqui (ex.: itens de velocidade).</summary>
        public Atributo Velocidade { get; private set; }

        /// <summary>
        /// Lê a entrada de movimento agora (x → X do mundo, y → Z), mesmo quando suspenso.
        /// Lê direto da ação, então quem roda antes deste componente no quadro já recebe a entrada atual.
        /// </summary>
        public Vector2 LerEntrada() => acaoMover != null ? acaoMover.action.ReadValue<Vector2>() : Vector2.zero;

        /// <summary>
        /// Quando <c>true</c>, o componente não move nem gira o personagem (ex.: durante a investida, que
        /// faz o próprio deslocamento). Os modificadores continuam perdendo tempo.
        /// </summary>
        public bool Suspenso { get; set; }

        /// <summary>
        /// Quando <c>true</c>, o personagem fica parado e só gira para o lado da entrada (ex.: carregando a investida).
        /// </summary>
        public bool SoGirar { get; set; }

        private void Awake()
        {
            _controlador = GetComponent<CharacterController>();
            Velocidade = new Atributo(velocidadeBase, valorMinimo: 0f);
        }

        private void OnEnable()
        {
            if (acaoMover != null)
            {
                acaoMover.action.Enable();
            }
            else
            {
                Debug.LogWarning($"{name}: a ação de movimento não foi definida no Inspector.", this);
            }
        }

        private void OnDisable()
        {
            if (acaoMover != null)
            {
                acaoMover.action.Disable();
            }
        }

        private void Update()
        {
            var deltaTempo = Time.deltaTime;
            Velocidade.Atualizar(deltaTempo);

            if (Suspenso)
            {
                return;
            }

            var entrada = LerEntrada();

            if (!SoGirar)
            {
                _controlador.Move(CalculadoraDeMovimento.CalcularDeslocamento(entrada, Velocidade.ValorFinal, deltaTempo));
            }

            if (CalculadoraDeMovimento.TentarCalcularAnguloAlvo(entrada, out var anguloAlvo))
            {
                var anguloAtual = transform.eulerAngles.y;
                var novoAngulo = CalculadoraDeMovimento.GirarEmDirecao(anguloAtual, anguloAlvo, velocidadeDeGiro, deltaTempo);
                transform.rotation = Quaternion.Euler(0f, novoAngulo, 0f);
            }
        }
    }
}
