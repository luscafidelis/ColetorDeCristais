using System;
using System.Collections.Generic;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// O sangue nas paredes e nos móveis do nível: guarda as manchas num <see cref="ManchasDeSangue"/> e desenha cada uma
    /// num quadrado colado na superfície, com o shader <c>ColetorDeCristais/ManchaDeSangue</c>, que recorta a borda
    /// irregular.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Quem mancha é o respingo da morte de um faxineiro (<c>SangueDoFaxineiro</c>) e o Carniça sujo
    /// (<see cref="SangueDoJogador"/>), pelo <see cref="Manchar"/>.</item>
    /// <item>Cada desenho é um filho deste objeto, a <see cref="Afastamento"/> da superfície, virado para fora dela. A
    /// semente da borda vem do <see cref="ControladorDoNivel.Sorteio"/> do nível no pai.</item>
    /// <item>Com a lista cheia, a mancha mais antiga sai, e o desenho dela também.</item>
    /// <item>As manchas duram até a cena acabar: recomeçar a partida recarrega a cena e limpa as paredes. Os faxineiros
    /// não as limpam.</item>
    /// <item>Sem definição, sem material ou com valores inválidos, registra um erro e se desliga: <see cref="Manchar"/>
    /// não faz nada.</item>
    /// </list>
    /// </remarks>
    public class MarcasDeSangue : MonoBehaviour
    {
        /// <summary>Distância do desenho até a superfície, em metros, para não brigar com ela na tela.</summary>
        public const float Afastamento = 0.002f;

        /// <summary>
        /// Maior inclinação de uma superfície que pode ser manchada, pelo y da normal: só paredes e lados de móveis,
        /// não o chão nem os tampos.
        /// </summary>
        public const float NormalVerticalMaxima = 0.3f;

        private static readonly int IdDasFases = Shader.PropertyToID("_Fases");
        private static readonly int IdDaVariacao = Shader.PropertyToID("_VariacaoDaBorda");

        [Tooltip("Os valores do sangue (tamanhos, espaço e limite das manchas).")]
        [SerializeField] private DefinicaoSangue definicao;

        [Tooltip("Material das manchas (shader ColetorDeCristais/ManchaDeSangue).")]
        [SerializeField] private Material material;

        private readonly Dictionary<ManchaDeSangue, GameObject> _desenhos = new Dictionary<ManchaDeSangue, GameObject>();
        private System.Random _sorteio;
        private MaterialPropertyBlock _bloco;

        // O mesmo quadrado serve para todas as manchas; ele não é salvo com a cena.
        private static Mesh _quadrado;

        /// <summary>As manchas (nulo com o componente desligado por erro).</summary>
        public ManchasDeSangue Manchas { get; private set; }

        /// <summary>Os valores do sangue (nulo se faltarem).</summary>
        public DefinicaoSangue Definicao => definicao;

        private void Awake()
        {
            if (definicao == null || material == null)
            {
                Debug.LogError($"{name}: falta a definição do sangue ou o material das manchas; as paredes ficam sem sangue.",
                    this);
                enabled = false;
                return;
            }

            try
            {
                ConferirValores(definicao);
                Manchas = new ManchasDeSangue(definicao.MaximoDeManchas, definicao.VariacaoDaBorda);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores das manchas inválidos em {definicao.name}: {erro.Message}", this);
                enabled = false;
                return;
            }

            var nivel = GetComponentInParent<ControladorDoNivel>();
            _sorteio = nivel != null ? nivel.Sorteio : new System.Random();
            _bloco = new MaterialPropertyBlock();
            if (_quadrado == null)
            {
                _quadrado = CriarQuadrado();
            }
        }

        /// <summary>
        /// Indica se uma superfície pode ganhar sangue: um colisor sólido, quase vertical, que não seja de um inimigo, de
        /// um carrinho (que andam) nem do Carniça.
        /// </summary>
        /// <param name="colisor">O colisor batido.</param>
        /// <param name="normal">Para onde a superfície aponta no ponto batido.</param>
        public static bool PodeManchar(Collider colisor, Vector3 normal)
        {
            if (colisor == null || !colisor.enabled || colisor.isTrigger || !colisor.gameObject.activeInHierarchy)
            {
                return false;
            }

            if (float.IsNaN(normal.y) || normal.sqrMagnitude < 1e-8f
                || Mathf.Abs(normal.normalized.y) > NormalVerticalMaxima)
            {
                return false;
            }

            return colisor.GetComponentInParent<VidaDoInimigo>() == null
                   && colisor.GetComponentInParent<CarrinhoVaiEVem>() == null
                   && colisor.GetComponentInParent<CharacterController>() == null;
        }

        /// <summary>
        /// Põe uma mancha numa superfície e a desenha, se não houver outra da mesma superfície a menos de
        /// <paramref name="espacoMinimo"/>. Com a lista cheia, a mais antiga sai.
        /// </summary>
        /// <param name="superficie">O colisor da parede ou do móvel (ver <see cref="PodeManchar"/>).</param>
        /// <param name="ponto">Centro da mancha, no mundo, na superfície.</param>
        /// <param name="normal">Para onde a superfície aponta.</param>
        /// <param name="largura">Largura da mancha, em metros, sem a borda irregular.</param>
        /// <param name="espacoMinimo">Distância mínima até o centro de outra mancha da mesma superfície (zero: sempre
        /// põe).</param>
        /// <returns>A mancha nova, ou nulo se a superfície não pode ser manchada, havia outra perto demais, os valores são
        /// inválidos ou o componente está desligado por erro.</returns>
        public ManchaDeSangue Manchar(Collider superficie, Vector3 ponto, Vector3 normal, float largura, float espacoMinimo)
        {
            if (Manchas == null || !PodeManchar(superficie, normal))
            {
                return null;
            }

            ManchaDeSangue mancha;
            ManchaDeSangue removida;
            try
            {
                mancha = Manchas.Adicionar(superficie, ponto, normal, largura * 0.5f, _sorteio.Next(), espacoMinimo,
                    out removida);
            }
            catch (ArgumentException)
            {
                return null;
            }

            if (removida != null && _desenhos.TryGetValue(removida, out var antigo))
            {
                _desenhos.Remove(removida);
                Destruir(antigo);
            }

            if (mancha != null)
            {
                _desenhos[mancha] = Desenhar(mancha);
            }

            return mancha;
        }

        /// <summary>Indica se um ponto de uma superfície está numa mancha dela (ver <see cref="ManchasDeSangue.TemManchaEm"/>).</summary>
        /// <param name="superficie">O colisor.</param>
        /// <param name="ponto">O ponto, no mundo.</param>
        /// <param name="criadasAntes">Só as manchas criadas antes desta contagem (ver <see cref="Criadas"/>); por padrão,
        /// todas.</param>
        public bool TemManchaEm(Collider superficie, Vector3 ponto, int criadasAntes = int.MaxValue) =>
            Manchas != null && superficie != null && Manchas.TemManchaEm(superficie, ponto, criadasAntes);

        /// <summary>Quantas manchas já foram criadas, contando as que saíram (zero desligado).</summary>
        public int Criadas => Manchas != null ? Manchas.Criadas : 0;

        /// <summary>O desenho de uma mancha (nulo se ela já saiu). Público para testes pela CLI.</summary>
        /// <param name="mancha">A mancha.</param>
        public GameObject DesenhoDe(ManchaDeSangue mancha) =>
            mancha != null && _desenhos.TryGetValue(mancha, out var desenho) ? desenho : null;

        // Os valores que só as manchas usam; a variação da borda e o máximo são conferidos pelo ManchasDeSangue.
        private static void ConferirValores(DefinicaoSangue valores)
        {
            if (!Positivo(valores.LarguraDoRespingo) || !NaoNegativo(valores.AlcanceDoRespingo)
                || !NaoNegativo(valores.TempoSujo) || !Positivo(valores.LarguraDaManchaDoCarnica)
                || !NaoNegativo(valores.EspacoEntreManchas))
            {
                throw new ArgumentException(
                    "as larguras precisam ser finitas e maiores que zero, e o alcance, o tempo sujo e o espaço, finitos e não negativos.");
            }
        }

        private static bool Positivo(float valor) => NaoNegativo(valor) && valor > 0f;

        private static bool NaoNegativo(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor) && valor >= 0f;

        // Um quadrado no plano da mancha: x pela tangente, y pela bitangente e z para fora da superfície. A escala cobre
        // a borda irregular mais larga.
        private GameObject Desenhar(ManchaDeSangue mancha)
        {
            var objeto = new GameObject("Mancha");
            objeto.transform.SetParent(transform, false);
            objeto.transform.SetPositionAndRotation(mancha.Ponto + mancha.Normal * Afastamento,
                Quaternion.LookRotation(mancha.Normal, mancha.Bitangente));
            objeto.transform.localScale = Vector3.one * (mancha.Raio * (1f + Manchas.VariacaoDaBorda));
            objeto.AddComponent<MeshFilter>().sharedMesh = _quadrado;
            var desenho = objeto.AddComponent<MeshRenderer>();
            desenho.sharedMaterial = material;
            desenho.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            desenho.receiveShadows = true;
            _bloco.Clear();
            _bloco.SetVector(IdDasFases, new Vector4(mancha.Fases.x, mancha.Fases.y, mancha.Fases.z, 0f));
            _bloco.SetFloat(IdDaVariacao, Manchas.VariacaoDaBorda);
            desenho.SetPropertyBlock(_bloco);
            return objeto;
        }

        private static Mesh CriarQuadrado()
        {
            var malha = new Mesh { name = "ManchaDeSangue", hideFlags = HideFlags.HideAndDontSave };
            malha.SetVertices(new[]
            {
                new Vector3(-1f, -1f, 0f), new Vector3(-1f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, -1f, 0f),
            });
            malha.SetUVs(0, new[] { new Vector2(-1f, -1f), new Vector2(-1f, 1f), new Vector2(1f, 1f), new Vector2(1f, -1f) });
            malha.SetNormals(new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward });
            malha.SetTriangles(new[] { 0, 2, 1, 0, 3, 2 }, 0);
            malha.RecalculateBounds();
            return malha;
        }

        private static void Destruir(GameObject objeto)
        {
            if (Application.isPlaying)
            {
                Destroy(objeto);
            }
            else
            {
                DestroyImmediate(objeto);
            }
        }
    }
}
