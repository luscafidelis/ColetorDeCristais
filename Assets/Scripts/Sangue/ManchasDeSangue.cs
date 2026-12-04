using System;
using System.Collections.Generic;
using UnityEngine;

namespace ColetorDeCristais.Sangue
{
    /// <summary>
    /// As manchas de sangue nas paredes e nos móveis (C# puro): o espaço mínimo entre elas, o limite com a saída da mais
    /// antiga e a pergunta se um ponto de uma superfície está numa mancha.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Cada mancha tem a borda irregular das poças do chão: o mesmo <see cref="CampoDeSangue.Ruido"/>, com a
    /// <see cref="VariacaoDaBorda"/> em volta do raio e as fases sorteadas por uma semente.</item>
    /// <item>Cabem no máximo <see cref="Maximo"/>; com a lista cheia, a mais antiga sai para a nova entrar.</item>
    /// <item><see cref="TemManchaEm"/> só olha as manchas da mesma superfície e usa a borda irregular, a mesma do
    /// desenho.</item>
    /// </list>
    /// </remarks>
    public class ManchasDeSangue
    {
        /// <summary>
        /// Até que distância da superfície, em metros, um ponto ainda conta como sobre ela (a batida do Carniça fica no
        /// colisor, e a mancha, a poucos milímetros dele).
        /// </summary>
        public const float EspessuraMaxima = 0.1f;

        private readonly List<ManchaDeSangue> _manchas = new List<ManchaDeSangue>();

        /// <summary>Quantas manchas já foram criadas, contando as que saíram (a <see cref="ManchaDeSangue.Ordem"/> da próxima).</summary>
        public int Criadas { get; private set; }

        /// <summary>
        /// Cria a lista vazia.
        /// </summary>
        /// <param name="maximo">Quantas manchas cabem (1 ou mais).</param>
        /// <param name="variacaoDaBorda">Quanto a borda varia em volta do raio, em fração dele (de 0 a menos de 0,5).</param>
        /// <exception cref="ArgumentException">Se o máximo for menor que 1 ou a variação estiver fora da faixa.</exception>
        public ManchasDeSangue(int maximo, float variacaoDaBorda)
        {
            if (maximo < 1)
            {
                throw new ArgumentException("O máximo de manchas precisa ser 1 ou mais.", nameof(maximo));
            }

            if (float.IsNaN(variacaoDaBorda) || variacaoDaBorda < 0f || variacaoDaBorda >= 0.5f)
            {
                throw new ArgumentException("A variação da borda precisa ir de 0 a menos de 0,5.", nameof(variacaoDaBorda));
            }

            Maximo = maximo;
            VariacaoDaBorda = variacaoDaBorda;
        }

        /// <summary>Quantas manchas cabem.</summary>
        public int Maximo { get; }

        /// <summary>Quanto a borda varia em volta do raio, em fração dele.</summary>
        public float VariacaoDaBorda { get; }

        /// <summary>As manchas, da mais antiga para a mais nova.</summary>
        public IReadOnlyList<ManchaDeSangue> Manchas => _manchas;

