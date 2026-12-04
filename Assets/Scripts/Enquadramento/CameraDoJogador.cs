using System;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Partida;
using UnityEngine;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>
    /// Câmera que segue o jogador dentro dos limites do nível, se afasta quando ele cresce e vai até o chefe na vez dele.
    /// As contas ficam no <see cref="SeguidorDaCamera"/>.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Roda no <c>LateUpdate</c>, depois dos outros componentes (<see cref="DefaultExecutionOrderAttribute"/>): o
    /// jogador já andou, e o chefe já apareceu ou sumiu neste quadro.</item>
    /// <item>Usa o tempo do jogo, então para junto com ele nas ofertas e na pausa.</item>
    /// <item>Só usa a posição do jogador no chão: quando ele cai num vão, a câmera não desce.</item>
    /// <item>Sem os valores, a partida, o jogador ou os limites do nível, registra um erro e a câmera fica parada. Sem
    /// <see cref="CorpoDoJogador"/>, o zoom não muda. Sem <see cref="ApresentacaoDoChefe"/> na partida, ou sem o objeto do
    /// chefe, ela não vai até ele.</item>
    /// </list>
    /// </remarks>
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(Camera))]
    public class CameraDoJogador : MonoBehaviour
    {
        [Tooltip("Valores da câmera (asset DefinicaoCamera).")]
        [SerializeField] private DefinicaoCamera definicao;

        [Tooltip("Partida da cena. O jogador e os limites do nível vêm dela.")]
        [SerializeField] private ControladorDaPartida partida;

        private Camera _camera;
        private Transform _jogador;
        private CorpoDoJogador _corpo;
        private ApresentacaoDoChefe _apresentacao;

        /// <summary>O movimento da câmera. Nulo se faltar algo ou se algum valor for inválido.</summary>
        public SeguidorDaCamera Seguidor { get; private set; }

        private Vector2 NoChao => new Vector2(_jogador.position.x, _jogador.position.z);

        private float Tamanho => _corpo != null ? _corpo.Tamanho.ValorFinal : 0f;

        // Onde está o chefe, só na vez dele (na luta, a câmera segue o jogador).
        private Vector2? Chefe
        {
            get
            {
                if (_apresentacao == null || _apresentacao.Chefe == null || !ApresentacaoDoChefe.CameraVaiAteOChefe(partida.Ciclo))
                {
                    return null;
                }

                var posicao = _apresentacao.Chefe.transform.position;
                return new Vector2(posicao.x, posicao.z);
            }
        }

        /// <summary>Aplica a uma câmera a lente, a inclinação e o fundo liso.</summary>
        /// <param name="camera">A câmera.</param>
        /// <param name="valores">Os valores da câmera.</param>
        /// <exception cref="ArgumentException">Se algum valor for inválido.</exception>
        public static void Configurar(Camera camera, DefinicaoCamera valores)
        {
            var parametros = valores.Parametros;
            camera.fieldOfView = parametros.Lente;
            camera.transform.rotation = Quaternion.Euler(parametros.Inclinacao, 0f, 0f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = valores.CorDoFundo;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (definicao == null || partida == null || partida.Jogador == null || partida.Nivel == null)
            {
                Debug.LogError($"{name}: a câmera precisa de DefinicaoCamera e de uma partida com jogador e nível; ela vai ficar parada.", this);
                enabled = false;
                return;
            }

            try
            {
                Seguidor = new SeguidorDaCamera(definicao.Parametros, partida.Nivel.LimitesDaCamera);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos em {definicao.name} ou {partida.Nivel.name} ({erro.Message}); a câmera vai ficar parada.", this);
                enabled = false;
                return;
            }

            _jogador = partida.Jogador.transform;
            _corpo = partida.Jogador.GetComponent<CorpoDoJogador>();
            _apresentacao = partida.GetComponent<ApresentacaoDoChefe>();
            Configurar(_camera, definicao);
        }

        // No Start, o corpo do jogador já tem o tamanho inicial.
        private void Start()
        {
            Seguidor.Posicionar(NoChao, Tamanho, _camera.aspect);
            transform.position = Seguidor.Posicao;
        }

        private void LateUpdate() => Atualizar(Time.deltaTime);

        // O quadro inteiro, com o tempo à parte, para os testes.
        private void Atualizar(float deltaTempo)
        {
            Seguidor.Atualizar(NoChao, Tamanho, _camera.aspect, Chefe, deltaTempo);
            transform.position = Seguidor.Posicao;
        }
    }
}
