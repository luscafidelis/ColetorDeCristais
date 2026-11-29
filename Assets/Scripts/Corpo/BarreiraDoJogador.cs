using ColetorDeCristais.Atributos;
using ColetorDeCristais.Habilidades;
using UnityEngine;
using UnityEngine.Rendering;

namespace ColetorDeCristais.Corpo
{
    /// <summary>
    /// Barreira de gelo do jogador: bloqueia batidas (pelo <see cref="CorpoDoJogador"/>), deixa lentos os carrinhos
    /// que estão perto e mostra no chão um anel com o raio da lentidão.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Os bloqueios e a recarga ficam na <see cref="BarreiraDeGelo"/>. O total de bloqueios, a recarga e o raio
    /// são <see cref="Atributo"/>s: os itens aplicam modificadores neles. Os valores base vêm da
    /// <see cref="DefinicaoBarreira"/>.</item>
    /// <item>A lentidão e o anel só existem com pelo menos um bloqueio pronto e não mudam com o tamanho do
    /// personagem: o raio é em metros, a partir do centro dele.</item>
    /// <item>Desligada (fora das ondas), a recarga para, o anel some e os carrinhos voltam ao normal.</item>
    /// <item>O anel é criado aqui, fora da hierarquia do personagem, para não mudar de tamanho nem piscar com ele.</item>
    /// </list>
    /// </remarks>
    public class BarreiraDoJogador : MonoBehaviour
    {
        private const int SegmentosDoAnel = 64;

        [Tooltip("Valores da barreira (asset DefinicaoBarreira).")]
        [SerializeField] private DefinicaoBarreira definicao;

        private CharacterController _controlador;
        private GameObject _anel;
        private Mesh _malha;
        private float _raioDesenhado = -1f;

        /// <summary>Bloqueios prontos, total e recarga em andamento.</summary>
        public BarreiraDeGelo Barreira { get; } = new BarreiraDeGelo();

        /// <summary>Total de bloqueios (base 0). Cada sorvete soma 1.</summary>
        public Atributo Bloqueios { get; } = new Atributo(0f, valorMinimo: 0f);

        /// <summary>Segundos para um bloqueio voltar. Nulo se a definição faltar.</summary>
        public Atributo Recarga { get; private set; }

        /// <summary>Raio da lentidão, em metros. Nulo se a definição faltar.</summary>
        public Atributo Raio { get; private set; }

        private void Awake()
        {
            _controlador = GetComponent<CharacterController>();
            if (definicao == null)
            {
                Debug.LogError($"{name}: a barreira não tem DefinicaoBarreira; ela não vai funcionar.", this);
                return;
            }

            Recarga = new Atributo(definicao.Recarga, valorMinimo: definicao.RecargaMinima);
            Raio = new Atributo(definicao.Raio, valorMinimo: 0f);
        }

        private void OnDisable() => MostrarAnel(false);

        private void OnDestroy()
        {
            if (_anel != null)
            {
                Destroy(_anel);
            }

            if (_malha != null)
            {
                Destroy(_malha);
            }
        }

        private void Update()
        {
            if (Recarga == null)
            {
                return;
            }

            AtualizarTotal();
            Barreira.Atualizar(Time.deltaTime, Recarga.ValorFinal);
        }

        private void LateUpdate()
        {
            var visivel = Recarga != null && Barreira.Ativa && definicao.MaterialDoAnel != null;
            if (visivel)
            {
                PrepararAnel();
                _anel.transform.position = new Vector3(transform.position.x, AlturaDoAnel(), transform.position.z);
            }

            MostrarAnel(visivel);
        }

        /// <summary>
        /// Passa o atributo <see cref="Bloqueios"/> para a barreira. Chamado a cada quadro e pelo efeito do item, para
        /// o bloqueio novo já valer na hora.
        /// </summary>
        public void AtualizarTotal()
        {
            var total = Mathf.FloorToInt(Bloqueios.ValorFinal);
            if (total != Barreira.Total)
            {
                Barreira.DefinirTotal(total);
            }
        }

        /// <summary>Tenta bloquear uma batida. Desligada ou sem bloqueio pronto, não bloqueia.</summary>
        /// <returns><c>true</c> se a batida foi bloqueada.</returns>
        public bool TentarBloquear() =>
            enabled && Recarga != null && Barreira.TentarBloquear(Recarga.ValorFinal);

        /// <summary>Por quanto multiplicar a velocidade de um obstáculo a esta distância do personagem (1 = normal).</summary>
        /// <param name="distancia">Distância no chão, em metros, do centro do personagem até o obstáculo.</param>
        public float FatorDeVelocidade(float distancia) =>
            enabled && Raio != null && Barreira.Ativa && distancia <= Raio.ValorFinal ? 1f - definicao.Lentidao : 1f;

        private void PrepararAnel()
        {
            if (_anel == null)
            {
                _malha = new Mesh { name = "AnelDaBarreira" };
                _anel = new GameObject("AnelDaBarreira");
                _anel.AddComponent<MeshFilter>().sharedMesh = _malha;
                var desenho = _anel.AddComponent<MeshRenderer>();
                desenho.sharedMaterial = definicao.MaterialDoAnel;
                desenho.shadowCastingMode = ShadowCastingMode.Off;
                desenho.receiveShadows = false;
            }

            var raio = Raio.ValorFinal;
            if (Mathf.Approximately(raio, _raioDesenhado))
            {
                return;
            }

            _raioDesenhado = raio;
            var interno = Mathf.Max(0f, raio - definicao.LarguraDoAnel);
            MalhaDeAnel.Gerar(interno, Mathf.Max(raio, interno + 0.01f), SegmentosDoAnel, out var vertices, out var triangulos);
            _malha.Clear();
            _malha.vertices = vertices;
            _malha.triangles = triangulos;
            _malha.RecalculateNormals();
            _malha.RecalculateBounds();
        }

        private void MostrarAnel(bool visivel)
        {
            if (_anel != null && _anel.activeSelf != visivel)
            {
                _anel.SetActive(visivel);
            }
        }

        private float AlturaDoAnel()
        {
            if (_controlador == null)
            {
                return definicao.AlturaDoAnel;
            }

            return RegraDeTamanho.AlturaDosPes(transform.position.y, _controlador.center.y, _controlador.height, transform.lossyScale.y)
                + definicao.AlturaDoAnel;
        }
    }
}
