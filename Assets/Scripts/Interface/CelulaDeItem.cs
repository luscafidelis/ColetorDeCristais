using System;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Tema;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Um item da grade da tela de pausa: a imagem e a quantidade. O selecionado ganha uma borda branca e fica um pouco
    /// maior. O clique e a seleção por teclado ou controle viram o evento <see cref="Apontada"/>. O ponteiro (ex.: o
    /// mouse) vira <see cref="PonteiroEntrou"/> e <see cref="PonteiroMoveu"/>, e o painel decide se ele troca o item.
    /// </summary>
    public class CelulaDeItem : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, ISelectHandler
    {
        private const float Borda = 6f;
        private const float EscalaSelecionada = 1.06f;

        private GameObject _borda;
        private UnityEngine.UI.Image _imagem;
        private UnityEngine.UI.Text _quantidade;

        /// <summary>O botão da célula (seleção e clique).</summary>
        public UnityEngine.UI.Button Botao { get; private set; }

        /// <summary>A célula foi clicada ou selecionada.</summary>
        public event Action Apontada;

        /// <summary>
        /// O ponteiro entrou na célula, na posição dada (em pixels da tela). Também acontece com ele parado, quando a
        /// célula aparece embaixo dele.
        /// </summary>
        public event Action<Vector2> PonteiroEntrou;

        /// <summary>
        /// A Unity avisou que o ponteiro se moveu em cima da célula, até a posição dada (em pixels da tela).
        /// </summary>
        public event Action<Vector2> PonteiroMoveu;

        /// <summary>Texto da quantidade: "x3".</summary>
        public static string TextoDaQuantidade(int quantidade) => $"x{quantidade}";

        /// <summary>Cria uma célula vazia, no lugar dela na grade.</summary>
        /// <param name="pai">O conjunto da tela de pausa.</param>
        /// <param name="fonte">Fonte da quantidade.</param>
        /// <param name="indice">Posição na grade, a partir de zero.</param>
        public static CelulaDeItem Criar(Transform pai, Font fonte, int indice)
        {
            var raiz = ElementosDeInterface.CriarRetangulo(pai, $"Item_{indice + 1}");
            raiz.sizeDelta = new Vector2(MedidasDaPausa.LarguraDaCelula, MedidasDaPausa.AlturaDaCelula);
            raiz.anchoredPosition = MedidasDaPausa.Celula(indice);
            var celula = raiz.gameObject.AddComponent<CelulaDeItem>();
            celula.Montar(raiz, fonte);
            return celula;
        }

        private void Montar(RectTransform raiz, Font fonte)
        {
            _borda = ElementosDeInterface.CriarImagem(raiz, "Borda", CoresDoCartaz.Branco, -Borda).gameObject;
            var moldura = ElementosDeInterface.CriarImagem(raiz, "Moldura", CoresDoCartaz.Vermelho, 0f);
            moldura.raycastTarget = true; // a área de clique da célula inteira
            ElementosDeInterface.CriarImagem(raiz, "Fundo", CoresDoCartaz.Fundo, 6f);

            _imagem = ElementosDeInterface.Area(raiz, "Imagem", 12f, 100f, 12f).gameObject.AddComponent<UnityEngine.UI.Image>();
            _imagem.preserveAspect = true;
            _imagem.raycastTarget = false;
            _quantidade = ElementosDeInterface.ConfigurarTexto(
                ElementosDeInterface.Area(raiz, "Quantidade", 110f, 44f, 12f).gameObject,
                fonte, 40, CartazDeOferta.TamanhoMinimoDoTexto, CoresDoCartaz.Vermelho, 0f);

            Botao = gameObject.AddComponent<UnityEngine.UI.Button>();
            Botao.transition = UnityEngine.UI.Selectable.Transition.None;
            Botao.targetGraphic = moldura;
            Botao.onClick.AddListener(() => Apontada?.Invoke());
            MostrarSelecao(false);
        }

        /// <summary>Preenche a célula.</summary>
        /// <param name="item">O item.</param>
        /// <param name="quantidade">Quantas vezes ele foi obtido.</param>
        public void Preencher(OpcaoDeEvolucao item, int quantidade)
        {
            _imagem.sprite = item.Imagem;
            _imagem.enabled = item.Imagem != null;
            _quantidade.text = TextoDaQuantidade(quantidade);
        }

        /// <summary>Mostra a célula como selecionada ou não.</summary>
        public void MostrarSelecao(bool selecionada)
        {
            _borda.SetActive(selecionada);
            transform.localScale = Vector3.one * (selecionada ? EscalaSelecionada : 1f);
        }

        /// <inheritdoc />
        public void OnPointerEnter(PointerEventData evento) => PonteiroEntrou?.Invoke(evento.position);

        /// <inheritdoc />
        public void OnPointerMove(PointerEventData evento) => PonteiroMoveu?.Invoke(evento.position);

        /// <inheritdoc />
        public void OnSelect(BaseEventData evento) => Apontada?.Invoke();
    }
}
