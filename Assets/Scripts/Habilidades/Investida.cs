using System;
using UnityEngine;

namespace ColetorDeCristais.Habilidades
{
    /// <summary>
    /// Estado da habilidade "investida" (avanço rápido), em C# puro: se está liberada,
    /// se está em andamento, a recarga e o deslocamento de cada quadro.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Começa bloqueada; <see cref="Liberar"/> libera para sempre (ex.: ao coletar o item).</item>
    /// <item><see cref="TentarIniciar"/> só funciona liberada, fora de uma investida e sem recarga.
    /// A velocidade é a de movimento no início × o multiplicador, e fica fixa até o fim.</item>
    /// <item>A recarga começa junto com a investida (ela já conta durante o avanço). Ela passa no ritmo dado ao
    /// <see cref="Atualizar"/> (1 = o tempo normal; 4 = quatro vezes mais rápido); o avanço sempre usa o tempo normal.</item>
    /// <item><see cref="Atualizar"/> avança o tempo e devolve o deslocamento do quadro. O último quadro
    /// usa só o tempo que faltava, então a distância total é exatamente velocidade × duração.</item>
    /// <item>Com ricochetes, uma batida (<see cref="TentarRicochetear"/>) reflete a direção como num espelho e recomeça
    /// a duração inteira, sem mexer na recarga. Uma batida no último trecho do avanço também vale.</item>
    /// <item>Um ricochete grátis (ex.: numa parede ensanguentada) reflete do mesmo jeito, mesmo sem ricochetes sobrando,
    /// mas não gasta ricochete, não conta como usado e não recomeça a duração: a investida sempre termina.</item>
    /// <item>Os contatos com inimigos seguem as regras da <see cref="AcertosDaInvestida"/>.</item>
    /// </list>
    /// Quem aplica o deslocamento (o <c>CharacterController</c>) decide as colisões: sem ricochetes, uma parede para o avanço.
    /// </remarks>
    public class Investida
    {
        // Menor parte da velocidade que precisa ir contra a superfície para ricochetear (cerca de 6 graus): quem só
        // raspa numa parede continua deslizando por ela, sem gastar um ricochete.
        private const float IncidenciaMinima = 0.1f;

        // Nos acertos em inimigos, qualquer raspão conta. Este mínimo (menos de 0,1 grau) só separa quem vai contra a
        // superfície de quem anda paralelo a ela.
        private const float IncidenciaMinimaNoAcerto = 0.001f;

        // Acima disto, a superfície é mais chão ou rampa do que parede.
        private const float NormalVerticalMaxima = 0.7f;

        private float _tempoRestante;
        private float _duracao;
        private bool _avancouNoUltimoPasso;
        private Vector3 _velocidade;

        /// <summary>Indica se a habilidade já foi liberada.</summary>
        public bool Liberada { get; private set; }

        /// <summary>Indica se uma investida está acontecendo agora.</summary>
        public bool EmAndamento => _tempoRestante > 0f;

        /// <summary>Segundos até poder usar de novo (zero quando pronta).</summary>
        public float RecargaRestante { get; private set; }

        /// <summary>Recarga total da última investida, em segundos (zero antes da primeira). Usada pela HUD.</summary>
        public float RecargaTotal { get; private set; }

        /// <summary>Indica se <see cref="TentarIniciar"/> funcionaria agora.</summary>
        public bool Pronta => Liberada && !EmAndamento && RecargaRestante <= 0f;

        /// <summary>Velocidade da investida atual (direção × m/s); zero fora de uma investida.</summary>
        public Vector3 Velocidade => EmAndamento ? _velocidade : Vector3.zero;

        /// <summary>Quantos ricochetes a investida atual ainda tem.</summary>
        public int RicochetesRestantes { get; private set; }

        /// <summary>Quantos ricochetes a investida já usou. Volta a zero quando outra começa.</summary>
        public int RicochetesUsados { get; private set; }

        /// <summary>Indica se uma batida conta agora: durante a investida e no último trecho dela.</summary>
        public bool PodeBater => EmAndamento || _avancouNoUltimoPasso;

        /// <summary>Libera a habilidade. Chamar de novo não muda nada.</summary>
        public void Liberar() => Liberada = true;

