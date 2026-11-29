using System;
using System.Collections.Generic;
using System.Text;

namespace ColetorDeCristais.Testes.Apoio
{
    /// <summary>
    /// Lê, do próprio arquivo TTF, os caracteres que uma fonte tem (tabela <c>cmap</c>, formato 4, que cobre os
    /// caracteres comuns).
    /// </summary>
    /// <remarks>
    /// <c>Font.HasCharacter</c> não serve para isto: numa fonte dinâmica, ele também aceita os caracteres que a Unity
    /// buscaria em outra fonte.
    /// </remarks>
    internal static class CaracteresDaFonte
    {
        /// <summary>Os caracteres que a fonte desenha.</summary>
        /// <param name="arquivo">O conteúdo do arquivo TTF.</param>
        /// <exception cref="InvalidOperationException">Se o arquivo não tiver uma tabela <c>cmap</c> no formato 4.</exception>
        public static HashSet<char> Ler(byte[] arquivo)
        {
            var cmap = Tabela(arquivo, "cmap");
            var quantidade = Numero16(arquivo, cmap + 2);
            for (var i = 0; i < quantidade; i++)
            {
                var registro = cmap + 4 + i * 8;
                var plataforma = Numero16(arquivo, registro);
                var tabela = cmap + Numero32(arquivo, registro + 4);
                // 0 e 3 são as plataformas com códigos Unicode (na 3, só a codificação 1).
                var unicode = plataforma == 0 || (plataforma == 3 && Numero16(arquivo, registro + 2) == 1);
                if (unicode && Numero16(arquivo, tabela) == 4)
                {
                    return LerFormato4(arquivo, tabela);
                }
            }

            throw new InvalidOperationException("A fonte não tem uma tabela cmap Unicode no formato 4.");
        }

        private static HashSet<char> LerFormato4(byte[] arquivo, int tabela)
        {
            // Cada segmento tem o fim, o início, a diferença até o número do desenho e, se não for zero, onde
            // estão os números dos desenhos. O desenho 0 é o de "caractere que falta".
            var caracteres = new HashSet<char>();
            var dobro = Numero16(arquivo, tabela + 6);
            var fins = tabela + 14;
            var inicios = fins + dobro + 2;
            var diferencas = inicios + dobro;
            var posicoes = diferencas + dobro;
            for (var segmento = 0; segmento < dobro; segmento += 2)
            {
                var fim = Numero16(arquivo, fins + segmento);
                var inicio = Numero16(arquivo, inicios + segmento);
                var diferenca = Numero16(arquivo, diferencas + segmento);
                var posicao = Numero16(arquivo, posicoes + segmento);
                for (var codigo = inicio; codigo <= fim && codigo < 0xFFFF; codigo++)
                {
                    var desenho = codigo;
                    if (posicao != 0)
                    {
                        desenho = Numero16(arquivo, posicoes + segmento + posicao + (codigo - inicio) * 2);
                    }

                    if ((posicao == 0 || desenho != 0) && ((desenho + diferenca) & 0xFFFF) != 0)
                    {
                        caracteres.Add((char)codigo);
                    }
                }
            }

            return caracteres;
        }

        private static int Tabela(byte[] arquivo, string nome)
        {
            var quantidade = Numero16(arquivo, 4);
            for (var i = 0; i < quantidade; i++)
            {
                var registro = 12 + i * 16;
                if (Encoding.ASCII.GetString(arquivo, registro, 4) == nome)
                {
                    return Numero32(arquivo, registro + 8);
                }
            }

            throw new InvalidOperationException($"A fonte não tem a tabela {nome}.");
        }

        private static int Numero16(byte[] arquivo, int posicao) => (arquivo[posicao] << 8) | arquivo[posicao + 1];

        private static int Numero32(byte[] arquivo, int posicao) =>
            (Numero16(arquivo, posicao) << 16) | Numero16(arquivo, posicao + 2);
    }
}
