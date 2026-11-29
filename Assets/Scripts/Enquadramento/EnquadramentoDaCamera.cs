using System;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>
    /// O que uma câmera inclinada mostra do chão e para onde ela deve olhar, em C# puro. A câmera olha para o norte
    /// (+Z), e a <b>mira</b> é o ponto do chão no meio da tela (x = X, y = Z do mundo). Imutável e validado.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item><b>Avanço</b> é quanto um ponto do chão está ao norte da mira, em metros. Cada avanço é uma linha da tela,
    /// de -1 (a borda de baixo) a 1 (a de cima). Quanto mais ao norte, mais largo é o trecho de chão visível.</item>
    /// <item>A mira segue três prioridades (<see cref="Mirar"/>): o personagem na área segura da tela, o mínimo do lado
    /// de fora do mapa e, por último, o personagem no meio.</item>
    /// </list>
    /// </remarks>
    public readonly struct EnquadramentoDaCamera
    {
        private readonly float _seno;
        private readonly float _cosseno;
        private readonly float _meiaAltura; // na distância 1
        private readonly float _meiaLargura; // na distância 1
        private readonly MargensDaTela _margens;

        /// <summary>Cria o enquadramento.</summary>
        /// <param name="inclinacao">Quanto a câmera olha para baixo, em graus: mais que metade da lente (a borda de cima da
        /// tela precisa mostrar o chão) e menos que 90.</param>
        /// <param name="lente">Campo de visão vertical, em graus (entre 0 e 180).</param>
        /// <param name="proporcao">Largura da tela dividida pela altura (maior que zero).</param>
        /// <param name="distancia">Distância da câmera até a mira, em metros (maior que zero).</param>
        /// <param name="margens">As margens da área segura.</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public EnquadramentoDaCamera(float inclinacao, float lente, float proporcao, float distancia, MargensDaTela margens)
        {
            ValidarAngulos(inclinacao, lente);
            if (!Positivo(proporcao))
            {
                throw new ArgumentException("A proporção precisa ser finita e maior que zero.", nameof(proporcao));
            }

            if (!Positivo(distancia))
            {
                throw new ArgumentException("A distância precisa ser finita e maior que zero.", nameof(distancia));
            }

            _seno = Mathf.Sin(inclinacao * Mathf.Deg2Rad);
            _cosseno = Mathf.Cos(inclinacao * Mathf.Deg2Rad);
            _meiaAltura = Mathf.Tan(lente * 0.5f * Mathf.Deg2Rad);
            _meiaLargura = _meiaAltura * proporcao;
            _margens = margens;
            Distancia = distancia;
        }

        /// <summary>Distância da câmera até a mira, em metros.</summary>
        public float Distancia { get; }

        /// <summary>Onde a câmera fica para olhar para uma mira.</summary>
        /// <param name="mira">O ponto do chão no meio da tela.</param>
        public Vector3 Posicao(Vector2 mira) =>
            new Vector3(mira.x, Distancia * _seno, mira.y - Distancia * _cosseno);

        /// <summary>Avanço do chão visto numa linha da tela.</summary>
        /// <param name="linha">A linha, de -1 (borda de baixo) a 1 (borda de cima).</param>
        public float Avanco(float linha) =>
            linha * _meiaAltura * Distancia / (_seno - linha * _meiaAltura * _cosseno);

        /// <summary>Metade da largura de chão visível num avanço, em metros.</summary>
        /// <param name="avanco">O avanço (precisa estar à frente da câmera).</param>
        public float MeiaLargura(float avanco) => (Distancia + avanco * _cosseno) * _meiaLargura;

        /// <summary>
        /// A mira para um ponto. Quando não dá para cumprir tudo, vale esta ordem:
        /// <list type="number">
        /// <item>O ponto fica na área segura da tela.</item>
        /// <item>A tela não passa dos limites do mapa: em cima, embaixo e, dos lados, na linha do ponto. Acima dessa linha,
        /// a tela mostra mais chão e ainda pode passar dos limites. Se o mapa for menor que a tela, ele fica no meio.</item>
        /// <item>O ponto fica no meio da tela.</item>
        /// </list>
        /// </summary>
        /// <param name="ponto">O ponto do chão seguido (ex.: o personagem).</param>
        /// <param name="limites">Os limites do mapa.</param>
        public Vector2 Mirar(Vector2 ponto, Retangulo limites)
        {
            var minimo = limites.Minimo;
            var maximo = limites.Maximo;
            var z = Limitar(ponto.y, minimo.y - Avanco(-1f), maximo.y - Avanco(1f));
            z = SegurarEmZ(z, ponto.y);

            // O limite dos lados usa a linha do ponto. Com a linha do meio, ele sairia da tela perto da frente do mapa,
            // porque a parte de baixo da tela mostra menos chão.
            var meiaLargura = MeiaLargura(ponto.y - z);
            var x = Limitar(ponto.x, minimo.x + meiaLargura, maximo.x - meiaLargura);
            return new Vector2(SegurarEmX(x, z, ponto), z);
        }

        /// <summary>A mira mais próxima da dada que deixa um ponto na área segura da tela.</summary>
        /// <param name="mira">A mira.</param>
        /// <param name="ponto">O ponto do chão seguido.</param>
        public Vector2 Segurar(Vector2 mira, Vector2 ponto)
        {
            var z = SegurarEmZ(mira.y, ponto.y);
            return new Vector2(SegurarEmX(mira.x, z, ponto), z);
        }

        /// <summary>Confere os ângulos da câmera.</summary>
        /// <exception cref="ArgumentException">Se algum ângulo estiver fora da faixa.</exception>
        internal static void ValidarAngulos(float inclinacao, float lente)
        {
            if (!Positivo(lente) || lente >= 180f)
            {
                throw new ArgumentException("A lente precisa ficar entre 0 e 180 graus.", nameof(lente));
            }

            if (!Positivo(inclinacao) || inclinacao <= lente * 0.5f || inclinacao >= 90f)
            {
                throw new ArgumentException("A inclinação precisa ser maior que metade da lente e menor que 90 graus.", nameof(inclinacao));
            }
        }

        private static bool Positivo(float valor) => valor > 0f && !float.IsInfinity(valor);

        private static float Limitar(float valor, float minimo, float maximo) =>
            minimo > maximo ? (minimo + maximo) * 0.5f : Mathf.Clamp(valor, minimo, maximo);

        private float SegurarEmZ(float z, float pontoZ) =>
            Mathf.Clamp(z, pontoZ - Avanco(1f - 2f * _margens.Cima), pontoZ - Avanco(2f * _margens.Baixo - 1f));

        private float SegurarEmX(float x, float z, Vector2 ponto)
        {
            var folga = MeiaLargura(ponto.y - z) * (1f - 2f * _margens.Laterais);
            return Mathf.Clamp(x, ponto.x - folga, ponto.x + folga);
        }
    }
}
