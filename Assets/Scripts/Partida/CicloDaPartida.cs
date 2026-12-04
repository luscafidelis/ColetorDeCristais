using System;

namespace ColetorDeCristais.Partida
{
    /// <summary>
    /// Estado da partida numa arena, em C# puro: onda atual, cronômetro regressivo e a fase
    /// (<see cref="EstadoDaPartida"/>).
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>Começa na onda 1, com o tempo cheio. O tempo só corre em <see cref="EstadoDaPartida.EmOnda"/>.</item>
    /// <item>Quando o tempo acaba (ou a onda é encerrada antes, por <see cref="EncerrarOnda"/>), vem o chefe: o da onda,
    /// ou o da arena na última onda.</item>
    /// <item>Numa onda com luta (<see cref="ParametrosDaPartida.OndasComLuta"/>), o chefe da onda luta em cena
    /// (<see cref="EstadoDaPartida.LutaComChefe"/>): o jogador continua jogando, e o tempo fica em zero.</item>
    /// <item>Na última onda com luta, o chefe da arena primeiro se apresenta (<see cref="EmApresentacao"/>, no estado
    /// <see cref="EstadoDaPartida.ChefeDaArena"/>) por <see cref="ParametrosDaPartida.TempoDeApresentacao"/>; depois,
    /// <see cref="AvancarApresentacao"/> começa a luta sozinho. Vencê-lo leva à vitória.</item>
    /// <item><see cref="DerrotarChefe"/> passa para a próxima onda (tempo cheio) ou, depois do chefe da arena, para a vitória.</item>
    /// <item><see cref="DerrotarJogador"/> leva à derrota (ex.: vida zerada) a partir de qualquer fase em jogo.</item>
    /// <item>Vitória e derrota encerram a partida; <see cref="Reiniciar"/> volta ao começo.</item>
    /// </list>
    /// </remarks>
    public class CicloDaPartida
    {
        private readonly ParametrosDaPartida _parametros;

        /// <summary>Cria a partida já na onda 1.</summary>
        public CicloDaPartida(ParametrosDaPartida parametros)
        {
            _parametros = parametros;
            Reiniciar();
        }

        /// <summary>Onda atual (começa em 1).</summary>
        public int Onda { get; private set; }

        /// <summary>Quantidade de ondas da arena.</summary>
        public int QuantidadeDeOndas => _parametros.QuantidadeDeOndas;

        /// <summary>Segundos que faltam na onda atual (zero depois que o tempo acaba).</summary>
        public float TempoRestante { get; private set; }

        /// <summary>Fase atual da partida.</summary>
        public EstadoDaPartida Estado { get; private set; }

        /// <summary>Indica se o jogador está jogando uma onda (cronômetro correndo).</summary>
        public bool EmOnda => Estado == EstadoDaPartida.EmOnda;

        /// <summary>
        /// Indica se é a vez de um chefe fora da luta (da onda ou da arena): o jogo para. Ele espera uma tecla, menos na
        /// apresentação do chefe da arena que vai lutar (<see cref="EmApresentacao"/>). A luta com um chefe em cena não conta
        /// (<see cref="EmLuta"/>).
        /// </summary>
        public bool EmChefe => Estado == EstadoDaPartida.ChefeDaOnda || Estado == EstadoDaPartida.ChefeDaArena;

        /// <summary>
        /// Indica se o chefe da arena está se apresentando antes de lutar: o jogo para, a tecla não conta e a luta começa
        /// sozinha (<see cref="AvancarApresentacao"/>).
        /// </summary>
        public bool EmApresentacao => Estado == EstadoDaPartida.ChefeDaArena && _parametros.TemLuta(Onda);

        /// <summary>Segundos que faltam na apresentação do chefe da arena (zero fora dela).</summary>
        public float ApresentacaoRestante { get; private set; }

        /// <summary>Indica se um chefe está lutando em cena (cronômetro parado em zero).</summary>
        public bool EmLuta => Estado == EstadoDaPartida.LutaComChefe;

        /// <summary>Indica se é a luta com o chefe da arena (a da última onda).</summary>
        public bool EmLutaDaArena => EmLuta && Onda >= _parametros.QuantidadeDeOndas;

        /// <summary>Indica se o jogador está jogando: numa onda ou na luta com um chefe.</summary>
        public bool EmJogo => EmOnda || EmLuta;

        /// <summary>Indica se a partida acabou (vitória ou derrota).</summary>
        public bool Encerrada => Estado == EstadoDaPartida.Vitoria || Estado == EstadoDaPartida.Derrota;

        /// <summary>Avança o cronômetro. Só tem efeito durante uma onda.</summary>
        /// <param name="deltaTempo">Segundos desde o último quadro (zero ou mais).</param>
        /// <param name="segurarOFim">Com <c>true</c>, o tempo chega a zero, mas a onda continua (ex.: no meio de um Bote).
        /// Ela acaba na primeira chamada com <c>false</c>.</param>
        /// <returns><c>true</c> se a onda acabou neste passo (a fase mudou para um chefe).</returns>
        /// <exception cref="ArgumentException">Se o tempo for negativo ou não finito.</exception>
        public bool Atualizar(float deltaTempo, bool segurarOFim = false)
        {
            if (float.IsNaN(deltaTempo) || float.IsInfinity(deltaTempo) || deltaTempo < 0f)
            {
                throw new ArgumentException("O tempo do quadro precisa ser finito e não negativo.", nameof(deltaTempo));
            }

            if (!EmOnda)
            {
                return false;
            }

            TempoRestante = Math.Max(0f, TempoRestante - deltaTempo);
            if (TempoRestante > 0f || segurarOFim)
            {
                return false;
            }

            Estado = EstadoDoChefe();
            return true;
        }

