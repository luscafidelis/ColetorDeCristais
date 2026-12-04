using System;
using System.Collections.Generic;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// As poças de sangue do chão e o campo que as une (C# puro). O shader <c>SangueNoChao</c> faz a mesma conta por
    /// pixel, então o que o jogo trata como sangue é o que aparece na tela.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Cada poça contribui com <c>g(x) = (1 - (x / suporte)²)³</c>, em que <c>x</c> é a distância ao centro em raios.
    /// A contribuição acaba no <see cref="ParametrosDoSangue.Suporte"/>.</item>
    /// <item>A borda irregular entra no limiar, não no alcance: o ruído de cada poça (<see cref="Ruido"/>, três ondas em
    /// volta do centro, de fases sorteadas) é somado com o peso da contribuição dela, e o limiar é
    /// <c>g(1 + variação × ruído)</c>. Sozinha, a poça vai até o raio × (1 + variação × ruído); a união com as vizinhas
    /// segue os raios redondos, então a folga da união vale em qualquer direção, mais ou menos a variação da borda.</item>
    /// <item>O <see cref="Campo"/> é a soma das contribuições dividida pelo limiar. Onde ele chega a 1, há sangue: perto de
    /// outra poça, as duas se unem por uma ponte.</item>
    /// <item>A poça nova cresce do zero ao raio alvo em <see cref="ParametrosDoSangue.TempoParaEspalhar"/>, cada vez mais
    /// devagar (<see cref="Espalhar"/>).</item>
    /// <item>Cabem no máximo <see cref="MaximoDePocas"/>; com o campo cheio, a mais antiga sai.</item>
    /// <item><see cref="Limpar"/> tira área das poças cujo círculo chega a um ponto, com um alcance em volta dele (a
    /// limpeza dos faxineiros, com o corpo deles); a poça que chega a zero sai.</item>
    /// </list>
    /// </remarks>
    public class CampoDeSangue
    {
        /// <summary>Quantas poças o campo (e o shader) guarda ao mesmo tempo.</summary>
        public const int MaximoDePocas = 32;

        private readonly List<Poca> _pocas = new List<Poca>();

        /// <summary>
        /// Cria um campo vazio.
        /// </summary>
        /// <param name="parametros">Valores validados das poças.</param>
        /// <exception cref="ArgumentException">Se os parâmetros não foram validados (<c>default</c>).</exception>
        public CampoDeSangue(ParametrosDoSangue parametros)
        {
            if (!parametros.Valido)
            {
                throw new ArgumentException("Os parâmetros do sangue não foram validados.", nameof(parametros));
            }

            Parametros = parametros;
        }

        /// <summary>Os valores das poças.</summary>
        public ParametrosDoSangue Parametros { get; }

        /// <summary>As poças, da mais antiga para a mais nova.</summary>
        public IReadOnlyList<Poca> Pocas => _pocas;

        /// <summary>Indica se alguma poça ainda está crescendo.</summary>
        public bool Espalhando
        {
            get
            {
                foreach (var poca in _pocas)
                {
                    if (poca.Raio < poca.RaioAlvo)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// Cria uma poça que começa a crescer agora.
        /// </summary>
        /// <param name="centro">Centro no chão (x e z do mundo).</param>
        /// <param name="escala">Escala de quem a deixou (1 = a largura padrão).</param>
        /// <param name="semente">Semente do formato da borda.</param>
        /// <returns>A poça criada.</returns>
        /// <exception cref="ArgumentException">Se o centro ou a escala não forem finitos, ou a escala não for maior que
        /// zero.</exception>
        public Poca Criar(Vector2 centro, float escala, int semente)
        {
            if (!Finito(centro.x) || !Finito(centro.y))
            {
                throw new ArgumentException("O centro precisa ser finito.", nameof(centro));
            }

            if (!Finito(escala) || escala <= 0f)
            {
                throw new ArgumentException("A escala precisa ser finita e maior que zero.", nameof(escala));
            }

            if (_pocas.Count >= MaximoDePocas)
            {
                _pocas.RemoveAt(0);
            }

            var poca = new Poca(centro, Parametros.LarguraDaPoca * 0.5f * escala, SortearFases(semente));
            if (Parametros.TempoParaEspalhar <= 0f)
            {
                poca.Raio = poca.RaioAlvo;
            }

            _pocas.Add(poca);
            return poca;
        }

        /// <summary>
        /// Passa o tempo: as poças novas crescem.
        /// </summary>
        /// <param name="deltaTempo">Segundos do quadro (zero ou mais).</param>
        /// <returns><c>true</c> se algum raio mudou.</returns>
        /// <exception cref="ArgumentException">Se o tempo for negativo ou não finito.</exception>
        public bool Atualizar(float deltaTempo)
        {
            if (!Finito(deltaTempo) || deltaTempo < 0f)
            {
                throw new ArgumentException("O tempo do quadro precisa ser finito e não negativo.", nameof(deltaTempo));
            }

            var mudou = false;
            foreach (var poca in _pocas)
            {
                poca.Idade += deltaTempo;
                if (poca.Raio >= poca.RaioAlvo)
                {
                    continue;
                }

                var tempo = Parametros.TempoParaEspalhar;
                var raio = tempo > 0f ? poca.RaioAlvo * Espalhar(poca.Idade / tempo) : poca.RaioAlvo;
                if (raio != poca.Raio)
                {
                    poca.Raio = raio;
                    mudou = true;
                }
            }

            return mudou;
        }

        /// <summary>
        /// Tira área de cada poça cujo círculo (o <see cref="Poca.Raio"/> de agora) chega a menos de
        /// <paramref name="alcance"/> do ponto. A área sai do tamanho final (<see cref="Poca.RaioAlvo"/>), e a poça que
        /// chega a zero sai do campo.
        /// </summary>
        /// <remarks>
        /// A poça encolhe em volta do próprio centro. Com alcance zero, quem limpa parado fora do centro deixaria um resto
        /// do tamanho da distância até ele; com o alcance do corpo, a poça some enquanto ela tocar o corpo.
        /// </remarks>
        /// <param name="ponto">Ponto no chão (x e z do mundo).</param>
        /// <param name="area">Área a tirar de cada poça, em m² (zero ou mais).</param>
        /// <param name="alcance">Distância em volta do ponto que também limpa, em metros (zero ou mais; zero: só o
        /// ponto).</param>
        /// <returns><c>true</c> se alguma poça mudou ou saiu.</returns>
        /// <exception cref="ArgumentException">Se o ponto não for finito ou a área ou o alcance forem negativos ou não
        /// finitos.</exception>
        public bool Limpar(Vector2 ponto, float area, float alcance = 0f)
        {
            if (!Finito(ponto.x) || !Finito(ponto.y))
            {
                throw new ArgumentException("O ponto precisa ser finito.", nameof(ponto));
            }

            if (!Finito(area) || area < 0f)
            {
                throw new ArgumentException("A área precisa ser finita e não negativa.", nameof(area));
            }

            if (!Finito(alcance) || alcance < 0f)
            {
                throw new ArgumentException("O alcance precisa ser finito e não negativo.", nameof(alcance));
            }

            if (area <= 0f)
            {
                return false;
            }

            var mudou = false;
            for (var i = _pocas.Count - 1; i >= 0; i--)
            {
                var poca = _pocas[i];
                var limite = poca.Raio + alcance;
                if (poca.Raio <= 0f || (ponto - poca.Centro).sqrMagnitude > limite * limite)
                {
                    continue;
                }

                mudou = true;
                var resto = poca.RaioAlvo * poca.RaioAlvo - area / Mathf.PI;
                if (resto <= 0f)
                {
                    _pocas.RemoveAt(i);
                    continue;
                }

                poca.RaioAlvo = Mathf.Sqrt(resto);
                poca.Raio = Mathf.Min(poca.Raio, poca.RaioAlvo);
            }

            return mudou;
        }

        /// <summary>
        /// O campo num ponto do chão: 1 na borda de uma poça sozinha, mais dentro dela e nas pontes entre poças próximas.
        /// </summary>
        /// <param name="ponto">Ponto no chão (x e z do mundo).</param>
        /// <returns>A soma das contribuições, dividida pelo limiar da borda ali (zero ou mais).</returns>
        public float Campo(Vector2 ponto)
        {
            var soma = 0f;
            var ruido = 0f;
            foreach (var poca in _pocas)
            {
                if (poca.Raio <= 0f)
                {
                    continue;
                }

                var diferenca = ponto - poca.Centro;
                var contribuicao = Contribuicao(diferenca.magnitude / poca.Raio, Parametros.Suporte);
                if (contribuicao <= 0f)
                {
                    continue;
                }

                soma += contribuicao;
                ruido += contribuicao * Ruido(Mathf.Atan2(diferenca.y, diferenca.x), poca.Fases);
            }

            if (soma <= 0f)
            {
                return 0f;
            }

            return soma / Contribuicao(1f + Parametros.VariacaoDaBorda * ruido / soma, Parametros.Suporte);
        }

        /// <summary>Indica se há sangue num ponto do chão (<see cref="Campo"/> de 1 ou mais).</summary>
        /// <param name="ponto">Ponto no chão (x e z do mundo).</param>
        public bool Contem(Vector2 ponto) => Campo(ponto) >= 1f;

        /// <summary>
        /// O ruído da borda numa direção, de -1 a 1: três ondas (3, 5 e 7 por volta), com pesos 0,5, 0,3 e 0,2.
        /// </summary>
        /// <param name="angulo">Direção a partir do centro, em radianos.</param>
        /// <param name="fases">As fases das três ondas, em radianos.</param>
        public static float Ruido(float angulo, Vector3 fases) =>
            0.5f * Mathf.Sin(3f * angulo + fases.x) + 0.3f * Mathf.Sin(5f * angulo + fases.y) +
            0.2f * Mathf.Sin(7f * angulo + fases.z);

        /// <summary>
        /// As três fases da borda irregular (de 0 a 2π), sorteadas por uma semente: a mesma semente dá as mesmas fases.
        /// As manchas das paredes usam o mesmo sorteio.
        /// </summary>
        /// <param name="semente">Semente do formato da borda.</param>
        public static Vector3 SortearFases(int semente)
        {
            var sorteio = new System.Random(semente);
            return new Vector3(Fase(sorteio), Fase(sorteio), Fase(sorteio));
        }

        /// <summary>
        /// Quanto do raio alvo a poça tem, de 0 a 1, numa fração do tempo de espalhar: cresce rápido e freia no fim.
        /// </summary>
        /// <param name="fracao">Fração do tempo de espalhar (limitada entre 0 e 1).</param>
        public static float Espalhar(float fracao)
        {
            var resto = 1f - Mathf.Clamp01(fracao);
            return 1f - resto * resto;
        }

        // A contribuição de uma poça, com a distância em raios da borda.
        private static float Contribuicao(float emRaios, float suporte)
        {
            if (emRaios >= suporte)
            {
                return 0f;
            }

            var resto = 1f - emRaios * emRaios / (suporte * suporte);
            return resto * resto * resto;
        }

        private static float Fase(System.Random sorteio) => (float)(sorteio.NextDouble() * 2.0 * Math.PI);

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
