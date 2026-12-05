using System;
using UnityEngine;

namespace ColetorDeCristais.Combate
{
    /// <summary>
    /// Dá uma <see cref="Vida"/> a um inimigo e avisa quando ele leva dano e quando morre. Serve para qualquer inimigo,
    /// inclusive os chefes.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A vida fica cheia no <c>Awake</c>. Mudar o valor no Inspector depois disso não muda a vida atual.</item>
    /// <item>Com o componente ou o objeto desligado, o dano é ignorado.</item>
    /// <item>Só guarda a vida e avisa: o que acontece na morte (ex.: o inimigo sumir) fica com quem escuta
    /// <see cref="Morreu"/>.</item>
    /// </list>
    /// </remarks>
    [DisallowMultipleComponent]
    public class VidaDoInimigo : MonoBehaviour, IRecebeDano
    {
        [Tooltip("Vida no começo (maior que zero).")]
        [SerializeField] private float vidaMaxima = 1f;

        private Vida _vida;

        /// <summary>Avisa a cada dano recebido, inclusive o que mata, com o dano do acerto.</summary>
        /// <remarks>O dano avisado pode ser maior que a vida que restava.</remarks>
        public event Action<float> LevouDano;

        /// <summary>Avisa uma única vez quando o inimigo morre, depois de <see cref="LevouDano"/>.</summary>
        public event Action Morreu;

        /// <summary>Avisa a cada cura que fez a vida subir, com quanto ela subiu.</summary>
        public event Action<float> Curou;

        /// <summary>Vida no começo (zero antes do <c>Awake</c> ou com um valor inválido).</summary>
        public float Maxima => _vida != null ? _vida.Maxima : 0f;

        /// <summary>Vida que resta (zero antes do <c>Awake</c>, com um valor inválido ou depois da morte).</summary>
        public float Atual => _vida != null ? _vida.Atual : 0f;

        /// <summary>Indica se o inimigo morreu. Com um valor inválido de vida, ele não morre.</summary>
        public bool Morto => _vida != null && _vida.Acabou;

        /// <summary>Indica se um dano maior que zero teria efeito agora.</summary>
        public bool PodeReceberDano => isActiveAndEnabled && _vida != null && !_vida.Acabou;

        private void Awake()
        {
            try
            {
                _vida = new Vida(vidaMaxima);
            }
            catch (ArgumentException erro)
            {
                Debug.LogError($"{name}: valor inválido de vida ({erro.Message}); o inimigo não recebe dano.", this);
            }
        }

        /// <summary>Tira vida do inimigo e dá os avisos.</summary>
        /// <param name="dano">Quanto tirar (finito e não negativo; zero não faz nada).</param>
        /// <returns>O que o dano fez. É <see cref="ResultadoDoDano.Ignorado"/> quando <see cref="PodeReceberDano"/> é
        /// falso.</returns>
        /// <exception cref="ArgumentException">Se o dano for negativo ou não finito e <see cref="PodeReceberDano"/> for
        /// verdadeiro.</exception>
        public ResultadoDoDano ReceberDano(float dano)
        {
            if (!PodeReceberDano)
            {
                return ResultadoDoDano.Ignorado;
            }

            var resultado = _vida.ReceberDano(dano);
            if (resultado == ResultadoDoDano.Ignorado)
            {
                return resultado;
            }

            LevouDano?.Invoke(dano);
            if (resultado == ResultadoDoDano.Morte)
            {
                Morreu?.Invoke();
            }

            return resultado;
        }

        /// <summary>Devolve vida ao inimigo, sem passar da máxima, e avisa se ela subiu.</summary>
        /// <param name="valor">Quanto devolver (finito e não negativo; zero não faz nada).</param>
        /// <returns>Quanto a vida subiu (zero quando <see cref="PodeReceberDano"/> é falso, morto ou com a vida
        /// cheia).</returns>
        /// <exception cref="ArgumentException">Se o valor for negativo ou não finito e <see cref="PodeReceberDano"/> for
        /// verdadeiro.</exception>
        public float Curar(float valor)
        {
            if (!PodeReceberDano)
            {
                return 0f;
            }

            var curado = _vida.Curar(valor);
            if (curado > 0f)
            {
                Curou?.Invoke(curado);
            }

            return curado;
        }
    }
}