        /// <summary>
        /// Começa uma investida, se a habilidade estiver pronta.
        /// </summary>
        /// <param name="direcao">Direção horizontal do avanço (y é ignorado; não precisa estar normalizada).</param>
        /// <param name="velocidadeDeMovimento">Velocidade normal do personagem agora, em m/s.</param>
        /// <param name="parametros">Multiplicador, duração e recarga.</param>
        /// <param name="ricochetes">Quantas vezes esta investida pode ricochetear (zero ou mais).</param>
        /// <returns><c>true</c> se a investida começou.</returns>
        /// <exception cref="ArgumentException">Se a direção ou a velocidade não forem finitas, ou se os ricochetes
        /// forem negativos.</exception>
        public bool TentarIniciar(Vector3 direcao, float velocidadeDeMovimento, ParametrosDeInvestida parametros, int ricochetes = 0)
        {
            if (ricochetes < 0)
            {
                throw new ArgumentException("Os ricochetes não podem ser negativos.", nameof(ricochetes));
            }

            if (!Finito(direcao.x) || !Finito(direcao.y) || !Finito(direcao.z))
            {
                throw new ArgumentException("A direção precisa ser finita.", nameof(direcao));
            }

            if (!Finito(velocidadeDeMovimento))
            {
                throw new ArgumentException("A velocidade precisa ser finita.", nameof(velocidadeDeMovimento));
            }

            var horizontal = new Vector3(direcao.x, 0f, direcao.z);
            if (!Pronta || horizontal.sqrMagnitude < 1e-8f || velocidadeDeMovimento <= 0f)
            {
                return false;
            }

            _velocidade = horizontal.normalized * (velocidadeDeMovimento * parametros.MultiplicadorDeVelocidade);
            _duracao = parametros.Duracao;
            _tempoRestante = _duracao;
            _avancouNoUltimoPasso = false;
            RicochetesRestantes = ricochetes;
            RicochetesUsados = 0;
            RecargaRestante = parametros.Recarga;
            RecargaTotal = parametros.Recarga;
            return true;
        }

        /// <summary>
        /// Interrompe a investida em andamento (ex.: o jogador foi travado no fim de uma onda).
        /// O resto do avanço é descartado; a recarga continua, porque a investida já foi usada.
        /// Sem efeito fora de uma investida.
        /// </summary>
        public void Cancelar()
        {
            _tempoRestante = 0f;
            _avancouNoUltimoPasso = false;
            RicochetesRestantes = 0;
        }

        /// <summary>
        /// Tenta ricochetear numa superfície: reflete a direção como num espelho, só na horizontal, e recomeça a
        /// duração inteira. Vale durante a investida e para a batida do último trecho dela.
        /// </summary>
        /// <param name="normal">Para onde a superfície aponta (para fora do obstáculo).</param>
        /// <param name="gratis">Ricochete grátis: vale mesmo sem ricochetes sobrando, não gasta nem conta como usado e não
        /// recomeça a duração (o resto do avanço segue na direção refletida).</param>
        /// <returns><c>true</c> se ricocheteou; <c>false</c> sem ricochetes (e sem ser grátis), fora de uma investida, no
        /// chão, se afastando da superfície ou só raspando nela.</returns>
        /// <exception cref="ArgumentException">Se a normal não for finita.</exception>
        public bool TentarRicochetear(Vector3 normal, bool gratis = false)
        {
            var vaiContra = VaiContra(normal, IncidenciaMinima, out var horizontal);
            return vaiContra && Mathf.Abs(normal.y) <= NormalVerticalMaxima && Ricochetear(horizontal, gratis);
        }

        /// <summary>
        /// Como <see cref="TentarRicochetear"/>, mas para um inimigo que levou um acerto e sobreviveu: também vale de
        /// raspão e em superfícies quase horizontais, desde que a investida vá contra elas (<see cref="VaiContra(Vector3)"/>).
        /// </summary>
        /// <param name="normal">Para onde a superfície do inimigo aponta (para fora dele).</param>
        /// <returns><c>true</c> se ricocheteou; <c>false</c> sem ricochetes ou se não for contra o inimigo.</returns>
        /// <exception cref="ArgumentException">Se a normal não for finita.</exception>
        public bool TentarRicochetearNoAcerto(Vector3 normal) =>
            VaiContra(normal, IncidenciaMinimaNoAcerto, out var horizontal) && Ricochetear(horizontal, false);

