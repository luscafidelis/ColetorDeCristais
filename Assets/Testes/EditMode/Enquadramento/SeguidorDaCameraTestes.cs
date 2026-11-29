using System;
using ColetorDeCristais.Enquadramento;
using ColetorDeCristais.Nivel;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Enquadramento
{
    /// <summary>
    /// Testes do <see cref="SeguidorDaCamera"/>: o movimento suave, o personagem rápido, o zoom e a ida até o chefe.
    /// </summary>
    public class SeguidorDaCameraTestes
    {
        private const float Tolerancia = 0.001f;
        private const float Proporcao = 16f / 9f;
        private const float VelocidadeDoBote = 17.5f;

        private static readonly MargensDaTela Margens = new MargensDaTela(0.08f, 0.2f, 0.2f);
        private static readonly Retangulo Mapa = new Retangulo(Vector2.zero, new Vector2(400f, 400f));
        private static readonly ParametrosDaCamera Parametros = Criar(0.15f, 0.5f, 0.6f);

        private SeguidorDaCamera _seguidor;

        [SetUp]
        public void Preparar()
        {
            _seguidor = new SeguidorDaCamera(Parametros, Mapa);
            _seguidor.Posicionar(Vector2.zero, 0.4f, Proporcao);
        }

        private static ParametrosDaCamera Criar(float seguir, float zoom, float chefe) =>
            new ParametrosDaCamera(60f, 60f, Margens, new ZoomDaCamera(9f, 12f, 0.4f, 1f), seguir, zoom, chefe);

        private void Andar(Vector2 personagem, float segundos, Vector2? chefe = null, float tamanho = 0.4f, int quadrosPorSegundo = 60)
        {
            var quadros = Mathf.RoundToInt(segundos * quadrosPorSegundo);
            for (var i = 0; i < quadros; i++)
            {
                _seguidor.Atualizar(personagem, tamanho, Proporcao, chefe, 1f / quadrosPorSegundo);
            }
        }

        private static void Iguais(Vector2 esperado, Vector2 obtido, float tolerancia = Tolerancia) =>
            Assert.AreEqual(0f, Vector2.Distance(esperado, obtido), tolerancia, $"esperado {esperado}, veio {obtido}");

        // --- Seguir ---

        [Test]
        public void Posicionar_DiretoNoLugar()
        {
            _seguidor.Posicionar(new Vector2(20f, -30f), 1f, Proporcao);

            Iguais(new Vector2(20f, -30f), _seguidor.Mira);
            Assert.AreEqual(12f, _seguidor.Enquadramento.Distancia, Tolerancia);
            Assert.AreEqual(0f, Vector3.Distance(_seguidor.Enquadramento.Posicao(_seguidor.Mira), _seguidor.Posicao), Tolerancia);
        }

        [Test]
        public void PersonagemParou_AproximaAosPoucosEChega()
        {
            var alvo = new Vector2(2f, 1f);

            Andar(alvo, 0.1f);
            Assert.Greater(_seguidor.Mira.x, 0f);
            Assert.Less(_seguidor.Mira.x, 2f);

            Andar(alvo, 3f);
            Iguais(alvo, _seguidor.Mira);
        }

        [TestCase(30)]
        [TestCase(144)]
        public void PersonagemParado_MesmoLugarEmQualquerTaxaDeQuadros(int quadrosPorSegundo)
        {
            Andar(new Vector2(2f, 1f), 0.5f, tamanho: 0.8f, quadrosPorSegundo: quadrosPorSegundo);

            var referencia = new SeguidorDaCamera(Parametros, Mapa);
            referencia.Posicionar(Vector2.zero, 0.4f, Proporcao);
            referencia.Atualizar(new Vector2(2f, 1f), 0.8f, Proporcao, null, 0.5f);
            Iguais(referencia.Mira, _seguidor.Mira);
            Assert.AreEqual(referencia.Enquadramento.Distancia, _seguidor.Enquadramento.Distancia, Tolerancia);
        }

        [Test]
        public void PersonagemAndando_QuaseOMesmoAtrasoA30EA120QuadrosPorSegundo()
        {
            float Atraso(int quadrosPorSegundo)
            {
                var seguidor = new SeguidorDaCamera(Parametros, Mapa);
                seguidor.Posicionar(Vector2.zero, 0.4f, Proporcao);
                var x = 0f;
                for (var i = 0; i < quadrosPorSegundo * 2; i++)
                {
                    x += 3.5f / quadrosPorSegundo;
                    seguidor.Atualizar(new Vector2(x, 0f), 0.4f, Proporcao, null, 1f / quadrosPorSegundo);
                }

                return x - seguidor.Mira.x;
            }

            Assert.AreEqual(Atraso(120), Atraso(30), 0.1f);
            Assert.Less(Atraso(30), 0.6f);
        }

        [TestCase(1f, 0f, 30)]
        [TestCase(0f, 1f, 30)]
        [TestCase(0f, -1f, 60)]
        [TestCase(-0.7f, -0.7f, 60)]
        public void Bote_OPersonagemNuncaSaiDaAreaSegura(float x, float z, int quadrosPorSegundo)
        {
            // Uma câmera lenta de propósito: sem a área segura, o personagem sairia da tela.
            _seguidor = new SeguidorDaCamera(Criar(2f, 0.5f, 0.6f), Mapa);
            _seguidor.Posicionar(Vector2.zero, 0.4f, Proporcao);
            var direcao = new Vector2(x, z).normalized;
            var ponto = Vector2.zero;
            for (var i = 0; i < quadrosPorSegundo * 2; i++)
            {
                ponto += direcao * (VelocidadeDoBote / quadrosPorSegundo);
                _seguidor.Atualizar(ponto, 0.4f, Proporcao, null, 1f / quadrosPorSegundo);
                Iguais(_seguidor.Mira, _seguidor.Enquadramento.Segurar(_seguidor.Mira, ponto));
            }

            Assert.Greater(Vector2.Distance(_seguidor.Mira, ponto), 1f, "a câmera ficou para trás");
        }

        [Test]
        public void TempoParado_ACameraNaoDesliza()
        {
            Andar(new Vector2(2f, 1f), 0.1f, tamanho: 0.8f);
            var mira = _seguidor.Mira;
            var distancia = _seguidor.Enquadramento.Distancia;

            _seguidor.Atualizar(new Vector2(2f, 1f), 0.8f, Proporcao, null, 0f);
            _seguidor.Atualizar(new Vector2(2f, 1f), 0.8f, Proporcao, new Vector2(50f, 50f), 0f);

            Iguais(mira, _seguidor.Mira);
            Assert.AreEqual(distancia, _seguidor.Enquadramento.Distancia, Tolerancia);
        }

        // --- Zoom ---

        [Test]
        public void CresceuEEncolheu_AfastaEAproximaAosPoucos()
        {
            Andar(Vector2.zero, 0.2f, tamanho: 1f);
            Assert.Greater(_seguidor.Enquadramento.Distancia, 9f);
            Assert.Less(_seguidor.Enquadramento.Distancia, 12f);

            Andar(Vector2.zero, 6f, tamanho: 1f);
            Assert.AreEqual(12f, _seguidor.Enquadramento.Distancia, Tolerancia);

            Andar(Vector2.zero, 6f, tamanho: 0.0625f);
            Assert.AreEqual(9f, _seguidor.Enquadramento.Distancia, Tolerancia);
        }

        [Test]
        public void ProporcaoMudou_OEnquadramentoAcompanha()
        {
            var larga = _seguidor.Enquadramento.MeiaLargura(0f);

            _seguidor.Atualizar(Vector2.zero, 0.4f, 4f / 3f, null, 0f);

            Assert.AreEqual(larga * 0.75f, _seguidor.Enquadramento.MeiaLargura(0f), Tolerancia);
        }

        // --- Chefe ---

        [Test]
        public void Chefe_VaiEm06Segundos_EVoltaNoMesmoTempo()
        {
            var chefe = new Vector2(40f, -20f);

            Andar(Vector2.zero, 0.3f, chefe);
            Iguais(chefe * 0.5f, _seguidor.Mira, 0.05f);
            Andar(Vector2.zero, 0.35f, chefe);
            Iguais(chefe, _seguidor.Mira);
            Andar(Vector2.zero, 5f, chefe);
            Iguais(chefe, _seguidor.Mira);

            Andar(Vector2.zero, 0.3f);
            Iguais(chefe * 0.5f, _seguidor.Mira, 0.05f);
            Andar(Vector2.zero, 0.35f);
            Iguais(Vector2.zero, _seguidor.Mira);
        }

        [Test]
        public void Chefe_NaVolta_OPersonagemJaPodeAndar()
        {
            Andar(Vector2.zero, 1f, new Vector2(40f, -20f));

            var ponto = Vector2.zero;
            for (var i = 0; i < 60; i++)
            {
                ponto += Vector2.right * (VelocidadeDoBote / 60f);
                _seguidor.Atualizar(ponto, 0.4f, Proporcao, null, 1f / 60f);
            }

            Iguais(_seguidor.Mira, _seguidor.Enquadramento.Segurar(_seguidor.Mira, ponto));
        }

        [Test]
        public void Chefe_SemDuracao_VaiEVoltaNaHora()
        {
            _seguidor = new SeguidorDaCamera(Criar(0f, 0f, 0f), Mapa);
            _seguidor.Posicionar(Vector2.zero, 0.4f, Proporcao);

            _seguidor.Atualizar(Vector2.zero, 0.4f, Proporcao, new Vector2(40f, -20f), 0.01f);
            Iguais(new Vector2(40f, -20f), _seguidor.Mira);

            _seguidor.Atualizar(Vector2.zero, 0.4f, Proporcao, null, 0.01f);
            Iguais(Vector2.zero, _seguidor.Mira);
        }

        [Test]
        public void Posicionar_CancelaAIdaAteOChefe()
        {
            Andar(Vector2.zero, 1f, new Vector2(40f, -20f));

            _seguidor.Posicionar(Vector2.one, 0.4f, Proporcao);
            _seguidor.Atualizar(Vector2.one, 0.4f, Proporcao, null, 0f);

            Iguais(Vector2.one, _seguidor.Mira);
        }

        [Test]
        public void LimitesInvalidos_Excecao() =>
            Assert.Throws<ArgumentException>(() => _ = new SeguidorDaCamera(Parametros, default));
    }
}
