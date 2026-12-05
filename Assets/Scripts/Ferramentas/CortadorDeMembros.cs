#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Inimigos;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Ferramenta só da Editor (não entra no build): recorta do modelo do chefe da arena o pedaço de cada membro que cai
    /// e cria os itens dele.
    /// </summary>
    /// <remarks>
    /// <para>Para cada membro de <see cref="Membros"/>, o pedaço é a parte da malha do modelo cujos vértices têm o osso do
    /// membro, ou um filho dele, como o de maior peso (<see cref="RecorteDaMalha"/>), na pose de origem do modelo,
    /// centrada. A malha é gravada em <see cref="PastaDasMalhas"/> (é uma modificação do modelo de terceiros, por isso fica
    /// junto dele).</para>
    /// <para>O item é uma variante do prefab <c>Cristal</c>, como as comidas: com a definição <c>MembroDoChefe</c>, a
    /// gema desligada e o filho <c>Visual/Membro</c> com a malha e os materiais do modelo, com o maior lado em
    /// <see cref="MaiorLado"/>. A lista de membros do asset <c>ChefeDaArena</c> é preenchida com os ossos e os itens, na
    /// ordem em que caem.</para>
    /// <para>Rode com a Editor aberta, fora do Play Mode:
    /// <c>ColetorDeCristais.Ferramentas.CortadorDeMembros.Cortar();</c>. Rodar de novo atualiza as malhas e os itens no
    /// lugar, mantendo as referências.</para>
    /// </remarks>
    public static class CortadorDeMembros
    {
        /// <summary>O prefab com o modelo do chefe.</summary>
        public const string CaminhoDoModelo = "Assets/Prefabs/VisualChefeTutorial.prefab";

        /// <summary>Pasta das malhas recortadas.</summary>
        public const string PastaDasMalhas = "Assets/Terceiros/Lu1X-F34/MeatMonstrosity/Membros";

        /// <summary>O prefab de base dos itens.</summary>
        public const string CaminhoDoCristal = "Assets/Prefabs/Cristal.prefab";

        /// <summary>A definição dos itens dos membros.</summary>
        public const string CaminhoDaDefinicao = "Assets/Dados/Cristais/MembroDoChefe.asset";

        /// <summary>O asset do chefe, que recebe a lista de membros.</summary>
        public const string CaminhoDoChefe = "Assets/Dados/Inimigos/ChefeDaArena.asset";

        /// <summary>O maior lado do pedaço no item, em metros.</summary>
        public const float MaiorLado = 0.8f;

        /// <summary>Os membros, na ordem em que caem: o nome do item e o osso do modelo.</summary>
        public static readonly IReadOnlyList<(string Nome, string Osso)> Membros = new[]
        {
            ("BracoEsquerdo", "l.arm.1"),
            ("BracoDireito", "r.arm"),
            ("Cabeca", "head"),
        };

        /// <summary>Caminho do prefab do item de um membro.</summary>
        public static string CaminhoDoPedaco(string nome) => $"Assets/Prefabs/Membro_{nome}.prefab";

        /// <summary>Caminho da malha recortada de um membro.</summary>
        public static string CaminhoDaMalha(string nome) => $"{PastaDasMalhas}/Membro_{nome}.asset";

        /// <summary>Recorta os membros, cria ou atualiza os itens e liga a lista do chefe.</summary>
        /// <returns>Um resumo do que foi feito.</returns>
        public static string Cortar()
        {
            var modelo = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoDoModelo);
            var cristal = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoDoCristal);
            var definicao = AssetDatabase.LoadAssetAtPath<DefinicaoCristal>(CaminhoDaDefinicao);
            var chefe = AssetDatabase.LoadAssetAtPath<DefinicaoChefeDaArena>(CaminhoDoChefe);
            var pele = modelo != null ? modelo.GetComponentInChildren<SkinnedMeshRenderer>() : null;
            if (pele == null || pele.sharedMesh == null || cristal == null || definicao == null || chefe == null)
            {
                Debug.LogError("CortadorDeMembros: falta o modelo do chefe, o prefab Cristal, a definição MembroDoChefe ou o asset ChefeDaArena.");
                return "nada feito";
            }

            if (!AssetDatabase.IsValidFolder(PastaDasMalhas))
            {
                AssetDatabase.CreateFolder(PastaDasMalhas.Substring(0, PastaDasMalhas.LastIndexOf('/')), "Membros");
            }

            var malha = pele.sharedMesh;
            var ossos = pele.bones;
            var maiorPeso = malha.boneWeights.Select(peso => peso.boneIndex0).ToArray();
            var lista = new List<MembroDoChefe>();
            var resumo = new List<string>();
            foreach (var (nome, osso) in Membros)
            {
                var raiz = ossos.FirstOrDefault(o => o.name == osso);
                if (raiz == null)
                {
                    Debug.LogError($"CortadorDeMembros: o modelo não tem o osso {osso}.");
                    return "nada feito";
                }

                var doMembro = new HashSet<int>(Enumerable.Range(0, ossos.Length).Where(i => ossos[i].IsChildOf(raiz)));
                var pedaco = Recortar(malha, maiorPeso, doMembro, pele.sharedMaterials, out var materiais);
                pedaco.name = $"Membro_{nome}";
                var malhaGravada = Gravar(pedaco, CaminhoDaMalha(nome));
                var prefab = CriarItem(cristal, definicao, nome, malhaGravada, materiais);
                lista.Add(new MembroDoChefe(osso, prefab));
                resumo.Add($"{nome}: {malhaGravada.vertexCount} vértices, {materiais.Length} materiais, {malhaGravada.bounds.size}");
            }

            var serializado = new SerializedObject(chefe);
            var propriedade = serializado.FindProperty("membros");
            propriedade.arraySize = lista.Count;
            for (var i = 0; i < lista.Count; i++)
            {
                var item = propriedade.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("osso").stringValue = lista[i].Osso;
                item.FindPropertyRelative("pedaco").objectReferenceValue = lista[i].Pedaco;
            }

            serializado.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(chefe);
            AssetDatabase.SaveAssetIfDirty(chefe);
            return string.Join(" | ", resumo);
        }

        // O recorte de todas as submalhas, centrado, só com as submalhas que ficaram com triângulos.
        private static Mesh Recortar(Mesh malha, IReadOnlyList<int> maiorPeso, ICollection<int> ossos,
            Material[] materiaisDoModelo, out Material[] materiais)
        {
            var mapa = new Dictionary<int, int>();
            var usados = new List<int>();
            var submalhas = new List<List<int>>();
            var escolhidos = new List<Material>();
            for (var sub = 0; sub < malha.subMeshCount; sub++)
            {
                var recorte = RecorteDaMalha.Recortar(malha.GetTriangles(sub), maiorPeso, ossos, mapa, usados);
                if (recorte.Count > 0)
                {
                    submalhas.Add(recorte);
                    escolhidos.Add(materiaisDoModelo[Mathf.Min(sub, materiaisDoModelo.Length - 1)]);
                }
            }

            var posicoes = malha.vertices;
            var normais = malha.normals;
            var tangentes = malha.tangents;
            var uvs = malha.uv;
            var novas = usados.Select(i => posicoes[i]).ToArray();
            var centro = GeometryUtility.CalculateBounds(novas, Matrix4x4.identity).center;
            var pedaco = new Mesh
            {
                vertices = novas.Select(p => p - centro).ToArray(),
                subMeshCount = submalhas.Count,
            };
            if (normais.Length == posicoes.Length) pedaco.normals = usados.Select(i => normais[i]).ToArray();
            if (tangentes.Length == posicoes.Length) pedaco.tangents = usados.Select(i => tangentes[i]).ToArray();
            if (uvs.Length == posicoes.Length) pedaco.uv = usados.Select(i => uvs[i]).ToArray();
            for (var sub = 0; sub < submalhas.Count; sub++)
            {
                pedaco.SetTriangles(submalhas[sub], sub);
            }

            pedaco.RecalculateBounds();
            materiais = escolhidos.ToArray();
            return pedaco;
        }

        // Grava a malha; se já existe, troca o conteúdo no lugar, para manter as referências.
        private static Mesh Gravar(Mesh malha, string caminho)
        {
            var existente = AssetDatabase.LoadAssetAtPath<Mesh>(caminho);
            if (existente == null)
            {
                AssetDatabase.CreateAsset(malha, caminho);
                return malha;
            }

            existente.Clear();
            EditorUtility.CopySerialized(malha, existente);
            existente.name = malha.name;
            Object.DestroyImmediate(malha);
            EditorUtility.SetDirty(existente);
            AssetDatabase.SaveAssetIfDirty(existente);
            return existente;
        }

        // A variante do Cristal com a definição, a gema desligada e o pedaço no Visual.
        private static GameObject CriarItem(GameObject cristal, DefinicaoCristal definicao, string nome, Mesh malha,
            Material[] materiais)
        {
            var caminho = CaminhoDoPedaco(nome);
            var existe = AssetDatabase.LoadAssetAtPath<GameObject>(caminho) != null;
            var raiz = existe ? PrefabUtility.LoadPrefabContents(caminho) : (GameObject)PrefabUtility.InstantiatePrefab(cristal);
            try
            {
                raiz.name = $"Membro_{nome}";
                var coletavel = raiz.GetComponent<CristalColetavel>();
                var serializado = new SerializedObject(coletavel);
                serializado.FindProperty("definicao").objectReferenceValue = definicao;
                serializado.ApplyModifiedPropertiesWithoutUndo();

                var visual = raiz.transform.Find("Visual");
                var gema = raiz.GetComponentsInChildren<Transform>(true).FirstOrDefault(filho => filho.name == "Gema");
                if (gema != null)
                {
                    gema.gameObject.SetActive(false);
                }

                var membro = visual.Find("Membro");
                if (membro == null)
                {
                    membro = new GameObject("Membro", typeof(MeshFilter), typeof(MeshRenderer)).transform;
                    membro.SetParent(visual, false);
                }

                membro.GetComponent<MeshFilter>().sharedMesh = malha;
                membro.GetComponent<MeshRenderer>().sharedMaterials = materiais;
                var tamanho = malha.bounds.size;
                var escala = MaiorLado / Mathf.Max(tamanho.x, tamanho.y, tamanho.z, 0.0001f);
                membro.localPosition = Vector3.zero;
                membro.localRotation = Quaternion.identity;
                membro.localScale = Vector3.one * escala;
                return PrefabUtility.SaveAsPrefabAsset(raiz, caminho);
            }
            finally
            {
                if (existe)
                {
                    PrefabUtility.UnloadPrefabContents(raiz);
                }
                else
                {
                    Object.DestroyImmediate(raiz);
                }
            }
        }
    }
}
#endif
