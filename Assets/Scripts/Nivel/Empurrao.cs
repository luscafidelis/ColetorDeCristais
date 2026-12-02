using System;
using UnityEngine;

namespace ColetorDeCristais.Nivel
{
    /// <summary>
    /// Empurrão de um obstáculo em movimento (ex.: um carrinho) no personagem, em C# puro.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O obstáculo é um <see cref="Retangulo"/> no chão e o personagem é um círculo (o raio do <c>CharacterController</c>).</item>
    /// <item>Se, depois de o obstáculo andar, o círculo ficou encostado por dentro dele, o personagem é empurrado
    /// na direção do movimento do obstáculo, só o bastante para sair, mais uma folga.</item>
    /// <item>Quem só encosta do lado (sem sobrepor) não é empurrado: o obstáculo passa raspando.</item>
    /// <item><see cref="SemSaida"/> diz se o personagem ficaria sem espaço, para o obstáculo não andar nesse quadro.</item>
    /// </list>
    /// A conta usa a forma do obstáculo "engordada" pelo raio (convexa), então a saída é achada por busca binária.
    /// </remarks>
    public static class Empurrao
    {
        private const int Iteracoes = 40;

        // Diferença ignorada nas distâncias, em metros: só erro de conta.
        private const float ErroDeConta = 1e-4f;

        // Folga além das duas peles, em metros.
        private const float FolgaDoEspaco = 0.01f;

        /// <summary>Deslocamento a aplicar no personagem (zero se não houver empurrão).</summary>
        /// <param name="obstaculo">Base do obstáculo já na posição nova.</param>
        /// <param name="movimento">Quanto o obstáculo andou neste quadro (x, z).</param>
        /// <param name="personagem">Centro do personagem no chão (x, z).</param>
        /// <param name="raio">Raio do personagem (maior que zero).</param>
        /// <param name="folga">Distância extra para o personagem ficar fora (zero ou mais).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static Vector2 Calcular(Retangulo obstaculo, Vector2 movimento, Vector2 personagem, float raio, float folga = 0.01f)
        {
            if (!Finito(movimento.x) || !Finito(movimento.y) || !Finito(personagem.x) || !Finito(personagem.y))
            {
                throw new ArgumentException("O movimento e a posição precisam ser finitos.");
            }

            if (!Finito(raio) || raio <= 0f)
            {
                throw new ArgumentException("O raio precisa ser finito e maior que zero.", nameof(raio));
            }

            if (!Finito(folga) || folga < 0f)
            {
                throw new ArgumentException("A folga precisa ser finita e não negativa.", nameof(folga));
            }

            var alcance = raio + folga;
            if (movimento.sqrMagnitude < 1e-12f || obstaculo.DistanciaAte(personagem) >= raio)
            {
                return Vector2.zero;
            }

            // Saída do retângulo engordado pelo alcance, na direção do movimento. A forma é convexa
            // e o ponto de partida está dentro, então "dentro" ao longo da reta é um único trecho.
            var direcao = movimento.normalized;
            var maximo = obstaculo.Tamanho.magnitude + 2f * alcance;
            var baixo = 0f;
            var alto = maximo;
            for (var i = 0; i < Iteracoes; i++)
            {
                var meio = (baixo + alto) * 0.5f;
                if (obstaculo.DistanciaAte(personagem + direcao * meio) < alcance)
                {
                    baixo = meio;
                }
                else
                {
                    alto = meio;
                }
            }

            return direcao * alto;
        }

        /// <summary>
        /// Espaço, além do tamanho do personagem, de que ele precisa entre o obstáculo e o que houver do outro lado: uma
        /// pele do <c>CharacterController</c> de cada lado e uma folga pequena.
        /// </summary>
        /// <param name="pele">Pele do <c>CharacterController</c> (zero ou mais).</param>
        public static float EspacoNecessario(float pele) => 2f * pele + FolgaDoEspaco;

