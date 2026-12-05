using System;
using System.Collections.Generic;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Nivel;
using UnityEngine;
using UnityEngine.AI;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O chefe da arena do Mercadinho, que luta na última onda: persegue o Carniça, machuca com o toque e cai com o Bote.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>É o objeto do chefe da <see cref="Partida.ApresentacaoDoChefe"/>, guardado desligado na cena: ele só fica
    /// ligado na apresentação e na luta com o chefe da arena. Só anda e toca na luta (<see cref="EmLuta"/>): fica parado
    /// na apresentação, na pausa, nas ofertas e no quadro em que a onda começa, antes de ser escondido.</item>
    /// <item>Persegue pelo caminho da malha de navegação (<see cref="Mover"/>), contornando as peças, as paredes e os
    /// móveis: anda canto a canto (<see cref="CaminhoDoChefe"/>) e, no último trecho, direto até o Carniça, parando na
    /// folga. Nada no caminho é atravessado: a própria cápsula mede o espaço à frente (<see cref="MedidaDaCapsula"/>). Até o
    /// Carniça, a folga também vale no chão, entre as bordas, porque ele cabe sob a base arredondada da cápsula. Sem malha
    /// (ou fora dela), vai em linha reta. Anda pelo <c>transform</c>, sem física.</item>
    /// <item>Toque (<see cref="Tocar"/>): pelas regras da <see cref="ToqueDoFaxineiro"/>, mas nunca é comido. Fora de um
    /// Bote, encostar dá ao Carniça a batida do chefe, com o dano e o tranco da definição. Durante um Bote, o contato em
    /// que ele anda até o Carniça vai para as regras do Bote (<see cref="InvestidaDoJogador.TocarInimigo"/>).</item>
    /// <item>Carne: com uma carne crua no chão até o alcance da definição (da borda dele), vai até a mais perto, pelo
    /// mesmo caminho da malha, antes de perseguir o Carniça (<see cref="AlvoDoChefe"/>). Uma carne sem caminho completo
    /// pela malha é deixada de lado. Ao encostar nela (<see cref="Comer"/>), a carne some, ele recupera vida, sem passar da
    /// máxima, e o último membro que caiu volta.</item>
    /// <item>Com um bloqueio pronto na barreira de gelo, perto do Carniça, anda mais devagar, como os faxineiros.</item>
    /// <item>A vida é a <see cref="VidaDoInimigo"/> do mesmo objeto. A cada parte da vida perdida, cai um membro, na
    /// ordem da definição (<see cref="MembrosDoChefe"/>): o osso dele some do desenho (escala zero, depois da animação)
    /// e o pedaço sai voando para o lado do membro e cai no chão, além da borda dele, como um item.</item>
    /// <item>Quando a vida acaba, cai o último membro (o golpe final), ele desliga o colisor, derruba as carnes em volta,
    /// tomba para trás, fica um tempo no chão e some (os desenhos se apagam; quem liga e desliga o objeto é a
    /// <see cref="Partida.ApresentacaoDoChefe"/>). Só então chama <see cref="Partida.ControladorDaPartida.VencerLuta"/>,
    /// que leva à vitória.</item>
    /// <item>Sem definição, sem nível, ou com valores inválidos, registra um erro e não faz nada.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(VidaDoInimigo))]
    public class ChefeDaArena : MonoBehaviour
    {
        [Tooltip("Valores do chefe (asset DefinicaoChefeDaArena).")]
        [SerializeField] private DefinicaoChefeDaArena definicao;

        [Tooltip("O nível da cena: o Carniça, se o jogo está correndo e a partida.")]
        [SerializeField] private ControladorDoNivel nivel;

        [Tooltip("Animator do modelo (opcional), com o bool Andando.")]
        [SerializeField] private Animator animador;

        // Quanto além do passo e da folga a medida olha.
        private const float AlcanceExtra = 0.5f;

        // De quanto em quanto tempo de jogo o caminho é calculado de novo, em segundos.
        private const float IntervaloDoCaminho = 0.25f;

        // Até onde, em metros, a busca procura a malha em volta do chefe e do Carniça.
        private const float BuscaNaMalha = 2f;

        // A distância, em metros, em que um canto do caminho já conta como alcançado.
        private const float ToleranciaDoCanto = 0.05f;

        private static readonly int ParametroAndando = Animator.StringToHash("Andando");

        private CapsuleCollider _colisor;
        private VidaDoInimigo _vida;
        private bool _pronto;
        private NavMeshPath _caminho;
        private readonly List<Vector2> _cantos = new List<Vector2>();
        private float _proximoCaminho;
        private MembrosDoChefe _membros;
        private Transform[] _ossos = Array.Empty<Transform>();
        private Vector3[] _escalasDosOssos = Array.Empty<Vector3>();
        private readonly List<int> _caidos = new List<int>();
        private readonly List<int> _voltaram = new List<int>();
        private MorteDoChefe _morte;
        private float _tempoMorto;
        private Quaternion _giroAoMorrer;
        private bool _avisouSemPedaco;
        private CristalColetavel _carne;
        private bool _atrasDeCarne;
        private readonly List<CristalColetavel> _carnesNoChao = new List<CristalColetavel>();
        private readonly List<Vector2> _lugaresDasCarnes = new List<Vector2>();

        /// <summary>Os valores validados (válidos só depois do <c>Awake</c>, com a definição certa).</summary>
        public ParametrosDoChefeDaArena Parametros { get; private set; }

        /// <summary>Quanto ele andou no último passo, no chão (x = X, y = Z do mundo; zero se não andou).</summary>
        public Vector2 UltimoPasso { get; private set; }

        /// <summary>Indica se ele morreu.</summary>
        public bool Morto => _vida != null && _vida.Morto;

        /// <summary>A vida do chefe.</summary>
        public VidaDoInimigo Vida => _vida;

        /// <summary>Os cantos do último caminho calculado, no chão (vazio sem caminho; para testes pela CLI).</summary>
        public IReadOnlyList<Vector2> Cantos => _cantos;

        /// <summary>Quais membros faltam (nulo antes do <c>Awake</c> ou sem definição).</summary>
        public MembrosDoChefe Membros => _membros;

        /// <summary>A carne que ele vai buscar agora (nulo: persegue o Carniça).</summary>
        public CristalColetavel CarneAlvo => _carne;

        /// <summary>Indica se, depois de morrer, ele já tombou, ficou no chão e sumiu.</summary>
        public bool Sumiu { get; private set; }

        /// <summary>
        /// Indica se ele luta agora: pronto, com o nível em jogo (<see cref="ControladorDoNivel.EmJogo"/>) e, se houver
        /// partida, na luta com o chefe da arena (<see cref="Partida.CicloDaPartida.EmLutaDaArena"/>).
        /// </summary>
        public bool EmLuta
        {
            get
            {
                if (!_pronto || !nivel.EmJogo)
                {
                    return false;
                }

                var partida = nivel.Partida;
                return partida == null || partida.Ciclo == null || partida.Ciclo.EmLutaDaArena;
            }
        }

        private void Awake()
        {
            _colisor = GetComponent<CapsuleCollider>();
            _vida = GetComponent<VidaDoInimigo>();
            _vida.Morreu -= Morrer;
            _vida.Morreu += Morrer;
            _vida.LevouDano -= AoMudarAVida;
            _vida.LevouDano += AoMudarAVida;
            _vida.Curou -= AoMudarAVida;
            _vida.Curou += AoMudarAVida;
            if (definicao == null || nivel == null)
            {
                Debug.LogError($"{name}: o chefe da arena precisa da definição e do nível; ele não vai lutar.", this);
                enabled = false;
                return;
            }

            try
            {
                Parametros = definicao.Parametros;
                _morte = definicao.Morte;
                PrepararMembros();
                _pronto = true;
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos em {definicao.name} ({erro.Message}); ele não vai lutar.", this);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            if (_vida != null)
            {
                _vida.Morreu -= Morrer;
                _vida.LevouDano -= AoMudarAVida;
                _vida.Curou -= AoMudarAVida;
            }
        }

        private void Update()
        {
            var segundos = Time.deltaTime;
            if (segundos <= 0f)
            {
                return;
            }

            if (Morto)
            {
                AvancarMorte(segundos);
                return;
            }

            var emJogo = EmLuta;
            var andando = emJogo && Mover(segundos * FatorDaBarreira());
            if (emJogo)
            {
                Comer();
                Tocar();
            }

            if (animador != null && !Morto)
            {
                animador.SetBool(ParametroAndando, andando);
            }
        }

        /// <summary>
        /// Anda até o Carniça pelo tempo dado (público para testes pela CLI): pelo caminho da malha, canto a canto, e, no
        /// último trecho, direto até ele, parando na folga, sem entrar no que estiver no caminho. Sem o Carniça (desligado ou
        /// fora da cena), fica parado.
        /// </summary>
        /// <param name="segundos">Tempo do passo (não negativo).</param>
        /// <returns>Se ele andou alguma coisa.</returns>
        public bool Mover(float segundos)
        {
            UltimoPasso = Vector2.zero;
            var controle = _pronto ? nivel.ControleDoJogador : null;
            if (controle == null || Morto || !controle.enabled || !controle.gameObject.activeInHierarchy)
            {
                return false;
            }

            var meu = NoChao(transform.position);
            var jogador = NoChao(controle.transform.position);
            _proximoCaminho -= segundos;
            // A carne que ele buscava pode ter sumido entre um cálculo e outro (coletada pelo Carniça): escolhe de novo.
            if (_proximoCaminho <= 0f || (_atrasDeCarne && !CarneNoChao(_carne)))
            {
                _proximoCaminho = IntervaloDoCaminho;
                EscolherAlvo(meu, controle);
            }

            var canto = CaminhoDoChefe.ProximoCanto(_cantos, meu, ToleranciaDoCanto);
            if (canto.HasValue)
            {
                return AndarAteOCanto(canto.Value - meu, segundos);
            }

            return _carne != null
                ? AndarAteOCanto(NoChao(_carne.transform.position) - meu, segundos)
                : AndarAteOJogador(jogador - meu, controle, segundos);
        }

        // A carne mais perto ao alcance, com caminho completo pela malha (ou sem malha); senão, o Carniça.
        private void EscolherAlvo(Vector2 meu, CharacterController controle)
        {
            _carne = null;
            _carnesNoChao.Clear();
            _lugaresDasCarnes.Clear();
            if (definicao.Carne != null)
            {
                foreach (var item in CristalColetavel.Ativos)
                {
                    if (item != null && item.Definicao == definicao.Carne && CarneNoChao(item))
                    {
                        _carnesNoChao.Add(item);
                        _lugaresDasCarnes.Add(NoChao(item.transform.position));
                    }
                }
            }

            var alcance = MedidaDaCapsula.Raio(_colisor) + definicao.AlcanceDaCarne;
            while (_carnesNoChao.Count > 0)
            {
                var indice = AlvoDoChefe.Escolher(meu, _lugaresDasCarnes, alcance);
                if (indice == AlvoDoChefe.Carnica)
                {
                    break;
                }

                if (CalcularCaminho(_carnesNoChao[indice].transform.position) != NavMeshPathStatus.PathPartial)
                {
                    _carne = _carnesNoChao[indice];
                    _atrasDeCarne = true;
                    return;
                }

                _carnesNoChao.RemoveAt(indice);
                _lugaresDasCarnes.RemoveAt(indice);
            }

            _atrasDeCarne = false;
            CalcularCaminho(controle.transform.position);
        }

        private static bool CarneNoChao(CristalColetavel item) =>
            item != null && item.isActiveAndEnabled && !item.Coletado && item.GetComponent<QuedaDoItem>() == null;

        /// <summary>
        /// Come a carne que ele buscava, se encostou nela (chamado no <c>Update</c>, depois de andar; público para testes
        /// pela CLI): até o alcance do toque entre a borda dele e o centro da carne. A carne some, ele recupera a vida da
        /// definição, sem passar da máxima, e o último membro que caiu volta.
        /// </summary>
        /// <returns>Se comeu.</returns>
        public bool Comer()
        {
            if (!_pronto || Morto || !CarneNoChao(_carne))
            {
                return false;
            }

            var distancia = Vector2.Distance(NoChao(transform.position), NoChao(_carne.transform.position));
            if (distancia > MedidaDaCapsula.Raio(_colisor) + Parametros.AlcanceDoToque)
            {
                return false;
            }

            var comida = _carne.gameObject;
            _carne = null;
            _atrasDeCarne = false;
            _proximoCaminho = 0f;
            comida.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(comida);
            }
            else
            {
                DestroyImmediate(comida);
            }

            _vida.Curar(definicao.VidaPorCarne);
            return true;
        }

        // Um passo até o canto do caminho, sem passar dele. Sem folga: a malha já deixa o raio dele livre em volta.
        private bool AndarAteOCanto(Vector2 ateOCanto, float segundos)
        {
            var falta = ateOCanto.magnitude;
            if (falta < 1e-4f)
            {
                return false;
            }

            var direcao = Virar(ateOCanto);
            var distancia = Mathf.Min(Parametros.Velocidade * segundos, falta);
            var livre = MedidaDaCapsula.EspacoLivre(_colisor, direcao, distancia + AlcanceExtra);
            return Andar(PerseguicaoDoFaxineiro.Passo(ateOCanto, distancia, livre, 0f));
        }

        // Um passo em linha reta até o Carniça, parando na folga.
        private bool AndarAteOJogador(Vector2 ateOJogador, CharacterController controle, float segundos)
        {
            if (ateOJogador.sqrMagnitude < 1e-8f)
            {
                return false;
            }

            var direcao = Virar(ateOJogador);
            var distancia = Parametros.Velocidade * segundos;
            var livre = MedidaDaCapsula.EspacoLivre(_colisor, direcao, distancia + Parametros.Folga + AlcanceExtra);
            // O Carniça pequeno cabe sob a base arredondada da cápsula, onde a medida não o vê: o espaço até ele também
            // conta no chão, entre as bordas, como no toque.
            var ateABorda = ateOJogador.magnitude - MedidaDaCapsula.Raio(_colisor) - RaioDe(controle);
            livre = Mathf.Min(livre, Mathf.Max(ateABorda, 0f));
            return Andar(PerseguicaoDoFaxineiro.Passo(ateOJogador, distancia, livre, Parametros.Folga));
        }

        private Vector3 Virar(Vector2 ate)
        {
            var direcao = new Vector3(ate.x, 0f, ate.y).normalized;
            transform.rotation = Quaternion.LookRotation(direcao);
            return direcao;
        }

        private bool Andar(Vector2 passo)
        {
            if (passo == Vector2.zero)
            {
                return false;
            }

            transform.position += new Vector3(passo.x, 0f, passo.y);
            UltimoPasso = passo;
            return true;
        }

        // O caminho da malha do chefe até o destino (o Carniça ou uma carne). Sem malha perto de algum dos dois, fica sem
        // cantos (vai direto) e devolve PathInvalid. O destino é procurado na altura do chão do chefe: o centro do Carniça
        // sobe com o tamanho, e o dos itens fica no alto, e ficariam longe da malha.
        private NavMeshPathStatus CalcularCaminho(Vector3 destino)
        {
            _cantos.Clear();
            var filtro = MalhaDeNavegacao.Filtro;
            var destinoNoChao = new Vector3(destino.x, transform.position.y, destino.z);
            if (!NavMesh.SamplePosition(transform.position, out var inicio, BuscaNaMalha, filtro)
                || !NavMesh.SamplePosition(destinoNoChao, out var fim, BuscaNaMalha, filtro))
            {
                return NavMeshPathStatus.PathInvalid;
            }

            _caminho ??= new NavMeshPath();
            if (!NavMesh.CalculatePath(inicio.position, fim.position, filtro, _caminho)
                || _caminho.status == NavMeshPathStatus.PathInvalid)
            {
                return NavMeshPathStatus.PathInvalid;
            }

            foreach (var canto in _caminho.corners)
            {
                _cantos.Add(NoChao(canto));
            }

            return _caminho.status;
        }

        /// <summary>
        /// Confere o toque com o Carniça e faz o que ele manda (público para testes pela CLI). Se o chefe andou até o
        /// Carniça durante um Bote, o contato vai primeiro para as regras do Bote. Fora de um Bote, o Carniça leva a batida
        /// do chefe, em qualquer tamanho.
        /// </summary>
        /// <returns>O que o toque fez (<see cref="ReacaoAoToque.Nenhuma"/> sem nível, morto ou sem encostar).</returns>
        public ReacaoAoToque Tocar()
        {
            var controle = _pronto ? nivel.ControleDoJogador : null;
            var corpo = _pronto ? nivel.CorpoDoJogador : null;
            if (Morto || controle == null || corpo == null)
            {
                return ReacaoAoToque.Nenhuma;
            }

            var meu = NoChao(transform.position);
            var jogador = NoChao(controle.transform.position);
            var folga = ToqueDoFaxineiro.Folga(meu, MedidaDaCapsula.Raio(_colisor), jogador, RaioDe(controle));
            if (!ToqueDoFaxineiro.Encostou(folga, Parametros.AlcanceDoToque))
            {
                return ReacaoAoToque.Nenhuma;
            }

            var sentido = transform.forward.x < 0f ? -1 : 1;
            var direcao = ToqueDoFaxineiro.DirecaoDoTranco(meu, jogador, sentido);
            var investida = nivel.InvestidaDoJogador;
            var emBote = investida != null && investida.EmInvestida;
            var tratado = emBote && ToqueDoFaxineiro.AndaParaOJogador(UltimoPasso, meu, jogador)
                && investida.TocarInimigo(_vida, new Vector3(direcao.x, 0f, direcao.y), _colisor) != ReacaoAoInimigo.Ignora;
            if (Morto)
            {
                return ReacaoAoToque.Nenhuma;
            }

            var reacao = ToqueDoFaxineiro.Escolher(true, emBote, tratado, corpo.Tamanho.ValorFinal, float.PositiveInfinity);
            if (reacao == ReacaoAoToque.Bater)
            {
                corpo.ReceberBatida(direcao, Parametros.DanoDoToque, Parametros.DistanciaDoTranco);
            }

            return reacao;
        }

        // Quanto a barreira do Carniça muda a velocidade, pela distância do centro dele até a borda do chefe.
        private float FatorDaBarreira()
        {
            var barreira = nivel.BarreiraDoJogador;
            if (barreira == null)
            {
                return 1f;
            }

            var distancia = Vector2.Distance(NoChao(transform.position), NoChao(barreira.transform.position))
                - MedidaDaCapsula.Raio(_colisor);
            return barreira.FatorDeVelocidade(Mathf.Max(distancia, 0f));
        }

        private static float RaioDe(CharacterController controle)
        {
            var escala = controle.transform.lossyScale;
            return controle.radius * Mathf.Max(Mathf.Abs(escala.x), Mathf.Abs(escala.z));
        }

        private static Vector2 NoChao(Vector3 ponto) => new Vector2(ponto.x, ponto.z);

        // Depois da animação, o osso de cada membro que falta fica com escala zero.
        private void LateUpdate() => AplicarMembros();

        /// <summary>
        /// Some do desenho com os ossos dos membros que faltam (escala zero; chamado depois da animação, no
        /// <c>LateUpdate</c>; público para testes pela CLI).
        /// </summary>
        public void AplicarMembros()
        {
            if (_membros == null)
            {
                return;
            }

            for (var i = 0; i < _ossos.Length; i++)
            {
                if (_ossos[i] != null && _membros.Falta(i))
                {
                    _ossos[i].localScale = Vector3.zero;
                }
            }
        }

        /// <summary>
        /// Avança a queda do corpo depois da morte (chamado no <c>Update</c>; público para testes pela CLI): tomba para
        /// trás, fica no chão e, no fim, some e chama a vitória, uma vez só. Vivo ou já sumido, não faz nada.
        /// </summary>
        /// <param name="segundos">Tempo de jogo passado (não negativo).</param>
        public void AvancarMorte(float segundos)
        {
            if (!_pronto || !Morto || Sumiu)
            {
                return;
            }

            _tempoMorto += Mathf.Max(segundos, 0f);
            transform.rotation = _giroAoMorrer * Quaternion.AngleAxis(-90f * _morte.Inclinacao(_tempoMorto), Vector3.right);
            if (!_morte.Sumiu(_tempoMorto))
            {
                return;
            }

            Sumiu = true;
            foreach (var desenho in GetComponentsInChildren<Renderer>())
            {
                desenho.enabled = false;
            }

            if (animador != null)
            {
                animador.enabled = false;
            }

            if (nivel.Partida != null)
            {
                nivel.Partida.VencerLuta();
            }
        }

        // Acha os ossos dos membros da definição e guarda a escala de cada um.
        private void PrepararMembros()
        {
            var lista = definicao.Membros;
            _membros = new MembrosDoChefe(lista.Count);
            _ossos = new Transform[lista.Count];
            _escalasDosOssos = new Vector3[lista.Count];
            var filhos = GetComponentsInChildren<Transform>(true);
            for (var i = 0; i < lista.Count; i++)
            {
                var nome = lista[i] != null ? lista[i].Osso : null;
                _ossos[i] = string.IsNullOrEmpty(nome) ? null : Array.Find(filhos, filho => filho.name == nome);
                if (_ossos[i] == null)
                {
                    Debug.LogWarning($"{name}: o modelo não tem o osso \"{nome}\" do membro {i + 1}; o pedaço cai, mas o desenho não muda.", this);
                    continue;
                }

                _escalasDosOssos[i] = _ossos[i].localScale;
            }
        }

        private void AoMudarAVida(float quanto) => AtualizarMembros();

        /// <summary>
        /// Confere os membros pela vida (chamado a cada dano; público para testes pela CLI): derruba o pedaço de cada
        /// membro que caiu e devolve a escala do osso de cada um que voltou.
        /// </summary>
        public void AtualizarMembros()
        {
            if (!_pronto || _membros == null || _vida.Maxima <= 0f)
            {
                return;
            }

            _membros.Atualizar(_vida.Maxima, _vida.Atual, _caidos, _voltaram);
            foreach (var indice in _caidos)
            {
                DerrubarPedaco(indice);
            }

            foreach (var indice in _voltaram)
            {
                if (_ossos[indice] != null)
                {
                    _ossos[indice].localScale = _escalasDosOssos[indice];
                }
            }

            AplicarMembros();
        }

        // O pedaço sai do osso e cai além da borda, para o lado do membro (ou à frente, se o osso estiver no meio). Se
        // esse lugar não estiver livre, tenta outros em volta; sem nenhum livre, cai no primeiro.
        private void DerrubarPedaco(int indice)
        {
            var prefab = definicao.Membros[indice] != null ? definicao.Membros[indice].Pedaco : null;
            if (prefab == null)
            {
                if (!_avisouSemPedaco)
                {
                    _avisouSemPedaco = true;
                    Debug.LogWarning($"{name}: falta o pedaço de um membro em {definicao.name}; ele não cai.", this);
                }

                return;
            }

            var osso = _ossos[indice];
            var centro = NoChao(transform.position);
            var lado = osso != null ? NoChao(osso.position) - centro : Vector2.zero;
            if (lado.sqrMagnitude < 0.0025f)
            {
                lado = NoChao(transform.forward);
            }

            lado.Normalize();
            var distancia = MedidaDaCapsula.Raio(_colisor) + definicao.DistanciaDoPedaco;
            var altura = transform.position.y + definicao.AlturaDosItens;
            var lugar = centro + lado * distancia;
            foreach (var giro in new[] { 0f, 45f, -45f, 90f, -90f, 135f, -135f, 180f })
            {
                var direcao = Quaternion.Euler(0f, 0f, giro) * lado;
                var tentativa = centro + new Vector2(direcao.x, direcao.y) * distancia;
                if (LugarDosItens.Livre(centro, tentativa, altura, definicao.AlturaDosItens, nivel))
                {
                    lugar = tentativa;
                    break;
                }
            }

            var inicio = osso != null ? osso.position : transform.position + Vector3.up * definicao.AlturaDosItens;
            Derrubar(prefab, inicio, new Vector3(lugar.x, altura, lugar.y));
        }

        // As carnes numa roda em volta do centro; um lugar ocupado tenta a metade do raio e, por fim, o centro.
        private void DerrubarCarnes()
        {
            var prefab = definicao.PrefabDaCarne;
            if (prefab == null || definicao.Carnes <= 0)
            {
                return;
            }

            var centro = NoChao(transform.position);
            var altura = transform.position.y + definicao.AlturaDosItens;
            var inicio = new Vector3(centro.x, transform.position.y + definicao.AlturaDosItens * 0.5f, centro.y);
            var giro = (float)(nivel.Sorteio.NextDouble() * 2.0 * Mathf.PI);
            for (var i = 0; i < definicao.Carnes; i++)
            {
                var lugar = centro;
                foreach (var raio in new[] { definicao.RaioDasCarnes, definicao.RaioDasCarnes * 0.5f })
                {
                    var tentativa = ItensDoFaxineiro.Posicao(centro, i, definicao.Carnes, raio, giro);
                    if (raio > 0f && LugarDosItens.Livre(centro, tentativa, altura, definicao.AlturaDosItens, nivel))
                    {
                        lugar = tentativa;
                        break;
                    }
                }

                Derrubar(prefab, inicio, new Vector3(lugar.x, altura, lugar.y));
            }
        }

        private void Derrubar(GameObject prefab, Vector3 inicio, Vector3 fim)
        {
            var item = Instantiate(prefab, inicio, Quaternion.identity, nivel.GrupoDeItens);
            QuedaDoItem.Derrubar(item, inicio, fim, definicao.DuracaoDaQuedaDosItens, definicao.AlturaDoArcoDosItens);
        }

        private void Morrer()
        {
            _colisor.enabled = false;
            if (animador != null)
            {
                animador.SetBool(ParametroAndando, false);
            }

            if (!_pronto)
            {
                return;
            }

            DerrubarCarnes();
            _giroAoMorrer = transform.rotation;
            _tempoMorto = 0f;
            AvancarMorte(0f);
        }
    }
}
