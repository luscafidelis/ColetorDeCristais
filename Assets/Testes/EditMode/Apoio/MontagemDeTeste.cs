using System.Reflection;
using ColetorDeCristais.Corpo;
using ColetorDeCristais.Cristais;
using ColetorDeCristais.Evolucao;
using ColetorDeCristais.Habilidades;
using ColetorDeCristais.Movimento;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ColetorDeCristais.Testes.Apoio
{
    /// <summary>
    /// Apoio aos testes que montam componentes: fora do Play Mode, a Unity não chama <c>Awake</c>, <c>Start</c> nem
    /// <c>Update</c> deles, então os testes chamam.
    /// </summary>
    internal static class MontagemDeTeste
    {
        /// <summary>Longe dos objetos da cena aberta na Editor.</summary>
        public static readonly Vector3 Origem = new Vector3(-5000f, 0f, 5000f);

        /// <summary>Chama um método privado (ex.: <c>Awake</c>) e devolve o resultado dele.</summary>
        public static object Chamar(object alvo, string metodo, params object[] argumentos)
        {
            var encontrado = alvo.GetType().GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(encontrado, $"{alvo.GetType().Name} sem {metodo}");
            return encontrado.Invoke(alvo, argumentos);
        }

        /// <summary>Muda um campo privado.</summary>
        public static void Definir(object alvo, string campo, object valor)
        {
            var encontrado = alvo.GetType().GetField(campo, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(encontrado, $"{alvo.GetType().Name} sem {campo}");
            encontrado.SetValue(alvo, valor);
        }

        /// <summary>Preenche uma referência do Inspector.</summary>
        public static void Ligar(Object componente, string campo, Object valor)
        {
            var serializado = new SerializedObject(componente);
            serializado.FindProperty(campo).objectReferenceValue = valor;
            serializado.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Carrega um asset do jogo; o teste falha se ele não existir.</summary>
        public static T Asset<T>(string caminho) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(caminho);
            Assert.IsNotNull(asset, caminho);
            return asset;
        }

        /// <summary>Carrega um efeito do jogo pelo nome do arquivo.</summary>
        public static EfeitoDeCristal Efeito(string nome) =>
            Asset<EfeitoDeCristal>($"Assets/Dados/Cristais/Efeitos/{nome}.asset");

        /// <summary>Carrega uma opção de oferta do jogo pelo nome (ex.: "Pimenta").</summary>
        public static OpcaoDeEvolucao Opcao(string nome) =>
            Asset<OpcaoDeEvolucao>($"Assets/Dados/Evolucao/Opcao{nome}.asset");

        /// <summary>
        /// Cria um jogador com todos os componentes usados pelos itens e os valores dos assets do jogo, já com o
        /// <c>Awake</c> chamado. Quem cria precisa destruir.
        /// </summary>
        public static GameObject CriarJogador()
        {
            var jogador = new GameObject("JogadorDeTeste");
            jogador.transform.position = Origem + Vector3.up;
            jogador.AddComponent<CharacterController>();
            jogador.AddComponent<ColetorDoJogador>();
            var movimento = jogador.AddComponent<MovimentoDoJogador>();
            var investida = jogador.AddComponent<InvestidaDoJogador>();
            var ima = jogador.AddComponent<ImaDoJogador>();
            var barreira = jogador.AddComponent<BarreiraDoJogador>();
            var experiencia = jogador.AddComponent<ExperienciaDoJogador>();
            var corpo = jogador.AddComponent<CorpoDoJogador>();
            Ligar(investida, "definicao", Asset<DefinicaoInvestida>("Assets/Dados/Habilidades/Investida.asset"));
            Ligar(ima, "definicao", Asset<DefinicaoIma>("Assets/Dados/Habilidades/Ima.asset"));
            Ligar(barreira, "definicao", Asset<DefinicaoBarreira>("Assets/Dados/Corpo/Barreira.asset"));
            Ligar(experiencia, "definicao", Asset<DefinicaoEvolucao>("Assets/Dados/Evolucao/Evolucao.asset"));
            Ligar(corpo, "definicao", Asset<DefinicaoCorpo>("Assets/Dados/Corpo/Corpo.asset"));
            foreach (var componente in new MonoBehaviour[] { movimento, investida, ima, barreira, experiencia, corpo })
            {
                Chamar(componente, "Awake");
            }

            return jogador;
        }
    }
}
