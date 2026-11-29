using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace ColetorDeCristais.Interface
{
    /// <summary>
    /// O <c>EventSystem</c> usado pelas telas com botões (ofertas e pausa), com as ações do mapa <c>UI</c> do projeto.
    /// </summary>
    internal static class SistemaDeEventos
    {
        /// <summary>Cria o <c>EventSystem</c> se a cena não tiver um.</summary>
        /// <param name="pai">Onde ele é criado.</param>
        public static void Garantir(Transform pai)
        {
            // Fora do Play Mode (testes), nenhum comando chega e o EventSystem não é necessário.
            if (!Application.isPlaying || Object.FindAnyObjectByType<EventSystem>() != null)
            {
                return;
            }

            var objeto = new GameObject("EventSystem");
            objeto.transform.SetParent(pai, false);
            objeto.AddComponent<EventSystem>();
            var modulo = objeto.AddComponent<InputSystemUIInputModule>();
            modulo.deselectOnBackgroundClick = false;
            // O módulo começa com as ações padrão do pacote; trocar o asset aponta para as de mesmo nome do projeto.
            if (InputSystem.actions != null)
            {
                modulo.actionsAsset = InputSystem.actions;
            }
        }

        /// <summary>Seleciona um objeto, se ele ainda não estiver selecionado (ex.: depois de um clique no fundo).</summary>
        public static void Selecionar(GameObject objeto)
        {
            var sistema = EventSystem.current;
            if (sistema != null && sistema.currentSelectedGameObject != objeto && !sistema.alreadySelecting)
            {
                sistema.SetSelectedGameObject(objeto);
            }
        }

        /// <summary>Tira a seleção, se ela estiver dentro da tela (antes de escondê-la).</summary>
        public static void Soltar(Transform tela)
        {
            var sistema = EventSystem.current;
            if (sistema != null && sistema.currentSelectedGameObject != null
                && sistema.currentSelectedGameObject.transform.IsChildOf(tela))
            {
                sistema.SetSelectedGameObject(null);
            }
        }
    }
}
