using System;
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Ferramentas;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Sangue;
using ColetorDeCristais.Testes.Apoio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace ColetorDeCristais.Testes.Nivel
{
    /// <summary>
    /// Testes do Mercadinho como cena principal: a ordem das cenas no build, o asset de nível igual à planta e os itens
    /// novos das ondas 2 e 3. A Arena, sem nível, continua com o quadrado da <see cref="DefinicaoPartida"/>.
    /// </summary>
    public class MercadinhoTestes
    {
        private const string CenaDaArena = "Assets/Scenes/Arena.unity";
        private const string CaminhoDaPartidaDaArena = "Assets/Dados/Partida/Partida.asset";

        private static DefinicaoNivel Nivel => MontagemDeTeste.Asset<DefinicaoNivel>(MontadorDoMercadinho.CaminhoDoNivel);

        private static DefinicaoPartida Partida => MontagemDeTeste.Asset<DefinicaoPartida>(MontadorDoMercadinho.CaminhoDaPartida);

        private static DefinicaoPartida PartidaDaArena => MontagemDeTeste.Asset<DefinicaoPartida>(CaminhoDaPartidaDaArena);

        /// <summary>Como está o ímã do jogador de teste quando a onda começa.</summary>
        public enum Faro
        {
            SemComponente,
            Bloqueado,
            Liberado
        }

        [Test]
        public void Build_MercadinhoPrimeiro_ArenaDepois_ComOsGuidsDasCenas()
        {
            var cenas = EditorBuildSettings.scenes;

            CollectionAssert.AreEqual(new[] { MontadorDoMercadinho.CaminhoDaCena, CenaDaArena }, cenas.Select(cena => cena.path));
            foreach (var cena in cenas)
            {
                Assert.IsTrue(cena.enabled, cena.path);
                Assert.AreEqual(AssetDatabase.AssetPathToGUID(cena.path), cena.guid.ToString(), cena.path);
            }
        }

        [Test]
        public void Cenas_MercadinhoUsaONivel_ECadaUmaUsaSoAPropriaPartida()
        {
            CollectionAssert.Contains(AssetDatabase.GetDependencies(MontadorDoMercadinho.CaminhoDaCena, true),
                MontadorDoMercadinho.CaminhoDoNivel);
            CollectionAssert.AreEqual(new[] { MontadorDoMercadinho.CaminhoDaPartida },
                PartidasDaCena(MontadorDoMercadinho.CaminhoDaCena));
            CollectionAssert.AreEqual(new[] { CaminhoDaPartidaDaArena }, PartidasDaCena(CenaDaArena));
        }

        private static IEnumerable<string> PartidasDaCena(string cena) => AssetDatabase.GetDependencies(cena, true)
            .Where(caminho => AssetDatabase.GetMainAssetTypeAtPath(caminho) == typeof(DefinicaoPartida));

        [Test]
        public void PartidaDoMercadinho_TresOndasDe150Segundos_SemFimAntecipado()
        {
            Assert.AreEqual(3, Partida.Parametros.QuantidadeDeOndas);
            Assert.AreEqual(150f, Partida.Parametros.DuracaoDaOnda);
            Assert.IsFalse(Partida.EncerrarAoColetarTudo, "a onda vai até o fim do tempo");
        }

        [Test]
        public void PartidaDoMercadinho_CadaOndaSoAcabaDepoisDe150Segundos()
        {
            var ciclo = new CicloDaPartida(Partida.Parametros);

            for (var onda = 1; onda <= 3; onda++)
            {
                Assert.AreEqual(onda, ciclo.Onda);
                Assert.AreEqual("2:30", CicloDaPartida.FormatarTempo(ciclo.TempoRestante), $"começo da onda {onda}");
                Assert.IsFalse(ciclo.Atualizar(149.5f), $"onda {onda} aos 149,5 s");
                Assert.IsTrue(ciclo.EmOnda, $"onda {onda} aos 149,5 s");
                Assert.IsTrue(ciclo.Atualizar(0.5f), $"onda {onda} aos 150 s");
                var esperado = onda == 1 ? EstadoDaPartida.LutaComChefe
                    : onda < 3 ? EstadoDaPartida.ChefeDaOnda : EstadoDaPartida.ChefeDaArena;
                Assert.AreEqual(esperado, ciclo.Estado, "luta com o chefe da onda 1 e, depois da apresentação, com o da arena");
                if (onda == 3)
                {
                    Assert.IsFalse(ciclo.AvancarApresentacao(2f), "a apresentação dura 2,1 s");
                    Assert.IsTrue(ciclo.AvancarApresentacao(0.2f), "a apresentação dura 2,1 s");
                    Assert.AreEqual(EstadoDaPartida.LutaComChefe, ciclo.Estado);
                }

                ciclo.DerrotarChefe();
            }

            Assert.AreEqual(EstadoDaPartida.Vitoria, ciclo.Estado);
        }

        [Test]
        public void PartidaDaArena_TresOndasDe120Segundos_ComOsItensDela()
        {
            var partida = PartidaDaArena;

            Assert.AreEqual(3, partida.Parametros.QuantidadeDeOndas);
            Assert.AreEqual(120f, partida.Parametros.DuracaoDaOnda);
            Assert.AreEqual(0.5f, partida.EsperaAntesDeContinuar);
            Assert.IsFalse(partida.EncerrarAoColetarTudo, "a onda vai até o fim do tempo");
            Assert.AreEqual(4, partida.CristaisDeExperienciaNaPrimeiraOnda);
            Assert.AreEqual("Cristal_Experiencia", partida.PrefabDeExperiencia.name);
            CollectionAssert.AreEqual(new[] { "Comida_Carne", "Comida_Peixe", "Comida_Peixe", "Comida_Coxa", "Comida_Coxa" },
                partida.ComidasPorOnda.Select(prefab => prefab.name));
            CollectionAssert.AreEqual(new[] { "Comida_Cafe", "Comida_Rosquinha" },
                partida.ItensDeHabilidade.Select(prefab => prefab.name));
            Assert.IsTrue(partida.ItemComImaLiberado == null, "o item de habilidade é sempre sorteado");
            Assert.AreEqual(8f, partida.LimiteDaArea);
            Assert.AreEqual(1.5f, partida.DistanciaMinima);
            Assert.AreEqual(0.8f, partida.AlturaDosItens);
        }

        [Test]
        public void Nivel_IgualAPlanta()
        {
            var planta = new PlantaDoMercadinho();
            var zonas = planta.AreasSemItensNovos;
            Assert.IsEmpty(Nivel.Vaos, "não há onde cair");
            Assert.IsEmpty(Nivel.AreasForaDoFimAntecipado);

            Iguais(planta.AreaDosItensNovos, Nivel.AreaDosItensNovos);
            Assert.AreEqual(PlantaDoMercadinho.FolgaDosItensNovos, Nivel.FolgaDosItensNovos);
            Assert.AreEqual(zonas.Count, Nivel.ZonasSemItensNovos.Count);
            for (var i = 0; i < zonas.Count; i++)
            {
                Iguais(zonas[i], Nivel.ZonasSemItensNovos[i]);
            }
        }

        [Test]
        public void Cena_SemVao_ComParedesEColunasIguaisAPlanta_EColisaoExata()
        {
            var planta = new PlantaDoMercadinho();
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var objetos = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<Transform>(true)).ToList();
                Assert.IsFalse(objetos.Any(objeto => objeto.name == "Vao" || objeto.name.StartsWith("BaseDaParede_")
                    || objeto.name.StartsWith("Mureta_Vao_")));
                Assert.AreEqual(planta.ParedesInternas.Count, objetos.Count(objeto => objeto.name.StartsWith("Mureta_Interna_")));
                for (var i = 0; i < planta.ParedesInternas.Count; i++)
                {
                    ColisaoIgual(planta.ParedesInternas[i], objetos.Single(objeto => objeto.name == $"Mureta_Interna_{i + 1}"));
                }

                ColisaoIgual(planta.ParedeDaPorta, objetos.Single(objeto => objeto.name == "Mureta_Porta"));
                Assert.AreEqual(planta.Contorno.Count, objetos.Count(objeto =>
                    System.Text.RegularExpressions.Regex.IsMatch(objeto.name, @"^Mureta_\d+$")));
                foreach (var coluna in planta.ColunasInternas)
                {
                    Assert.AreEqual(1, objetos.Count(objeto => objeto.name == "column" && objeto.parent.name == "Paredes"
                        && Vector3.Distance(objeto.position, new Vector3(coluna.x, 0f, coluna.y)) < 1e-3f), $"coluna em {coluna}");
                }

                Assert.AreEqual(78, objetos.Count(objeto => objeto.GetComponent<PrateleiraSecreta>() != null), "peças que derrubam itens");
                Assert.AreEqual(15, objetos.Count(objeto => objeto.name.StartsWith("Geladeiras_")
                    && objeto.GetComponent<PrateleiraSecreta>() != null), "geladeiras");
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        private static void ColisaoIgual(Retangulo esperado, Transform objeto)
        {
            var colisao = objeto.GetComponent<BoxCollider>();
            Assert.IsFalse(colisao.isTrigger, objeto.name);
            var altura = PlantaDoMercadinho.AlturaDaColisao;
            var tamanho = Vector3.Scale(colisao.size, colisao.transform.lossyScale);
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(esperado.Tamanho.x, altura, esperado.Tamanho.y), tamanho), 1e-3f, objeto.name);
            var centro = colisao.transform.TransformPoint(colisao.center);
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(esperado.Centro.x, altura * 0.5f, esperado.Centro.y), centro), 1e-3f, objeto.name);
        }

        [Test]
        public void Cena_PisoEmTodaAParteDeDentro_BrancoNoFundoENasTresAreas()
        {
            var planta = new PlantaDoMercadinho();
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var raizes = cena.GetRootGameObjects();
                var piso = raizes.SelectMany(raiz => raiz.GetComponentsInChildren<Transform>(true))
                    .Single(objeto => objeto.name == "Piso");
                var placas = piso.Cast<Transform>()
                    .ToDictionary(placa => Vector2Int.FloorToInt(new Vector2(placa.localPosition.x, placa.localPosition.z)));
                var esperadas = planta.PlacasDoPiso().ToDictionary(placa => Vector2Int.FloorToInt(placa.Centro));
                CollectionAssert.AreEquivalent(esperadas.Keys, placas.Keys, "as placas da planta, sem buracos");

                var semiplanos = planta.SemiplanosDoPiso;
                var cortadas = 0;
                foreach (var celula in placas.Keys)
                {
                    var esperada = esperadas[celula];
                    var placa = placas[celula];
                    Assert.AreEqual(esperada.Branca ? "floor" : "floor-wood", placa.name, $"{esperada.Centro}");
                    var filtro = placa.GetComponentInChildren<MeshFilter>();
                    if (esperada.Situacao == CorteDoPiso.Situacao.Inteira)
                    {
                        Assert.AreEqual(placa.name, filtro.sharedMesh.name, $"{esperada.Centro}: malha da Kenney");
                        continue;
                    }

                    // A placa cortada vai até o meio da parede, com a área da placa da planta cortada.
                    cortadas++;
                    var malha = filtro.sharedMesh;
                    Assert.AreEqual(placa.name + "_cortada", malha.name, $"{esperada.Centro}");
                    var naPlanta = malha.vertices
                        .Select(vertice => piso.InverseTransformPoint(filtro.transform.TransformPoint(vertice)))
                        .Select(vertice => new Vector2(vertice.x, vertice.z)).ToList();
                    foreach (var vertice in naPlanta)
                    {
                        Assert.That(semiplanos.Max(semiplano => semiplano.AlemDoPiso(vertice)), Is.LessThanOrEqualTo(1e-3f),
                            $"{esperada.Centro}: {vertice}");
                    }

                    var quadrado = new CorteDoPiso.Malha(
                        new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) },
                        Enumerable.Repeat(Vector3.up, 4).ToArray(), new Vector4[0], new Vector2[4], new[] { 0, 1, 2, 0, 2, 3 });
                    var esperadaCortada = CorteDoPiso.Cortar(quadrado,
                        vertice => esperada.Centro + new Vector2(vertice.x, vertice.z), semiplanos);
                    var area = AreaNoChao(naPlanta, malha.triangles);
                    Assert.AreEqual(AreaNoChao(esperadaCortada.Posicoes.Select(p => esperada.Centro + new Vector2(p.x, p.z)).ToList(),
                        esperadaCortada.Triangulos), area, 1e-3f, $"{esperada.Centro}: área");
                    Assert.That(area, Is.GreaterThan(0f).And.LessThan(1f), $"{esperada.Centro}: área");
                }

                Assert.AreEqual(esperadas.Values.Count(placa => placa.Situacao == CorteDoPiso.Situacao.Cortada), cortadas);

                var chao = raizes.SelectMany(raiz => raiz.GetComponentsInChildren<BoxCollider>(true)).Single(c => c.name == "Chao");
                var metade = chao.size * 0.5f;
                foreach (var canto in planta.Contorno)
                {
                    var local = chao.transform.InverseTransformPoint(new Vector3(canto.x, 0f, canto.y)) - chao.center;
                    Assert.LessOrEqual(Mathf.Abs(local.x), metade.x + 1e-3f, $"{canto}");
                    Assert.LessOrEqual(Mathf.Abs(local.z), metade.z + 1e-3f, $"{canto}");
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Cena_MoveisIguaisAPlanta_ComODesenhoDentroDaColisao_SemDerrubarItens()
        {
            var planta = new PlantaDoMercadinho();
            var moveis = MontadorDoMercadinho.MoveisDasAreas(planta);
            Assert.AreEqual(11, moveis.Count);
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var grupo = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<Transform>(true))
                    .Single(objeto => objeto.name == "Moveis");
                CollectionAssert.AreEquivalent(moveis.Select(movel => movel.Nome), grupo.Cast<Transform>().Select(objeto => objeto.name));
                Assert.AreEqual(moveis.Count, grupo.GetComponentsInChildren<Collider>(true).Length, "só uma colisão por móvel");
                Assert.IsEmpty(grupo.GetComponentsInChildren<PrateleiraSecreta>(true));
                foreach (var (nome, area, modelos) in moveis)
                {
                    var movel = grupo.Find(nome);
                    ColisaoIgual(area, movel);
                    Assert.AreEqual(modelos.Count, movel.childCount, nome);
                    for (var i = 0; i < modelos.Count; i++)
                    {
                        var modelo = movel.GetChild(i);
                        var arquivo = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(modelo.GetChild(0).gameObject);
                        Assert.AreEqual(modelos[i].Caminho, arquivo, nome);
                        var desenho = Desenho(modelo);
                        if (modelos[i].AteOTopoDaParede)
                        {
                            Assert.AreEqual(MontadorDoMercadinho.AlturaDoDesenhoDaParede, desenho.max.y, 1e-3f,
                                $"{nome}: topo do modelo {i}");
                            Assert.That(desenho.min.y, Is.GreaterThan(0f), $"{nome}: modelo {i} fora do chão");
                        }
                        else
                        {
                            Assert.AreEqual(modelos[i].Altura, desenho.min.y, 1e-3f, $"{nome}: altura do modelo {i}");
                        }

                        Assert.That(desenho.min.x, Is.GreaterThanOrEqualTo(area.Minimo.x - 2e-3f), $"{nome}: modelo {i}");
                        Assert.That(desenho.max.x, Is.LessThanOrEqualTo(area.Maximo.x + 2e-3f), $"{nome}: modelo {i}");
                        Assert.That(desenho.min.z, Is.GreaterThanOrEqualTo(area.Minimo.y - 2e-3f), $"{nome}: modelo {i}");
                        Assert.That(desenho.max.z, Is.LessThanOrEqualTo(area.Maximo.y + 2e-3f), $"{nome}: modelo {i}");
                        if (i == 0)
                        {
                            Assert.AreEqual(0f, modelos[i].Altura, $"{nome}: o primeiro fica no chão");
                            Assert.AreEqual(area.Tamanho.x, desenho.size.x, 2e-3f, $"{nome}: largura em x");
                            Assert.AreEqual(area.Tamanho.y, desenho.size.z, 2e-3f, $"{nome}: largura em z");
                        }

                        if (modelos[i].NaParede)
                        {
                            Assert.AreEqual(PlantaDoMercadinho.ZDaParedeNorte, desenho.max.z, 1e-3f, $"{nome}: encostado na parede");
                        }
                    }
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Cena_EspelhoDoBanheiro_ComOMesmoTamanho_DoTopoDaParedeParaBaixo()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var objetos = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<Transform>(true)).ToList();
                var paredes = objetos.Where(objeto => objeto.name == "wall").Select(objeto => objeto.GetComponent<MeshRenderer>())
                    .ToList();
                Assert.That(paredes, Is.Not.Empty);
                foreach (var parede in paredes)
                {
                    Assert.AreEqual(MontadorDoMercadinho.AlturaDoDesenhoDaParede, parede.bounds.max.y, 1e-3f, "topo da parede");
                }

                var espelho = Desenho(objetos.Single(objeto => objeto.name == "Modelo_bathroomMirror"));
                var pia = Desenho(objetos.Single(objeto => objeto.name == "Modelo_bathroomSink"));
                var modelo = MontadorDoMercadinho.MoveisDasAreas(new PlantaDoMercadinho()).SelectMany(movel => movel.Modelos)
                    .Single(m => m.Caminho.EndsWith("/bathroomMirror.fbx"));
                Assert.IsTrue(modelo.AteOTopoDaParede);
                var temporario = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(modelo.Caminho));
                try
                {
                    var tamanho = Desenho(temporario.transform).size.y * modelo.Escala;
                    Assert.AreEqual(tamanho, espelho.size.y, 1e-3f, "mesmo tamanho");
                }
                finally
                {
                    Object.DestroyImmediate(temporario);
                }

                Assert.AreEqual(MontadorDoMercadinho.AlturaDoDesenhoDaParede, espelho.max.y, 1e-3f, "até o topo da parede");
                Assert.That(espelho.min.y, Is.LessThan(pia.max.y), "a parte de baixo fica atrás da pia");
                Assert.AreEqual(PlantaDoMercadinho.ZDaParedeNorte, espelho.max.z, 1e-3f, "encostado na parede");
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        /// <summary>Área vista de cima, somando os triângulos.</summary>
        private static float AreaNoChao(IReadOnlyList<Vector2> pontos, IReadOnlyList<int> triangulos)
        {
            var area = 0f;
            for (var t = 0; t < triangulos.Count; t += 3)
            {
                var a = pontos[triangulos[t]];
                var b = pontos[triangulos[t + 1]];
                var c = pontos[triangulos[t + 2]];
                area += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) * 0.5f;
            }

            return area;
        }

        private static Bounds Desenho(Transform modelo)
        {
            var desenhos = modelo.GetComponentsInChildren<MeshRenderer>();
            var caixa = desenhos[0].bounds;
            foreach (var desenho in desenhos)
            {
                caixa.Encapsulate(desenho.bounds);
            }

            return caixa;
        }

        [Test]
        public void Cena_ParedesPecasECarrinhosComColisaoAlta_EItensSaindoDoAltoDaPeca()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                // Menos o chão, que é baixo.
                var colisoes = cena.GetRootGameObjects().SelectMany(raiz => raiz.GetComponentsInChildren<BoxCollider>(true))
                    .Where(colisao => !colisao.isTrigger && colisao.name != "Chao").ToList();
                Assert.AreEqual(117, colisoes.Count);
                Assert.AreEqual(6, colisoes.Count(colisao => colisao.GetComponent<CarrinhoVaiEVem>() != null), "carrinhos");
                foreach (var colisao in colisoes)
                {
                    var nome = colisao.name;
                    Assert.AreEqual(PlantaDoMercadinho.AlturaDaColisao, colisao.size.y * colisao.transform.lossyScale.y, 1e-3f, nome);
                    var embaixo = colisao.center - Vector3.up * (colisao.size.y * 0.5f);
                    Assert.AreEqual(0f, colisao.transform.TransformPoint(embaixo).y, 1e-3f, $"{nome}: apoiada no chão");
                    var peca = colisao.GetComponent<PrateleiraSecreta>();
                    if (peca != null)
                    {
                        Assert.That(new SerializedObject(peca).FindProperty("alturaDaPeca").floatValue, Is.InRange(1f, 1.7f), nome);
                    }
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Cena_ReaparecimentoDosFaxineiros_NoNivel_ComACameraEOGrupoVazio()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var raizes = cena.GetRootGameObjects();
                var nivel = raizes.Single(raiz => raiz.name == "Nivel");
                var reaparecimento = nivel.GetComponent<ReaparecimentoDosFaxineiros>();
                Assert.IsNotNull(reaparecimento);
                var serializado = new SerializedObject(reaparecimento);
                Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoReaparecimento>(MontadorDoMercadinho.CaminhoDoReaparecimento),
                    serializado.FindProperty("definicao").objectReferenceValue);
                var camera = (Camera)serializado.FindProperty("cameraDoJogo").objectReferenceValue;
                Assert.IsNotNull(camera);
                Assert.AreEqual("Main Camera", camera.name);
                var grupo = (Transform)serializado.FindProperty("grupo").objectReferenceValue;
                Assert.AreEqual(nivel.transform.Find("Faxineiros"), grupo);
                Assert.AreEqual(0, grupo.childCount, "os faxineiros só entram em jogo");
                Assert.AreEqual(1, raizes.Sum(raiz => raiz.GetComponentsInChildren<ReaparecimentoDosFaxineiros>(true).Length));
                Assert.AreEqual(0, raizes.Sum(raiz => raiz.GetComponentsInChildren<Faxineiro>(true).Length));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void Cena_SangueNoChao_NoNivel_CobreOsLimitesDaCamera_SemSombra_ComManchas_ELigadoAoJogador()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                var raizes = cena.GetRootGameObjects();
                var nivel = raizes.Single(raiz => raiz.name == "Nivel");
                var objeto = nivel.transform.Find("Sangue");
                Assert.IsNotNull(objeto);
                var sangue = objeto.GetComponent<SangueNoChao>();
                Assert.IsNotNull(sangue);
                Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoSangue>(MontadorDoMercadinho.CaminhoDoSangue),
                    new SerializedObject(sangue).FindProperty("definicao").objectReferenceValue);
                var planta = new PlantaDoMercadinho();
                Assert.AreEqual(planta.LimitesDaCamera.Centro, sangue.Area.Centro);
                Assert.AreEqual(planta.LimitesDaCamera.Tamanho, sangue.Area.Tamanho);
                Assert.AreEqual(MontadorDoMercadinho.AlturaDoSangue, sangue.Altura);
                var desenho = objeto.GetComponent<MeshRenderer>();
                Assert.AreEqual(MontagemDeTeste.Asset<Material>(MontadorDoMercadinho.CaminhoDoMaterialDoSangue), desenho.sharedMaterial);
                Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off, desenho.shadowCastingMode);
                Assert.IsTrue(desenho.receiveShadows);
                Assert.IsFalse(desenho.enabled, "só aparece com poças");
                Assert.AreEqual(1, raizes.Sum(raiz => raiz.GetComponentsInChildren<SangueNoChao>(true).Length));

                var doJogador = raizes.Single(raiz => raiz.name == "Jogador").GetComponent<SangueDoJogador>();
                Assert.IsNotNull(doJogador, "o Carniça sente o sangue");
                Assert.AreEqual(sangue, doJogador.Sangue);
                Assert.AreEqual(1, raizes.Sum(raiz => raiz.GetComponentsInChildren<SangueDoJogador>(true).Length));

                var manchas = nivel.transform.Find("Manchas");
                Assert.IsNotNull(manchas, "as manchas das paredes");
                var marcas = manchas.GetComponent<MarcasDeSangue>();
                Assert.IsNotNull(marcas);
                var serializadas = new SerializedObject(marcas);
                Assert.AreEqual(MontagemDeTeste.Asset<DefinicaoSangue>(MontadorDoMercadinho.CaminhoDoSangue),
                    serializadas.FindProperty("definicao").objectReferenceValue);
                Assert.AreEqual(MontagemDeTeste.Asset<Material>(MontadorDoMercadinho.CaminhoDoMaterialDaMancha),
                    serializadas.FindProperty("material").objectReferenceValue);
                Assert.AreEqual(0, manchas.childCount, "sem manchas na cena");
                Assert.AreEqual(marcas, doJogador.Marcas);
                Assert.AreEqual(1, raizes.Sum(raiz => raiz.GetComponentsInChildren<MarcasDeSangue>(true).Length));
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        [Test]
        public void ItensNovos_CabemOsDasOndas2E3_MesmoSemColetarNada()
        {
            // Pior caso: no chão, os itens que a cena já tem e todos os da onda 2.
            var planta = new PlantaDoMercadinho();
            var inicio = planta.Inicio;
            var daCena = ItensDaCena();
            Assert.AreEqual(21, daCena.Count);
            Assert.AreEqual(9, daCena.Count(p => p.y < PlantaDoMercadinho.ZDaParedeDaPorta), "no salão");
            Assert.AreEqual(1, daCena.Count(planta.AreaDosFuncionarios.Contem), "o café, na área dos funcionários");
            Assert.AreEqual(11, daCena.Count(planta.Fundo.Contem), "a rosquinha e os 10 cristais, no fundo");
            var menores = new[] { planta.Banheiro, planta.Limpeza };
            var nasMenores = new int[menores.Length];
            var semEspaco = 0;
            for (var semente = 0; semente < 200; semente++)
            {
                var sorteio = new Random(semente);
                var onda2 = Sortear(14, inicio, daCena, sorteio);
                var onda3 = Sortear(22, inicio, daCena.Concat(onda2).ToList(), sorteio);
                semEspaco += 14 - onda2.Count + 22 - onda3.Count;
                foreach (var p in onda2.Concat(onda3))
                {
                    Assert.IsTrue(PodeFicarEm(p), $"semente {semente}: {p}");
                    Assert.IsFalse(planta.Fundo.Contem(p), $"semente {semente}: {p} no fundo");
                    for (var i = 0; i < menores.Length; i++)
                    {
                        if (menores[i].Contem(p)) nasMenores[i]++;
                    }
                }
            }

            Assert.AreEqual(0, semEspaco, "itens que não couberam em 200 sorteios");
            for (var i = 0; i < menores.Length; i++)
            {
                Assert.Greater(nasMenores[i], 0, $"itens na área em {menores[i].Centro}");
            }
        }

        [Test]
        public void ItensNovos_NaAreaDosFuncionarios_SoDepoisDeColetarOCafe()
        {
            // Todo ponto livre da área fica a menos de 1,5 m (a distância mínima) do café da cena.
            var planta = new PlantaDoMercadinho();
            var daCena = ItensDaCena();
            var semOCafe = daCena.Where(p => !planta.AreaDosFuncionarios.Contem(p)).ToList();
            Assert.AreEqual(daCena.Count - 1, semOCafe.Count, "só o café fica na área");
            var comCafe = 0;
            var semCafe = 0;
            for (var semente = 0; semente < 200; semente++)
            {
                comCafe += Sortear(22, planta.Inicio, daCena, new Random(semente)).Count(planta.AreaDosFuncionarios.Contem);
                semCafe += Sortear(22, planta.Inicio, semOCafe, new Random(semente)).Count(planta.AreaDosFuncionarios.Contem);
            }

            Assert.AreEqual(0, comCafe, "com o café no lugar");
            Assert.Greater(semCafe, 0, "depois de coletar o café");
        }

        [Test]
        public void CarneEstragada_PodeCairNasTresAreas_MasNaoNoFundoNemNasPortasDasSalas()
        {
            var planta = new PlantaDoMercadinho();
            var zPorta = PlantaDoMercadinho.ZDoFundo + PlantaDoMercadinho.EspessuraDaParede * 0.5f;

            foreach (var area in new[] { planta.AreaDosFuncionarios, planta.Banheiro, planta.Limpeza })
            {
                Assert.IsTrue(SorteioDeDrop.LocalPermitido(area.Centro, Nivel.ZonasSemItensNovos), $"{area.Centro}");
            }

            foreach (var ponto in new[]
                     {
                         planta.Fundo.Centro,
                         new Vector2((planta.PortaDoBanheiro.x + planta.PortaDoBanheiro.y) * 0.5f, zPorta),
                         new Vector2((planta.PortaDaLimpeza.x + planta.PortaDaLimpeza.y) * 0.5f, zPorta),
                     })
            {
                Assert.IsFalse(SorteioDeDrop.LocalPermitido(ponto, Nivel.ZonasSemItensNovos), $"{ponto}");
            }
        }

        [TestCase(2, 14)]
        [TestCase(3, 22)]
        public void ColocarItensDaOnda_ComNivel_UsaAAreaEAFolgaDele(int onda, int esperado)
        {
            var itens = ColocarItens(Nivel, onda);

            Assert.AreEqual(esperado, itens.Count);
            foreach (var p in itens)
            {
                Assert.IsTrue(PodeFicarEm(p), $"{p}");
            }
        }

        [Test]
        public void ColocarItensDaOnda_SemNivelOuSemAreaPropria_UsaOLimiteDaPartida()
        {
            var semArea = ScriptableObject.CreateInstance<DefinicaoNivel>();
            try
            {
                foreach (var nivel in new[] { null, semArea })
                {
                    var itens = ColocarItens(nivel, 3, PartidaDaArena);

                    Assert.AreEqual(22, itens.Count);
                    foreach (var p in itens)
                    {
                        Assert.That(Mathf.Abs(p.x), Is.LessThanOrEqualTo(PartidaDaArena.LimiteDaArea), $"{p}");
                        Assert.That(Mathf.Abs(p.y), Is.LessThanOrEqualTo(PartidaDaArena.LimiteDaArea), $"{p}");
                    }
                }
            }
            finally
            {
                Object.DestroyImmediate(semArea);
            }
        }

        [Test]
        public void PartidaDoMercadinho_SorteiaCafeOuRosquinha_ETrazCafeComOFaroLiberado()
        {
            CollectionAssert.AreEqual(new[] { "Comida_Cafe", "Comida_Rosquinha" },
                Partida.ItensDeHabilidade.Select(prefab => prefab.name));
            Assert.AreSame(Partida.ItensDeHabilidade[0], Partida.ItemComImaLiberado);
        }

        [Test]
        public void ItemDeHabilidade_NoMercadinho_ComOFaroLiberado_ESempreCafe([Values(2, 3)] int onda)
        {
            CollectionAssert.AreEquivalent(new[] { "Comida_Cafe" },
                ItensDeHabilidadeSorteados(Nivel, Partida, onda, Faro.Liberado));
        }

        [Test]
        public void ItemDeHabilidade_NoMercadinho_SemOFaro_ContinuaSorteado(
            [Values(2, 3)] int onda, [Values(Faro.Bloqueado, Faro.SemComponente)] Faro faro)
        {
            CollectionAssert.AreEquivalent(new[] { "Comida_Cafe", "Comida_Rosquinha" },
                ItensDeHabilidadeSorteados(Nivel, Partida, onda, faro));
        }

        [Test]
        public void ItemDeHabilidade_NaArena_ComOFaroLiberado_ContinuaSorteado([Values(2, 3)] int onda)
        {
            CollectionAssert.AreEquivalent(new[] { "Comida_Cafe", "Comida_Rosquinha" },
                ItensDeHabilidadeSorteados(null, PartidaDaArena, onda, Faro.Liberado));
        }

        /// <summary>
        /// Coloca os itens da onda com 20 sorteios diferentes e devolve os itens de habilidade que apareceram, sem
        /// repetir. Confere, em cada sorteio, que só entrou um e que as comidas e os cristais não mudaram.
        /// </summary>
        private static HashSet<string> ItensDeHabilidadeSorteados(DefinicaoNivel nivel, DefinicaoPartida definicao, int onda, Faro faro)
        {
            var opcoes = definicao.ItensDeHabilidade.Select(prefab => prefab.name).ToList();
            var outros = definicao.ComidasPorOnda.Select(prefab => prefab.name).Concat(
                Enumerable.Repeat(definicao.PrefabDeExperiencia.name, onda == 2 ? 8 : 16)).ToList();
            var vistos = new HashSet<string>();
            for (var semente = 0; semente < 20; semente++)
            {
                var nomes = ColocarItens(nivel, onda, definicao, item => item.name.Replace("(Clone)", string.Empty),
                    faro, new Random(semente));
                Assert.AreEqual(1, nomes.Count(opcoes.Contains), $"semente {semente}");
                CollectionAssert.AreEquivalent(outros, nomes.Where(nome => !opcoes.Contains(nome)), $"semente {semente}");
                vistos.Add(nomes.First(opcoes.Contains));
            }

            return vistos;
        }

        /// <summary>Posições dos itens que a cena já tem, lidas sem abrir a cena na Editor.</summary>
        private static List<Vector2> ItensDaCena()
        {
            var cena = EditorSceneManager.OpenPreviewScene(MontadorDoMercadinho.CaminhoDaCena);
            try
            {
                return cena.GetRootGameObjects()
                    .SelectMany(raiz => raiz.GetComponentsInChildren<CristalColetavel>())
                    .Select(item => new Vector2(item.transform.position.x, item.transform.position.z))
                    .ToList();
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
            }
        }

        private static bool PodeFicarEm(Vector2 ponto) =>
            Nivel.AreaDosItensNovos.Contem(ponto) &&
            Nivel.ZonasSemItensNovos.All(zona => zona.DistanciaAte(ponto) >= PlantaDoMercadinho.FolgaDosItensNovos);

        private static List<Vector2> Sortear(int quantidade, Vector2 jogador, IReadOnlyList<Vector2> ocupadas, Random sorteio) =>
            GeradorDePosicoes.Gerar(quantidade, Nivel.AreaDosItensNovos, jogador, ocupadas, Partida.DistanciaMinima, sorteio,
                GeradorDePosicoes.TentativasNaAreaDoNivel, proibidas: Nivel.ZonasSemItensNovos, folga: Nivel.FolgaDosItensNovos);

        private static void Iguais(Retangulo esperado, Retangulo atual)
        {
            Assert.That(Vector2.Distance(esperado.Centro, atual.Centro), Is.LessThan(0.0001f), $"centro {atual.Centro}");
            Assert.That(Vector2.Distance(esperado.Tamanho, atual.Tamanho), Is.LessThan(0.0001f), $"tamanho {atual.Tamanho}");
        }

        /// <summary>
        /// Coloca os itens novos da onda, como o jogo faz, e devolve as posições deles no chão. Sem
        /// <paramref name="definicao"/>, usa a partida do Mercadinho.
        /// </summary>
        private static List<Vector2> ColocarItens(DefinicaoNivel nivel, int onda, DefinicaoPartida definicao = null) =>
            ColocarItens(nivel, onda, definicao != null ? definicao : Partida,
                item => new Vector2(item.position.x, item.position.z), Faro.SemComponente, new Random());

        /// <summary>Coloca os itens novos da onda, como o jogo faz, e devolve o que <paramref name="ler"/> lê de cada um.</summary>
        private static List<T> ColocarItens<T>(DefinicaoNivel nivel, int onda, DefinicaoPartida definicao,
            Func<Transform, T> ler, Faro faro, Random sorteio)
        {
            var objeto = new GameObject("PartidaDeTeste");
            var grupo = new GameObject("ItensDeTeste");
            var jogador = new GameObject("JogadorDeTeste");
            try
            {
                jogador.transform.position = MontagemDeTeste.Origem;
                if (faro != Faro.SemComponente)
                {
                    // Entre as ondas, o jogo desliga o ímã. A regra usa o estado dele.
                    var ima = jogador.AddComponent<ImaDoJogador>();
                    ima.enabled = false;
                    if (faro == Faro.Liberado)
                    {
                        ima.Liberar();
                    }
                }

                var partida = objeto.AddComponent<ControladorDaPartida>();
                MontagemDeTeste.Definir(partida, "_sorteio", sorteio);
                MontagemDeTeste.Ligar(partida, "definicao", definicao);
                MontagemDeTeste.Ligar(partida, "jogador", jogador);
                MontagemDeTeste.Ligar(partida, "grupoDeItens", grupo.transform);
                MontagemDeTeste.Ligar(partida, "nivel", nivel);
                MontagemDeTeste.Chamar(partida, "ColocarItensDaOnda", onda);
                return grupo.transform.Cast<Transform>().Select(ler).ToList();
            }
            finally
            {
                Object.DestroyImmediate(objeto);
                Object.DestroyImmediate(grupo);
                Object.DestroyImmediate(jogador);
            }
        }
    }
}
