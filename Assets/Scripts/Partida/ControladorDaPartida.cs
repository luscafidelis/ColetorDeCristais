using System;
using System.Collections.Generic;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using ColetorDeCristais.Nivel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

namespace ColetorDeCristais.Partida
{
    /// <summary>
    /// Ponte entre o <see cref="CicloDaPartida"/> e a cena: corre o cronômetro, trava o jogador fora das ondas,
    /// espera uma tecla para continuar, coloca os itens novos de cada onda e recomeça a partida.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Fora de uma onda (chefe, vitória, derrota), desliga o movimento, a investida, o ímã, a coleta, o corpo
    /// (tranco e pisca-pisca) e a barreira do jogador.
    /// Os efeitos temporários também param, porque perdem tempo no <see cref="MovimentoDoJogador"/>.</item>
    /// <item>Com <see cref="DefinicaoPartida.EncerrarAoColetarTudo"/>, a onda acaba mais cedo quando não
    /// falta nenhum item que conta (<see cref="RegraDoFimAntecipado"/>; as áreas fora da contagem vêm do <i>Nivel</i>).</item>
    /// <item>Com uma escolha de evolução pendente (<see cref="EscolhaDeEvolucao"/>, opcional, no mesmo objeto), o tempo
    /// não passa e a onda não acaba. A derrota não espera a escolha. O mesmo vale para a pausa do jogador
    /// (<see cref="PausaDaPartida"/>, opcional, no mesmo objeto).</item>
    /// <item>Num <i>Nivel</i> com vão, a onda não acaba no meio de um Bote nem com o jogador sobre o vão, tanto pelo tempo
    /// quanto pelo fim antecipado (<see cref="RegraDeQueda.SeguraOFimDaOnda"/>). Se o tempo acabar, ele fica em zero, e o
    /// jogo continua até o Bote terminar. Parar o jogador no meio do salto o deixaria sobre o vão, e ele cairia no começo
    /// da onda seguinte. Sem vão, a onda acaba na hora.</item>
    /// <item>Os chefes que não lutam (no Mercadinho, o visual aparece pelo <see cref="ApresentacaoDoChefe"/>): na vez de
    /// um chefe, qualquer tecla conta como chefe derrotado.</item>
    /// <item>Numa onda com luta (<see cref="DefinicaoPartida"/>), o fim do tempo não para o jogo: o chefe entra pelo nível
    /// (no Mercadinho, o <c>ReaparecimentoDosFaxineiros</c>), os controles continuam ligados, e o cronômetro fica em zero.
    /// Quem traz o chefe chama <see cref="VencerLuta"/> quando ele morre, e a próxima onda começa.</item>
    /// <item>Depois do fim (vitória ou derrota), qualquer tecla recarrega a cena.</item>
    /// <item>A derrota acontece por <see cref="DerrotarJogador"/>, para o futuro sistema de vida chamar.</item>
    /// </list>
    /// </remarks>
    public class ControladorDaPartida : MonoBehaviour
    {
        [Tooltip("Valores da partida (asset DefinicaoPartida).")]
        [SerializeField] private DefinicaoPartida definicao;

        [Tooltip("O jogador (objeto com MovimentoDoJogador, InvestidaDoJogador, ImaDoJogador, ColetorDoJogador e CorpoDoJogador; opcionais: BarreiraDoJogador e ExperienciaDoJogador).")]
        [SerializeField] private GameObject jogador;

        [Tooltip("Pai dos itens novos de cada onda (o objeto Cristais da cena).")]
        [SerializeField] private Transform grupoDeItens;

        [Tooltip("Nível da cena (opcional): os itens novos usam a área e a folga dele e não entram nos vãos nem nas áreas " +
                 "sem itens. Sem área própria no nível, vale o 'Limite Da Area' da definição.")]
        [SerializeField] private DefinicaoNivel nivel;

