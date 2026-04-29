using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Idioma
    {
        private string nombreIdioma;
        private string descripcion;

        public Idioma(string nombreIdioma, string descripcion)
        {
            this.nombreIdioma = nombreIdioma;
            this.descripcion = descripcion;
        }

        public Idioma()
        {
        }

        public string NombreIdioma { get => nombreIdioma; set => nombreIdioma = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }

    }
}
