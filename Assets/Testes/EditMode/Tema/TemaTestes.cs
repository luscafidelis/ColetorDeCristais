using ColetorDeCristais.Tema;
using NUnit.Framework;
using UnityEngine;

namespace ColetorDeCristais.Testes.Tema
{
    /// <summary>Testes do tema: as cores decididas (<see cref="PaletaDoTema"/>).</summary>
    public class TemaTestes
    {
        [Test]
        public void Paleta_CoresDecididas()
        {
            Assert.AreEqual("5A0F14", ColorUtility.ToHtmlStringRGB(PaletaDoTema.Sangue));
            Assert.AreEqual("8E3B3B", ColorUtility.ToHtmlStringRGB(PaletaDoTema.Carne));
            Assert.AreEqual("6B7A3A", ColorUtility.ToHtmlStringRGB(PaletaDoTema.Gosma));
            Assert.AreEqual("4A0D14", ColorUtility.ToHtmlStringRGB(PaletaDoTema.Contorno));
        }
    }
}
