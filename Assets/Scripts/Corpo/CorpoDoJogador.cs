using System;
using ColetorDeCristais.Atributos;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Partida;
using UnityEngine;

namespace ColetorDeCristais.Corpo
{
    /// <summary>
    /// Corpo do jogador: guarda o tamanho (um <see cref="Atributo"/>), o aplica na escala do personagem mantendo os
    /// pés no chão, e recebe as batidas (dano, tranco e invulnerabilidade, pelo <see cref="DanoNoCorpo"/>).
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O tamanho multiplica a escala do objeto inteiro: o desenho e o <c>CharacterController</c> crescem juntos,
    /// então a colisão acompanha o que se vê. A velocidade, a investida e o ímã não mudam com o tamanho.</item>
    /// <item>Itens mudam o tamanho com modificadores no <see cref="Tamanho"/> (ex.: a carne, pelo
    /// <see cref="ColetorDeCristais.Cristais.EfeitoDeTamanho"/>).</item>
    /// <item>A altura do centro só é ajustada quando o tamanho muda, para não brigar com quem mexe na altura
    /// (ex.: a descida da queda no vão).</item>
    /// <item>Uma batida (<see cref="ReceberBatida(Vector2)"/>) encolhe, joga o personagem para trás com
    /// <c>CharacterController.Move</c> (as paredes seguram) e o deixa piscando, sem novo dano, por um tempo. Uma batida
    /// pode ter outro dano e outra distância do tranco (<see cref="ReceberBatida(Vector2, float, float)"/>, a do
    /// faxineiro); o resto segue as mesmas regras.
    /// Abaixo do tamanho mínimo, chama <see cref="ControladorDaPartida.DerrotarJogador"/>.</item>
    /// <item>Com um bloqueio pronto na <see cref="BarreiraDoJogador"/> (opcional), a batida não causa dano, não dá tranco
    /// e não derruba carne estragada: só gasta o bloqueio e deixa o personagem invulnerável.</item>
    /// <item>Toda batida que não é ignorada, mesmo bloqueada, cancela a carga da investida.</item>
    /// <item>Uma batida que não derrota tem uma chance (<see cref="DefinicaoCorpo.ChanceDeCarneEstragada"/>) de derrubar
    /// uma carne estragada, que sobe e cai (<see cref="QuedaDoItem"/>) no ponto da batida, enquanto o personagem é
    /// jogado para longe. Sobre um vão ou uma área sem itens novos do nível, não cai nada.</item>
    /// <item>O <see cref="ControladorDaPartida"/> desliga este componente fora das ondas: o tranco para e o
    /// personagem volta a aparecer.</item>
    /// </list>
    /// </remarks>
    public class CorpoDoJogador : MonoBehaviour
    {
        // Menor escala aplicada: com tamanho zero (derrota), a escala zero quebraria o CharacterController.
        private const float EscalaMinima = 0.01f;

        [Tooltip("Valores do corpo (asset DefinicaoCorpo).")]
        [SerializeField] private DefinicaoCorpo definicao;

        [Tooltip("Partida da cena (opcional): recebe a derrota quando o tamanho fica abaixo do mínimo.")]
        [SerializeField] private ControladorDaPartida partida;

        [Tooltip("Pai dos itens que caem do personagem, como a carne estragada (o objeto Cristais da cena).")]
        [SerializeField] private Transform grupoDeItens;

        private readonly DanoNoCorpo _dano = new DanoNoCorpo();
        private readonly System.Random _sorteio = new System.Random();
        private CharacterController _controlador;
        private BarreiraDoJogador _barreira;
        private InvestidaDoJogador _investida;
        private Renderer[] _desenhos = Array.Empty<Renderer>();
        private bool _visivel = true;
        private float _alturaNaEscalaUm;
        private float _tamanhoAplicado = float.NaN;

