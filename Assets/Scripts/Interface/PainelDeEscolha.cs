using System;
using System.Collections.Generic;
using ColetorDeCristais.Evolucao;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Tela de ofertas: escurece o jogo e mostra o título e os cartazes (<see cref="CartazDeOferta"/>) lado a lado.
    /// Avisa a escolha pelo evento <see cref="Escolhida"/>; quem aplica é a <see cref="EscolhaDeEvolucao"/>.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Canvas de uGUI em <c>Screen Space - Camera</c>, acima da HUD, então aparece nas capturas da câmera.</item>
    /// <item>O mouse, as setas, o WASD, o Enter e o controle passam pelo <c>EventSystem</c>, com as ações do mapa
    /// <c>UI</c> do projeto (<see cref="SistemaDeEventos"/>). As teclas 1, 2, 3... são lidas
    /// à parte.</item>
    /// <item>Nos primeiros instantes (<see cref="MedidasDosCartazes.EsperaDeEntrada"/>, em tempo real, porque o jogo
    /// está pausado), nenhum comando vale, para não escolher sem querer.</item>
    /// </list>
    /// </remarks>
    public class PainelDeEscolha : MonoBehaviour
    {
        private const int OrdemNaFrenteDaHud = 10;

        private static readonly Key[] _teclas = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5 };
        private static readonly Key[] _teclasDoNumerico = { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5 };

        private readonly List<CartazDeOferta> _cartazes = new List<CartazDeOferta>();
        private RectTransform _tela;
        private RectTransform _fileira;
        private CanvasGroup _grupo;
        private UnityEngine.UI.Text _titulo;
        private Font _fonte;
        private int _quantidade;
        private float _mostradoEm;
        private float _larguraAjustada;

        /// <summary>Uma oferta foi escolhida (posição do cartaz, a partir de zero).</summary>
        public event Action<int> Escolhida;

        /// <summary>Posição do cartaz selecionado.</summary>
        public int Selecionado { get; private set; }

        /// <summary>Fonte usada nos textos: a pedida ou, se ela faltar, a da HUD.</summary>
        public Font Fonte => _fonte;

        /// <summary>Indica se o painel está na tela.</summary>
        public bool Visivel => gameObject.activeSelf;

        /// <summary>Indica se o painel já aceita comandos.</summary>
        public bool AceitaComandos =>
            Visivel && MedidasDosCartazes.AceitaComandos(_mostradoEm, Time.unscaledTime);

        /// <summary>Título da tela.</summary>
        /// <param name="nivel">Nível que o personagem alcançou.</param>
        public static string TextoDoTitulo(int nivel) => $"Nível {nivel}! Escolha sua oferta";

        /// <summary>Cria o painel, escondido.</summary>
        /// <param name="pai">Onde ele fica.</param>
        /// <param name="fonte">Fonte dos textos; nula, usa a da HUD.</param>
        public static PainelDeEscolha Criar(Transform pai, Font fonte)
        {
            var objeto = new GameObject("PainelDeEscolha");
            objeto.SetActive(false);
            objeto.transform.SetParent(pai, false);
            var painel = objeto.AddComponent<PainelDeEscolha>();
            painel.Montar(fonte);
            return painel;
        }

        private void Montar(Font fonte)
        {
            _fonte = ElementosDeInterface.FonteOuPadrao(fonte);
            ElementosDeInterface.ConfigurarCanvas(gameObject, OrdemNaFrenteDaHud);
            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            _grupo = gameObject.AddComponent<CanvasGroup>();
            _tela = (RectTransform)transform;

            _titulo = ElementosDeInterface.CriarFundoETitulo(_tela, _fonte);
            _fileira = ElementosDeInterface.CriarRetangulo(_tela, "Cartazes");
            _fileira.anchoredPosition = new Vector2(0f, MedidasDosCartazes.PosicaoY);
            _fileira.sizeDelta = Vector2.zero;
        }

        /// <summary>Mostra as ofertas, com a primeira selecionada, e recomeça a espera dos comandos.</summary>
        /// <param name="nivel">Nível que o personagem alcançou.</param>
        /// <param name="opcoes">As ofertas, da esquerda para a direita.</param>
        /// <exception cref="ArgumentException">Se não houver ofertas.</exception>
        public void Mostrar(int nivel, IReadOnlyList<OpcaoDeEvolucao> opcoes)
        {
            if (opcoes == null || opcoes.Count == 0)
            {
                throw new ArgumentException("O painel precisa de pelo menos uma oferta.", nameof(opcoes));
            }

            while (_cartazes.Count < opcoes.Count)
            {
                CriarCartaz(_cartazes.Count);
            }

            _quantidade = opcoes.Count;
            for (var i = 0; i < _cartazes.Count; i++)
            {
                _cartazes[i].gameObject.SetActive(i < _quantidade);
                if (i < _quantidade)
                {
                    _cartazes[i].Preencher(opcoes[i]);
                    ((RectTransform)_cartazes[i].transform).anchoredPosition =
                        new Vector2(MedidasDosCartazes.PosicaoX(i, _quantidade), 0f);
                    LigarVizinhos(i);
                }
            }

            _titulo.text = TextoDoTitulo(nivel);
            _mostradoEm = Time.unscaledTime;
            _larguraAjustada = 0f;
            // Sem interação durante a espera: nem o mouse nem o EventSystem chegam aos cartazes.
            _grupo.interactable = false;
            _grupo.blocksRaycasts = false;
            gameObject.SetActive(true);
            SistemaDeEventos.Garantir(transform.parent);
            Destacar(0);
        }

        /// <summary>Esconde o painel.</summary>
        public void Esconder()
        {
            if (!Visivel)
            {
                return;
            }

            SistemaDeEventos.Soltar(transform);
            gameObject.SetActive(false);
        }

        /// <summary>Escolhe um cartaz (clique, Enter, controle ou número). Sem efeito durante a espera.</summary>
        /// <param name="indice">Posição do cartaz, a partir de zero.</param>
        /// <returns><c>true</c> se a escolha foi aceita.</returns>
        public bool Confirmar(int indice)
        {
            if (!AceitaComandos || indice < 0 || indice >= _quantidade)
            {
                return false;
            }

            Escolhida?.Invoke(indice);
            return true;
        }

        /// <summary>Seleciona um cartaz. Sem efeito durante a espera ou se ele não existir.</summary>
        /// <param name="indice">Posição do cartaz, a partir de zero.</param>
        public void Selecionar(int indice)
        {
            if (AceitaComandos && indice >= 0 && indice < _quantidade)
            {
                Destacar(indice);
            }
        }

        private void Update()
        {
            AjustarEscala();
            if (!AceitaComandos)
            {
                return;
            }

            if (!_grupo.interactable)
            {
                _grupo.interactable = true;
                _grupo.blocksRaycasts = true;
            }

            // Mantém o EventSystem no cartaz destacado, mesmo depois de um clique fora dos cartazes.
            SistemaDeEventos.Selecionar(_cartazes[Selecionado].gameObject);

            var teclado = Keyboard.current;
            for (var i = 0; teclado != null && i < _quantidade && i < _teclas.Length; i++)
            {
                if (teclado[_teclas[i]].wasPressedThisFrame || teclado[_teclasDoNumerico[i]].wasPressedThisFrame)
                {
                    Confirmar(i);
                    return;
                }
            }
        }

        private void CriarCartaz(int indice)
        {
            var cartaz = CartazDeOferta.Criar(_fileira, _fonte, indice);
            cartaz.Confirmado += () => Confirmar(indice);
            cartaz.Apontado += () => Selecionar(indice);
            _cartazes.Add(cartaz);
        }

        // A navegação vai só para os lados e para nas pontas.
        private void LigarVizinhos(int indice)
        {
            _cartazes[indice].Botao.navigation = new UnityEngine.UI.Navigation
            {
                mode = UnityEngine.UI.Navigation.Mode.Explicit,
                selectOnLeft = indice > 0 ? _cartazes[indice - 1].Botao : null,
                selectOnRight = indice < _quantidade - 1 ? _cartazes[indice + 1].Botao : null,
            };
        }

        private void Destacar(int indice)
        {
            Selecionado = indice;
            for (var i = 0; i < _cartazes.Count; i++)
            {
                _cartazes[i].MostrarSelecao(i == indice);
            }

            // O selecionado fica na frente dos vizinhos.
            _cartazes[indice].transform.SetAsLastSibling();
        }

        // A largura da tela pode mudar com o painel aberto (ex.: a janela foi redimensionada).
        private void AjustarEscala()
        {
            var largura = _tela.rect.width;
            if (largura > 0f && !Mathf.Approximately(largura, _larguraAjustada))
            {
                _larguraAjustada = largura;
                _fileira.localScale = Vector3.one * MedidasDosCartazes.Escala(largura, _quantidade);
            }
        }

    }
}
