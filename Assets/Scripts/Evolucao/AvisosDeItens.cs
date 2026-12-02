using ColetorDeCristais.Cristais;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Partida;
using UnityEngine;

namespace ColetorDeCristais.Evolucao
{
    /// <summary>
    /// Guarda os itens obtidos na partida (<see cref="HistoricoDeItens"/>) e mostra o cartaz lateral
    /// (<see cref="AvisoDoItem"/>) na primeira coleta de cada um, sem parar o jogo.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Durante uma oferta, na pausa e fora de uma onda e da luta com um chefe, o cartaz some e o tempo dele não
    /// passa.</item>
    /// <item>As ofertas escolhidas entram no histórico, mas não mostram o cartaz lateral.</item>
    /// <item>Itens sem cartaz na <see cref="DefinicaoCristal"/> são ignorados.</item>
    /// <item>Tudo vale por uma partida: recarregar a cena começa do zero.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(ControladorDaPartida))]
    public class AvisosDeItens : MonoBehaviour
    {
        [Tooltip("Fonte do cartaz. Sem ela, vale a fonte da HUD, com um aviso.")]
        [SerializeField] private Font fonte;

        private ControladorDaPartida _partida;
        private ColetorDoJogador _coletor;
        private EscolhaDeEvolucao _escolha;
        private PausaDaPartida _pausa;

        /// <summary>Os itens obtidos na partida.</summary>
        public HistoricoDeItens Historico { get; } = new HistoricoDeItens();

        /// <summary>Os cartazes de itens novos: o atual e os que esperam.</summary>
        public FilaDeAvisos Fila { get; } = new FilaDeAvisos();

        /// <summary>O cartaz lateral (nulo se o componente não puder funcionar).</summary>
        public AvisoDoItem Aviso { get; private set; }

        private bool PodeMostrar =>
            _partida.Ciclo != null && _partida.Ciclo.EmJogo
            && (_escolha == null || !_escolha.Ocupada)
            && (_pausa == null || !_pausa.Aberta);

        private void Awake()
        {
            _partida = GetComponent<ControladorDaPartida>();
            _escolha = GetComponent<EscolhaDeEvolucao>();
            _pausa = GetComponent<PausaDaPartida>();
            _coletor = _partida.Jogador != null ? _partida.Jogador.GetComponent<ColetorDoJogador>() : null;
            if (_coletor == null)
            {
                Debug.LogError($"{name}: os avisos de itens precisam de um jogador com ColetorDoJogador; eles não vão funcionar.", this);
                enabled = false;
                return;
            }

            if (fonte == null)
            {
                Debug.LogWarning($"{name}: os avisos de itens não têm fonte; vão usar a da HUD.", this);
            }

            Aviso = AvisoDoItem.Criar(transform, fonte);
            _coletor.Coletado += AoColetar;
            if (_escolha != null)
            {
                _escolha.OfertaAplicada += Historico.RegistrarOferta;
            }
        }

        private void OnDisable()
        {
            if (Aviso != null)
            {
                Aviso.Esconder();
            }
        }

        private void OnDestroy()
        {
            if (_coletor != null)
            {
                _coletor.Coletado -= AoColetar;
            }

            if (_escolha != null)
            {
                _escolha.OfertaAplicada -= Historico.RegistrarOferta;
            }
        }

        // No LateUpdate, a oferta, a pausa e a partida já se atualizaram neste quadro.
        private void LateUpdate()
        {
            if (!PodeMostrar)
            {
                Aviso.Esconder();
                return;
            }

            Fila.Atualizar(Time.deltaTime);
            if (Fila.Atual != null)
            {
                Aviso.Mostrar(Fila.Atual, Fila.Tempo);
            }
            else
            {
                Aviso.Esconder();
            }
        }

        private void AoColetar(DefinicaoCristal item)
        {
            if (item.Cartaz != null && Historico.RegistrarColeta(item.Cartaz))
            {
                Fila.Adicionar(item.Cartaz);
            }
        }
    }
}
