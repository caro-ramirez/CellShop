using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Cliente
    {
        public static List<Cliente> Clientes = new List<Cliente>();

        private string c_Nombre;

        public string c_nombre
        {
            get { return c_Nombre; }
            set { c_Nombre = value; }
        }

        private string c_Apellido;

        public string c_apellido
        {
            get { return c_Apellido; }
            set { c_Apellido = value; }
        }

        private int c_DNI;

        public int c_dni
        {
            get { return c_DNI; }
            set { c_DNI = value; }
        }
    }
}
