using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLL_H
{
    public class Observador : IObservador
    {
        private readonly Form formulario;

        public Observador(Form formulario)
        {
            this.formulario = formulario;
        }

        public void Update(Sujeto sujeto)
        {
            TraducirControlYDescendientes(formulario);
        }

        /// <summary>
        /// T05 - Antes esto solo miraba los controles de PRIMER NIVEL del formulario
        /// (mas un par de casos especiales como GroupBox). Cualquier control dentro
        /// de un Panel, un TabPage, o un GroupBox anidado dentro de otro control
        /// nunca se traducia porque la recursion no bajaba mas de un nivel.
        /// Ahora se recorre TODO el arbol de controles de forma genuinamente
        /// recursiva: Panel, GroupBox, TabControl/TabPage, o cualquier otro
        /// contenedor funcionan igual, porque todos heredan de Control y exponen
        /// su propia coleccion Controls.
        /// </summary>
        private void TraducirControlYDescendientes(Control control)
        {
            // Casos especiales: estos no guardan sus elementos en Control.Controls,
            // asi que hay que recorrerlos aparte (ToolStripItems y DataGridViewColumn
            // no son Control).
            if (control is MenuStrip menu)
            {
                var items = HelperStripMenu.GetToolStripMenuItemsRecursive(menu.Items);
                items.ToList().ForEach(TraducirElementoSiSePuede);
            }
            else if (control is StatusStrip status)
            {
                var items = HelperStripMenu.GetStatusStripItems(status.Items);
                items.ToList().ForEach(TraducirElementoSiSePuede);
            }
            else if (control is DataGridView grid)
            {
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    TraducirElementoSiSePuede(column);
                }
            }

            // Traducir el control actual (si tiene Tag + Text/HeaderText)
            TraducirElementoSiSePuede(control);

            // Bajar recursivamente a CUALQUIER hijo, sea cual sea el tipo de contenedor
            foreach (Control hijo in control.Controls)
            {
                TraducirControlYDescendientes(hijo);
            }
        }

        private void TraducirElementoSiSePuede(object elemento)
        {
            if (HelperPropiedades.HasProperty(elemento, "Tag") && HelperPropiedades.HasProperty(elemento, "Text") && HelperPropiedades.GetPropertyValue(elemento, "Tag") != null)
            {
                var tag = HelperPropiedades.GetPropertyValue(elemento, "Tag");
                var text = HelperPropiedades.GetPropertyValue(elemento, "Text");
                var traduccion = Traducir(tag?.ToString(), text?.ToString());
                HelperPropiedades.SetPropertyValue(elemento, "Text", traduccion);
            }
            else if (HelperPropiedades.HasProperty(elemento, "Tag") && HelperPropiedades.HasProperty(elemento, "HeaderText") && HelperPropiedades.GetPropertyValue(elemento, "Tag") != null)
            {
                var tag = HelperPropiedades.GetPropertyValue(elemento, "Tag");
                var text = HelperPropiedades.GetPropertyValue(elemento, "HeaderText");
                var traduccion = Traducir(tag?.ToString(), text?.ToString());
                HelperPropiedades.SetPropertyValue(elemento, "HeaderText", traduccion);
            }
        }

        private string Traducir(string tag, string defaultText = "")
        {
            string finalTag = tag;
            string stringFinal = defaultText;
            if (tag.Contains("#"))
            {
                finalTag = GetStringBetweenCharacters(tag, '#', '#');
            }
            var traduccion = IdiomaService.GetInstance.GetTraduccion(finalTag);
            stringFinal = tag.Contains("#") ? tag.Replace("#" + finalTag + "#", traduccion) : traduccion;
            if (!string.IsNullOrEmpty(stringFinal))
            {
                return stringFinal;
            }

            return defaultText;
        }

        public static string GetStringBetweenCharacters(string input, char charFrom, char charTo)
        {
            int posFrom = input.IndexOf(charFrom);
            if (posFrom != -1) //if found char
            {
                int posTo = input.IndexOf(charTo, posFrom + 1);
                if (posTo != -1) //if found char
                {
                    return input.Substring(posFrom + 1, posTo - posFrom - 1);
                }
            }

            return string.Empty;
        }
    }
}
