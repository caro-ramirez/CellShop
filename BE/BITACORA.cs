using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class BITACORA
    {
        private string Usuario;

        public string usuario
        {
            get { return Usuario; }
            set { Usuario = value; }
        }

        private DateTime Horario;

        public DateTime horario
        {
            get { return Horario; }
            set { Horario = value; }
        }

        private string Accion;

        public string accion
        {
            get { return Accion; }
            set { Accion = value; }
        }
    }
}