        /// <summary>
        /// Encerra a onda atual agora (ex.: quando o jogador coletou tudo): zera o tempo e passa para o
        /// chefe (ou para a luta com ele), como se o tempo tivesse acabado. Sem efeito fora de uma onda.
        /// </summary>
        /// <returns><c>true</c> se a onda foi encerrada.</returns>
        public bool EncerrarOnda()
        {
            if (!EmOnda)
            {
                return false;
            }

            TempoRestante = 0f;
            Estado = EstadoDoChefe();
            return true;
        }

        // O que vem no fim da onda atual: a luta com o chefe dela, o chefe da onda ou, na última, o chefe da arena (que,
        // se lutar, primeiro se apresenta).
        private EstadoDaPartida EstadoDoChefe()
        {
            if (!_parametros.TemLuta(Onda))
            {
                return Onda >= _parametros.QuantidadeDeOndas ? EstadoDaPartida.ChefeDaArena : EstadoDaPartida.ChefeDaOnda;
            }

            if (Onda >= _parametros.QuantidadeDeOndas && _parametros.TempoDeApresentacao > 0f)
            {
                ApresentacaoRestante = _parametros.TempoDeApresentacao;
                return EstadoDaPartida.ChefeDaArena;
            }

            return EstadoDaPartida.LutaComChefe;
        }

        /// <summary>Avança a apresentação do chefe da arena. Só tem efeito durante ela.</summary>
        /// <param name="deltaTempo">Segundos desde o último quadro (zero ou mais).</param>
        /// <returns><c>true</c> se a luta começou neste passo.</returns>
        /// <exception cref="ArgumentException">Se o tempo for negativo ou não finito.</exception>
        public bool AvancarApresentacao(float deltaTempo)
        {
            if (float.IsNaN(deltaTempo) || float.IsInfinity(deltaTempo) || deltaTempo < 0f)
            {
                throw new ArgumentException("O tempo do quadro precisa ser finito e não negativo.", nameof(deltaTempo));
            }

            if (!EmApresentacao)
            {
                return false;
            }

            ApresentacaoRestante = Math.Max(0f, ApresentacaoRestante - deltaTempo);
            if (ApresentacaoRestante > 0f)
            {
                return false;
            }

            Estado = EstadoDaPartida.LutaComChefe;
            return true;
        }

        /// <summary>
        /// Registra que o chefe atual foi derrotado (na vez dele ou na luta): começa a próxima onda, ou, depois do chefe da
        /// arena, vem a vitória. Na apresentação do chefe da arena, não tem efeito: ele precisa ser vencido na luta.
        /// </summary>
        /// <returns><c>true</c> se começou uma nova onda; <c>false</c> se foi a vitória ou se não havia chefe.</returns>
        public bool DerrotarChefe()
        {
            switch (Estado)
            {
                case EstadoDaPartida.LutaComChefe when Onda >= _parametros.QuantidadeDeOndas:
                    Estado = EstadoDaPartida.Vitoria;
                    return false;
                case EstadoDaPartida.ChefeDaOnda:
                case EstadoDaPartida.LutaComChefe:
                    Onda++;
                    TempoRestante = _parametros.DuracaoDaOnda;
                    Estado = EstadoDaPartida.EmOnda;
                    return true;
                case EstadoDaPartida.ChefeDaArena when !EmApresentacao:
                    Estado = EstadoDaPartida.Vitoria;
                    return false;
                default:
                    return false;
            }
        }

        /// <summary>Registra que o jogador foi derrotado (ex.: vida zerada). Sem efeito se a partida já acabou.</summary>
        /// <returns><c>true</c> se a partida passou para a derrota.</returns>
        public bool DerrotarJogador()
        {
            if (Encerrada)
            {
                return false;
            }

            Estado = EstadoDaPartida.Derrota;
            return true;
        }

        /// <summary>Volta para a onda 1, com o tempo cheio.</summary>
        public void Reiniciar()
        {
            Onda = 1;
            TempoRestante = _parametros.DuracaoDaOnda;
            ApresentacaoRestante = 0f;
            Estado = EstadoDaPartida.EmOnda;
        }

        /// <summary>
        /// Formata segundos como "m:ss" para um cronômetro regressivo: arredonda para cima, então mostra
        /// "2:00" no início de uma onda de 120 s e só mostra "0:00" quando o tempo acabou.
        /// </summary>
        public static string FormatarTempo(float segundos)
        {
            var inteiros = SegundosExibidos(segundos);
            return $"{inteiros / 60}:{inteiros % 60:00}";
        }

        /// <summary>
        /// Segundos inteiros que o cronômetro mostra (arredondados para cima, de 0 a 359999).
        /// Só muda uma vez por segundo, então serve para saber quando refazer o texto.
        /// </summary>
        public static int SegundosExibidos(float segundos) =>
            float.IsNaN(segundos) ? 0 : (int)Math.Ceiling(Math.Max(0f, Math.Min(segundos, 359999f)));
    }
}
