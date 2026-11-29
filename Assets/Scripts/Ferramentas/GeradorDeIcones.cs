#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace ColetorDeCristais.Ferramentas
{
    /// <summary>
    /// Ferramenta só da Editor (não entra no build): tira a foto de um modelo, com fundo transparente, e a salva como
    /// sprite em <c>Assets/Icones/</c>. Usada nas imagens dos cartazes de oferta.
    /// </summary>
    /// <remarks>
    /// Usa uma cena de visualização separada, então a cena aberta não muda. A transparência vem de duas fotos iguais,
    /// uma com fundo preto e outra com fundo branco (<see cref="Recortar"/>): o resultado não depende de o pipeline
    /// gravar o canal alfa. Uso, fora do Play Mode:
    /// <c>ColetorDeCristais.Ferramentas.GeradorDeIcones.Gerar("Assets/.../donut.fbx", "Rosquinha", 35f, 30f);</c>
    /// <para>Confira cada imagem gerada. A primeira foto de um material ainda não desenhado na Editor pode sair errada
    /// (apagada e meio transparente). Se isso acontecer, gere de novo.</para>
    /// </remarks>
    public static class GeradorDeIcones
    {
        /// <summary>Pasta dos sprites.</summary>
        public const string Pasta = "Assets/Icones";

        private const int Lado = 512;
        private const float Folga = 1.08f;

        /// <summary>Gera (ou refaz) o sprite de um modelo.</summary>
        /// <param name="caminhoDoModelo">Caminho do modelo ou prefab no projeto.</param>
        /// <param name="nome">Nome do arquivo, sem extensão.</param>
        /// <param name="inclinacao">Quantos graus a câmera olha de cima.</param>
        /// <param name="giro">Quantos graus o modelo gira em Y.</param>
        /// <returns>O sprite salvo.</returns>
        /// <exception cref="ArgumentException">Se o modelo não existir ou não tiver o que desenhar.</exception>
        public static Sprite Gerar(string caminhoDoModelo, string nome, float inclinacao, float giro)
        {
            var modelo = AssetDatabase.LoadAssetAtPath<GameObject>(caminhoDoModelo);
            if (modelo == null)
            {
                throw new ArgumentException($"Modelo não encontrado: {caminhoDoModelo}.", nameof(caminhoDoModelo));
            }

            var imagem = Fotografar(modelo, inclinacao, giro);
            try
            {
                Directory.CreateDirectory(Pasta);
                var caminho = $"{Pasta}/{nome}.png";
                File.WriteAllBytes(caminho, imagem.EncodeToPNG());
                AssetDatabase.ImportAsset(caminho);
                var importador = (TextureImporter)AssetImporter.GetAtPath(caminho);
                importador.textureType = TextureImporterType.Sprite;
                importador.spriteImportMode = SpriteImportMode.Single;
                importador.alphaIsTransparency = true;
                importador.mipmapEnabled = true; // aparecem bem pequenos nos cartazes das paredes
                importador.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Sprite>(caminho);
            }
            finally
            {
                Object.DestroyImmediate(imagem);
            }
        }

        /// <summary>
        /// Recupera a cor e a transparência de um pixel fotografado com fundo preto e com fundo branco. O que muda
        /// entre as fotos é o fundo que aparece através dele.
        /// </summary>
        /// <param name="noPreto">O pixel na foto com fundo preto.</param>
        /// <param name="noBranco">O pixel na foto com fundo branco.</param>
        public static Color Recortar(Color noPreto, Color noBranco)
        {
            var diferenca = (noBranco.r - noPreto.r + noBranco.g - noPreto.g + noBranco.b - noPreto.b) / 3f;
            var alfa = Mathf.Clamp01(1f - diferenca);
            if (alfa < 0.004f)
            {
                return Color.clear;
            }

            return new Color(
                Mathf.Clamp01(noPreto.r / alfa), Mathf.Clamp01(noPreto.g / alfa), Mathf.Clamp01(noPreto.b / alfa), alfa);
        }

        private static Texture2D Fotografar(GameObject modelo, float inclinacao, float giro)
        {
            var cena = EditorSceneManager.NewPreviewScene();
            var alvo = new RenderTexture(Lado, Lado, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 };
            try
            {
                var objeto = Object.Instantiate(modelo);
                EditorSceneManager.MoveGameObjectToScene(objeto, cena);
                objeto.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0f, giro, 0f));
                var desenhos = objeto.GetComponentsInChildren<Renderer>();
                if (desenhos.Length == 0)
                {
                    throw new ArgumentException($"{modelo.name} não tem o que desenhar.", nameof(modelo));
                }

                var limites = desenhos[0].bounds;
                foreach (var desenho in desenhos)
                {
                    limites.Encapsulate(desenho.bounds);
                }

                var luz = new GameObject("Luz").AddComponent<Light>();
                EditorSceneManager.MoveGameObjectToScene(luz.gameObject, cena);
                luz.type = LightType.Directional;
                luz.intensity = 1.6f;
                luz.transform.rotation = Quaternion.Euler(45f, 150f, 0f);

                var camera = new GameObject("Camera").AddComponent<Camera>();
                EditorSceneManager.MoveGameObjectToScene(camera.gameObject, cena);
                camera.scene = cena;
                camera.orthographic = true;
                camera.transform.rotation = Quaternion.Euler(inclinacao, 180f, 0f);
                camera.transform.position = limites.center - camera.transform.forward * (limites.size.magnitude * 2f + 1f);
                camera.nearClipPlane = 0.01f;
                camera.farClipPlane = limites.size.magnitude * 4f + 2f;
                camera.orthographicSize = MeioEnquadramento(limites, camera.transform) * Folga;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.allowHDR = false;
                camera.targetTexture = alvo;
                var dados = camera.GetUniversalAdditionalCameraData();
                dados.renderPostProcessing = false;
                dados.renderShadows = false;

                var noPreto = Renderizar(camera, alvo, Color.black);
                var noBranco = Renderizar(camera, alvo, Color.white);
                var pixels = noPreto.GetPixels();
                var brancos = noBranco.GetPixels();
                for (var i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Recortar(pixels[i], brancos[i]);
                }

                noPreto.SetPixels(pixels);
                noPreto.Apply();
                Object.DestroyImmediate(noBranco);
                return noPreto;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(cena);
                alvo.Release();
                Object.DestroyImmediate(alvo);
            }
        }

        // Metade do lado do quadrado que contém a caixa do modelo, vista pela câmera.
        private static float MeioEnquadramento(Bounds limites, Transform camera)
        {
            var maior = 0f;
            for (var canto = 0; canto < 8; canto++)
            {
                var sinais = new Vector3((canto & 1) == 0 ? -1f : 1f, (canto & 2) == 0 ? -1f : 1f, (canto & 4) == 0 ? -1f : 1f);
                var naCamera = camera.InverseTransformDirection(Vector3.Scale(limites.extents, sinais));
                maior = Mathf.Max(maior, Mathf.Abs(naCamera.x), Mathf.Abs(naCamera.y));
            }

            return maior;
        }

        private static Texture2D Renderizar(Camera camera, RenderTexture alvo, Color fundo)
        {
            camera.backgroundColor = fundo;
            camera.Render();
            var anterior = RenderTexture.active;
            RenderTexture.active = alvo;
            var foto = new Texture2D(alvo.width, alvo.height, TextureFormat.RGBA32, false);
            foto.ReadPixels(new Rect(0f, 0f, alvo.width, alvo.height), 0, 0);
            foto.Apply();
            RenderTexture.active = anterior;
            return foto;
        }
    }
}
#endif
