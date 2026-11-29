using System;
using System.Collections.Generic;
using ColetorDeCristais.Evolucao;
using UnityEngine;

namespace ColetorDeCristais.Cristais
{
    /// <summary>
    /// Marca o objeto como capaz de coletar cristais (o jogador) e guarda a contagem de coletas.
    /// É só a ponte com a Unity: a contagem fica no <see cref="ContadorDeColeta"/>.
    /// </summary>
    public class ColetorDoJogador : MonoBehaviour
    {
        /// <summary>Cristais coletados por este jogador, no total e por tipo.</summary>
        public ContadorDeColeta Contador { get; } = new ContadorDeColeta();

        /// <summary>
        /// Um item foi coletado, depois da contagem, da experiência e dos efeitos. Um erro em quem escuta vai para o
        /// Console e não interrompe a coleta.
        /// </summary>
        public event Action<DefinicaoCristal> Coletado;

        /// <summary>
        /// Registra a coleta de um cristal, dá a experiência dele (se o jogador tiver
        /// <see cref="ExperienciaDoJogador"/>) e aplica os efeitos. Chamado pelo <see cref="CristalColetavel"/>.
        /// </summary>
        /// <param name="definicao">Definição do cristal coletado.</param>
        public void Registrar(DefinicaoCristal definicao)
        {
            if (definicao == null)
            {
                Debug.LogError($"{name}: cristal coletado sem definição; a coleta não foi contada.", this);
                return;
            }

            Contador.Registrar(definicao.Identificador);
            Debug.Log($"Cristal coletado: {definicao.NomeExibicao} ({definicao.Identificador}). Total: {Contador.Total}.", this);

            if (TryGetComponent<ExperienciaDoJogador>(out var experiencia))
            {
                experiencia.Ganhar(definicao.Experiencia);
            }

            AplicarEfeitos(definicao.Efeitos);
            try
            {
                Coletado?.Invoke(definicao);
            }
            catch (Exception excecao)
            {
                Debug.LogException(excecao, this);
            }
        }

        /// <summary>
        /// Aplica efeitos neste jogador, em ordem, sem contar como coleta nem dar experiência. Usado pela coleta e
        /// pelas ofertas.
        /// </summary>
        /// <param name="efeitos">Os efeitos (nulos na lista são ignorados).</param>
        /// <exception cref="ArgumentNullException">Se a lista for nula.</exception>
        public void AplicarEfeitos(IReadOnlyList<EfeitoDeCristal> efeitos)
        {
            if (efeitos == null)
            {
                throw new ArgumentNullException(nameof(efeitos));
            }

            foreach (var efeito in efeitos)
            {
                if (efeito == null)
                {
                    continue;
                }

                // Um efeito com erro não pode impedir os outros nem a coleta (o cristal ainda precisa sumir).
                try
                {
                    efeito.Aplicar(this);
                }
                catch (Exception excecao)
                {
                    Debug.LogException(excecao, efeito);
                }
            }
        }
    }
}
