using ColetorDeCristais.Combate;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Sangue;
using UnityEngine;

namespace ColetorDeCristais.Inimigos
{
    /// <summary>
    /// O sangue e o faxineiro: ele deixa uma poça quando morre, seja pelo Bote, seja comido, e um respingo na parede ou
    /// no móvel mais próximo, e limpa as poças por onde passa enquanto está vivo.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>O sangue é o <see cref="SangueNoChao"/> do nível (o primeiro nos filhos do <see cref="ControladorDoNivel"/>
    /// no pai). Sem nível ou sem sangue no nível, nada acontece.</item>
    /// <item>A poça nasce nos pés dele. O tamanho acompanha a escala do faxineiro: a do chefe, com escala 2, tem o dobro
    /// da largura. O formato da borda é sorteado pelo <see cref="ControladorDoNivel.Sorteio"/>.</item>
    /// <item><b>Respingo:</b> na morte, raios horizontais saem do centro do corpo em <see cref="DirecoesDoRespingo"/>
    /// direções, até o <see cref="DefinicaoSangue.AlcanceDoRespingo"/> além do corpo. A parede ou o móvel mais próximo
    /// (ver <see cref="MarcasDeSangue.PodeManchar"/>) ganha uma mancha no ponto batido, na altura do centro do corpo, com a
    /// <see cref="DefinicaoSangue.LarguraDoRespingo"/> vezes a escala. As manchas são as <see cref="MarcasDeSangue"/> do
    /// nível; sem elas, não há respingo.</item>
    /// <item><b>Limpeza:</b> vivo, durante uma onda ou a luta com o chefe (<see cref="ControladorDoNivel.EmJogo"/>), a
    /// cada quadro limpa as poças que tocam o corpo dele (<see cref="SangueNoChao.Limpar"/>, com o
    /// <see cref="Alcance"/>), no tempo do jogo: na pausa e nas ofertas, não limpa. Morto, não limpa mais.</item>
    /// </list>
    /// </remarks>
    [RequireComponent(typeof(VidaDoInimigo))]
    public class SangueDoFaxineiro : MonoBehaviour
    {
        private VidaDoInimigo _vida;
        private ControladorDoNivel _nivel;
        private SangueNoChao _sangue;
        private CapsuleCollider _colisor;
        private MarcasDeSangue _marcas;

        /// <summary>Quantos raios horizontais o respingo usa, igualmente espaçados em volta do corpo.</summary>
        public const int DirecoesDoRespingo = 16;

        private static readonly RaycastHit[] _batidasDoRespingo = new RaycastHit[16];

        /// <summary>
        /// O raio do corpo, em metros, que limpa em volta do centro: o raio do <see cref="CapsuleCollider"/> vezes a
        /// escala (o do chefe, com escala 2, é o dobro). Sem colisor, zero: só o centro limpa.
        /// </summary>
        public float Alcance => _colisor != null ? _colisor.radius * Mathf.Abs(transform.lossyScale.x) : 0f;

        private void Awake()
        {
            _vida = GetComponent<VidaDoInimigo>();
            _colisor = GetComponent<CapsuleCollider>();
            // Tira antes de pôr: chamar o Awake de novo (testes pela CLI) não faz a morte sangrar duas vezes.
            _vida.Morreu -= AoMorrer;
            _vida.Morreu += AoMorrer;
        }

        private void OnDestroy()
        {
            if (_vida != null)
            {
                _vida.Morreu -= AoMorrer;
            }
        }

        private void Update() => Limpar(Time.deltaTime);

        private void AoMorrer()
        {
            Sangrar();
            Respingar();
        }

        /// <summary>
        /// Deixa a poça agora (chamado na morte; público para testes pela CLI).
        /// </summary>
        /// <returns>A poça criada, ou nulo sem nível ou sem sangue no nível.</returns>
        public Poca Sangrar()
        {
            Procurar();
            return _sangue != null
                ? _sangue.CriarPoca(transform.position, transform.lossyScale.x, _nivel.Sorteio.Next())
                : null;
        }

        /// <summary>
        /// Deixa o respingo da morte agora (chamado na morte; público para testes pela CLI): uma mancha na parede ou no
        /// móvel mais próximo, se houver um ao alcance.
        /// </summary>
        /// <returns>A mancha criada, ou nulo sem nível, sem manchas no nível ou sem parede ou móvel ao alcance.</returns>
        public ManchaDeSangue Respingar()
        {
            Procurar();
            if (_marcas == null || _marcas.Manchas == null)
            {
                return null;
            }

            var escala = Mathf.Abs(transform.lossyScale.x);
            if (float.IsNaN(escala) || float.IsInfinity(escala) || escala <= 0f)
            {
                escala = 1f;
            }

            var definicao = _marcas.Definicao;
            var centro = _colisor != null ? transform.TransformPoint(_colisor.center) : transform.position;
            var alcance = definicao.AlcanceDoRespingo + Alcance;
            if (alcance <= 0f)
            {
                return null;
            }

            var achou = false;
            var melhor = default(RaycastHit);
            for (var i = 0; i < DirecoesDoRespingo; i++)
            {
                var angulo = i * 2f * Mathf.PI / DirecoesDoRespingo;
                var direcao = new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo));
                var batidas = Physics.RaycastNonAlloc(centro, direcao, _batidasDoRespingo, alcance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                for (var j = 0; j < batidas; j++)
                {
                    var batida = _batidasDoRespingo[j];
                    if (batida.distance > 0f && (!achou || batida.distance < melhor.distance)
                        && MarcasDeSangue.PodeManchar(batida.collider, batida.normal))
                    {
                        melhor = batida;
                        achou = true;
                    }
                }
            }

            return achou
                ? _marcas.Manchar(melhor.collider, melhor.point, melhor.normal, definicao.LarguraDoRespingo * escala, 0f)
                : null;
        }

        /// <summary>
        /// Limpa as poças que tocam o corpo do faxineiro durante um tempo, se ele estiver vivo e o jogo estiver correndo
        /// (chamado a cada quadro; público para testes pela CLI).
        /// </summary>
        /// <param name="segundos">Tempo do quadro (zero ou mais).</param>
        /// <returns><c>true</c> se alguma poça mudou ou saiu.</returns>
        public bool Limpar(float segundos)
        {
            if (_vida == null || _vida.Morto)
            {
                return false;
            }

            Procurar();
            return _sangue != null && _nivel.EmJogo && _sangue.Limpar(transform.position, segundos, Alcance);
        }

        // O faxineiro pode ser posto no nível depois de criado: procura enquanto não achar.
        private void Procurar()
        {
            if (_nivel != null)
            {
                return;
            }

            _nivel = GetComponentInParent<ControladorDoNivel>();
            _sangue = _nivel != null ? _nivel.GetComponentInChildren<SangueNoChao>() : null;
            _marcas = _nivel != null ? _nivel.GetComponentInChildren<MarcasDeSangue>() : null;
        }
    }
}
