using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class IdiomaControl
    {
        private string idioma;
        private string codControl;
        private string traduccion;

        public string Idioma { get => idioma; set => idioma = value; }
        public string CodControl { get => codControl; set => codControl = value; }
        public string Traduccion { get => traduccion; set => traduccion = value; }
    }
}