        /// <summary>
        /// Limita um empurrão ao espaço livre na direção dele (ex.: o faxineiro, que não atravessa paredes ao ser
        /// empurrado).
        /// </summary>
        /// <param name="empurrao">O empurrão de <see cref="Calcular"/>.</param>
        /// <param name="espacoLivre">Quanto quem é empurrado pode andar na direção do empurrão (zero ou mais; infinito
        /// vale).</param>
        /// <param name="semSaida">Se o espaço não deu para o empurrão inteiro.</param>
        /// <returns>O empurrão, encurtado até o espaço livre.</returns>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static Vector2 Limitar(Vector2 empurrao, float espacoLivre, out bool semSaida)
        {
            if (!Finito(empurrao.x) || !Finito(empurrao.y))
            {
                throw new ArgumentException("O empurrão precisa ser finito.", nameof(empurrao));
            }

            if (float.IsNaN(espacoLivre) || espacoLivre < 0f)
            {
                throw new ArgumentException("O espaço livre precisa ser não negativo (infinito vale).", nameof(espacoLivre));
            }

            var tamanho = empurrao.magnitude;
            if (tamanho <= 0f)
            {
                semSaida = false;
                return Vector2.zero;
            }

            var andou = Mathf.Min(tamanho, espacoLivre);
            semSaida = andou < tamanho - ErroDeConta;
            return empurrao * (andou / tamanho);
        }

        /// <summary>
        /// Indica se o personagem, na frente do obstáculo, ficaria sem espaço se o obstáculo andasse.
        /// </summary>
        /// <remarks>
        /// <list type="bullet">
        /// <item>Conta o espaço entre o obstáculo e o personagem e o espaço livre depois dele. Não basta conferir se os dois
        /// se sobrepõem: perto do obstáculo, o <c>CharacterController</c> se afasta até uma pele de distância sem conferir
        /// o que há atrás, e entraria numa parede ou peça.</item>
        /// <item>Se o obstáculo se afasta do personagem ou passa ao lado dele, o resultado é <c>false</c>, mesmo que eles já
        /// estejam sobrepostos. Assim, o obstáculo sempre pode se afastar.</item>
        /// </list>
        /// </remarks>
        /// <param name="antes">Base do obstáculo antes de andar.</param>
        /// <param name="depois">Base do obstáculo na posição nova.</param>
        /// <param name="personagem">Centro do personagem no chão (x, z), já empurrado.</param>
        /// <param name="raio">Raio do personagem (maior que zero).</param>
        /// <param name="pele">Pele do <c>CharacterController</c> (zero ou mais).</param>
        /// <param name="espacoLivre">Quanto o personagem ainda pode andar no sentido do obstáculo (zero ou mais; infinito
        /// se nada estiver perto).</param>
        /// <exception cref="ArgumentException">Se algum valor estiver fora da faixa.</exception>
        public static bool SemSaida(Retangulo antes, Retangulo depois, Vector2 personagem, float raio, float pele, float espacoLivre)
        {
            if (!Finito(personagem.x) || !Finito(personagem.y))
            {
                throw new ArgumentException("A posição precisa ser finita.", nameof(personagem));
            }

            if (!Finito(raio) || raio <= 0f)
            {
                throw new ArgumentException("O raio precisa ser finito e maior que zero.", nameof(raio));
            }

            if (!Finito(pele) || pele < 0f)
            {
                throw new ArgumentException("A pele precisa ser finita e não negativa.", nameof(pele));
            }

            if (float.IsNaN(espacoLivre) || espacoLivre < 0f)
            {
                throw new ArgumentException("O espaço livre não pode ser negativo.", nameof(espacoLivre));
            }

            var distancia = depois.DistanciaAte(personagem);
            if (distancia >= antes.DistanciaAte(personagem) - ErroDeConta)
            {
                return false;
            }

            if (distancia < raio - ErroDeConta)
            {
                return true;
            }

            // Só conta quem está mesmo na frente: adiantado em linha reta, o obstáculo entraria no personagem.
            var necessario = EspacoNecessario(pele);
            var direcao = (depois.Centro - antes.Centro).normalized;
            var adiantado = new Retangulo(depois.Centro + direcao * necessario, depois.Tamanho);
            return adiantado.DistanciaAte(personagem) < raio && distancia - raio + espacoLivre < necessario;
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