        /// <summary>
        /// Tamanho do personagem, como multiplicador da escala do modelo (mínimo 0). A base vem da
        /// <see cref="DefinicaoCorpo"/>; aplique modificadores aqui.
        /// </summary>
        public Atributo Tamanho { get; } = new Atributo(1f, valorMinimo: 0f);

        /// <summary>Indica se o personagem está invulnerável (piscando) depois de uma batida.</summary>
        public bool Invulneravel => _dano.Invulnerabilidade.Ativa;

        /// <summary>Indica se o personagem está sendo jogado para trás por uma batida.</summary>
        public bool EmTranco => _dano.Tranco.EmAndamento;

        private void Awake()
        {
            _controlador = GetComponent<CharacterController>();
            _barreira = GetComponent<BarreiraDoJogador>();
            _investida = GetComponent<InvestidaDoJogador>();
            // Só os desenhos que já aparecem: o pisca-pisca não pode ligar um que estava desligado de propósito.
            _desenhos = Array.FindAll(GetComponentsInChildren<Renderer>(true), desenho => desenho.enabled);
            if (definicao == null)
            {
                Debug.LogError($"{name}: o corpo não tem DefinicaoCorpo; o personagem fica no tamanho 1 e não recebe dano.", this);
            }
            else
            {
                Tamanho.ValorBase = definicao.TamanhoInicial;
            }

            var escala = transform.localScale.y;
            _alturaNaEscalaUm = escala > 0f ? transform.position.y / escala : transform.position.y;
            AplicarTamanho();
        }

        private void OnDisable()
        {
            _dano.Interromper();
            DefinirVisivel(true);
        }

        /// <summary>
        /// Recebe uma batida (ex.: de um carrinho). Invulnerável, não acontece nada. Com um bloqueio pronto, só gasta o
        /// bloqueio e fica invulnerável. Senão, encolhe, é jogado na direção dada e fica invulnerável; abaixo do
        /// tamanho mínimo, é derrotado.
        /// </summary>
        /// <param name="direcao">Para onde o personagem é jogado, no chão (x = X, y = Z do mundo).</param>
        /// <returns>O que a batida fez.</returns>
        public ResultadoDaBatida ReceberBatida(Vector2 direcao) => ReceberBatida(direcao, null, null);

        /// <summary>
        /// Recebe uma batida com outro dano e outra distância do tranco (ex.: a do faxineiro). O resto é igual ao de
        /// <see cref="ReceberBatida(Vector2)"/>: invulnerabilidade, barreira, derrota e carne estragada.
        /// </summary>
        /// <param name="direcao">Para onde o personagem é jogado, no chão (x = X, y = Z do mundo).</param>
        /// <param name="dano">Quanto a batida tira do tamanho (zero ou mais).</param>
        /// <param name="distanciaDoTranco">Distância do tranco, em metros (zero ou mais).</param>
        /// <returns>O que a batida fez. Com valores inválidos, registra um erro e devolve
        /// <see cref="ResultadoDaBatida.Ignorada"/>.</returns>
        public ResultadoDaBatida ReceberBatida(Vector2 direcao, float dano, float distanciaDoTranco) =>
            ReceberBatida(direcao, (float?)dano, distanciaDoTranco);

        private ResultadoDaBatida ReceberBatida(Vector2 direcao, float? dano, float? distanciaDoTranco)
        {
            if (!isActiveAndEnabled || definicao == null)
            {
                return ResultadoDaBatida.Ignorada;
            }

            ParametrosDeDano parametros;
            try
            {
                parametros = definicao.ParametrosDeDano;
                if (dano.HasValue)
                {
                    parametros = parametros.ComDanoETranco(dano.Value, distanciaDoTranco.Value);
                }
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos na batida ({erro.Message}); ela não causou dano.", this);
                return ResultadoDaBatida.Ignorada;
            }

            var resultado = _dano.ReceberBatida(Tamanho, direcao, parametros,
                _barreira != null ? _barreira.TentarBloquear : (Func<bool>)null);
            if (resultado == ResultadoDaBatida.Ignorada)
            {
                return resultado;
            }

            if (_investida != null)
            {
                _investida.CancelarCarga();
            }

            Debug.Log($"{name}: batida, tamanho {Tamanho.ValorFinal:0.###} ({resultado}).", this);
            if (resultado == ResultadoDaBatida.Derrota)
            {
                if (partida != null)
                {
                    partida.DerrotarJogador();
                }
            }
            else if (resultado == ResultadoDaBatida.Dano && SorteioDeDrop.Sorteou(definicao.ChanceDeCarneEstragada, _sorteio.NextDouble()))
            {
                DerrubarCarneEstragada();
            }

            return resultado;
        }

