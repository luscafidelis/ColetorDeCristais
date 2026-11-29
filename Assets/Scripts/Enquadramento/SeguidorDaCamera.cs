using System;
using ColetorDeCristais.Nivel;
using UnityEngine;

namespace ColetorDeCristais.Enquadramento
{
    /// <summary>
    /// Movimento da câmera que segue o personagem, em C# puro: junta o enquadramento, o zoom e a ida até o chefe.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>A câmera se aproxima aos poucos da mira e da distância certas. Se ficar para trás (ex.: numa investida), ela
    /// acompanha o personagem para ele não sair da área segura da tela.</item>
    /// <item>Na ida até o chefe e na volta, a mira desliza entre a do personagem e a do chefe. Nessa hora, o personagem
    /// pode sair da tela.</item>
    /// </list>
    /// </remarks>
    public sealed class SeguidorDaCamera
    {
        private readonly ParametrosDaCamera _parametros;
        private readonly Retangulo _limites;
        private Vector2 _miraDoPersonagem;
        private Vector2 _miraDoChefe;
        private float _distancia;
        private float _progressoAteOChefe;

        /// <summary>Cria o movimento. Chame <see cref="Posicionar"/> antes de <see cref="Atualizar"/>.</summary>
        /// <param name="parametros">Os valores da câmera.</param>
        /// <param name="limites">Os limites do mapa.</param>
        /// <exception cref="ArgumentException">Se os limites forem inválidos.</exception>
        public SeguidorDaCamera(ParametrosDaCamera parametros, Retangulo limites)
        {
            if (!limites.Valido)
            {
                throw new ArgumentException("Os limites da câmera precisam ser um retângulo válido.", nameof(limites));
            }

            _parametros = parametros;
            _limites = limites;
        }

        /// <summary>O ponto do chão no meio da tela.</summary>
        public Vector2 Mira { get; private set; }

        /// <summary>O enquadramento do último quadro.</summary>
        public EnquadramentoDaCamera Enquadramento { get; private set; }

        /// <summary>Onde a câmera fica.</summary>
        public Vector3 Posicao => Enquadramento.Posicao(Mira);

        /// <summary>Põe a câmera direto no lugar, sem deslizar.</summary>
        /// <param name="personagem">Posição do personagem no chão.</param>
        /// <param name="tamanho">Tamanho do personagem.</param>
        /// <param name="proporcao">Largura da tela dividida pela altura.</param>
        /// <exception cref="ArgumentException">Se a proporção for inválida.</exception>
        public void Posicionar(Vector2 personagem, float tamanho, float proporcao)
        {
            _distancia = _parametros.Zoom.Distancia(tamanho);
            _progressoAteOChefe = 0f;
            Enquadrar(proporcao);
            _miraDoPersonagem = Enquadramento.Mirar(personagem, _limites);
            Mira = _miraDoPersonagem;
        }

        /// <summary>Move a câmera num quadro. Com o tempo parado, ela não desliza.</summary>
        /// <param name="personagem">Posição do personagem no chão.</param>
        /// <param name="tamanho">Tamanho do personagem.</param>
        /// <param name="proporcao">Largura da tela dividida pela altura.</param>
        /// <param name="chefe">Posição do chefe no chão enquanto ele aparece, ou nulo.</param>
        /// <param name="deltaTempo">Segundos do quadro.</param>
        /// <exception cref="ArgumentException">Se a proporção for inválida.</exception>
        public void Atualizar(Vector2 personagem, float tamanho, float proporcao, Vector2? chefe, float deltaTempo)
        {
            _distancia = Mathf.Lerp(_distancia, _parametros.Zoom.Distancia(tamanho),
                Suavizacao.Fracao(_parametros.TempoDoZoom, deltaTempo));
            Enquadrar(proporcao);

            var mira = Vector2.Lerp(_miraDoPersonagem, Enquadramento.Mirar(personagem, _limites),
                Suavizacao.Fracao(_parametros.TempoParaSeguir, deltaTempo));
            _miraDoPersonagem = Enquadramento.Segurar(mira, personagem);

            // Na volta, o chefe já sumiu: vale o último lugar dele.
            if (chefe.HasValue)
            {
                _miraDoChefe = Enquadramento.Mirar(chefe.Value, _limites);
            }

            _progressoAteOChefe = Suavizacao.Andar(_progressoAteOChefe, chefe.HasValue, _parametros.TempoAteOChefe, deltaTempo);
            Mira = Vector2.Lerp(_miraDoPersonagem, _miraDoChefe, Suavizacao.Curva(_progressoAteOChefe));
        }

        private void Enquadrar(float proporcao) =>
            Enquadramento = new EnquadramentoDaCamera(
                _parametros.Inclinacao, _parametros.Lente, proporcao, _distancia, _parametros.Margens);
    }
}
