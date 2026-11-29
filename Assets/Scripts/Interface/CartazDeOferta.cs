using System;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Tema;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// O cartaz de um item: faixa, nome, imagem e preço em reais. Embaixo do preço, ele muda com o <see cref="ModoDoCartaz"/>.
    /// Na tela de ofertas (<see cref="Criar"/>), mostra o efeito, a observação e a tecla, e pode ser escolhido. Na tela de
    /// pausa, mostra o efeito e a observação e, no cartaz lateral, a dica e o lembrete da pausa
    /// (<see cref="CriarParaLeitura"/>). Criado em código e reaproveitado.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Na tela de ofertas, o cartaz selecionado cresce, inclina e ganha uma borda branca; os outros escurecem.</item>
    /// <item>O clique, o mouse em cima e a seleção por teclado ou controle viram eventos para o
    /// <see cref="PainelDeEscolha"/>, que decide o que fazer.</item>
    /// <item>Os textos longos quebram linha e diminuem até um tamanho mínimo, sem sair da área deles.</item>
    /// </list>
    /// </remarks>
    public class CartazDeOferta : MonoBehaviour, IPointerEnterHandler, ISelectHandler
    {
        /// <summary>Menor tamanho de letra do cartaz, em unidades de referência.</summary>
        public const int TamanhoMinimoDoTexto = 24;

        private RectTransform _borda;
        private RectTransform _veu;
        private UnityEngine.UI.Text _nome;
        private UnityEngine.UI.Image _imagem;
        private UnityEngine.UI.Text _preco;
        private UnityEngine.UI.Text _unidade;
        private UnityEngine.UI.Text _explicacao;
        private UnityEngine.UI.Text _observacao;
        private UnityEngine.UI.Text _dica;

        /// <summary>O botão do cartaz (seleção e clique). Nulo nos cartazes só de leitura.</summary>
        public UnityEngine.UI.Button Botao { get; private set; }

        /// <summary>O cartaz foi clicado ou confirmado.</summary>
        public event Action Confirmado;

        /// <summary>O mouse passou sobre o cartaz ou ele foi selecionado por teclado ou controle.</summary>
        public event Action Apontado;

        /// <summary>Texto da tecla que escolhe o cartaz: "(1)", "(2)"... (a fonte das ofertas não tem colchetes).</summary>
        /// <param name="indice">Posição do cartaz, a partir de zero.</param>
        public static string TextoDaTecla(int indice) => $"({indice + 1})";

        /// <summary>Texto fixo da faixa.</summary>
        public const string TextoDaFaixa = "OFERTA";

        /// <summary>Símbolo da moeda, ao lado do preço (fixo: o preço do asset só tem o número).</summary>
        public const string TextoDaMoeda = "R$";

        /// <summary>Lembrete do cartaz lateral: o botão que mostra os detalhes.</summary>
        public const string TextoDoLembrete = "Esc ou Start: detalhes";

        /// <summary>Cria um cartaz vazio para a tela de ofertas.</summary>
        /// <param name="pai">Onde ele fica.</param>
        /// <param name="fonte">Fonte dos textos.</param>
        /// <param name="indice">Posição na fileira, a partir de zero (nome do objeto e tecla).</param>
        public static CartazDeOferta Criar(Transform pai, Font fonte, int indice)
        {
            var cartaz = CriarVazio(pai, $"Cartaz_{indice + 1}", MedidasDosCartazes.Altura);
            var raiz = (RectTransform)cartaz.transform;
            cartaz._borda = ElementosDeInterface.CriarImagem(raiz, "Borda", CoresDoCartaz.Branco, -MedidasDosCartazes.Borda).rectTransform;
            var moldura = cartaz.MontarParteComum(raiz, fonte);
            cartaz.MontarEfeito(raiz, fonte);
            cartaz.MontarEscolha(raiz, fonte, moldura, indice);
            return cartaz;
        }

        /// <summary>Cria um cartaz vazio que não pode ser escolhido nem recebe cliques.</summary>
        /// <param name="pai">Onde ele fica.</param>
        /// <param name="fonte">Fonte dos textos.</param>
        /// <param name="modo"><see cref="ModoDoCartaz.Detalhes"/> ou <see cref="ModoDoCartaz.Aviso"/>.</param>
        /// <exception cref="ArgumentException">Se o modo for <see cref="ModoDoCartaz.Oferta"/>.</exception>
        public static CartazDeOferta CriarParaLeitura(Transform pai, Font fonte, ModoDoCartaz modo)
        {
            if (modo == ModoDoCartaz.Oferta)
            {
                throw new ArgumentException("O cartaz da tela de ofertas é criado por Criar.", nameof(modo));
            }

            var aviso = modo == ModoDoCartaz.Aviso;
            var cartaz = CriarVazio(pai, aviso ? "CartazDeAviso" : "CartazDeDetalhes",
                aviso ? MedidasDosCartazes.AlturaDoAviso : MedidasDosCartazes.AlturaDosDetalhes);
            var raiz = (RectTransform)cartaz.transform;
            cartaz.MontarParteComum(raiz, fonte);
            if (aviso)
            {
                cartaz.MontarDica(raiz, fonte);
            }
            else
            {
                cartaz.MontarEfeito(raiz, fonte);
            }

            return cartaz;
        }

        private static CartazDeOferta CriarVazio(Transform pai, string nome, float altura)
        {
            var raiz = ElementosDeInterface.CriarRetangulo(pai, nome);
            raiz.sizeDelta = new Vector2(MedidasDosCartazes.Largura, altura);
            return raiz.gameObject.AddComponent<CartazDeOferta>();
        }

        // Da faixa até o preço. Devolve a moldura.
        private UnityEngine.UI.Image MontarParteComum(RectTransform raiz, Font fonte)
        {
            var moldura = ElementosDeInterface.CriarImagem(raiz, "Moldura", CoresDoCartaz.Vermelho, 0f);
            ElementosDeInterface.CriarImagem(raiz, "Fundo", CoresDoCartaz.Fundo, 12f);

            var faixa = ElementosDeInterface.Area(raiz, "Faixa", 0f, 170f, 0f);
            var desenhoDaFaixa = faixa.gameObject.AddComponent<FaixaDoCartaz>();
            desenhoDaFaixa.color = CoresDoCartaz.Vermelho;
            desenhoDaFaixa.raycastTarget = false;
            Texto(raiz, "TextoDaFaixa", fonte, 10f, 110f, 88, CoresDoCartaz.Branco, 4f).text = TextoDaFaixa;

            // Abaixo da ponta da faixa, para o acento de "Pão" não encostar nela.
            _nome = Texto(raiz, "Nome", fonte, 182f, 64f, 60, CoresDoCartaz.Preto, 0f);

            var areaDaImagem = ElementosDeInterface.Area(raiz, "Imagem", 248f, 156f, 100f);
            _imagem = areaDaImagem.gameObject.AddComponent<UnityEngine.UI.Image>();
            _imagem.preserveAspect = true;
            _imagem.raycastTarget = false;

            // O preço fica no meio, com a moeda no alto, à esquerda, e a unidade embaixo, à direita.
            var moeda = Texto(raiz, "Moeda", fonte, 408f, 54f, 44, CoresDoCartaz.Vermelho, 0f);
            moeda.rectTransform.offsetMin = new Vector2(20f, moeda.rectTransform.offsetMin.y);
            moeda.rectTransform.offsetMax = new Vector2(68f - MedidasDosCartazes.Largura, moeda.rectTransform.offsetMax.y);
            moeda.alignment = TextAnchor.UpperLeft;
            moeda.text = TextoDaMoeda;
            _preco = Texto(raiz, "Preco", fonte, 400f, 130f, 140, CoresDoCartaz.Vermelho, 5f);
            _preco.rectTransform.offsetMin = new Vector2(68f, _preco.rectTransform.offsetMin.y);
            _preco.rectTransform.offsetMax = new Vector2(-110f, _preco.rectTransform.offsetMax.y);
            _preco.alignment = TextAnchor.MiddleRight;
            _preco.resizeTextMinSize = 100;
            _unidade = Texto(raiz, "Unidade", fonte, 466f, 50f, 36, CoresDoCartaz.Vermelho, 0f);
            _unidade.rectTransform.offsetMin = new Vector2(MedidasDosCartazes.Largura - 106f, _unidade.rectTransform.offsetMin.y);
            _unidade.alignment = TextAnchor.LowerLeft;
            return moldura;
        }

        private void MontarEfeito(RectTransform raiz, Font fonte)
        {
            _explicacao = Texto(raiz, "Explicacao", fonte, 532f, 84f, 40, CoresDoCartaz.Preto, 0f);

            CriarFundoCreme(raiz, "FundoDaObservacao", 618f, 84f);
            _observacao = Texto(raiz, "Observacao", fonte, 622f, 76f, 30, CoresDoCartaz.Preto, 0f);
        }

        private void MontarDica(RectTransform raiz, Font fonte)
        {
            _dica = Texto(raiz, "Dica", fonte, 532f, 104f, 36, CoresDoCartaz.Preto, 0f);
            CriarFundoCreme(raiz, "FundoDoLembrete", 640f, 42f);
            Texto(raiz, "Lembrete", fonte, 642f, 38f, 28, CoresDoCartaz.Preto, 0f).text = TextoDoLembrete;
        }

        private static void CriarFundoCreme(Transform raiz, string nome, float topo, float altura)
        {
            var desenho = ElementosDeInterface.Area(raiz, nome, topo, altura, 20f).gameObject.AddComponent<UnityEngine.UI.Image>();
            desenho.color = CoresDoCartaz.Creme;
            desenho.raycastTarget = false;
        }

        private void MontarEscolha(RectTransform raiz, Font fonte, UnityEngine.UI.Image moldura, int indice)
        {
            moldura.raycastTarget = true; // a área de clique do cartaz inteiro
            Texto(raiz, "Tecla", fonte, 704f, 42f, 36, CoresDoCartaz.Preto, 0f).text = TextoDaTecla(indice);

            _veu = ElementosDeInterface.CriarImagem(raiz, "Veu", CoresDoCartaz.Veu, 0f).rectTransform;

            Botao = gameObject.AddComponent<UnityEngine.UI.Button>();
            Botao.transition = UnityEngine.UI.Selectable.Transition.None;
            Botao.targetGraphic = moldura;
            Botao.onClick.AddListener(() => Confirmado?.Invoke());
            MostrarSelecao(false);
        }

        /// <summary>Preenche o cartaz com uma opção.</summary>
        /// <param name="opcao">A opção.</param>
        /// <exception cref="ArgumentNullException">Se a opção for nula.</exception>
        public void Preencher(OpcaoDeEvolucao opcao)
        {
            if (opcao == null)
            {
                throw new ArgumentNullException(nameof(opcao));
            }

            _nome.text = opcao.Nome;
            _imagem.sprite = opcao.Imagem;
            _imagem.enabled = opcao.Imagem != null;
            _preco.text = opcao.Preco;
            _unidade.text = opcao.Unidade;
            if (_dica != null)
            {
                _dica.text = opcao.Dica;
            }
            else
            {
                _explicacao.text = opcao.Explicacao;
                _observacao.text = opcao.Observacao;
            }
        }

        /// <summary>Mostra o cartaz como selecionado ou não (só os da tela de ofertas).</summary>
        public void MostrarSelecao(bool selecionado)
        {
            _borda.gameObject.SetActive(selecionado);
            _veu.gameObject.SetActive(!selecionado);
            transform.localScale = Vector3.one * (selecionado ? MedidasDosCartazes.EscalaSelecionado : 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, selecionado ? MedidasDosCartazes.InclinacaoSelecionado : 0f);
        }

        /// <inheritdoc />
        public void OnPointerEnter(PointerEventData evento) => Apontado?.Invoke();

        /// <inheritdoc />
        public void OnSelect(BaseEventData evento) => Apontado?.Invoke();

        private static UnityEngine.UI.Text Texto(Transform pai, string nome, Font fonte, float topo, float altura,
            int tamanho, Color cor, float sombra)
        {
            var area = ElementosDeInterface.Area(pai, nome, topo, altura, 28f);
            return ElementosDeInterface.ConfigurarTexto(area.gameObject, fonte, tamanho, TamanhoMinimoDoTexto, cor, sombra);
        }
    }
}
