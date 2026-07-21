using System;
using System.Windows.Forms;
using BLL_H;

namespace CellShop
{
    /// reutiliza el MISMO diccionario cacheado por IdiomaService (misma tabla
    /// Control/IdiomaControl, mismo patron Observer) para traducir esos strings.
    public static class Traductor
    {
        public static string T(string codControl, string textoPorDefecto)
        {
            var traduccion = IdiomaService.GetInstance.GetTraduccion(codControl);
            return string.IsNullOrEmpty(traduccion) ? textoPorDefecto : traduccion;
        }

        public static DialogResult MostrarMensaje(
            string codControlMensaje,
            string textoPorDefecto,
            string codControlTitulo = null,
            string tituloPorDefecto = "",
            MessageBoxButtons botones = MessageBoxButtons.OK,
            MessageBoxIcon icono = MessageBoxIcon.None)
        {
            string mensaje = T(codControlMensaje, textoPorDefecto);
            string titulo = codControlTitulo != null ? T(codControlTitulo, tituloPorDefecto) : tituloPorDefecto;

            return MessageBox.Show(mensaje, titulo, botones, icono);
        }
    }
}

