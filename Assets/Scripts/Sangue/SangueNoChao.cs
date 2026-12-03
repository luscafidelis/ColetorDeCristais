using System;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// O sangue do chão do nível: guarda as poças num <see cref="CampoDeSangue"/> e as desenha num plano rente ao chão,
    /// com o shader <c>ColetorDeCristais/SangueNoChao</c>, que une as poças próximas.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O plano cobre a <see cref="area"/> (x e z do mundo) na <see cref="altura"/>. Ele é montado no <c>Awake</c>.</item>
    /// <item>As poças vão para o material por um <see cref="MaterialPropertyBlock"/>, só quando mudam (uma nova ou uma que
    /// cresceu). Sem poças, o desenho fica desligado.</item>
    /// <item>As poças crescem no tempo do jogo (<see cref="Time.deltaTime"/>): param na pausa e nas ofertas.</item>
    /// <item>Duram até a cena acabar: recomeçar a partida recarrega a cena e limpa o chão.</item>
    /// <item>Sem definição ou com valores inválidos, registra um erro e se desliga: <see cref="CriarPoca"/> não faz nada.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SangueNoChao : MonoBehaviour
    {
        private static readonly int IdDasPocas = Shader.PropertyToID("_Pocas");
        private static readonly int IdDasFases = Shader.PropertyToID("_Fases");
        private static readonly int IdDaQuantidade = Shader.PropertyToID("_QuantidadeDePocas");
        private static readonly int IdDoSuporte = Shader.PropertyToID("_Suporte");
        private static readonly int IdDaVariacao = Shader.PropertyToID("_VariacaoDaBorda");

        [Tooltip("Os valores das poças.")]
        [SerializeField] private DefinicaoSangue definicao;

        [Tooltip("A parte do chão que pode ter sangue (x e z do mundo).")]
        [SerializeField] private Retangulo area = new Retangulo(Vector2.zero, new Vector2(10f, 10f));

        [Tooltip("Altura do plano do sangue no mundo, em metros: um pouco acima do chão.")]
        [SerializeField] private float altura = 0.01f;

        private readonly Vector4[] _pocas = new Vector4[CampoDeSangue.MaximoDePocas];
        private readonly Vector4[] _fases = new Vector4[CampoDeSangue.MaximoDePocas];
        private MaterialPropertyBlock _bloco;
        private MeshRenderer _desenho;
        private Mesh _malha;

        /// <summary>As poças e o campo que as une (nulo com o componente desligado por erro).</summary>
        public CampoDeSangue Campo { get; private set; }

        /// <summary>Os valores do sangue (nulo se faltarem).</summary>
        public DefinicaoSangue Definicao => definicao;

        /// <summary>A parte do chão que pode ter sangue.</summary>
        public Retangulo Area => area;

        /// <summary>Altura do plano do sangue no mundo, em metros.</summary>
        public float Altura => altura;

        private void Awake()
        {
            _desenho = GetComponent<MeshRenderer>();
            _bloco = new MaterialPropertyBlock();
            if (definicao == null)
            {
                Debug.LogError($"{name}: falta a definição do sangue; o chão fica sem sangue.", this);
                Desligar();
                return;
            }

            if (!area.Valido || area.Tamanho.x <= 0f || area.Tamanho.y <= 0f)
            {
                Debug.LogError($"{name}: a área do sangue é inválida; o chão fica sem sangue.", this);
                Desligar();
                return;
            }

            try
            {
                Campo = new CampoDeSangue(definicao.Parametros);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores do sangue inválidos em {definicao.name}: {erro.Message}", this);
                Desligar();
                return;
            }

            MontarPlano();
            Enviar();
        }

        private void OnDestroy()
        {
            if (_malha != null)
            {
                Destroy(_malha);
            }
        }

        private void Update()
        {
            if (Campo != null && Campo.Atualizar(Time.deltaTime))
            {
                Enviar();
            }
        }

        /// <summary>
        /// Cria uma poça que começa a crescer agora.
        /// </summary>
        /// <param name="posicao">Onde, no mundo (só x e z contam).</param>
        /// <param name="escala">Escala de quem a deixou (1 = a largura padrão); valores inválidos contam como 1.</param>
        /// <param name="semente">Semente do formato da borda.</param>
        /// <returns>A poça criada, ou nulo com o componente desligado por erro.</returns>
        public Poca CriarPoca(Vector3 posicao, float escala, int semente)
        {
            if (Campo == null)
            {
                return null;
            }

            if (float.IsNaN(escala) || float.IsInfinity(escala) || escala <= 0f)
            {
                escala = 1f;
            }

            var poca = Campo.Criar(new Vector2(posicao.x, posicao.z), escala, semente);
            Enviar();
            return poca;
        }

        /// <summary>
        /// Limpa as poças sob uma posição durante um tempo, na <see cref="ParametrosDoSangue.LimpezaPorSegundo"/>
        /// (ver <see cref="CampoDeSangue.Limpar"/>). Com o componente desligado por erro, não faz nada.
        /// </summary>
        /// <param name="posicao">Onde, no mundo (só x e z contam).</param>
        /// <param name="segundos">Por quanto tempo (zero ou mais).</param>
        /// <param name="alcance">Distância em volta da posição que também limpa, em metros (o raio do corpo de quem
        /// limpa; zero: só a posição).</param>
        /// <returns><c>true</c> se alguma poça mudou ou saiu.</returns>
        /// <exception cref="ArgumentException">Se a posição não for finita ou o tempo ou o alcance forem negativos ou não
        /// finitos.</exception>
        public bool Limpar(Vector3 posicao, float segundos, float alcance = 0f)
        {
            if (float.IsNaN(segundos) || float.IsInfinity(segundos) || segundos < 0f)
            {
                throw new ArgumentException("O tempo precisa ser finito e não negativo.", nameof(segundos));
            }

            if (Campo == null || !Campo.Limpar(new Vector2(posicao.x, posicao.z), Campo.Parametros.LimpezaPorSegundo * segundos,
                    alcance))
            {
                return false;
            }

            Enviar();
            return true;
        }

        /// <summary>Indica se há sangue sob uma posição do mundo (só x e z contam).</summary>
        /// <param name="posicao">A posição no mundo.</param>
        public bool Contem(Vector3 posicao) => Campo != null && Campo.Contem(new Vector2(posicao.x, posicao.z));

        private void Desligar()
        {
            _desenho.enabled = false;
            enabled = false;
        }

        // Um retângulo virado para cima, com os cantos da área na altura do sangue (em coordenadas do objeto).
        private void MontarPlano()
        {
            var minimo = area.Minimo;
            var maximo = area.Maximo;
            var cantos = new[]
            {
                new Vector3(minimo.x, altura, minimo.y),
                new Vector3(minimo.x, altura, maximo.y),
                new Vector3(maximo.x, altura, maximo.y),
                new Vector3(maximo.x, altura, minimo.y),
            };

            for (var i = 0; i < cantos.Length; i++)
            {
                cantos[i] = transform.InverseTransformPoint(cantos[i]);
            }

            _malha = new Mesh { name = "SangueNoChao", hideFlags = HideFlags.DontSave };
            _malha.SetVertices(cantos);
            _malha.SetNormals(new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
            _malha.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            _malha.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = _malha;
        }

        // Passa as poças ao material e liga o desenho só quando há alguma.
        private void Enviar()
        {
            var pocas = Campo.Pocas;
            for (var i = 0; i < _pocas.Length; i++)
            {
                if (i < pocas.Count)
                {
                    var poca = pocas[i];
                    _pocas[i] = new Vector4(poca.Centro.x, poca.Centro.y, poca.Raio, 0f);
                    _fases[i] = new Vector4(poca.Fases.x, poca.Fases.y, poca.Fases.z, 0f);
                }
                else
                {
                    _pocas[i] = Vector4.zero;
                    _fases[i] = Vector4.zero;
                }
            }

            _desenho.GetPropertyBlock(_bloco);
            _bloco.SetVectorArray(IdDasPocas, _pocas);
            _bloco.SetVectorArray(IdDasFases, _fases);
            _bloco.SetFloat(IdDaQuantidade, pocas.Count);
            _bloco.SetFloat(IdDoSuporte, Campo.Parametros.Suporte);
            _bloco.SetFloat(IdDaVariacao, Campo.Parametros.VariacaoDaBorda);
            _desenho.SetPropertyBlock(_bloco);
            _desenho.enabled = pocas.Count > 0;
        }
    }
}
