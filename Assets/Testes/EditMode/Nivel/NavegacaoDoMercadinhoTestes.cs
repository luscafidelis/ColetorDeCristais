using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using Retangulo = ColetorDeCristais.Nivel.Retangulo;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes da malha de navegação do chefe da arena: o componente <see cref="MalhaDeNavegacao"/>, o asset gravado pelo
    /// montador e os caminhos dele pelo Mercadinho (as fileiras, o fundo e as áreas menores).
    /// </summary>
    public class NavegacaoDoMercadinhoTestes
    {
        // Onde o chefe começa a luta, no fim do corredor central.
        private static readonly Vector3 InicioDoChefe = new Vector3(-0.53f, 0f, 0.6f);

        private GameObject _objeto;

        private static NavMeshData Dados => MontagemDeTeste.Asset<NavMeshData>(MontadorDoMercadinho.CaminhoDaNavegacao);

        [TearDown]
        public void Limpar()
        {
            if (_objeto != null)
            {
                MontagemDeTeste.Chamar(_objeto.GetComponent<MalhaDeNavegacao>(), "OnDisable");
                Object.DestroyImmediate(_objeto);
            }
        }

        private MalhaDeNavegacao Ligar(NavMeshData dados)
        {
            _objeto = new GameObject("MalhaDeTeste");
            var malha = _objeto.AddComponent<MalhaDeNavegacao>();
            MontagemDeTeste.Ligar(malha, "dados", dados);
            MontagemDeTeste.Chamar(malha, "OnEnable");
            return malha;
        }

        private static NavMeshPathStatus Caminho(Vector3 de, Vector3 ate)
        {
            var filtro = MalhaDeNavegacao.Filtro;
            Assert.IsTrue(NavMesh.SamplePosition(de, out var inicio, 1f, filtro), $"{de} na malha");
            Assert.IsTrue(NavMesh.SamplePosition(ate, out var fim, 1.5f, filtro), $"{ate} na malha");
            var caminho = new NavMeshPath();
            NavMesh.CalculatePath(inicio.position, fim.position, filtro, caminho);
            return caminho.status;
        }

        [Test]
        public void Componente_EntraESaiDoNavMesh()
        {
            var malha = Ligar(Dados);
            Assert.IsTrue(malha.Ligada);

            MontagemDeTeste.Chamar(malha, "OnDisable");

            Assert.IsFalse(malha.Ligada);
        }

        [Test]
        public void Componente_SemDados_RegistraErro()
        {
            LogAssert.Expect(LogType.Error, "MalhaDeTeste: a malha de navegação não tem dados; o chefe vai andar em linha reta.");

            var malha = Ligar(null);

            Assert.IsFalse(malha.Ligada);
        }

        [Test]
        public void Cena_LigaOAssetNoNivel()
        {
            CollectionAssert.Contains(AssetDatabase.GetDependencies(MontadorDoMercadinho.CaminhoDaCena, false),
                MontadorDoMercadinho.CaminhoDaNavegacao);
        }

        [Test]
        public void Malha_ChegaAsFileirasAoFundoEAsAreasMenores()
        {
            Ligar(Dados);
            var planta = new PlantaDoMercadinho(2.1f);

            foreach (var corredor in planta.Corredores)
            {
                var meio = new Vector3(corredor.X, 0f, (corredor.ZDoInicio + corredor.ZDoFim) * 0.5f);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, Caminho(InicioDoChefe, meio), corredor.Nome);
            }

            foreach (var (nome, area) in new[]
                     {
                         ("fundo", planta.Fundo), ("funcionários", planta.AreaDosFuncionarios), ("banheiro", planta.Banheiro),
                         ("limpeza", planta.Limpeza),
                     })
            {
                var centro = new Vector3(area.Centro.x, 0f, area.Centro.y);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, Caminho(InicioDoChefe, centro), nome);
            }
        }

        [Test]
        public void Malha_DeixaORaioDoChefeLivreEmVoltaDasPecasEDasParedesInternas()
        {
            Ligar(Dados);
            var planta = new PlantaDoMercadinho(2.1f);
            var raio = MontagemDeTeste.Asset<GameObject>(MontadorDoMercadinho.CaminhoDoChefeDaArena)
                .GetComponent<CapsuleCollider>().radius;
            var solidos = new System.Collections.Generic.List<Retangulo>(planta.Obstaculos);
            solidos.AddRange(planta.ParedesInternas);
            solidos.Add(planta.ParedeDaPorta);
            var vertices = NavMesh.CalculateTriangulation().vertices;
            Assert.Greater(vertices.Length, 100);

            var menor = float.PositiveInfinity;
            foreach (var vertice in vertices)
            {
                foreach (var solido in solidos)
                {
                    menor = Mathf.Min(menor, solido.DistanciaAte(new Vector2(vertice.x, vertice.z)));
                }
            }

            // Com a margem, nenhum ponto da malha põe a cápsula do chefe dentro das peças.
            Assert.GreaterOrEqual(menor, raio);
        }
    }
}
