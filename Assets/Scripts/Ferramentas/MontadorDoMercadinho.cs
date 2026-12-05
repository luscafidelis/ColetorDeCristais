#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Enquadramento;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Inimigos;
using ColetorDeCristais.Interface;
using ColetorDeCristais.Nivel;
using ColetorDeCristais.Partida;
using ColetorDeCristais.Sangue;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Ferramenta só da Editor (não entra no build): monta a cena <c>Mercadinho</c> a partir da
    /// <see cref="PlantaDoMercadinho"/>.
    /// </summary>
    /// <remarks>
    /// <para>Remonta a cena, que precisa existir com os objetos do jogo (jogador, partida, câmera, HUD): refaz as
    /// paredes, o piso, as peças, os móveis, os carrinhos, os itens, a posição do jogador, a do chefe e a câmera, e grava
    /// a <see cref="DefinicaoNivel"/> <c>Mercadinho</c> com as áreas e os limites da câmera. O nível não tem vãos. A partida
    /// (3 ondas), a câmera, a experiência, as ofertas, os avisos de itens, a pausa, a barreira de gelo, o reaparecimento
    /// dos faxineiros e o sangue do chão também são ligados aqui, sem duplicar os componentes nas próximas montagens.</para>
    /// <para>No fim, gera a malha de navegação do chefe da arena (<see cref="ConfigurarNavegacao"/>).</para>
    /// <para>Os cartazes das paredes (<see cref="CartazDeParede"/>) vêm de <see cref="CartazesDasParedes"/>, que liga os
    /// lugares da planta às ofertas de cada parede. Eles só são desenhados em Play Mode.</para>
    /// <para>As fileiras que derrubam itens viram uma peça por modelo, cada uma com a colisão, a
    /// <see cref="PrateleiraSecreta"/> e a lista de itens dela (<see cref="ItensDasPecas"/>). As gôndolas usam a lista do
    /// nível, e os caixas, os chicletes e os displays não derrubam nada.</para>
    /// <para>Os móveis da área dos funcionários, do banheiro e da limpeza (<see cref="MoveisDasAreas"/>) têm colisão e
    /// não derrubam itens. O que fica em cima deles, ou na parede, é só desenho.</para>
    /// <para>Rode com a Editor aberta e fora do Play Mode (abre o Mercadinho; outra cena aberta não pode ter
    /// alterações sem salvar): <c>ColetorDeCristais.Ferramentas.MontadorDoMercadinho.Montar(2.1f);</c>. O número é a largura
    /// dos corredores, em metros.</para>
    /// </remarks>
    public static class MontadorDoMercadinho
    {
        /// <summary>Caminho da cena.</summary>
        public const string CaminhoDaCena = "Assets/Scenes/Mercadinho.unity";

        /// <summary>Caminho do asset de nível da cena.</summary>
        public const string CaminhoDoNivel = "Assets/Dados/Nivel/Mercadinho.asset";

        /// <summary>Caminho da partida da cena (3 ondas). A Arena usa outra, a <c>Partida</c>.</summary>
        public const string CaminhoDaPartida = "Assets/Dados/Partida/PartidaDoMercadinho.asset";

        /// <summary>
        /// Distância do topo da tela até o cronômetro, em pixels de referência. Fica mais alta que o padrão da
        /// <see cref="HudDaPartida"/> para cobrir menos os cartazes das paredes.
        /// </summary>
        public const float DistanciaDoCronometroAoTopo = 8f;

        /// <summary>Altura do desenho das paredes: o modelo <c>wall</c> da Kenney, sem escala em Y.</summary>
        public const float AlturaDoDesenhoDaParede = 1f;

        /// <summary>Caminho dos valores da câmera da cena.</summary>
        public const string CaminhoDaCamera = "Assets/Dados/Camera/Mercadinho.asset";

        /// <summary>Asset com os valores do reaparecimento dos faxineiros.</summary>
        public const string CaminhoDoReaparecimento = "Assets/Dados/Inimigos/ReaparecimentoDosFaxineiros.asset";

        /// <summary>Asset com os valores do sangue (poças do chão).</summary>
        public const string CaminhoDoSangue = "Assets/Dados/Sangue/Sangue.asset";

        /// <summary>Material do sangue do chão (shader <c>ColetorDeCristais/SangueNoChao</c>).</summary>
        public const string CaminhoDoMaterialDoSangue = "Assets/Materiais/SangueNoChao.mat";

        /// <summary>Material das manchas de sangue nas paredes e nos móveis (shader <c>ColetorDeCristais/ManchaDeSangue</c>).</summary>
        public const string CaminhoDoMaterialDaMancha = "Assets/Materiais/ManchaDeSangue.mat";

        /// <summary>Prefab do chefe da arena: a cápsula dele dá o raio e a altura da malha de navegação.</summary>
        public const string CaminhoDoChefeDaArena = "Assets/Prefabs/ChefeTutorial.prefab";

        /// <summary>Asset com os dados da malha de navegação do chefe da arena.</summary>
        public const string CaminhoDaNavegacao = "Assets/Dados/Nivel/NavegacaoDoMercadinho.asset";

        /// <summary>Os objetos da cena que entram na malha de navegação: o que não se move.</summary>
        public static readonly IReadOnlyList<string> GeometriaDaNavegacao = new[]
        {
            "Mercado", "Nivel/Prateleiras", "Nivel/Pecas", "Nivel/Moveis",
        };

        /// <summary>
        /// Lado das células da malha de navegação, em metros: fino o bastante para a cápsula passar pelas portas do
        /// banheiro e da limpeza com a <see cref="MargemDaNavegacao"/>.
        /// </summary>
        public const float CelulaDaNavegacao = 0.03f;

        /// <summary>
        /// Quanto a malha soma ao raio do chefe, em metros. A borda da malha chega até cerca de 10 cm mais perto das peças
        /// que o raio do agente; a margem mantém a cápsula inteira fora delas.
        /// </summary>
        public const float MargemDaNavegacao = 0.1f;

        /// <summary>Altura do plano do sangue: 1 cm acima do piso, que fica em y = 0.</summary>
        public const float AlturaDoSangue = 0.01f;

        /// <summary>Ofertas dos cartazes da parede nordeste (nomes dos assets), de oeste para leste.</summary>
        public static readonly IReadOnlyList<string> OfertasDaParedeNordeste = new[] { "OpcaoCarne", "OpcaoCoxa" };

        /// <summary>Ofertas dos cartazes da parede norte do fundo, de oeste para leste.</summary>
        public static readonly IReadOnlyList<string> OfertasDaParedeNorte = new[]
        {
            "OpcaoCafe", "OpcaoRosquinha", "OpcaoRefrigerante", "OpcaoPao", "OpcaoPeixe",
        };

        /// <summary>Oferta do cartaz da parede leste do fundo.</summary>
        public static readonly IReadOnlyList<string> OfertasDaParedeLeste = new[] { "OpcaoCarne" };

        /// <summary>Ofertas dos cartazes da parede a oeste da entrada do fundo, de oeste para leste.</summary>
        public static readonly IReadOnlyList<string> OfertasDaEntradaDoFundo = new[] { "OpcaoPeixe", "OpcaoPao" };

        private const string PastaDosPrefabs = "Assets/Prefabs/";
        private const string PastaDaEvolucao = "Assets/Dados/Evolucao/";
        private const string CaminhoDaEntrada = "Assets/InputSystem_Actions.inputactions";
        private const string PastaDoKit = "Assets/Terceiros/Kenney/MiniShop/";
        private const string PastaDosMoveis = "Assets/Terceiros/Kenney/FurnitureKit/";
        private const string CaminhoDaEvolucao = "Assets/Dados/Evolucao/Evolucao.asset";
        private const string CaminhoDaBarreira = "Assets/Dados/Corpo/Barreira.asset";
        private const string CaminhoDaFonte = "Assets/Terceiros/EduardoRamalho/OfertaDoDia/Oferta-do-Dia.ttf";
        private const float EspessuraDaParede = PlantaDoMercadinho.EspessuraDaParede;
        private const float AlturaDosItens = 0.8f;
        private const float AlturaDaGondola = 1.42f;

        private static readonly float[] FasesDosCarrinhos = { 0f, 1f / 3f, 0.5f, 2f / 3f, 1f / 6f, 5f / 6f };

        // Os modelos dos móveis, na ordem das listas da planta. Sem giro, a frente fica para o sul nos do Furniture Kit e
        // para o norte nos do Mini Shop. Na parede oeste (giro 270), a frente fica para o leste.
        private static readonly (string Nome, ModeloDoMovel[] Modelos)[] MoveisDosFuncionarios =
        {
            ("Armario", new[]
            {
                new ModeloDoMovel(PastaDosMoveis + "kitchenCabinet", 0.2f, 270f),
                new ModeloDoMovel(PastaDosMoveis + "kitchenCoffeeMachine", 0.2f, 270f, 0.9f),
            }),
            ("Cabideiro", new[] { new ModeloDoMovel(PastaDosMoveis + "coatRackStanding", 0.2f, 270f) }),
            ("CaixasDePapelao", new[]
            {
                new ModeloDoMovel(PastaDosMoveis + "cardboardBoxClosed", 0.2f, 270f),
                new ModeloDoMovel(PastaDosMoveis + "cardboardBoxClosed", 0.16f, 285f, 0.562f),
            }),
        };

        private static readonly (string Nome, ModeloDoMovel[] Modelos)[] MoveisDoBanheiro =
        {
            ("Vaso_1", new[] { new ModeloDoMovel(PastaDosMoveis + "toilet", 0.17f, 0f) }),
            ("Vaso_2", new[] { new ModeloDoMovel(PastaDosMoveis + "toilet", 0.17f, 0f) }),
            ("Pia", new[]
            {
                new ModeloDoMovel(PastaDosMoveis + "bathroomSink", 0.14f, 0f),
                new ModeloDoMovel(PastaDosMoveis + "bathroomMirror", 0.14f, 0f, naParede: true, ateOTopoDaParede: true),
            }),
            ("Lixeira", new[] { new ModeloDoMovel(PastaDosMoveis + "trashcan", 0.13f, 0f) }),
        };

        private static readonly (string Nome, ModeloDoMovel[] Modelos)[] MoveisDaLimpeza =
        {
            ("Lavadora", new[] { new ModeloDoMovel(PastaDosMoveis + "washer", 0.2f, 0f) }),
            ("Secadora", new[]
            {
                new ModeloDoMovel(PastaDosMoveis + "dryer", 0.2f, 0f),
                new ModeloDoMovel(PastaDosMoveis + "cardboardBoxClosed", 0.2f, 0f, 0.94f),
            }),
            ("Estante", new[] { new ModeloDoMovel(PastaDoKit + "shelf-boxes", 1f, 180f) }),
            ("CarrinhoDeCarga", new[] { new ModeloDoMovel(PastaDoKit + "hand-truck", 1f, 180f) }),
        };

        /// <summary>
        /// Um modelo de um móvel. Só o primeiro modelo de cada móvel fica no chão e define a colisão; os outros são só
        /// desenho.
        /// </summary>
        public readonly struct ModeloDoMovel
        {
            /// <summary>Cria o modelo.</summary>
            /// <param name="caminho">Caminho do modelo, sem a extensão.</param>
            /// <param name="escala">Escala, além da que o modelo já tem.</param>
            /// <param name="giro">Giro em Y, em graus, além do que o modelo já tem.</param>
            /// <param name="altura">Altura do ponto mais baixo do modelo. Não vale com <paramref name="ateOTopoDaParede"/>.</param>
            /// <param name="naParede">Encostado na parede norte, e não no meio do móvel.</param>
            /// <param name="ateOTopoDaParede">
            /// Com o ponto mais alto no topo do desenho da parede (<see cref="AlturaDoDesenhoDaParede"/>), sem mudar o tamanho.
            /// </param>
            public ModeloDoMovel(string caminho, float escala, float giro, float altura = 0f, bool naParede = false,
                bool ateOTopoDaParede = false)
            {
                Caminho = caminho + ".fbx";
                Escala = escala;
                Giro = giro;
                Altura = altura;
                NaParede = naParede;
                AteOTopoDaParede = ateOTopoDaParede;
            }

            /// <summary>Caminho do modelo.</summary>
            public string Caminho { get; }

            /// <summary>Escala, além da que o modelo já tem.</summary>
            public float Escala { get; }

            /// <summary>Giro em Y, em graus, além do que o modelo já tem.</summary>
            public float Giro { get; }

            /// <summary>Altura do ponto mais baixo do modelo.</summary>
            public float Altura { get; }

            /// <summary>Se fica encostado na parede norte, e não no meio do móvel.</summary>
            public bool NaParede { get; }

            /// <summary>
            /// Se o ponto mais alto fica no topo do desenho da parede. Nesse caso, a <see cref="Altura"/> não vale.
            /// </summary>
            public bool AteOTopoDaParede { get; }
        }

        /// <summary>O que cada tipo de peça derruba (um item é sorteado quando há mais de um).</summary>
        private sealed class ItensDasPecas
        {
            public readonly GameObject[] Verduras = Carregar("Produto_Tomate");
            public readonly GameObject[] Latas = Carregar("Produto_Lata");
            public readonly GameObject[] Bebidas = Carregar("Produto_Refrigerante", "Produto_Garrafa");
            public readonly GameObject[] Paes = Carregar("Produto_Pao");
            public readonly GameObject[] Freezers = Carregar("Produto_Picole");

            private static GameObject[] Carregar(params string[] nomes)
            {
                var itens = new GameObject[nomes.Length];
                for (var i = 0; i < nomes.Length; i++)
                {
                    itens[i] = AssetDatabase.LoadAssetAtPath<GameObject>($"{PastaDosPrefabs}{nomes[i]}.prefab");
                    if (itens[i] == null)
                    {
                        throw new MissingReferenceException($"Falta o prefab {nomes[i]} em {PastaDosPrefabs}; a cena não mudou.");
                    }
                }

                return itens;
            }
        }

        /// <summary>Remonta a cena. Devolve um resumo, ou o motivo de não ter montado.</summary>
        /// <param name="larguraDoCorredor">Largura dos corredores, em metros (padrão 2,1).</param>
        public static string Montar(float larguraDoCorredor = PlantaDoMercadinho.LarguraDoCorredorPadrao)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return "Saia do Play Mode antes de montar a cena.";
            }

            var planta = new PlantaDoMercadinho(larguraDoCorredor);
            var itensDasPecas = new ItensDasPecas(); // antes de mudar a cena: para com erro se faltar um prefab
            var ativa = EditorSceneManager.GetActiveScene();
            if (ativa.path != CaminhoDaCena && ativa.isDirty)
            {
                return $"A cena {ativa.path} tem alterações sem salvar; salve ou descarte antes de montar.";
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CaminhoDaCena) == null)
            {
                return $"Falta a cena {CaminhoDaCena}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<DefinicaoNivel>(CaminhoDoNivel) == null)
            {
                return $"Falta o nível {CaminhoDoNivel}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<DefinicaoPartida>(CaminhoDaPartida) == null)
            {
                return $"Falta a partida {CaminhoDaPartida}; nada mudou.";
            }

            var daCamera = AssetDatabase.LoadAssetAtPath<DefinicaoCamera>(CaminhoDaCamera);
            if (daCamera == null)
            {
                return $"Faltam os valores da câmera em {CaminhoDaCamera}; nada mudou.";
            }

            _ = daCamera.Parametros; // para com erro, antes de mudar a cena, se algum valor for inválido
            var falta = CartazesDasParedes(planta).Select(cartaz => cartaz.Oferta).FirstOrDefault(nome => Oferta(nome) == null);
            if (falta != null)
            {
                return $"Falta a oferta {falta} em {PastaDaEvolucao}; nada mudou.";
            }

            var modelo = MoveisDasAreas(planta).SelectMany(movel => movel.Modelos).Select(m => m.Caminho)
                .FirstOrDefault(caminho => AssetDatabase.LoadAssetAtPath<GameObject>(caminho) == null);
            if (modelo != null)
            {
                return $"Falta o modelo {modelo}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<Font>(CaminhoDaFonte) == null)
            {
                return $"Falta a fonte {CaminhoDaFonte}; nada mudou.";
            }

            if (AcaoPausar() == null)
            {
                return $"Falta a ação Player/Pausar em {CaminhoDaEntrada}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<DefinicaoReaparecimento>(CaminhoDoReaparecimento) == null)
            {
                return $"Falta o reaparecimento dos faxineiros em {CaminhoDoReaparecimento}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<DefinicaoSangue>(CaminhoDoSangue) == null)
            {
                return $"Falta o sangue em {CaminhoDoSangue}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<Material>(CaminhoDoMaterialDoSangue) == null)
            {
                return $"Falta o material do sangue em {CaminhoDoMaterialDoSangue}; nada mudou.";
            }

            if (AssetDatabase.LoadAssetAtPath<Material>(CaminhoDoMaterialDaMancha) == null)
            {
                return $"Falta o material das manchas de sangue em {CaminhoDoMaterialDaMancha}; nada mudou.";
            }

            if (CapsulaDoChefe() == null)
            {
                return $"Falta o chefe da arena, com CapsuleCollider, em {CaminhoDoChefeDaArena}; nada mudou.";
            }

            // Os assets são carregados depois de abrir a cena: trocar de cena pode descarregar os que não estão em uso.
            var cena = ativa.path == CaminhoDaCena ? ativa : EditorSceneManager.OpenScene(CaminhoDaCena, OpenSceneMode.Single);
            var definicao = AssetDatabase.LoadAssetAtPath<DefinicaoNivel>(CaminhoDoNivel);

            var mercado = Achar("Mercado");
            var nivel = Achar("Nivel");
            var itens = Achar("Cristais");
            MontarParedesEPiso(planta, mercado);
            RemoverFilho(nivel, "Vao");
            MontarPecas(planta, nivel, itensDasPecas);
            MontarMoveis(planta, Filho(nivel, "Moveis"));
            MontarCartazes(planta, Filho(nivel, "CartazesDasParedes"));
            MontarCarrinhos(planta, Filho(nivel, "Carrinhos"));
            MontarItens(planta, itens);
            PosicionarJogadorEChefe(planta);
            ConfigurarCamera(planta);
            ConfigurarEvolucao();
            ConfigurarFaxineiros(nivel);
            ConfigurarSangue(planta, nivel);
            GravarNivel(planta, definicao);

            Ligar(nivel.GetComponent<ControladorDoNivel>(), "definicao", definicao);
            var partida = Achar("Partida").GetComponent<ControladorDaPartida>();
            Ligar(partida, "nivel", definicao);
            Ligar(partida, "definicao", AssetDatabase.LoadAssetAtPath<DefinicaoPartida>(CaminhoDaPartida));
            ConfigurarHud();
            ConfigurarNavegacao(planta, nivel);

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            AssetDatabase.SaveAssets();
            return $"{CaminhoDaCena} montada: corredores de {planta.LarguraDoCorredor:0.00} m, " +
                   $"corredor central de {planta.LarguraDoCorredorCentral:0.00} m.";
        }

        /// <summary>
        /// Liga o <see cref="ReaparecimentoDosFaxineiros"/> no objeto <c>Nivel</c>: a definição, a câmera principal e o
        /// grupo <c>Nivel/Faxineiros</c>, vazio na cena.
        /// </summary>
        private static void ConfigurarFaxineiros(GameObject nivel)
        {
            var reaparecimento = Componente<ReaparecimentoDosFaxineiros>(nivel);
            Ligar(reaparecimento, "definicao", AssetDatabase.LoadAssetAtPath<DefinicaoReaparecimento>(CaminhoDoReaparecimento));
            Ligar(reaparecimento, "cameraDoJogo", Achar("Main Camera").GetComponent<Camera>());
            Ligar(reaparecimento, "grupo", Filho(nivel, "Faxineiros"));
        }

        /// <summary>
        /// Liga o <see cref="SangueNoChao"/> no objeto <c>Nivel/Sangue</c>: a definição, o material e a área do chão, que é
        /// a mesma dos limites da câmera. O desenho não faz sombra e só aparece quando há poças. O objeto
        /// <c>Nivel/Manchas</c> ganha as <see cref="MarcasDeSangue"/> (a definição e o material das manchas). O
        /// <c>Jogador</c> ganha o <see cref="SangueDoJogador"/>, ligado a esse sangue e a essas manchas.
        /// </summary>
        public static void ConfigurarSangue(PlantaDoMercadinho planta, GameObject nivel)
        {
            var objeto = Filho(nivel, "Sangue").gameObject;
            Componente<MeshFilter>(objeto);
            var desenho = Componente<MeshRenderer>(objeto);
            desenho.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(CaminhoDoMaterialDoSangue);
            desenho.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            desenho.receiveShadows = true;
            desenho.enabled = false;
            var sangue = Componente<SangueNoChao>(objeto);
            Ligar(sangue, "definicao", AssetDatabase.LoadAssetAtPath<DefinicaoSangue>(CaminhoDoSangue));
            var serializado = new SerializedObject(sangue);
            Gravar(serializado.FindProperty("area"), planta.LimitesDaCamera);
            serializado.FindProperty("altura").floatValue = AlturaDoSangue;
            serializado.ApplyModifiedPropertiesWithoutUndo();
            var marcas = Componente<MarcasDeSangue>(Filho(nivel, "Manchas").gameObject);
            Ligar(marcas, "definicao", AssetDatabase.LoadAssetAtPath<DefinicaoSangue>(CaminhoDoSangue));
            Ligar(marcas, "material", AssetDatabase.LoadAssetAtPath<Material>(CaminhoDoMaterialDaMancha));
            var doJogador = Componente<SangueDoJogador>(Achar("Jogador"));
            Ligar(doJogador, "sangue", sangue);
            Ligar(doJogador, "marcas", marcas);
        }

        /// <summary>
        /// Gera a malha de navegação do chefe da arena e a liga ao <see cref="MalhaDeNavegacao"/> do objeto <c>Nivel</c>.
        /// Entram só os colisores do que não se move (<see cref="GeometriaDaNavegacao"/>): o piso, as paredes, as peças, as
        /// prateleiras e os móveis; os carrinhos, os itens, o Carniça e os inimigos ficam de fora. O agente tem o raio da
        /// cápsula do chefe mais a <see cref="MargemDaNavegacao"/> e a altura dela, no tipo de agente
        /// <see cref="MalhaDeNavegacao.TipoDoAgente"/>. Os dados vão para o
        /// asset <see cref="CaminhoDaNavegacao"/>, atualizado no lugar (o GUID não muda).
        /// </summary>
        /// <returns>Quantos colisores entraram e quantos vértices a malha tem.</returns>
        public static string ConfigurarNavegacao(PlantaDoMercadinho planta, GameObject nivel)
        {
            var capsula = CapsulaDoChefe();
            if (capsula == null)
            {
                return $"Falta o chefe da arena, com CapsuleCollider, em {CaminhoDoChefeDaArena}; nada mudou.";
            }

            var fontes = new List<NavMeshBuildSource>();
            foreach (var caminho in GeometriaDaNavegacao)
            {
                var parte = new List<NavMeshBuildSource>();
                NavMeshBuilder.CollectSources(Achar(caminho).transform, ~0, NavMeshCollectGeometry.PhysicsColliders, 0,
                    new List<NavMeshBuildMarkup>(), parte);
                fontes.AddRange(parte);
            }

            var ajustes = NavMesh.GetSettingsByID(MalhaDeNavegacao.TipoDoAgente);
            ajustes.agentRadius = capsula.radius + MargemDaNavegacao;
            ajustes.agentHeight = capsula.height;
            ajustes.agentClimb = 0.2f;
            ajustes.agentSlope = 30f;
            ajustes.overrideVoxelSize = true;
            ajustes.voxelSize = CelulaDaNavegacao;
            ajustes.minRegionArea = 1f;
            var chao = planta.LimitesDaCamera;
            var limites = new Bounds(new Vector3(chao.Centro.x, 1.5f, chao.Centro.y),
                new Vector3(chao.Tamanho.x + 2f, 4f, chao.Tamanho.y + 2f));

            var dados = AssetDatabase.LoadAssetAtPath<NavMeshData>(CaminhoDaNavegacao);
            if (dados == null)
            {
                dados = new NavMeshData(MalhaDeNavegacao.TipoDoAgente) { name = "NavegacaoDoMercadinho" };
                AssetDatabase.CreateAsset(dados, CaminhoDaNavegacao);
            }

            NavMeshBuilder.UpdateNavMeshData(dados, ajustes, fontes, limites);
            EditorUtility.SetDirty(dados);
            AssetDatabase.SaveAssetIfDirty(dados);

            var malha = Componente<MalhaDeNavegacao>(nivel);
            Ligar(malha, "dados", dados);
            return $"navegação: {fontes.Count} colisores, limites {dados.sourceBounds}.";
        }

        private static CapsuleCollider CapsulaDoChefe()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoDoChefeDaArena);
            return prefab != null ? prefab.GetComponent<CapsuleCollider>() : null;
        }

        /// <summary>Sobe o cronômetro da <see cref="HudDaPartida"/> (no objeto <c>Partida</c>).</summary>
        private static void ConfigurarHud()
        {
            var hud = new SerializedObject(Achar("Partida").GetComponent<HudDaPartida>());
            hud.FindProperty("distanciaDoCronometroAoTopo").floatValue = DistanciaDoCronometroAoTopo;
            hud.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject Achar(string nome)
        {
            var objeto = GameObject.Find(nome);
            if (objeto == null)
            {
                throw new MissingReferenceException($"A cena {CaminhoDaCena} não tem o objeto {nome}.");
            }

            return objeto;
        }

        /// <summary>Devolve o filho com o nome dado, vazio (cria se não existir; apaga os filhos dele se existir).</summary>
        private static Transform Filho(GameObject pai, string nome)
        {
            var filho = pai.transform.Find(nome);
            if (filho == null)
            {
                filho = new GameObject(nome).transform;
                filho.SetParent(pai.transform, false);
            }

            for (var i = filho.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(filho.GetChild(i).gameObject);
            }

            return filho;
        }

        private static void RemoverFilho(GameObject pai, string nome)
        {
            var filho = pai.transform.Find(nome);
            if (filho != null)
            {
                Object.DestroyImmediate(filho.gameObject);
            }
        }

        private static Vector3 NoMundo(Vector2 ponto, float altura = 0f) => new Vector3(ponto.x, altura, ponto.y);

        private static GameObject Modelo(string nome, Transform pai, Vector3 posicao, float giro, float escala)
        {
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(PastaDoKit + nome + ".fbx");
            var modelo = (GameObject)PrefabUtility.InstantiatePrefab(original, pai);
            modelo.transform.localPosition = posicao;
            modelo.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            modelo.transform.localScale = Vector3.one * escala;
            return modelo;
        }

        /// <summary>
        /// Troca a malha de uma placa do piso pela malha cortada no fim do piso (<see cref="CorteDoPiso.Cortar"/>), com o
        /// mesmo desenho. A malha original da Kenney não é legível; os dados dela vêm de
        /// <see cref="MeshUtility.AcquireReadOnlyMeshData(Mesh)"/>. A malha nova fica guardada na cena.
        /// </summary>
        private static void CortarPlaca(GameObject placa, Transform piso, IReadOnlyList<CorteDoPiso.Semiplano> semiplanos)
        {
            var filtro = placa.GetComponentInChildren<MeshFilter>();
            var original = filtro.sharedMesh;
            var paraAPlanta = piso.worldToLocalMatrix * filtro.transform.localToWorldMatrix;
            CorteDoPiso.Malha cortada;
            using (var dados = MeshUtility.AcquireReadOnlyMeshData(original))
            {
                var malha = dados[0];
                if (malha.subMeshCount != 1)
                {
                    throw new System.InvalidOperationException($"A placa {original.name} precisa ter uma submalha só.");
                }

                var vertices = malha.vertexCount;
                using (var posicoes = new NativeArray<Vector3>(vertices, Allocator.Temp))
                using (var normais = new NativeArray<Vector3>(vertices, Allocator.Temp))
                using (var tangentes = new NativeArray<Vector4>(vertices, Allocator.Temp))
                using (var uvs = new NativeArray<Vector2>(vertices, Allocator.Temp))
                using (var triangulos = new NativeArray<int>(malha.GetSubMesh(0).indexCount, Allocator.Temp))
                {
                    malha.GetVertices(posicoes);
                    malha.GetNormals(normais);
                    var comTangentes = malha.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Tangent);
                    if (comTangentes)
                    {
                        malha.GetTangents(tangentes);
                    }

                    malha.GetUVs(0, uvs);
                    malha.GetIndices(triangulos, 0);
                    cortada = CorteDoPiso.Cortar(
                        new CorteDoPiso.Malha(posicoes.ToArray(), normais.ToArray(),
                            comTangentes ? tangentes.ToArray() : new Vector4[0], uvs.ToArray(), triangulos.ToArray()),
                        ponto =>
                        {
                            var naPlanta = paraAPlanta.MultiplyPoint3x4(ponto);
                            return new Vector2(naPlanta.x, naPlanta.z);
                        },
                        semiplanos);
                }
            }

            var nova = new Mesh { name = original.name + "_cortada" };
            nova.SetVertices(cortada.Posicoes.ToList());
            nova.SetNormals(cortada.Normais.ToList());
            if (cortada.Tangentes.Count > 0)
            {
                nova.SetTangents(cortada.Tangentes.ToList());
            }

            nova.SetUVs(0, cortada.Uvs.ToList());
            nova.SetTriangles(cortada.Triangulos.ToList(), 0);
            nova.RecalculateBounds();
            filtro.sharedMesh = nova;
            PrefabUtility.RecordPrefabInstancePropertyModifications(filtro);
        }

        private static GameObject Caixa(string nome, Transform pai, Vector3 centro, Vector3 tamanho, float giro = 0f)
        {
            var caixa = new GameObject(nome);
            caixa.transform.SetParent(pai, false);
            caixa.transform.localPosition = centro;
            caixa.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            caixa.AddComponent<BoxCollider>().size = tamanho;
            return caixa;
        }

        /// <summary>
        /// Aumenta a colisão de uma parede, peça ou carrinho até <see cref="PlantaDoMercadinho.AlturaDaColisao"/>, sem mudar a base
        /// nem a posição do objeto e dos modelos dentro dele.
        /// </summary>
        private static void AumentarColisao(GameObject caixa)
        {
            var colisao = caixa.GetComponent<BoxCollider>();
            var tamanho = colisao.size;
            colisao.center += Vector3.up * ((PlantaDoMercadinho.AlturaDaColisao - tamanho.y) * 0.5f);
            colisao.size = new Vector3(tamanho.x, PlantaDoMercadinho.AlturaDaColisao, tamanho.z);
        }

        private static GameObject Prefab(string caminho, Transform pai, string nome, Vector2 ponto)
        {
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(caminho);
            var item = (GameObject)PrefabUtility.InstantiatePrefab(original, pai);
            item.name = nome;
            item.transform.localPosition = NoMundo(ponto, AlturaDosItens);
            return item;
        }

        private static void MontarParedesEPiso(PlantaDoMercadinho planta, GameObject mercado)
        {
            for (var i = mercado.transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(mercado.transform.GetChild(i).gameObject);
            }

            var min = new Vector2(-PlantaDoMercadinho.MetadeDaLargura, PlantaDoMercadinho.ZDaEntrada);
            var max = new Vector2(PlantaDoMercadinho.MetadeDaLargura, PlantaDoMercadinho.ZDaParedeNorte);
            var chao = Caixa("Chao", mercado.transform, NoMundo((min + max) * 0.5f, -0.1f),
                new Vector3(max.x - min.x, 0.2f, max.y - min.y));
            chao.isStatic = true;

            var visual = new GameObject("VisualKenney").transform;
            visual.SetParent(mercado.transform, false);
            var piso = new GameObject("Piso").transform;
            piso.SetParent(visual, false);
            // Piso de madeira no salão e branco no fundo, no banheiro, na limpeza e na área dos funcionários. Nas paredes
            // chanfradas da frente, as placas que passam do meio da parede são cortadas nele.
            var semiplanos = planta.SemiplanosDoPiso;
            foreach (var placa in planta.PlacasDoPiso())
            {
                var modelo = Modelo(placa.Branca ? "floor" : "floor-wood", piso, NoMundo(placa.Centro), 0f, 1f);
                if (placa.Situacao == CorteDoPiso.Situacao.Cortada)
                {
                    CortarPlaca(modelo, piso, semiplanos);
                }
            }

            var paredes = new GameObject("Paredes").transform;
            paredes.SetParent(visual, false);
            var contorno = planta.Contorno;
            for (var i = 0; i < contorno.Count; i++)
            {
                var a = contorno[i];
                var b = contorno[(i + 1) % contorno.Count];
                var paraFora = ParaFora(a, b);
                var ehEntrada = Mathf.Approximately(a.y, PlantaDoMercadinho.ZDaEntrada) &&
                                Mathf.Approximately(b.y, PlantaDoMercadinho.ZDaEntrada);
                Parede(mercado.transform, paredes, $"Mureta_{i}", a, b, paraFora, ehEntrada);
            }

            // Colunas nos cantos, cobrindo a junção das paredes (nos chanfros, as peças não se encontram).
            for (var i = 0; i < contorno.Count; i++)
            {
                var anterior = contorno[(i + contorno.Count - 1) % contorno.Count];
                var canto = contorno[i];
                var seguinte = contorno[(i + 1) % contorno.Count];
                var foraAntes = ParaFora(anterior, canto);
                var foraDepois = ParaFora(canto, seguinte);
                var bissetriz = (foraAntes + foraDepois) / (1f + Vector2.Dot(foraAntes, foraDepois));
                Modelo("column", paredes, NoMundo(canto + bissetriz * (EspessuraDaParede * 0.5f)), 0f, 1f);
            }

            // A parede da porta fechada, ao sul da área dos funcionários, e as paredes internas.
            ParedeDeDentro(mercado.transform, paredes, "Mureta_Porta", planta.ParedeDaPorta, true);
            for (var i = 0; i < planta.ParedesInternas.Count; i++)
            {
                ParedeDeDentro(mercado.transform, paredes, $"Mureta_Interna_{i + 1}", planta.ParedesInternas[i], false);
            }

            foreach (var coluna in planta.ColunasInternas)
            {
                Modelo("column", paredes, NoMundo(coluna), 0f, 1f);
            }
        }

        /// <summary>
        /// Uma parede de dentro do mercado, virada para o sul ou, se for mais comprida em z, para o oeste. A colisão tem o
        /// tamanho exato: com a sobra das paredes do contorno, ela estreitaria as passagens.
        /// </summary>
        private static void ParedeDeDentro(Transform paiDaColisao, Transform paiDoVisual, string nome, Retangulo r, bool comPorta)
        {
            var colisao = Caixa(nome, paiDaColisao, NoMundo(r.Centro, 0.5f), new Vector3(r.Tamanho.x, 1f, r.Tamanho.y));
            colisao.isStatic = true;
            AumentarColisao(colisao);
            if (r.Tamanho.x >= r.Tamanho.y)
            {
                PecasDaParede(paiDoVisual, r.Minimo, new Vector2(r.Maximo.x, r.Minimo.y), Vector2.up, comPorta);
            }
            else
            {
                PecasDaParede(paiDoVisual, r.Minimo, new Vector2(r.Minimo.x, r.Maximo.y), Vector2.right, comPorta);
            }
        }

        /// <summary>Normal para fora de um lado do contorno (no sentido horário, fora fica à esquerda).</summary>
        private static Vector2 ParaFora(Vector2 a, Vector2 b)
        {
            var direcao = (b - a).normalized;
            return new Vector2(-direcao.y, direcao.x);
        }

        /// <summary>
        /// Uma parede de <paramref name="a"/> a <paramref name="b"/>, por fora do segmento: a colisão (invisível) e as
        /// peças da Kenney, com uma porta no meio quando <paramref name="comPorta"/>.
        /// </summary>
        private static void Parede(Transform paiDaColisao, Transform paiDoVisual, string nome, Vector2 a, Vector2 b,
            Vector2 paraFora, bool comPorta)
        {
            var giro = GiroDaParede(paraFora);
            var meio = (a + b) * 0.5f + paraFora * (EspessuraDaParede * 0.5f);
            var colisao = Caixa(nome, paiDaColisao, NoMundo(meio, 0.5f),
                new Vector3(Vector2.Distance(a, b) + EspessuraDaParede, 1f, EspessuraDaParede), giro);
            colisao.isStatic = true;
            AumentarColisao(colisao);
            PecasDaParede(paiDoVisual, a, b, paraFora, comPorta);
        }

        private static float GiroDaParede(Vector2 paraFora) => Quaternion.LookRotation(NoMundo(-paraFora)).eulerAngles.y;

        /// <summary>
        /// As peças da Kenney de uma parede, por fora do segmento de <paramref name="a"/> a <paramref name="b"/>, sem
        /// colisão.
        /// </summary>
        private static void PecasDaParede(Transform pai, Vector2 a, Vector2 b, Vector2 paraFora, bool comPorta)
        {
            var comprimento = Vector2.Distance(a, b);
            var direcao = (b - a) / comprimento;
            var giro = GiroDaParede(paraFora);
            var pecas = Mathf.Max(1, Mathf.RoundToInt(comprimento));
            var passo = comprimento / pecas;
            for (var i = 0; i < pecas; i++)
            {
                var centro = a + direcao * (passo * (i + 0.5f)) + paraFora * (EspessuraDaParede * 0.5f);
                var modelo = comPorta && i == pecas / 2 ? "wall-door-rotate" : "wall";
                var peca = Modelo(modelo, pai, NoMundo(centro), giro, 1f);
                peca.transform.localScale = new Vector3(passo, 1f, 1f);
            }
        }

        /// <summary>
        /// Uma peça sólida: a colisão com a base do retângulo e o modelo da Kenney repetido para preenchê-lo. Cada modelo
        /// é centrado pela caixa do desenho dele (alguns modelos têm a origem na frente, e não no meio).
        /// </summary>
        private static void Bloco(Transform pai, string nome, Retangulo r, float altura, string modelo, float escala,
            Vector2 tamanhoDoModelo, float giro)
        {
            var bloco = Caixa(nome, pai, NoMundo(r.Centro, altura * 0.5f), new Vector3(r.Tamanho.x, altura, r.Tamanho.y));
            bloco.isStatic = true;
            AumentarColisao(bloco);
            foreach (var area in PlantaDoMercadinho.Dividir(r, tamanhoDoModelo * escala))
            {
                var alvo = area.Centro - r.Centro;
                var peca = Modelo(modelo, bloco.transform, NoMundo(alvo, -altura * 0.5f), giro, escala);
                Centrar(peca, alvo);
            }
        }

        /// <summary>
        /// Move o modelo para o meio do desenho dele ficar no ponto dado, nos eixos do pai.
        /// </summary>
        private static void Centrar(GameObject modelo, Vector2 ponto)
        {
            if (Medir(modelo, out var minimo, out var maximo))
            {
                var meio = (minimo + maximo) * 0.5f;
                modelo.transform.localPosition += new Vector3(ponto.x - meio.x, 0f, ponto.y - meio.z);
            }
        }

        /// <summary>
        /// Mede o desenho do modelo, nos eixos do pai, e indica se há alguma malha. A conta usa a caixa de cada malha nos
        /// eixos do pai: com o pai girado, a caixa no mundo seria maior que o desenho.
        /// </summary>
        private static bool Medir(GameObject modelo, out Vector3 minimo, out Vector3 maximo)
        {
            var pai = modelo.transform.parent;
            minimo = Vector3.positiveInfinity;
            maximo = Vector3.negativeInfinity;
            foreach (var malha in modelo.GetComponentsInChildren<MeshFilter>())
            {
                var caixa = malha.sharedMesh.bounds;
                for (var canto = 0; canto < 8; canto++)
                {
                    var sinais = new Vector3((canto & 1) == 0 ? -1f : 1f, (canto & 2) == 0 ? -1f : 1f, (canto & 4) == 0 ? -1f : 1f);
                    var noPai = pai.InverseTransformPoint(
                        malha.transform.TransformPoint(caixa.center + Vector3.Scale(caixa.extents, sinais)));
                    minimo = Vector3.Min(minimo, noPai);
                    maximo = Vector3.Max(maximo, noPai);
                }
            }

            return minimo.x <= maximo.x;
        }

        /// <summary>
        /// Uma peça que derruba itens: a colisão e a <see cref="PrateleiraSecreta"/> no mesmo objeto, com o modelo da
        /// Kenney centrado dentro. <paramref name="giro"/> gira a peça inteira, e <paramref name="giroDoModelo"/>, só o
        /// modelo dentro dela.
        /// </summary>
        private static void PecaQueDerruba(Transform pai, string nome, Vector2 centro, Vector2 tamanho, float giro,
            float altura, string modelo, float escala, float giroDoModelo, GameObject[] itens)
        {
            var peca = Caixa(nome, pai, NoMundo(centro, altura * 0.5f), new Vector3(tamanho.x, altura, tamanho.y), giro);
            peca.isStatic = true;
            AumentarColisao(peca);
            var serializado = new SerializedObject(peca.AddComponent<PrateleiraSecreta>());
            serializado.FindProperty("alturaDaPeca").floatValue = altura;
            var lista = serializado.FindProperty("produtos");
            lista.arraySize = itens.Length;
            for (var i = 0; i < itens.Length; i++)
            {
                lista.GetArrayElementAtIndex(i).objectReferenceValue = itens[i];
            }

            serializado.ApplyModifiedPropertiesWithoutUndo();
            Centrar(Modelo(modelo, peca.transform, new Vector3(0f, -altura * 0.5f, 0f), giroDoModelo, escala), Vector2.zero);
        }

        /// <summary>
        /// Uma fileira de peças que derrubam itens, uma por modelo. As colisões vizinhas se encostam e cobrem a área
        /// inteira. O giro segue a <see cref="Fileira"/>, e <paramref name="tamanhoDaPeca"/> é a largura e o fundo da
        /// peça sem giro, já na escala.
        /// </summary>
        private static void FileiraQueDerruba(Transform pai, string nome, Retangulo r, float altura, string modelo,
            float escala, Vector2 tamanhoDaPeca, float giro, GameObject[] itens)
        {
            var fileira = new GameObject(nome).transform;
            fileira.SetParent(pai, false);
            var areas = PlantaDoMercadinho.Dividir(r, ComGiro(tamanhoDaPeca, giro));
            for (var i = 0; i < areas.Count; i++)
            {
                PecaQueDerruba(fileira, $"{nome}_Peca_{i + 1}", areas[i].Centro, areas[i].Tamanho, 0f, altura, modelo,
                    escala, giro, itens);
            }
        }

        /// <summary>O tamanho em x e em z de uma peça virada para um dos quatro lados (0, 90, 180 ou 270).</summary>
        private static Vector2 ComGiro(Vector2 tamanho, float giro) =>
            Mathf.Approximately(giro, 90f) || Mathf.Approximately(giro, 270f) ? new Vector2(tamanho.y, tamanho.x) : tamanho;

        /// <summary>
        /// Uma fileira de peças viradas para um lado: com <paramref name="giro"/> 0, a frente do modelo fica para o norte;
        /// 90, para o leste; 180, para o sul; e 270, para o oeste. <paramref name="tamanhoDoModelo"/> é a largura e o
        /// fundo do modelo sem giro.
        /// </summary>
        private static void Fileira(Transform pai, string nome, Retangulo r, float altura, string modelo, float escala,
            Vector2 tamanhoDoModelo, float giro)
        {
            Bloco(pai, nome, r, altura, modelo, escala, ComGiro(tamanhoDoModelo, giro), giro);
        }

        private static void MontarPecas(PlantaDoMercadinho planta, GameObject nivel, ItensDasPecas itens)
        {
            var antigo = nivel.transform.Find("Acougue");
            if (antigo != null)
            {
                Object.DestroyImmediate(antigo.gameObject);
            }

            var pecas = Filho(nivel, "Pecas");
            FileiraQueDerruba(pecas, "Hortifruti", planta.Hortifruti, 1f, "display-fruit", 2f,
                PlantaDoMercadinho.TamanhoDaBancadaDeVerduras, 0f, itens.Verduras);
            for (var i = 0; i < planta.BalcoesDeOfertas.Count; i++)
            {
                FileiraQueDerruba(pecas, $"Ofertas_{i + 1}", planta.BalcoesDeOfertas[i], 1.1f, "display-cans", 1.25f,
                    PlantaDoMercadinho.TamanhoDaPilhaDeLatas, 0f, itens.Latas);
            }

            for (var i = 0; i < planta.Caixas.Count; i++)
            {
                Bloco(pecas, $"Caixa_{i + 1}", planta.Caixas[i], 1f, "cash-register", 1.6f, new Vector2(0.9f, 0.85f), 180f);
            }

            for (var i = 0; i < planta.BalcoesDoAcougue.Count; i++)
            {
                // A colisão fica mais alta que o freezer (0,34 m), para o Carniça não subir nele. Um balcão mais comprido
                // em z (o da parede leste do fundo) tem os freezers girados.
                var balcao = planta.BalcoesDoAcougue[i];
                var deFrente = balcao.Tamanho.x >= balcao.Tamanho.y;
                var freezer = new Vector2(PlantaDoMercadinho.ComprimentoDoFreezer, PlantaDoMercadinho.ProfundidadeDoFreezer);
                FileiraQueDerruba(pecas, $"Acougue_{i + 1}", balcao, 1f, "freezer", 1f, freezer, deFrente ? 0f : 90f,
                    itens.Freezers);
            }

            // Geladeiras, prateleira de bebidas na parede leste, pontas de gôndola com bebidas, chiclete e display em
            // frente aos caixas e pães. As colisões têm pelo menos 1 m, para o Carniça não subir nas peças baixas.
            for (var i = 0; i < planta.Geladeiras.Count; i++)
            {
                // A fileira da parede oeste olha para o leste; as outras, para o sul.
                var geladeiras = planta.Geladeiras[i];
                FileiraQueDerruba(pecas, $"Geladeiras_{i + 1}", geladeiras, 1.5f, "freezers-standing", 1.6f,
                    PlantaDoMercadinho.TamanhoDaGeladeira,
                    geladeiras.Tamanho.x >= geladeiras.Tamanho.y ? 180f : 90f, itens.Bebidas);
            }

            FileiraQueDerruba(pecas, "PrateleiraDaParede", planta.PrateleiraDaParede, 1.7f, "shelf-end", 1.6f,
                new Vector2(PlantaDoMercadinho.ComprimentoDaPeca, PlantaDoMercadinho.FundoDaPrateleiraDeParede),
                270f, itens.Bebidas);

            for (var i = 0; i < planta.PontasDasGondolas.Count; i++)
            {
                FileiraQueDerruba(pecas, $"Bebidas_{i + 1}", planta.PontasDasGondolas[i], 1.5f, "shelf-end", 1.4f,
                    new Vector2(PlantaDoMercadinho.ProfundidadeDaGondola, PlantaDoMercadinho.FundoDaPontaDeGondola),
                    180f, itens.Bebidas);
            }

            for (var i = 0; i < planta.Chicletes.Count; i++)
            {
                Fileira(pecas, $"Chiclete_{i + 1}", planta.Chicletes[i], 1.6f, "gacha-machine", 1.6f, new Vector2(0.43f, 0.45f), 180f);
                Fileira(pecas, $"DisplayDoCaixa_{i + 1}", planta.DisplaysDosCaixas[i], 1.4f, "display-small", 1.6f, new Vector2(0.39f, 0.28f), 180f);
            }

            for (var i = 0; i < planta.BancadasDePaes.Count; i++)
            {
                // Os pães ficam virados para o salão, de costas para a parede diagonal da frente.
                var paes = planta.BancadasDePaes[i];
                PecaQueDerruba(pecas, $"Paes_{i + 1}", paes.Centro, paes.Tamanho, paes.Giro, 1f, "display-bread", 1.6f, 0f,
                    itens.Paes);
            }

            // Gôndolas: peças de prateleira em escala ×1,6, cada uma com o segredo das prateleiras. As da esquerda
            // olham para leste e as da direita para oeste, as duas para o corredor central.
            var prateleiras = Filho(nivel, "Prateleiras");
            var gondolas = new List<(string Nome, Retangulo Area, float Giro)>();
            for (var i = 0; i < planta.GondolasDaEsquerda.Count; i++)
            {
                gondolas.Add(($"Esquerda{i + 1}", planta.GondolasDaEsquerda[i], 90f));
            }

            for (var i = 0; i < planta.GondolasDaDireita.Count; i++)
            {
                gondolas.Add(($"Direita{i + 1}", planta.GondolasDaDireita[i], 270f));
            }

            foreach (var gondola in gondolas)
            {
                for (var j = 0; j < PlantaDoMercadinho.PecasPorGondola; j++)
                {
                    var z = gondola.Area.Minimo.y + PlantaDoMercadinho.ComprimentoDaPeca * (j + 0.5f);
                    var peca = Caixa($"Prateleira_{gondola.Nome}_{j + 1}", prateleiras,
                        new Vector3(gondola.Area.Centro.x, 0f, z), Vector3.one);
                    var colisao = peca.GetComponent<BoxCollider>();
                    colisao.center = new Vector3(0f, AlturaDaGondola * 0.5f, 0f);
                    colisao.size = new Vector3(PlantaDoMercadinho.ProfundidadeDaGondola, AlturaDaGondola, PlantaDoMercadinho.ComprimentoDaPeca);
                    AumentarColisao(peca);
                    var segredo = new SerializedObject(peca.AddComponent<PrateleiraSecreta>());
                    segredo.FindProperty("alturaDaPeca").floatValue = AlturaDaGondola;
                    segredo.ApplyModifiedPropertiesWithoutUndo();
                    Modelo(j % 2 == 0 ? "shelf-boxes" : "shelf-bags", peca.transform, Vector3.zero, gondola.Giro, 1.6f);
                }
            }
        }

        /// <summary>
        /// Os móveis da área dos funcionários, do banheiro e da limpeza: o nome do objeto na cena, o lugar na planta e os
        /// modelos.
        /// </summary>
        /// <param name="planta">A planta com os lugares.</param>
        /// <exception cref="System.InvalidOperationException">Se uma área não tiver um lugar para cada móvel.</exception>
        public static IReadOnlyList<(string Nome, Retangulo Area, IReadOnlyList<ModeloDoMovel> Modelos)> MoveisDasAreas(
            PlantaDoMercadinho planta)
        {
            var moveis = new List<(string, Retangulo, IReadOnlyList<ModeloDoMovel>)>();
            void NaArea(string area, IReadOnlyList<Retangulo> lugares, (string Nome, ModeloDoMovel[] Modelos)[] daArea)
            {
                if (lugares.Count != daArea.Length)
                {
                    throw new System.InvalidOperationException($"{area}: {lugares.Count} lugares e {daArea.Length} móveis.");
                }

                for (var i = 0; i < lugares.Count; i++)
                {
                    moveis.Add(($"{area}_{daArea[i].Nome}", lugares[i], daArea[i].Modelos));
                }
            }

            NaArea("Funcionarios", planta.MoveisDosFuncionarios, MoveisDosFuncionarios);
            NaArea("Banheiro", planta.MoveisDoBanheiro, MoveisDoBanheiro);
            NaArea("Limpeza", planta.MoveisDaLimpeza, MoveisDaLimpeza);
            return moveis;
        }

        private static void MontarMoveis(PlantaDoMercadinho planta, Transform pai)
        {
            foreach (var (nome, area, modelos) in MoveisDasAreas(planta))
            {
                var movel = Caixa(nome, pai, NoMundo(area.Centro, 0.5f), new Vector3(area.Tamanho.x, 1f, area.Tamanho.y));
                movel.isStatic = true;
                AumentarColisao(movel);
                foreach (var modelo in modelos)
                {
                    MontarModeloDoMovel(modelo, movel.transform, area);
                }
            }
        }

        /// <summary>
        /// Um modelo de um móvel. Alguns modelos do Furniture Kit têm giro ou escala próprios, e a origem de quase todos
        /// fica fora do meio: o giro e a escala do móvel ficam num objeto em volta, alinhado pelo desenho.
        /// </summary>
        private static void MontarModeloDoMovel(ModeloDoMovel modelo, Transform movel, Retangulo area)
        {
            var original = AssetDatabase.LoadAssetAtPath<GameObject>(modelo.Caminho);
            var emVolta = new GameObject($"Modelo_{original.name}");
            emVolta.transform.SetParent(movel, false);
            emVolta.transform.localRotation = Quaternion.Euler(0f, modelo.Giro, 0f);
            emVolta.transform.localScale = Vector3.one * modelo.Escala;
            PrefabUtility.InstantiatePrefab(original, emVolta.transform);
            if (Medir(emVolta, out var minimo, out var maximo))
            {
                var meio = (minimo + maximo) * 0.5f;
                var z = modelo.NaParede ? area.Tamanho.y * 0.5f - maximo.z : -meio.z;
                var y = modelo.AteOTopoDaParede ? AlturaDoDesenhoDaParede - maximo.y : modelo.Altura - minimo.y;
                emVolta.transform.localPosition += new Vector3(-meio.x, y - movel.localPosition.y, z);
            }
        }

        private static void MontarCarrinhos(PlantaDoMercadinho planta, Transform carrinhos)
        {
            for (var i = 0; i < planta.Corredores.Count; i++)
            {
                var corredor = planta.Corredores[i];
                var carrinho = Caixa($"Carrinho_{corredor.Nome}", carrinhos,
                    new Vector3(corredor.X, 0f, corredor.ZDoInicio), Vector3.one);
                var colisao = carrinho.GetComponent<BoxCollider>();
                colisao.center = new Vector3(0f, 0.387f, 0.02f);
                colisao.size = new Vector3(PlantaDoMercadinho.BaseDoCarrinho.x, 0.773f, PlantaDoMercadinho.BaseDoCarrinho.y);
                AumentarColisao(carrinho);
                var corpo = carrinho.AddComponent<Rigidbody>();
                corpo.isKinematic = true;
                corpo.useGravity = false;
                var vaiEVem = carrinho.AddComponent<CarrinhoVaiEVem>();
                var serializado = new SerializedObject(vaiEVem);
                serializado.FindProperty("pontoDeVolta").vector3Value = new Vector3(0f, 0f, corredor.ZDoFim - corredor.ZDoInicio);
                serializado.FindProperty("fase").floatValue = FasesDosCarrinhos[i % FasesDosCarrinhos.Length];
                serializado.ApplyModifiedPropertiesWithoutUndo();
                Modelo("shopping-cart", carrinho.transform, Vector3.zero, 0f, 2f);
            }
        }

        private static void MontarItens(PlantaDoMercadinho planta, GameObject grupo)
        {
            for (var i = grupo.transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(grupo.transform.GetChild(i).gameObject);
            }

            var pai = grupo.transform;
            var corredores = planta.Corredores;
            Prefab(PastaDosPrefabs + "Comida_Carne.prefab", pai, "Comida_Inicio", planta.Inicio);
            Prefab(PastaDosPrefabs + "Comida_Coxa.prefab", pai, "Comida_Coxa_Hortifruti", new Vector2(corredores[0].X, -7f));
            Prefab(PastaDosPrefabs + "Comida_Coxa.prefab", pai, "Comida_Coxa_Entrada", new Vector2(corredores[2].X, -11.8f));
            Prefab(PastaDosPrefabs + "Comida_Peixe.prefab", pai, "Comida_Peixe_Esquerda", new Vector2(corredores[1].X, -6.5f));
            Prefab(PastaDosPrefabs + "Comida_Peixe.prefab", pai, "Comida_Peixe_Direita", new Vector2(corredores[3].X, -3f));
            Prefab(PastaDosPrefabs + "Comida_Cafe.prefab", pai, "Comida_Cafe", planta.Cafe);
            Prefab(PastaDosPrefabs + "Cristal_Experiencia.prefab", pai, "Cristal_Experiencia_1", new Vector2(corredores[4].X, -6.5f));
            Prefab(PastaDosPrefabs + "Cristal_Experiencia.prefab", pai, "Cristal_Experiencia_2", new Vector2(corredores[5].X, -4f));
            Prefab(PastaDosPrefabs + "Cristal_Experiencia.prefab", pai, "Cristal_Experiencia_3", new Vector2(corredores[2].X, -5f));
            Prefab(PastaDosPrefabs + "Cristal_Experiencia.prefab", pai, "Cristal_Experiencia_4", new Vector2(-2.8f, -11.4f));
            Prefab(PastaDosPrefabs + "Comida_Rosquinha.prefab", pai, "Comida_Rosquinha", new Vector2(-3f, 7.5f));
            for (var i = 0; i < 10; i++)
            {
                // Uma linha no meio do fundo, a 2 m do começo dele.
                var x = Mathf.Lerp(-9f, 2f, i / 9f);
                Prefab(PastaDosPrefabs + "Cristal_Experiencia.prefab", pai, $"Cristal_Bonus_{i + 1}", new Vector2(x, 7f));
            }
        }

        private static void PosicionarJogadorEChefe(PlantaDoMercadinho planta)
        {
            Achar("Jogador").transform.position = NoMundo(planta.Inicio, 1f);

            // O chefe (guardado desligado) aparece no fim do corredor central, olhando para a câmera.
            foreach (var raiz in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (raiz.name == "ChefeTutorial")
                {
                    raiz.transform.position = new Vector3(planta.Corredores[2].X, 0f, 0.6f);
                }
            }
        }

        // A câmera segue o jogador em Play Mode. Na cena, ela fica onde a partida começa, numa tela 16:9.
        private static void ConfigurarCamera(PlantaDoMercadinho planta)
        {
            var valores = AssetDatabase.LoadAssetAtPath<DefinicaoCamera>(CaminhoDaCamera);
            var camera = Achar("Main Camera").GetComponent<Camera>();
            var componente = Componente<CameraDoJogador>(camera.gameObject);
            Ligar(componente, "definicao", valores);
            Ligar(componente, "partida", Achar("Partida").GetComponent<ControladorDaPartida>());

            var seguidor = new SeguidorDaCamera(valores.Parametros, planta.LimitesDaCamera);
            seguidor.Posicionar(planta.Inicio, valores.Parametros.Zoom.TamanhoInicial, 16f / 9f);
            CameraDoJogador.Configurar(camera, valores);
            camera.transform.position = seguidor.Posicao;
        }

        /// <summary>
        /// Todos os cartazes das paredes: o nome do objeto na cena, o lugar na planta e a oferta (o nome do asset). As
        /// ofertas podem se repetir em paredes diferentes; os nomes dos objetos, não.
        /// </summary>
        /// <param name="planta">A planta com os lugares.</param>
        /// <exception cref="System.InvalidOperationException">Se uma parede não tiver uma oferta para cada lugar.</exception>
        public static IReadOnlyList<(string Nome, LugarDoCartaz Lugar, string Oferta)> CartazesDasParedes(PlantaDoMercadinho planta)
        {
            var cartazes = new List<(string, LugarDoCartaz, string)>();
            void NaParede(string parede, IReadOnlyList<LugarDoCartaz> lugares, IReadOnlyList<string> ofertas)
            {
                if (lugares.Count != ofertas.Count)
                {
                    throw new System.InvalidOperationException($"{parede}: {lugares.Count} lugares e {ofertas.Count} ofertas.");
                }

                for (var i = 0; i < lugares.Count; i++)
                {
                    cartazes.Add(($"{ofertas[i].Replace("Opcao", "Cartaz_")}_{parede}", lugares[i], ofertas[i]));
                }
            }

            NaParede("Nordeste", planta.CartazesDaParedeNordeste, OfertasDaParedeNordeste);
            NaParede("Norte", planta.CartazesDaParedeNorte, OfertasDaParedeNorte);
            NaParede("Leste", planta.CartazesDaParedeLeste, OfertasDaParedeLeste);
            NaParede("EntradaDoFundo", planta.CartazesDaEntradaDoFundo, OfertasDaEntradaDoFundo);
            return cartazes;
        }

        private static void MontarCartazes(PlantaDoMercadinho planta, Transform pai)
        {
            var fonte = AssetDatabase.LoadAssetAtPath<Font>(CaminhoDaFonte);
            foreach (var (nome, lugar, oferta) in CartazesDasParedes(planta))
            {
                var cartaz = new GameObject(nome).AddComponent<CartazDeParede>();
                cartaz.transform.SetParent(pai, false);
                cartaz.transform.SetLocalPositionAndRotation(lugar.Posicao, lugar.Rotacao);
                cartaz.transform.localScale = Vector3.one * lugar.Escala;
                Ligar(cartaz, "oferta", Oferta(oferta));
                Ligar(cartaz, "fonte", fonte);
            }
        }

        private static OpcaoDeEvolucao Oferta(string nome) =>
            AssetDatabase.LoadAssetAtPath<OpcaoDeEvolucao>($"{PastaDaEvolucao}{nome}.asset");

        // O arquivo também guarda uma cópia oculta de cada referência, que o Inspector não mostra.
        private static InputActionReference AcaoPausar() =>
            AssetDatabase.LoadAllAssetsAtPath(CaminhoDaEntrada).OfType<InputActionReference>()
                .FirstOrDefault(r => r.name == "Player/Pausar" && (r.hideFlags & HideFlags.HideInHierarchy) == 0);

        // Experiência e barreira no jogador; ofertas, avisos de itens e pausa na partida. Reaproveita os componentes que
        // já existirem.
        private static void ConfigurarEvolucao()
        {
            var jogador = Achar("Jogador");
            Ligar(Componente<ExperienciaDoJogador>(jogador), "definicao", AssetDatabase.LoadAssetAtPath<DefinicaoEvolucao>(CaminhoDaEvolucao));
            Ligar(Componente<BarreiraDoJogador>(jogador), "definicao", AssetDatabase.LoadAssetAtPath<DefinicaoBarreira>(CaminhoDaBarreira));

            var partida = Achar("Partida");
            var fonte = AssetDatabase.LoadAssetAtPath<Font>(CaminhoDaFonte);
            Ligar(Componente<EscolhaDeEvolucao>(partida), "fonte", fonte);
            Ligar(Componente<AvisosDeItens>(partida), "fonte", fonte);
            var pausa = Componente<PausaDaPartida>(partida);
            Ligar(pausa, "fonte", fonte);
            Ligar(pausa, "acaoPausar", AcaoPausar());
        }

        private static T Componente<T>(GameObject objeto) where T : Component =>
            objeto.TryGetComponent<T>(out var componente) ? componente : objeto.AddComponent<T>();

        private static void GravarNivel(PlantaDoMercadinho planta, DefinicaoNivel definicao)
        {
            var serializado = new SerializedObject(definicao);
            void Lista(string campo, IReadOnlyList<Retangulo> retangulos)
            {
                var lista = serializado.FindProperty(campo);
                lista.arraySize = retangulos.Count;
                for (var i = 0; i < retangulos.Count; i++)
                {
                    Gravar(lista.GetArrayElementAtIndex(i), retangulos[i]);
                }
            }

            Lista("vaos", System.Array.Empty<Retangulo>());
            Lista("areasSemItensNovos", planta.AreasSemItensNovos);
            Gravar(serializado.FindProperty("areaDosItensNovos"), planta.AreaDosItensNovos);
            Gravar(serializado.FindProperty("limitesDaCamera"), planta.LimitesDaCamera);
            serializado.FindProperty("folgaDosItensNovos").floatValue = PlantaDoMercadinho.FolgaDosItensNovos;
            Lista("areasForaDoFimAntecipado", planta.AreasForaDoFimAntecipado);
            serializado.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(definicao);
        }

        private static void Gravar(SerializedProperty campo, Retangulo retangulo)
        {
            campo.FindPropertyRelative("centro").vector2Value = retangulo.Centro;
            campo.FindPropertyRelative("tamanho").vector2Value = retangulo.Tamanho;
        }

        private static void Ligar(Object componente, string campo, Object valor)
        {
            var serializado = new SerializedObject(componente);
            serializado.FindProperty(campo).objectReferenceValue = valor;
            serializado.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
