using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class ControlUsuario
    {
        private string codControl;
        private string descripcion;

        public string CodControl { get => codControl; set => codControl = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
    }
}