        private readonly System.Random _sorteio = new System.Random();
        private Behaviour[] _controlesDoJogador = Array.Empty<Behaviour>();
        private InvestidaDoJogador _investida;
        private EscolhaDeEvolucao _escolha;
        private PausaDaPartida _pausa;
        private IDisposable _escutaDeTecla;
        private float _esperaRestante;
        private bool _apresentando;
        private readonly List<Vector2> _itensQueFaltam = new List<Vector2>();

        /// <summary>Estado da partida (onda, tempo, fase). Nulo se o componente não tiver definição.</summary>
        public CicloDaPartida Ciclo { get; private set; }

        /// <summary>Nível da cena (vãos e áreas sem itens novos). Nulo se não houver.</summary>
        public DefinicaoNivel Nivel => nivel;

        /// <summary>O jogador da partida (pode ser nulo se a cena estiver incompleta).</summary>
        public GameObject Jogador => jogador;

        /// <summary>
        /// Quantos itens que contam para o fim antecipado ainda faltam (<see cref="RegraDoFimAntecipado.ItensQueFaltam"/>),
        /// medido a cada quadro da onda. -1 quando a partida não tem fim antecipado (ou antes da primeira medida).
        /// </summary>
        public int ItensQueFaltam { get; private set; } = -1;

        /// <summary>
        /// Indica se o jogo já aceita uma tecla para continuar (fora de uma onda e da luta com um chefe, e depois da espera).
        /// </summary>
        public bool AguardandoTecla => Ciclo != null && !Ciclo.EmJogo && !Ciclo.EmApresentacao && _esperaRestante <= 0f;

        private void Awake()
        {
            if (definicao == null || jogador == null)
            {
                Debug.LogError($"{name}: a partida precisa de DefinicaoPartida e do jogador; ela não vai funcionar.", this);
                enabled = false;
                return;
            }

            try
            {
                Ciclo = new CicloDaPartida(definicao.Parametros);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valores inválidos em {definicao.name} ({erro.Message}); a partida não vai funcionar.", this);
                enabled = false;
                return;
            }

            _investida = jogador.GetComponent<InvestidaDoJogador>();
            _controlesDoJogador = new Behaviour[]
            {
                jogador.GetComponent<MovimentoDoJogador>(),
                _investida,
                jogador.GetComponent<ImaDoJogador>(),
                jogador.GetComponent<ColetorDoJogador>(),
                jogador.GetComponent<CorpoDoJogador>(),
                jogador.GetComponent<BarreiraDoJogador>(),
            };
            _escolha = GetComponent<EscolhaDeEvolucao>();
            _pausa = GetComponent<PausaDaPartida>();
        }

        private void OnDisable() => PararDeEscutar();

        private void Update()
        {
            if (Ciclo.EmOnda)
            {
                // No quadro em que a escolha ou a pausa abre, ainda passa tempo: as duas vêm antes do fim da onda.
                // A contagem continua, para a HUD não mostrar um item que acabou de ser coletado.
                if ((_escolha != null && _escolha.SegurandoAPartida) || (_pausa != null && _pausa.Aberta))
                {
                    if (definicao.EncerrarAoColetarTudo)
                    {
                        TudoColetado();
                    }

                    return;
                }

                var segurarOFim = DeveSegurarOFim();
                if (Ciclo.Atualizar(Time.deltaTime, segurarOFim)
                    || (definicao.EncerrarAoColetarTudo && TudoColetado() && !segurarOFim && Ciclo.EncerrarOnda()))
                {
                    if (Ciclo.EmLuta)
                    {
                        Debug.Log($"Partida: luta com o chefe da onda {Ciclo.Onda}.", this);
                    }
                    else if (Ciclo.EmApresentacao)
                    {
                        PararDeEscutar();
                        DefinirControleDoJogador(false);
                        _apresentando = true;
                        Debug.Log("Partida: apresentação do chefe da arena.", this);
                    }
                    else
                    {
                        EntrarEmEspera();
                    }
                }

                return;
            }

            // Na apresentação do chefe da arena, o jogador fica travado e a tecla não conta; quando ela acaba, a luta começa
            // e os controles voltam.
            if (_apresentando)
            {
                Ciclo.AvancarApresentacao(Time.deltaTime);
                if (Ciclo.EmApresentacao)
                {
                    return;
                }

                _apresentando = false;
                if (Ciclo.EmLuta)
                {
                    DefinirControleDoJogador(true);
                    Debug.Log("Partida: luta com o chefe da arena.", this);
                    return;
                }
            }

            // Na luta, o jogo continua e o tempo não passa: ela acaba pelo VencerLuta.
            if (Ciclo.EmLuta)
            {
                return;
            }

            if (_esperaRestante > 0f)
            {
                _esperaRestante -= Time.deltaTime;
                if (_esperaRestante <= 0f)
                {
                    _escutaDeTecla = InputSystem.onAnyButtonPress.CallOnce(_ => Continuar());
                }
            }
        }

