using ColetorDeCristais.Evolucao;
using UnityEngine;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// Cartaz de item novo no lado direito da tela, com a dica do item (<see cref="ModoDoCartaz.Aviso"/>). Não recebe
    /// comandos. Quem decide quando ele aparece é o <see cref="AvisosDeItens"/>.
    /// </summary>
    /// <remarks>Canvas de uGUI em <c>Screen Space - Camera</c>, entre a HUD e as telas de ofertas e de pausa.</remarks>
    public class AvisoDoItem : MonoBehaviour
    {
        private const int OrdemNaFrenteDaHud = 5;

        private RectTransform _tela;
        private OpcaoDeEvolucao _mostrado;

        /// <summary>O cartaz.</summary>
        public CartazDeOferta Cartaz { get; private set; }

        /// <summary>Indica se o cartaz está na tela.</summary>
        public bool Visivel => gameObject.activeSelf;

        /// <summary>Cria o cartaz, escondido.</summary>
        /// <param name="pai">Onde ele fica.</param>
        /// <param name="fonte">Fonte dos textos; nula, usa a da HUD.</param>
        public static AvisoDoItem Criar(Transform pai, Font fonte)
        {
            var objeto = new GameObject("AvisoDoItem");
            objeto.SetActive(false);
            objeto.transform.SetParent(pai, false);
            var aviso = objeto.AddComponent<AvisoDoItem>();
            ElementosDeInterface.ConfigurarCanvas(objeto, OrdemNaFrenteDaHud);
            aviso._tela = (RectTransform)objeto.transform;
            aviso.Cartaz = CartazDeOferta.CriarParaLeitura(
                aviso._tela, ElementosDeInterface.FonteOuPadrao(fonte), ModoDoCartaz.Aviso);
            var retangulo = (RectTransform)aviso.Cartaz.transform;
            retangulo.anchorMin = Vector2.one;
            retangulo.anchorMax = Vector2.one;
            retangulo.pivot = Vector2.one;
            return aviso;
        }

        /// <summary>Mostra o cartaz de um item.</summary>
        /// <param name="item">O item.</param>
        /// <param name="tempo">Segundos desde que ele apareceu (posição na entrada).</param>
        public void Mostrar(OpcaoDeEvolucao item, float tempo)
        {
            if (!ReferenceEquals(item, _mostrado))
            {
                _mostrado = item;
                Cartaz.Preencher(item);
            }

            if (!Visivel)
            {
                gameObject.SetActive(true);
            }

            // No primeiro quadro, o Canvas pode ainda não ter o tamanho da tela.
            var largura = _tela.rect.width;
            var escala = largura > 0f ? MedidasDoAviso.Escala(largura) : MedidasDoAviso.EscalaMinima;
            var retangulo = (RectTransform)Cartaz.transform;
            retangulo.localScale = Vector3.one * escala;
            retangulo.anchoredPosition = new Vector2(
                MedidasDoAviso.Deslocamento(tempo, escala) - MedidasDoAviso.Margem, -MedidasDoAviso.Topo);
        }

        /// <summary>Esconde o cartaz.</summary>
        public void Esconder()
        {
            if (Visivel)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