        /// <summary>
        /// Indica se a investida vai contra uma superfície, em qualquer ângulo. Só conta a parte horizontal da normal.
        /// </summary>
        /// <param name="normal">Para onde a superfície aponta (para fora do obstáculo).</param>
        /// <returns><c>false</c> se não puder bater agora (<see cref="PodeBater"/>), se for paralela, se estiver se
        /// afastando ou se a normal não tiver parte horizontal.</returns>
        /// <exception cref="ArgumentException">Se a normal não for finita.</exception>
        public bool VaiContra(Vector3 normal) => VaiContra(normal, IncidenciaMinimaNoAcerto, out _);

        private bool VaiContra(Vector3 normal, float incidenciaMinima, out Vector3 horizontal)
        {
            if (!Finito(normal.x) || !Finito(normal.y) || !Finito(normal.z))
            {
                throw new ArgumentException("A normal precisa ser finita.", nameof(normal));
            }

            horizontal = new Vector3(normal.x, 0f, normal.z);
            if (!PodeBater || horizontal.sqrMagnitude < 1e-8f)
            {
                return false;
            }

            horizontal.Normalize();
            return Vector3.Dot(_velocidade.normalized, horizontal) <= -incidenciaMinima;
        }

        // A direção (horizontal e normalizada) já foi conferida por VaiContra.
        private bool Ricochetear(Vector3 horizontal, bool gratis)
        {
            if (gratis)
            {
                _velocidade = Vector3.Reflect(_velocidade, horizontal);
                return true;
            }

            if (RicochetesRestantes <= 0)
            {
                return false;
            }

            _velocidade = Vector3.Reflect(_velocidade, horizontal);
            _tempoRestante = _duracao;
            RicochetesRestantes--;
            RicochetesUsados++;
            return true;
        }

        /// <summary>Avança o tempo da investida e da recarga.</summary>
        /// <param name="deltaTempo">Segundos desde o último quadro (zero ou mais).</param>
        /// <param name="ritmoDaRecarga">Quantos segundos de recarga passam a cada segundo do quadro (1 = o tempo normal;
        /// zero ou mais). Não muda o avanço.</param>
        /// <returns>Deslocamento a aplicar neste quadro (zero fora de uma investida).</returns>
        /// <exception cref="ArgumentException">Se o tempo ou o ritmo forem negativos ou não finitos.</exception>
        public Vector3 Atualizar(float deltaTempo, float ritmoDaRecarga = 1f)
        {
            if (!Finito(deltaTempo) || deltaTempo < 0f)
            {
                throw new ArgumentException("O tempo do quadro precisa ser finito e não negativo.", nameof(deltaTempo));
            }

            if (!Finito(ritmoDaRecarga) || ritmoDaRecarga < 0f)
            {
                throw new ArgumentException("O ritmo da recarga precisa ser finito e não negativo.", nameof(ritmoDaRecarga));
            }

            RecargaRestante = Mathf.Max(0f, RecargaRestante - deltaTempo * ritmoDaRecarga);
            _avancouNoUltimoPasso = EmAndamento && deltaTempo > 0f;
            if (!EmAndamento)
            {
                return Vector3.zero;
            }

            var passo = Mathf.Min(deltaTempo, _tempoRestante);
            _tempoRestante -= passo;
            return _velocidade * passo;
        }

        /// <summary>
        /// Direção da investida: a da entrada de movimento, se houver; senão, para onde o personagem está virado.
        /// </summary>
        /// <param name="entrada">Entrada de movimento (x → X do mundo, y → Z), como no <c>MovimentoDoJogador</c>.</param>
        /// <param name="frente">Frente do personagem no mundo (só a parte horizontal conta).</param>
        /// <param name="entradaMinima">Abaixo deste tamanho, a entrada é ignorada.</param>
        /// <returns>Direção horizontal normalizada; +Z se nem a entrada nem a frente servirem.</returns>
        public static Vector3 CalcularDirecao(Vector2 entrada, Vector3 frente, float entradaMinima)
        {
            if (Finito(entrada.x) && Finito(entrada.y) && entrada.magnitude >= entradaMinima && entrada.sqrMagnitude > 0f)
            {
                return new Vector3(entrada.x, 0f, entrada.y).normalized;
            }

            var horizontal = new Vector3(frente.x, 0f, frente.z);
            return horizontal.sqrMagnitude > 1e-8f ? horizontal.normalized : Vector3.forward;
        }

        private static bool Finito(float valor) => !float.IsNaN(valor) && !float.IsInfinity(valor);
    }
}
