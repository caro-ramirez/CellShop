using PdfSharp.Fonts;
using System.IO;

namespace CellShop
{
    // PdfSharp 6.x ya no usa GDI+ para resolver fuentes: hay que decirle
    // explicitamente de donde sacar los bytes de cada tipografia.
    // Esta implementacion lee las fuentes directamente de Windows.
    public class SystemFontResolver : IFontResolver
    {
        public byte[] GetFont(string faceName)
        {
            string carpeta = @"C:\Windows\Fonts\";
            string archivo;

            if (faceName == "Arial#Bold")
                archivo = "arialbd.ttf";
            else if (faceName == "Arial#Italic")
                archivo = "ariali.ttf";
            else if (faceName == "Arial#BoldItalic")
                archivo = "arialbi.ttf";
            else
                archivo = "arial.ttf";

            return File.ReadAllBytes(carpeta + archivo);
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            string faceName = "Arial";

            if (isBold && isItalic) faceName = "Arial#BoldItalic";
            else if (isBold) faceName = "Arial#Bold";
            else if (isItalic) faceName = "Arial#Italic";

            return new FontResolverInfo(faceName);
        }
    }
}