        /// <summary>
        /// O que "qualquer tecla" faz: na vez de um chefe que não luta, conta como derrotado e segue para a próxima onda
        /// ou para a vitória; depois do fim, recomeça a partida. Sem efeito durante uma onda, na apresentação do chefe da
        /// arena e na luta com um chefe. Público para testes pela CLI.
        /// </summary>
        public void Continuar()
        {
            PararDeEscutar();
            if (Ciclo == null || Ciclo.EmJogo || Ciclo.EmApresentacao)
            {
                return;
            }

            if (Ciclo.Encerrada)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }

            if (Ciclo.DerrotarChefe())
            {
                ColocarItensDaOnda(Ciclo.Onda);
                DefinirControleDoJogador(true);
                Debug.Log($"Partida: onda {Ciclo.Onda} de {Ciclo.QuantidadeDeOndas}.", this);
            }
            else
            {
                EntrarEmEspera(); // vitória
            }
        }

        /// <summary>
        /// Registra que o chefe da luta morreu: começa a próxima onda, com o tempo cheio e os itens novos dela, e os controles
        /// do jogador continuam ligados. Depois da luta com o chefe da arena, vem a vitória, como depois da tecla. Chamado
        /// por quem traz o chefe.
        /// </summary>
        /// <returns><c>true</c> se a luta foi vencida (próxima onda ou vitória); <c>false</c> fora de uma luta (ex.: depois
        /// de uma derrota).</returns>
        public bool VencerLuta()
        {
            if (Ciclo == null || !Ciclo.EmLuta)
            {
                return false;
            }

            if (!Ciclo.DerrotarChefe())
            {
                EntrarEmEspera(); // vitória
                return true;
            }

            ColocarItensDaOnda(Ciclo.Onda);
            Debug.Log($"Partida: chefe vencido; onda {Ciclo.Onda} de {Ciclo.QuantidadeDeOndas}.", this);
            return true;
        }

        // O Bote anda antes deste Update, e a queda só é conferida no LateUpdate do nível (ControladorDoNivel).
        private bool DeveSegurarOFim()
        {
            var p = jogador.transform.position;
            return nivel != null && RegraDeQueda.SeguraOFimDaOnda(
                new Vector2(p.x, p.z), _investida != null && _investida.EmInvestida, nivel.Vaos);
        }

        // Fim antecipado: nenhum item que conta (fora das áreas ignoradas do nível) ainda no chão ou caindo. Um item
        // caindo entra na lista pelo lugar onde vai parar: se for numa área ignorada, não conta.
        private bool TudoColetado()
        {
            _itensQueFaltam.Clear();
            foreach (var cristal in CristalColetavel.Ativos)
            {
                if (!cristal.Coletado)
                {
                    var p = cristal.transform.position;
                    _itensQueFaltam.Add(new Vector2(p.x, p.z));
                }
            }

            foreach (var queda in QuedaDoItem.Caindo)
            {
                var destino = queda.Destino;
                _itensQueFaltam.Add(new Vector2(destino.x, destino.z));
            }

            ItensQueFaltam = RegraDoFimAntecipado.ItensQueFaltam(
                _itensQueFaltam, 0, nivel != null ? nivel.AreasForaDoFimAntecipado : null);
            return ItensQueFaltam == 0;
        }

