using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;


namespace BE_H
{
    public class Usuari0
    {
        public Usuari0()
        { }

        public Usuari0(int i, string n)
        {
            id = i;
            nombre = n;
        }

        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }


        private List<Menu> permisos = new List<Menu>();

        public List<Menu> Permisos
        {
            get { return permisos; }

        }
    }
}