        /// <summary>
        /// Põe uma mancha numa superfície, se não houver outra da mesma superfície a menos de
        /// <paramref name="espacoMinimo"/> do ponto. Com a lista cheia, a mais antiga sai.
        /// </summary>
        /// <param name="superficie">A superfície (no jogo, o colisor).</param>
        /// <param name="ponto">Centro da mancha, no mundo.</param>
        /// <param name="normal">Para onde a superfície aponta (qualquer comprimento maior que zero).</param>
        /// <param name="raio">Raio da mancha, em metros (maior que zero).</param>
        /// <param name="semente">Semente do formato da borda.</param>
        /// <param name="espacoMinimo">Distância mínima, em metros, até o centro de outra mancha da mesma superfície
        /// (zero: sempre põe).</param>
        /// <param name="removida">A mancha mais antiga, se saiu para esta entrar; senão, nulo.</param>
        /// <returns>A mancha nova, ou nulo se havia outra perto demais.</returns>
        /// <exception cref="ArgumentNullException">Se a superfície for nula.</exception>
        /// <exception cref="ArgumentException">Se o ponto ou a normal não forem finitos, a normal for zero, o raio não for
        /// maior que zero ou o espaço for negativo ou não finito.</exception>
        public ManchaDeSangue Adicionar(object superficie, Vector3 ponto, Vector3 normal, float raio, int semente,
            float espacoMinimo, out ManchaDeSangue removida)
        {
            removida = null;
            if (superficie == null)
            {
                throw new ArgumentNullException(nameof(superficie));
            }

            if (!Finito(ponto))
            {
                throw new ArgumentException("O ponto precisa ser finito.", nameof(ponto));
            }

            if (!Finito(normal) || normal.sqrMagnitude < 1e-8f)
            {
                throw new ArgumentException("A normal precisa ser finita e maior que zero.", nameof(normal));
            }

            if (!Finito(raio) || raio <= 0f)
            {
                throw new ArgumentException("O raio precisa ser finito e maior que zero.", nameof(raio));
            }

            if (!Finito(espacoMinimo) || espacoMinimo < 0f)
            {
                throw new ArgumentException("O espaço mínimo precisa ser finito e não negativo.", nameof(espacoMinimo));
            }

            if (espacoMinimo > 0f)
            {
                foreach (var outra in _manchas)
                {
                    if (Equals(outra.Superficie, superficie) && (outra.Ponto - ponto).sqrMagnitude < espacoMinimo * espacoMinimo)
                    {
                        return null;
                    }
                }
            }

            if (_manchas.Count >= Maximo)
            {
                removida = _manchas[0];
                _manchas.RemoveAt(0);
            }

            var mancha = new ManchaDeSangue(superficie, ponto, normal.normalized, raio, CampoDeSangue.SortearFases(semente),
                Criadas);
            Criadas++;
            _manchas.Add(mancha);
            return mancha;
        }

        /// <summary>
        /// Indica se um ponto de uma superfície está numa mancha dela: no plano da mancha, dentro da borda irregular, e a
        /// até <see cref="EspessuraMaxima"/> desse plano.
        /// </summary>
        /// <param name="superficie">A superfície (no jogo, o colisor).</param>
        /// <param name="ponto">O ponto, no mundo.</param>
        /// <param name="criadasAntes">Só olha as manchas com <see cref="ManchaDeSangue.Ordem"/> menor que isto (as que já
        /// existiam quando <see cref="Criadas"/> valia isto); por padrão, todas.</param>
        public bool TemManchaEm(object superficie, Vector3 ponto, int criadasAntes = int.MaxValue)
        {
            if (superficie == null || !Finito(ponto))
            {
                return false;
            }

            foreach (var mancha in _manchas)
            {
                if (mancha.Ordem < criadasAntes && Equals(mancha.Superficie, superficie) && Contem(mancha, ponto))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Indica se um ponto está numa mancha, com a borda irregular (sem olhar a superfície).
        /// </summary>
        /// <param name="mancha">A mancha.</param>
        /// <param name="ponto">O ponto, no mundo.</param>
        public bool Contem(ManchaDeSangue mancha, Vector3 ponto)
        {
            var diferenca = ponto - mancha.Ponto;
            if (Mathf.Abs(Vector3.Dot(diferenca, mancha.Normal)) > EspessuraMaxima)
            {
                return false;
            }

            var u = Vector3.Dot(diferenca, mancha.Tangente);
            var v = Vector3.Dot(diferenca, mancha.Bitangente);
            var limite = mancha.Raio * (1f + VariacaoDaBorda * CampoDeSangue.Ruido(Mathf.Atan2(v, u), mancha.Fases));
            return u * u + v * v <= limite * limite;
        }

        /// <summary>
        /// As duas direções do plano de uma superfície: a tangente, horizontal, e a bitangente, para cima ao longo da
        /// superfície. Com a normal quase vertical, a tangente é o x do mundo.
        /// </summary>
        /// <param name="normal">Para onde a superfície aponta (qualquer comprimento maior que zero).</param>
        /// <returns>A tangente e a bitangente, de comprimento 1 e perpendiculares à normal e entre si.</returns>
        public static (Vector3 Tangente, Vector3 Bitangente) Base(Vector3 normal)
        {
            var n = normal.normalized;
            var tangente = Vector3.Cross(Vector3.up, n);
            tangente = tangente.sqrMagnitude < 1e-6f ? Vector3.right : tangente.normalized;
            var bitangente = Vector3.Cross(n, tangente).normalized;
            return (tangente, bitangente);
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);

        private static bool Finito(Vector3 valor) => Finito(valor.x) && Finito(valor.y) && Finito(valor.z);
    }
}