        /// <summary>Registra a derrota do jogador (ex.: vida zerada). Sem efeito se a partida já acabou.</summary>
        public void DerrotarJogador()
        {
            if (Ciclo != null && Ciclo.DerrotarJogador())
            {
                EntrarEmEspera();
            }
        }

        private void EntrarEmEspera()
        {
            PararDeEscutar();
            DefinirControleDoJogador(false);
            _esperaRestante = Mathf.Max(definicao.EsperaAntesDeContinuar, 0.0001f);
            Debug.Log($"Partida: {Ciclo.Estado} (onda {Ciclo.Onda}).", this);
        }

        private void PararDeEscutar()
        {
            _escutaDeTecla?.Dispose();
            _escutaDeTecla = null;
        }

        private void DefinirControleDoJogador(bool ligado)
        {
            foreach (var controle in _controlesDoJogador)
            {
                if (controle != null)
                {
                    controle.enabled = ligado;
                }
            }
        }

        private void ColocarItensDaOnda(int onda)
        {
            if (!ComposicaoDaOnda.TrazItensNovos(onda))
            {
                return;
            }

            // Ordem de prioridade se a área encher: habilidade, comidas, experiência.
            var prefabs = new List<GameObject>();
            AdicionarItemDeHabilidade(prefabs);
            prefabs.AddRange(definicao.ComidasPorOnda);
            var experiencia = ComposicaoDaOnda.CristaisDeExperiencia(onda, definicao.CristaisDeExperienciaNaPrimeiraOnda);
            for (var i = 0; i < experiencia; i++)
            {
                prefabs.Add(definicao.PrefabDeExperiencia);
            }

            var ocupadas = new List<Vector2>();
            foreach (var cristal in CristalColetavel.Ativos)
            {
                var p = cristal.transform.position;
                ocupadas.Add(new Vector2(p.x, p.z));
            }

            var posicaoDoJogador = jogador.transform.position;
            var areaDoNivel = nivel != null && nivel.AreaDosItensNovos.Valido;
            var area = areaDoNivel ? nivel.AreaDosItensNovos : GeradorDePosicoes.Quadrado(definicao.LimiteDaArea);
            var posicoes = GeradorDePosicoes.Gerar(
                prefabs.Count, area, new Vector2(posicaoDoJogador.x, posicaoDoJogador.z),
                ocupadas, definicao.DistanciaMinima, _sorteio,
                areaDoNivel ? GeradorDePosicoes.TentativasNaAreaDoNivel : GeradorDePosicoes.TentativasNoQuadrado,
                proibidas: nivel != null ? nivel.ZonasSemItensNovos : null,
                folga: nivel != null ? nivel.FolgaDosItensNovos : 0f);
            if (posicoes.Count < prefabs.Count)
            {
                Debug.LogWarning($"Partida: só coube {posicoes.Count} de {prefabs.Count} itens novos na onda {onda}.", this);
            }

            for (var i = 0; i < posicoes.Count; i++)
            {
                if (prefabs[i] == null)
                {
                    continue;
                }

                var posicao = new Vector3(posicoes[i].x, definicao.AlturaDosItens, posicoes[i].y);
                Instantiate(prefabs[i], posicao, Quaternion.identity, grupoDeItens);
            }
        }

        // Vale o estado do ímã, e não se o componente está ligado: entre as ondas, ele fica desligado.
        private void AdicionarItemDeHabilidade(List<GameObject> prefabs)
        {
            var imaLiberado = jogador.TryGetComponent<ImaDoJogador>(out var ima) && ima.Ima.Liberada;
            if (!ComposicaoDaOnda.SorteiaItemDeHabilidade(imaLiberado, definicao.ItemComImaLiberado != null))
            {
                prefabs.Add(definicao.ItemComImaLiberado);
                return;
            }

            var sorteado = ComposicaoDaOnda.SortearItemDeHabilidade(definicao.ItensDeHabilidade.Count, _sorteio);
            if (sorteado >= 0)
            {
                prefabs.Add(definicao.ItensDeHabilidade[sorteado]);
            }
        }
    }
}
