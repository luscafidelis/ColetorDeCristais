using System;
using System.Collections.Generic;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Tema;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Tela de pausa: escurece o jogo e mostra os itens obtidos na partida (<see cref="CelulaDeItem"/>) e o cartaz
    /// completo do selecionado. Só mostra e navega; quem abre, fecha e pausa é a
    /// <see cref="ColetorDeCristais.Partida.PausaDaPartida"/>.
    /// </summary>
    /// <remarks>
    /// Canvas de uGUI em <c>Screen Space - Camera</c>, acima da HUD. O mouse, as setas, o WASD e o controle passam pelo
    /// <c>EventSystem</c> (<see cref="SistemaDeEventos"/>), como na tela de ofertas. Parado desde a abertura, o mouse
    /// não troca o item (<see cref="PonteiroParado"/>), mas o clique funciona.
    /// </remarks>
    public class PainelDeItens : MonoBehaviour
    {
        /// <summary>Título da tela.</summary>
        public const string TextoDoTitulo = "Pausa";

        /// <summary>Lembrete de como voltar.</summary>
        public const string TextoDoLembrete = "Esc ou Start: voltar ao jogo";

        /// <summary>Texto mostrado sem nenhum item.</summary>
        public const string TextoSemItens = "Nenhum item ainda";

        private const int OrdemNaFrenteDaHud = 10;

        private readonly List<CelulaDeItem> _celulas = new List<CelulaDeItem>();
        private readonly List<OpcaoDeEvolucao> _itens = new List<OpcaoDeEvolucao>();
        private readonly PonteiroParado _ponteiro = new PonteiroParado();
        private RectTransform _tela;
        private RectTransform _conjunto;
        private GameObject _semItens;
        private Font _fonte;
        private float _larguraAjustada;

        /// <summary>O cartaz do item selecionado (escondido sem itens).</summary>
        public CartazDeOferta Cartaz { get; private set; }

        /// <summary>Posição do item selecionado na grade, ou -1 sem itens.</summary>
        public int Selecionado { get; private set; } = -1;

        /// <summary>Indica se o painel está na tela.</summary>
        public bool Visivel => gameObject.activeSelf;

        /// <summary>Cria o painel, escondido.</summary>
        /// <param name="pai">Onde ele fica.</param>
        /// <param name="fonte">Fonte dos textos; nula, usa a da HUD.</param>
        public static PainelDeItens Criar(Transform pai, Font fonte)
        {
            var objeto = new GameObject("PainelDeItens");
            objeto.SetActive(false);
            objeto.transform.SetParent(pai, false);
            var painel = objeto.AddComponent<PainelDeItens>();
            painel.Montar(ElementosDeInterface.FonteOuPadrao(fonte));
            return painel;
        }

        private void Montar(Font fonte)
        {
            _fonte = fonte;
            ElementosDeInterface.ConfigurarCanvas(gameObject, OrdemNaFrenteDaHud);
            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            _tela = (RectTransform)transform;
            ElementosDeInterface.CriarFundoETitulo(_tela, _fonte).text = TextoDoTitulo;

            _conjunto = ElementosDeInterface.CriarRetangulo(_tela, "Itens");
            _conjunto.anchoredPosition = new Vector2(0f, MedidasDosCartazes.PosicaoY);
            _conjunto.sizeDelta = new Vector2(MedidasDaPausa.Largura, MedidasDaPausa.Altura);

            Cartaz = CartazDeOferta.CriarParaLeitura(_conjunto, _fonte, ModoDoCartaz.Detalhes);
            ((RectTransform)Cartaz.transform).anchoredPosition =
                new Vector2((MedidasDaPausa.Largura - MedidasDosCartazes.Largura) * 0.5f, 0f);

            CriarTexto("Lembrete", TextoDoLembrete, 44,
                MedidasDaPausa.Altura - MedidasDaPausa.AlturaDoLembrete, MedidasDaPausa.AlturaDoLembrete);
            _semItens = CriarTexto("SemItens", TextoSemItens, 64, 0f, MedidasDaPausa.AlturaDaGrade);
        }

        // Um texto na largura da grade.
        private GameObject CriarTexto(string nome, string conteudo, int tamanho, float topo, float altura)
        {
            var area = ElementosDeInterface.Area(_conjunto, nome, topo, altura, 0f);
            area.offsetMax = new Vector2(MedidasDaPausa.LarguraDaGrade - MedidasDaPausa.Largura, area.offsetMax.y);
            ElementosDeInterface.ConfigurarTexto(area.gameObject, _fonte, tamanho, CartazDeOferta.TamanhoMinimoDoTexto,
                CoresDoCartaz.Branco, 3f).text = conteudo;
            return area.gameObject;
        }

        /// <summary>Mostra os itens de uma partida.</summary>
        /// <param name="historico">Os itens obtidos (a grade mostra os primeiros que couberem).</param>
        /// <param name="inicial">O item selecionado; nulo ou fora da grade, o primeiro.</param>
        /// <exception cref="ArgumentNullException">Se o histórico for nulo.</exception>
        public void Mostrar(HistoricoDeItens historico, OpcaoDeEvolucao inicial)
        {
            if (historico == null)
            {
                throw new ArgumentNullException(nameof(historico));
            }

            _itens.Clear();
            for (var i = 0; i < historico.Itens.Count && i < MedidasDaPausa.Capacidade; i++)
            {
                _itens.Add(historico.Itens[i]);
            }

            while (_celulas.Count < _itens.Count)
            {
                CriarCelula(_celulas.Count);
            }

            for (var i = 0; i < _celulas.Count; i++)
            {
                _celulas[i].gameObject.SetActive(i < _itens.Count);
                if (i < _itens.Count)
                {
                    _celulas[i].Preencher(_itens[i], historico.Quantidade(_itens[i]));
                    LigarVizinhos(i);
                }
            }

            var temItens = _itens.Count > 0;
            Cartaz.gameObject.SetActive(temItens);
            _semItens.SetActive(!temItens);
            _larguraAjustada = 0f;
            Selecionado = -1;
            var ponteiro = Pointer.current;
            _ponteiro.Comecar(ponteiro != null ? ponteiro.position.ReadValue() : (Vector2?)null);
            gameObject.SetActive(true);
            SistemaDeEventos.Garantir(transform.parent);
            Selecionar(Mathf.Max(0, _itens.IndexOf(inicial)));
        }

        /// <summary>Esconde o painel.</summary>
        public void Esconder()
        {
            if (Visivel)
            {
                SistemaDeEventos.Soltar(transform);
                gameObject.SetActive(false);
            }
        }

        /// <summary>Seleciona um item e mostra o cartaz dele. Sem efeito se ele não existir.</summary>
        /// <param name="indice">Posição do item na grade, a partir de zero.</param>
        public void Selecionar(int indice)
        {
            if (indice < 0 || indice >= _itens.Count || indice == Selecionado)
            {
                return;
            }

            Selecionado = indice;
            for (var i = 0; i < _celulas.Count; i++)
            {
                _celulas[i].MostrarSelecao(i == indice);
            }

            Cartaz.Preencher(_itens[indice]);
        }

        private void Update()
        {
            // A largura da tela pode mudar com o painel aberto (ex.: a janela foi redimensionada).
            var largura = _tela.rect.width;
            if (largura > 0f && !Mathf.Approximately(largura, _larguraAjustada))
            {
                _larguraAjustada = largura;
                _conjunto.localScale = Vector3.one * MedidasDaPausa.Escala(largura);
            }

            // Mantém o EventSystem no item selecionado, mesmo depois de um clique fora da grade.
            if (Selecionado >= 0)
            {
                SistemaDeEventos.Selecionar(_celulas[Selecionado].gameObject);
            }
        }

        private void CriarCelula(int indice)
        {
            var celula = CelulaDeItem.Criar(_conjunto, _fonte, indice);
            celula.Apontada += () => Selecionar(indice);
            celula.PonteiroEntrou += posicao =>
            {
                _ponteiro.ComecouAMover(posicao);
                if (!_ponteiro.Parado)
                {
                    Selecionar(indice);
                }
            };
            // Se a célula já estava embaixo do mouse, ele não entra nela de novo: vale o primeiro movimento.
            celula.PonteiroMoveu += posicao =>
            {
                if (_ponteiro.ComecouAMover(posicao))
                {
                    Selecionar(indice);
                }
            };
            _celulas.Add(celula);
        }

        private void LigarVizinhos(int indice)
        {
            UnityEngine.UI.Button Vizinho(Vector2Int direcao)
            {
                var vizinho = MedidasDaPausa.Vizinho(indice, direcao, _itens.Count);
                return vizinho >= 0 ? _celulas[vizinho].Botao : null;
            }

            _celulas[indice].Botao.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnLeft = Vizinho(Vector2Int.left),
                selectOnRight = Vizinho(Vector2Int.right),
                selectOnUp = Vizinho(Vector2Int.up),
                selectOnDown = Vizinho(Vector2Int.down),
            };
        }
    }
}