        /// <summary>
        /// Derruba uma carne estragada onde o personagem está: ela sobe e cai no chão. Chamado por
        /// <see cref="ReceberBatida(Vector2)"/> quando o sorteio acerta; público para testes pela CLI.
        /// </summary>
        /// <remarks>
        /// Não cai nada se o ponto estiver num vão ou numa área sem itens novos do nível
        /// (<see cref="ColetorDeCristais.Nivel.DefinicaoNivel.ZonasSemItensNovos"/>, pela partida). Num vão ou dentro
        /// de uma peça ou parede, o item poderia ficar fora de alcance e segurar o fim antecipado da onda. Essa lista também
        /// pode ter áreas aonde dá para andar, mas que não recebem itens novos (ex.: o fundo do Mercadinho).
        /// </remarks>
        /// <returns>A carne criada, ou nulo se não houver prefab ou se o ponto não aceitar itens.</returns>
        public GameObject DerrubarCarneEstragada()
        {
            if (definicao == null || definicao.PrefabDaCarneEstragada == null)
            {
                return null;
            }

            var inicio = transform.position;
            var zonasProibidas = partida != null && partida.Nivel != null ? partida.Nivel.ZonasSemItensNovos : null;
            if (!SorteioDeDrop.LocalPermitido(new Vector2(inicio.x, inicio.z), zonasProibidas))
            {
                return null;
            }

            var fim = new Vector3(inicio.x, definicao.AlturaDaCarneEstragada, inicio.z);
            var carne = Instantiate(definicao.PrefabDaCarneEstragada, inicio, Quaternion.identity, grupoDeItens);
            QuedaDoItem.Derrubar(carne, inicio, fim, definicao.DuracaoDaQuedaDaCarneEstragada, definicao.AlturaDoArcoDaCarneEstragada);
            return carne;
        }

        private void Update()
        {
            var deslocamento = _dano.Atualizar(Time.deltaTime);
            if (deslocamento != Vector2.zero && _controlador != null && _controlador.enabled)
            {
                _controlador.Move(new Vector3(deslocamento.x, 0f, deslocamento.y));
            }

            DefinirVisivel(_dano.Invulnerabilidade.Visivel(definicao != null ? definicao.PiscadasPorSegundo : 0f));
        }

        private void LateUpdate()
        {
            if (!Mathf.Approximately(Tamanho.ValorFinal, _tamanhoAplicado))
            {
                AplicarTamanho();
            }
        }

        private void AplicarTamanho()
        {
            var tamanho = Tamanho.ValorFinal;
            _tamanhoAplicado = tamanho;
            var escala = Mathf.Max(tamanho, EscalaMinima);
            transform.localScale = Vector3.one * escala;
            var posicao = transform.position;
            posicao.y = RegraDeTamanho.AlturaDoCentro(_alturaNaEscalaUm, escala);
            transform.position = posicao;
            // O CharacterController precisa enxergar a escala e a posição novas antes do próximo Move.
            Physics.SyncTransforms();
        }

        private void DefinirVisivel(bool visivel)
        {
            if (visivel == _visivel)
            {
                return;
            }

            _visivel = visivel;
            foreach (var desenho in _desenhos)
            {
                if (desenho != null)
                {
                    desenho.enabled = visivel;
                }
            }
        }
    }
}
