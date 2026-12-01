using System;
using ColetorDeCristais.Combate;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Habilidades
{
    /// <summary>
    /// Testes dos <see cref="AcertosDaInvestida"/>: dano, limite por inimigo, ricochete, raspão e travessia. Os contatos
    /// são simulados, sem física.
    /// </summary>
    public class AcertosDaInvestidaTestes
    {
        private const float Tolerancia = 0.0001f;
        private const float Trecho = 4.375f;
        private static readonly ParametrosDeInvestida DoJogo = new ParametrosDeInvestida(5f, 0.25f, 5f);

        private Investida _investida;
        private AcertosDaInvestida _acertos;

        private sealed class Alvo : IRecebeDano
        {
            private readonly Vida _vida;

            public Alvo(float vida) => _vida = new Vida(vida);

            public bool Protegido { get; set; }

            public int Acertos { get; private set; }

            public Action AoLevarDano { get; set; }

            public float Atual => _vida.Atual;

            public bool Morto => _vida.Acabou;

            public ResultadoDoDano ReceberDano(float dano)
            {
                if (Protegido)
                {
                    return ResultadoDoDano.Ignorado;
                }

                var resultado = _vida.ReceberDano(dano);
                if (resultado != ResultadoDoDano.Ignorado)
                {
                    Acertos++;
                    AoLevarDano?.Invoke();
                }

                return resultado;
            }
        }

        // Alvo com vida de sobra para nunca morrer com dano 1.
        private static Alvo Resistente() => new Alvo(1000f);

        private void Iniciar(Vector3 direcao, int ricochetes)
        {
            _investida = new Investida();
            _investida.Liberar();
            Assert.IsTrue(_investida.TentarIniciar(direcao, 3.5f, DoJogo, ricochetes));
            _acertos = new AcertosDaInvestida(_investida);
        }

        // Normal de um contato em que a investida, indo para +Z, chega com este ângulo em relação à superfície.
        private static Vector3 NormalDeRaspao(float graus) => Quaternion.Euler(0f, graus, 0f) * Vector3.right;

        private static void AssertVetor(Vector3 esperado, Vector3 obtido, string mensagem = "")
        {
            Assert.AreEqual(esperado.x, obtido.x, Tolerancia, mensagem + " x");
            Assert.AreEqual(esperado.y, obtido.y, Tolerancia, mensagem + " y");
            Assert.AreEqual(esperado.z, obtido.z, Tolerancia, mensagem + " z");
        }

        [Test]
        public void Sobrevivente_LevaDano_EAInvestidaRicocheteiaRecomecandoADistancia()
        {
            Iniciar(Vector3.forward, 2);
            var alvo = new Alvo(3f);
            _investida.Atualizar(0.2f);

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(alvo, Vector3.back, 1f));

            Assert.AreEqual(2f, alvo.Atual);
            Assert.AreEqual(1, _investida.RicochetesRestantes);
            Assert.AreEqual(1, _investida.RicochetesUsados);
            Assert.AreEqual(4.8f, _investida.RecargaRestante, Tolerancia, "a recarga não muda");
            AssertVetor(Vector3.back * Trecho, _investida.Atualizar(1f));
        }

        [Test]
        public void SobreviventeNaDiagonal_RicocheteiaComoUmEspelho()
        {
            Iniciar(new Vector3(1f, 0f, 1f), 1);

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(Resistente(), Vector3.back, 1f));

            AssertVetor(new Vector3(1f, 0f, -1f).normalized * 17.5f, _investida.Velocidade);
        }

        [TestCase(0)]
        [TestCase(2)]
        public void Morto_EAtravessado_SemGastarRicochete(int ricochetes)
        {
            Iniciar(Vector3.forward, ricochetes);
            var alvo = new Alvo(1f);
            _investida.Atualizar(0.1f);

            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(alvo, Vector3.back, 1f));
            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(alvo, Vector3.back, 1f), "ainda encostado");
            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(alvo, Vector3.forward, 1f), "saindo do outro lado");

            Assert.AreEqual(1, alvo.Acertos);
            Assert.AreEqual(ricochetes, _investida.RicochetesRestantes);
            Assert.AreEqual(0, _investida.RicochetesUsados);
            AssertVetor(Vector3.forward * (Trecho * 0.6f), _investida.Atualizar(1f), "só a distância que faltava");
        }

        [Test]
        public void JaMortoAntesDaInvestida_EAtravessadoSemDano()
        {
            Iniciar(Vector3.forward, 1);
            var alvo = new Alvo(1f);
            alvo.ReceberDano(1f);

            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(alvo, Vector3.back, 1f));

            Assert.AreEqual(1, alvo.Acertos);
            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo));
        }

        [Test]
        public void VariosInimigos_AtravessaOsMortosERicocheteiaNoSobrevivente()
        {
            Iniciar(Vector3.forward, 1);
            var fracos = new[] { new Alvo(1f), new Alvo(0.5f), new Alvo(1f) };
            var forte = new Alvo(3f);

            foreach (var fraco in fracos)
            {
                Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(fraco, Vector3.back, 1f));
            }

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(forte, Vector3.back, 1f));

            Assert.AreEqual(2f, forte.Atual);
            Assert.AreEqual(0, _investida.RicochetesRestantes);
        }

        // O inimigo fica na frente, e uma parede atrás devolve a investida, como no jogo.
        [TestCase(0, 1)]
        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(4, 3)]
        [TestCase(8, 5)]
        public void InimigoParadoEParedeAtras_OsRicochetesSeDividem(int ricochetes, int acertosEsperados)
        {
            Iniciar(Vector3.forward, ricochetes);
            var alvo = Resistente();
            while (true)
            {
                _investida.Atualizar(0.1f);
                if (_acertos.Tocar(alvo, Vector3.back, 1f) != ReacaoAoInimigo.Ricocheteia)
                {
                    break;
                }

                _investida.Atualizar(0.1f);
                if (!_investida.TentarRicochetear(Vector3.forward))
                {
                    break;
                }
            }

            Assert.AreEqual(acertosEsperados, alvo.Acertos);
            Assert.AreEqual(ricochetes, _investida.RicochetesUsados);
            Assert.AreEqual(0, _investida.RicochetesRestantes);
        }

        // O inimigo volta para a frente da investida depois de cada ricochete: o único jeito de chegar a N + 1.
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(4)]
        [TestCase(8)]
        public void InimigoSempreNaFrente_UmAcertoAMaisQueOsRicochetes(int ricochetes)
        {
            Iniciar(Vector3.forward, ricochetes);
            var alvo = Resistente();
            for (var contato = 0; contato <= ricochetes; contato++)
            {
                _investida.Atualizar(0.1f);
                Assert.AreEqual(contato < ricochetes ? ReacaoAoInimigo.Ricocheteia : ReacaoAoInimigo.Segura,
                    _acertos.Tocar(alvo, -_investida.Velocidade.normalized, 1f), $"contato {contato + 1}");
            }

            for (var contato = 0; contato < 5; contato++)
            {
                Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, -_investida.Velocidade.normalized, 1f));
            }

            Assert.AreEqual(ricochetes + 1, alvo.Acertos);
        }

        [Test]
        public void EntreDoisInimigos_AcabaQuandoOsRicochetesAcabam()
        {
            Iniciar(Vector3.forward, 4);
            var frente = Resistente();
            var tras = Resistente();
            var contatos = 0;
            var reacao = ReacaoAoInimigo.Ricocheteia;
            while (reacao == ReacaoAoInimigo.Ricocheteia && contatos < 100)
            {
                _investida.Atualizar(0.1f);
                reacao = contatos % 2 == 0
                    ? _acertos.Tocar(frente, Vector3.back, 1f)
                    : _acertos.Tocar(tras, Vector3.forward, 1f);
                contatos++;
            }

            Assert.AreEqual(ReacaoAoInimigo.Segura, reacao);
            Assert.AreEqual(5, contatos);
            Assert.AreEqual(3, frente.Acertos);
            Assert.AreEqual(2, tras.Acertos);
        }

        [Test]
        public void SemRicochetes_OAcertoVale_EOInimigoSeguraSemMaisDano()
        {
            Iniciar(Vector3.forward, 0);
            var alvo = Resistente();

            for (var contato = 0; contato < 5; contato++)
            {
                Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.back, 1f));
            }

            Assert.AreEqual(1, alvo.Acertos);
            AssertVetor(Vector3.forward * 17.5f, _investida.Velocidade);
        }

        [Test]
        public void RicochetesAntesDoAcerto_NaoAcumulamAcertos()
        {
            Iniciar(Vector3.forward, 2);
            var alvo = Resistente();
            Assert.IsTrue(_investida.TentarRicochetear(Vector3.back));
            Assert.IsTrue(_investida.TentarRicochetear(Vector3.forward));

            for (var contato = 0; contato < 5; contato++)
            {
                Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.back, 1f));
            }

            Assert.AreEqual(1, alvo.Acertos);
        }

        [Test]
        public void RicochetearNumInimigo_LiberaOAcertoNeleENosOutros()
        {
            Iniciar(Vector3.forward, 2);
            var primeiro = Resistente();
            var segundo = Resistente();
            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(primeiro, Vector3.back, 1f));
            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(segundo, Vector3.forward, 1f));
            Assert.IsTrue(_acertos.TemAcertoLiberado(primeiro));
            Assert.IsTrue(_acertos.TemAcertoLiberado(segundo));

            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(primeiro, Vector3.back, 1f));
            Assert.AreEqual(2, primeiro.Acertos);
            Assert.IsFalse(_acertos.TemAcertoLiberado(primeiro), "sem ricochete depois do acerto");
            Assert.IsTrue(_acertos.TemAcertoLiberado(segundo), "o acerto no primeiro não gasta o do segundo");
        }

        // Com ricochetes sobrando, o ricochete do próprio acerto já libera o próximo. Para testar um contato antes disso,
        // ele acontece durante o aviso do dano, quando o acerto já foi registrado e o ricochete ainda não aconteceu.
        [Test]
        public void SemAcertoLiberado_ValeComoParede_EORicocheteLiberaOProximo()
        {
            Iniciar(Vector3.forward, 2);
            var alvo = Resistente();
            var noAviso = ReacaoAoInimigo.Ignora;
            alvo.AoLevarDano = () =>
            {
                alvo.AoLevarDano = null;
                noAviso = _acertos.Tocar(alvo, Vector3.back, 1f);
            };

            _acertos.Tocar(alvo, Vector3.back, 1f);

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, noAviso, "valeu como parede e gastou um ricochete");
            Assert.AreEqual(1, alvo.Acertos, "sem dano no contato sem acerto liberado");
            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo));
            Assert.AreEqual(1, _investida.RicochetesUsados);

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(alvo, Vector3.forward, 1f));
            Assert.AreEqual(2, alvo.Acertos);
            Assert.AreEqual(0, _investida.RicochetesRestantes);
        }

        [TestCase(1f)]
        [TestCase(5f)]
        public void Raspao_CausaDanoERicocheteiaGastandoUm(float graus)
        {
            Iniciar(Vector3.forward, 1);
            var alvo = Resistente();
            var normal = NormalDeRaspao(graus);
            Assert.IsFalse(_investida.TentarRicochetear(normal), "numa parede, só deslizaria");

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(alvo, normal, 1f));

            Assert.AreEqual(1, alvo.Acertos);
            Assert.AreEqual(0, _investida.RicochetesRestantes);
            AssertVetor(Vector3.Reflect(Vector3.forward * 17.5f, normal), _investida.Velocidade);
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, normal, 1f), "já está se afastando");
            Assert.AreEqual(1, alvo.Acertos);
        }

        [Test]
        public void RaspaoQueMata_Atravessa()
        {
            Iniciar(Vector3.forward, 1);

            Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(new Alvo(1f), NormalDeRaspao(5f), 1f));

            Assert.AreEqual(1, _investida.RicochetesRestantes);
            AssertVetor(Vector3.forward * 17.5f, _investida.Velocidade);
        }

        [Test]
        public void RaspaoSemRicochetes_CausaUmDanoEDesliza()
        {
            Iniciar(Vector3.forward, 0);
            var alvo = Resistente();

            for (var contato = 0; contato < 5; contato++)
            {
                Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, NormalDeRaspao(5f), 1f));
            }

            Assert.AreEqual(1, alvo.Acertos);
            AssertVetor(Vector3.forward * 17.5f, _investida.Velocidade);
        }

        [TestCase(5f, ReacaoAoInimigo.Segura, 1)]
        [TestCase(7f, ReacaoAoInimigo.Ricocheteia, 0)]
        public void DanoIgnorado_ValeComoParede_ComOLimiteDoRaspao(float graus, ReacaoAoInimigo esperada, int restantes)
        {
            Iniciar(Vector3.forward, 1);
            var alvo = new Alvo(1f) { Protegido = true };

            Assert.AreEqual(esperada, _acertos.Tocar(alvo, NormalDeRaspao(graus), 1f));

            Assert.AreEqual(0, alvo.Acertos);
            Assert.AreEqual(restantes, _investida.RicochetesRestantes);
        }

        [Test]
        public void DanoIgnorado_NaoGastaOAcerto()
        {
            Iniciar(Vector3.forward, 0);
            var alvo = new Alvo(3f) { Protegido = true };
            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.back, 1f));
            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo));

            alvo.Protegido = false;
            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.back, 1f));

            Assert.AreEqual(2f, alvo.Atual);
            Assert.IsFalse(_acertos.TemAcertoLiberado(alvo));
        }

        [Test]
        public void DanoIgnorado_DepoisDeUmAcerto_MantemORegistroAnterior()
        {
            Iniciar(Vector3.forward, 1);
            var alvo = new Alvo(3f);
            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(alvo, Vector3.back, 1f));

            alvo.Protegido = true;
            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.forward, 1f));
            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo), "o acerto liberado pelo ricochete continua valendo");

            alvo.Protegido = false;
            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.forward, 1f));
            Assert.AreEqual(1f, alvo.Atual);
        }

        [Test]
        public void DanoZero_ValeComoParede()
        {
            Iniciar(Vector3.forward, 1);
            var alvo = new Alvo(1f);

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(alvo, Vector3.back, 0f));

            Assert.AreEqual(1f, alvo.Atual);
            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo));
        }

        [Test]
        public void ContatoQueNaoVaiContraOInimigo_EIgnorado()
        {
            Iniciar(Vector3.forward, 1);
            var alvo = new Alvo(1f);

            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.forward, 1f), "se afastando");
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.right, 1f), "paralelo");
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.up, 1f), "em cima");
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.zero, 1f), "sem normal");

            Assert.AreEqual(0, alvo.Acertos);
            Assert.AreEqual(1, _investida.RicochetesRestantes);
        }

        [Test]
        public void NormalMuitoInclinada_AcertaERicocheteiaNaHorizontal()
        {
            Iniciar(Vector3.forward, 1);
            var normal = new Vector3(0f, 0.9f, -0.4f).normalized;
            Assert.IsFalse(_investida.TentarRicochetear(normal), "numa parede, contaria como chão");

            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(Resistente(), normal, 1f));

            AssertVetor(Vector3.back * 17.5f, _investida.Velocidade);
        }

        [Test]
        public void ContatoNoUltimoTrecho_Vale_DepoisDele_Nao()
        {
            Iniciar(Vector3.forward, 1);
            var alvo = Resistente();
            _investida.Atualizar(0.25f);
            Assert.IsFalse(_investida.EmAndamento);
            Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(alvo, Vector3.back, 1f));
            Assert.IsTrue(_investida.EmAndamento);

            _investida.Atualizar(0.25f);
            _investida.Atualizar(0.02f);
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.forward, 1f));
            Assert.AreEqual(1, alvo.Acertos);
        }

        [Test]
        public void SemInvestidaOuDepoisDeCancelar_EIgnorado()
        {
            var alvo = new Alvo(1f);
            var parada = new AcertosDaInvestida(new Investida());
            Assert.AreEqual(ReacaoAoInimigo.Ignora, parada.Tocar(alvo, Vector3.back, 1f));

            Iniciar(Vector3.forward, 2);
            _investida.Atualizar(0.1f);
            _investida.Cancelar();
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.back, 1f));
            Assert.AreEqual(0, alvo.Acertos);

            alvo.ReceberDano(1f);
            Assert.AreEqual(ReacaoAoInimigo.Ignora, _acertos.Tocar(alvo, Vector3.back, 1f), "morto, sem investida");
        }

        [Test]
        public void InvestidaCanceladaDuranteODano_NaoRicocheteia()
        {
            Iniciar(Vector3.forward, 2);
            var alvo = Resistente();
            alvo.AoLevarDano = _investida.Cancelar;

            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.back, 1f));

            Assert.AreEqual(1, alvo.Acertos);
            Assert.IsFalse(_investida.EmAndamento);
            Assert.AreEqual(0, _investida.RicochetesUsados);
        }

        [Test]
        public void InvestidaNova_PodeAcertarDeNovoOMesmoInimigo()
        {
            Iniciar(Vector3.forward, 0);
            var alvo = new Alvo(3f);
            _acertos.Tocar(alvo, Vector3.back, 1f);
            Assert.IsFalse(_acertos.TemAcertoLiberado(alvo));

            _investida.Atualizar(5f);
            Assert.IsTrue(_investida.TentarIniciar(Vector3.forward, 3.5f, DoJogo));
            _acertos.Reiniciar();

            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo));
            Assert.AreEqual(ReacaoAoInimigo.Segura, _acertos.Tocar(alvo, Vector3.back, 1f));
            Assert.AreEqual(1f, alvo.Atual);
        }

        [Test]
        public void ComAVidaDoInimigo_AcertaEAtravessa()
        {
            var objeto = new GameObject("InimigoDeTeste") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var inimigo = objeto.AddComponent<VidaDoInimigo>();
                MontagemDeTeste.Definir(inimigo, "vidaMaxima", 2f);
                MontagemDeTeste.Chamar(inimigo, "Awake");
                Iniciar(Vector3.forward, 1);

                Assert.AreEqual(ReacaoAoInimigo.Ricocheteia, _acertos.Tocar(inimigo, Vector3.back, 1f));
                Assert.AreEqual(1f, inimigo.Atual);
                Assert.AreEqual(ReacaoAoInimigo.Atravessa, _acertos.Tocar(inimigo, Vector3.forward, 1f));
                Assert.IsTrue(inimigo.Morto);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(objeto);
            }
        }

        [Test]
        public void ValoresInvalidos_GeramErroSemMudarNada()
        {
            Assert.Throws<ArgumentNullException>(() => new AcertosDaInvestida(null));

            Iniciar(Vector3.forward, 1);
            var alvo = new Alvo(1f);
            Assert.Throws<ArgumentNullException>(() => _acertos.Tocar(null, Vector3.back, 1f));
            Assert.Throws<ArgumentNullException>(() => _acertos.TemAcertoLiberado(null));
            Assert.Throws<ArgumentException>(() => _acertos.Tocar(alvo, new Vector3(float.NaN, 0f, 0f), 1f));
            Assert.Throws<ArgumentException>(() => _acertos.Tocar(alvo, Vector3.back, -1f));
            Assert.Throws<ArgumentException>(() => _acertos.Tocar(alvo, Vector3.back, float.NaN));
            Assert.Throws<ArgumentException>(() => _acertos.Tocar(alvo, Vector3.back, float.PositiveInfinity));

            Assert.AreEqual(1f, alvo.Atual);
            Assert.AreEqual(1, _investida.RicochetesRestantes);
            Assert.IsTrue(_acertos.TemAcertoLiberado(alvo));
        }
    }
}
