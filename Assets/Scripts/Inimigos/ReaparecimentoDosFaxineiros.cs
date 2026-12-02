using System;
using System.Collections.Generic;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// Faz os faxineiros reaparecerem durante as ondas, pela <see cref="RegraDoReaparecimento"/>, num lugar fora da tela.
    /// Fica no objeto do <see cref="ControladorDoNivel"/>.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O relógio só anda durante uma onda da partida do nível (<see cref="ControladorDoNivel.Partida"/>); na pausa e
    /// na escolha de oferta, o tempo do jogo para. Sem partida, ninguém reaparece.</item>
    /// <item>O lugar é sorteado na área dos itens novos do nível, fora das zonas sem itens novos. Ele precisa ficar fora da
    /// vista da câmera, com a margem da definição, e sem nada sólido na cápsula do faxineiro mais a folga (paredes, peças,
    /// carrinhos, o Carniça e outros faxineiros). Sem lugar, tenta de novo no quadro seguinte.</item>
    /// <item>Os faxineiros novos ficam no <i>Grupo</i>, dentro do nível, virados para o leste. Contam como vivos só os
    /// criados aqui e ainda não mortos.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(ControladorDoNivel))]
    public class ReaparecimentoDosFaxineiros : MonoBehaviour
    {
        [Tooltip("Valores do reaparecimento (asset DefinicaoReaparecimento).")]
        [SerializeField] private DefinicaoReaparecimento definicao;

        [Tooltip("A câmera do jogo: os faxineiros reaparecem fora da vista dela. Vazio: a câmera principal.")]
        [SerializeField] private Camera cameraDoJogo;

        [Tooltip("Pai dos faxineiros novos, dentro do nível. Vazio: o próprio nível.")]
        [SerializeField] private Transform grupo;

        // A base da cápsula do faxineiro fica a esta altura do chão, ou mais (o piso não conta na medida).
        private const float AlturaMinimaDaBase = 0.01f;

        private readonly List<Faxineiro> _vivos = new List<Faxineiro>();
        private readonly Plane[] _planos = new Plane[6];
        private ControladorDoNivel _nivel;
        private CapsuleCollider _capsula;
        private bool _avisouSemCamera;
        private bool _avisouSemArea;

        /// <summary>A regra do reaparecimento. Nula sem definição, sem prefab válido ou com valores inválidos.</summary>
        public RegraDoReaparecimento Regra { get; private set; }

        /// <summary>Quantos faxineiros criados aqui estão vivos.</summary>
        public int Vivos
        {
            get
            {
                _vivos.RemoveAll(faxineiro => faxineiro == null || faxineiro.Morto);
                return _vivos.Count;
            }
        }

        private void Start()
        {
            _nivel = GetComponent<ControladorDoNivel>();
            _capsula = definicao != null && definicao.Prefab != null ? definicao.Prefab.GetComponent<CapsuleCollider>() : null;
            if (_capsula == null || definicao.Prefab.GetComponent<Faxineiro>() == null)
            {
                Debug.LogError($"{name}: o reaparecimento precisa de uma definição com o prefab do faxineiro (Faxineiro e " +
                               "CapsuleCollider); ninguém vai reaparecer.", this);
                enabled = false;
                return;
            }

            try
            {
                Regra = new RegraDoReaparecimento(definicao.PrimeiraOnda, definicao.Intervalo, definicao.MaximoDeVivos);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos em {definicao.name} ({erro.Message}); ninguém vai reaparecer.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            var partida = _nivel.Partida;
            if (partida != null && partida.Ciclo != null && partida.Ciclo.EmOnda)
            {
                Atualizar(Time.deltaTime, partida.Ciclo.Onda);
            }
        }

        /// <summary>
        /// Anda o relógio pelo tempo de onda dado e, se for a hora e houver lugar, cria um faxineiro (público para testes
        /// pela CLI).
        /// </summary>
        /// <param name="segundos">Tempo de onda do quadro.</param>
        /// <param name="onda">A onda atual.</param>
        /// <returns>O faxineiro criado, ou nulo.</returns>
        public Faxineiro Atualizar(float segundos, int onda)
        {
            if (Regra == null || !Regra.Atualizar(segundos, onda, Vivos) || !AcharLugar(out var lugar))
            {
                return null;
            }

            var pai = grupo != null ? grupo : transform;
            var objeto = Instantiate(definicao.Prefab, new Vector3(lugar.x, transform.position.y, lugar.y),
                Quaternion.identity, pai);
            Regra.Confirmar();
            objeto.name = $"{definicao.Prefab.name}_{Regra.Criados}";
            var faxineiro = objeto.GetComponent<Faxineiro>();
            _vivos.Add(faxineiro);
            Physics.SyncTransforms();
            return faxineiro;
        }

        /// <summary>
        /// Indica se o faxineiro, num lugar do chão (x = X, y = Z do mundo), ficaria fora da vista da câmera, com a margem
        /// da definição (público para testes pela CLI). Sem câmera, falso.
        /// </summary>
        public bool ForaDaTela(Vector2 lugar)
        {
            var olho = cameraDoJogo != null ? cameraDoJogo : Camera.main;
            if (olho == null)
            {
                return false;
            }

            GeometryUtility.CalculateFrustumPlanes(olho, _planos);
            return !GeometryUtility.TestPlanesAABB(_planos, Limites(lugar));
        }

        /// <summary>
        /// Indica se não há nada sólido na cápsula do faxineiro, mais a folga, num lugar do chão (público para testes pela
        /// CLI). Os gatilhos (itens) não contam.
        /// </summary>
        public bool Livre(Vector2 lugar)
        {
            var (raio, baixo, alto) = Medidas(definicao.FolgaEmVolta);
            var chao = new Vector3(lugar.x, transform.position.y, lugar.y);
            return !Physics.CheckCapsule(chao + Vector3.up * baixo, chao + Vector3.up * alto, raio, Physics.AllLayers,
                QueryTriggerInteraction.Ignore);
        }

        private bool AcharLugar(out Vector2 lugar)
        {
            lugar = Vector2.zero;
            var area = _nivel.Definicao != null ? _nivel.Definicao.AreaDosItensNovos : default;
            if (!area.Valido)
            {
                if (!_avisouSemArea)
                {
                    _avisouSemArea = true;
                    Debug.LogWarning($"{name}: o nível não tem área dos itens novos; ninguém vai reaparecer.", this);
                }

                return false;
            }

            if (cameraDoJogo == null && Camera.main == null)
            {
                if (!_avisouSemCamera)
                {
                    _avisouSemCamera = true;
                    Debug.LogWarning($"{name}: sem câmera, não dá para saber o que está fora da tela; ninguém vai reaparecer.", this);
                }

                return false;
            }

            return RegraDoReaparecimento.Sortear(area, _nivel.Definicao.ZonasSemItensNovos, _nivel.Sorteio,
                candidato => ForaDaTela(candidato) && Livre(candidato), definicao.Tentativas, out lugar);
        }

        // A caixa do faxineiro no lugar dado, com a margem da tela.
        private Bounds Limites(Vector2 lugar)
        {
            var (raio, baixo, alto) = Medidas(0f);
            var margem = definicao.MargemDaTela;
            var altura = alto - baixo + 2f * raio;
            var centro = new Vector3(lugar.x, transform.position.y + baixo - raio + altura * 0.5f, lugar.y);
            return new Bounds(centro, new Vector3(2f * (raio + margem), altura + 2f * margem, 2f * (raio + margem)));
        }

        // Raio e alturas dos centros das esferas de baixo e de cima da cápsula do prefab, a partir do chão, com a folga.
        private (float Raio, float Baixo, float Alto) Medidas(float folga)
        {
            var escala = definicao.Prefab.transform.localScale;
            var raio = _capsula.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z)) + folga;
            var altura = Mathf.Max(_capsula.height * Mathf.Abs(escala.y), 2f * raio);
            var pe = Mathf.Max((_capsula.center.y - _capsula.height * 0.5f) * Mathf.Abs(escala.y), AlturaMinimaDaBase);
            var baixo = pe + raio;
            var alto = Mathf.Max(pe + altura - raio, baixo);
            return (raio, baixo, alto);
        }
    }
}
