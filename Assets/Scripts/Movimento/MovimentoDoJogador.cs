using System;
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
    /// <para><b>Chão escorregadio</b> (<see cref="Escorregar"/>, ex.: o sangue): a velocidade passa a mudar aos poucos,
    /// com a aceleração dada (<see cref="CalculadoraDeMovimento.Deslizar"/>), e depois do <c>Move</c> vira a velocidade
    /// real do <see cref="CharacterController"/>: bater numa parede tira a parte que ia contra ela. Fora dele, a
    /// velocidade é sempre a pedida pela entrada, como antes. <see cref="Suspenso"/> zera a velocidade (depois de um Bote,
    /// o andar recomeça parado); <see cref="SoGirar"/> só tira a entrada, então o personagem desliza até parar.</para>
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
        private float _aceleracaoEscorregando;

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

        /// <summary>Indica se o chão está escorregadio (ver <see cref="Escorregar"/>).</summary>
        public bool Escorregando { get; private set; }

        /// <summary>Velocidade horizontal do andar no último quadro, em m/s (zero suspenso).</summary>
        public Vector3 VelocidadeDoAndar { get; private set; }

        /// <summary>
        /// Deixa o chão escorregadio: a velocidade do andar passa a mudar no máximo <paramref name="aceleracao"/> m/s por
        /// segundo.
        /// </summary>
        /// <param name="aceleracao">Em m/s²; finita e maior que zero.</param>
        /// <exception cref="ArgumentException">Se a aceleração não for finita ou não for maior que zero.</exception>
        public void Escorregar(float aceleracao)
        {
            if (float.IsNaN(aceleracao) || float.IsInfinity(aceleracao) || aceleracao <= 0f)
            {
                throw new ArgumentException("A aceleração do chão escorregadio precisa ser finita e maior que zero.",
                    nameof(aceleracao));
            }

            _aceleracaoEscorregando = aceleracao;
            Escorregando = true;
        }

        /// <summary>Volta ao chão normal: o controle é imediato de novo.</summary>
        public void PararDeEscorregar() => Escorregando = false;

        /// <summary>Zera a velocidade do andar: no chão escorregadio, o próximo quadro começa parado (ex.: um tranco).</summary>
        public void ZerarVelocidade() => VelocidadeDoAndar = Vector3.zero;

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
                VelocidadeDoAndar = Vector3.zero;
                return;
            }

            Mover(LerEntrada(), deltaTempo);
        }

        // Anda e gira um quadro com a entrada dada.
        private void Mover(Vector2 entrada, float deltaTempo)
        {
            if (Escorregando)
            {
                var desejada = SoGirar
                    ? Vector3.zero
                    : CalculadoraDeMovimento.CalcularDeslocamento(entrada, Velocidade.ValorFinal, 1f);
                VelocidadeDoAndar = CalculadoraDeMovimento.Deslizar(VelocidadeDoAndar, desejada,
                    _aceleracaoEscorregando, deltaTempo);
                if (deltaTempo > 0f && VelocidadeDoAndar != Vector3.zero)
                {
                    var antes = transform.position;
                    var pedido = VelocidadeDoAndar * deltaTempo;
                    _controlador.Move(pedido);

                    // O CharacterController ignora passos menores que o minMoveDistance (comum partindo do repouso
                    // com quadros curtos): aí a velocidade pedida continua, senão ela voltaria a zero e nunca cresceria.
                    if (pedido.magnitude >= _controlador.minMoveDistance)
                    {
                        var real = (transform.position - antes) / deltaTempo;
                        VelocidadeDoAndar = new Vector3(real.x, 0f, real.z);
                    }
                }
            }
            else if (!SoGirar)
            {
                var deslocamento = CalculadoraDeMovimento.CalcularDeslocamento(entrada, Velocidade.ValorFinal, deltaTempo);
                _controlador.Move(deslocamento);
                VelocidadeDoAndar = deltaTempo > 0f ? deslocamento / deltaTempo : Vector3.zero;
            }
            else
            {
                VelocidadeDoAndar = Vector3.zero;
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
