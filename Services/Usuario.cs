using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE_H;

namespace Services
{
    public class Usuario
    {
        private string Username;

        public string username
        {
            get { return Username; }
            set { Username = value; }
        }

        private string Password;

        public string password
        {
            get { return Password; }
            set { Password = value; }
        }

        private int Intentos;

        public int intentos
        {
            get { return Intentos; }
            set { Intentos = value; }
        }

        private int Bloqueado;

        public int bloqueado
        {
            get { return Bloqueado; }
            set { Bloqueado = value; }
        }

        private int RolUser;

        public int rolUser
        {
            get { return RolUser; }
            set { RolUser = value; }
        }

        private Idioma Idioma;

        public Idioma idioma
        {
            get { return Idioma; }
            set { Idioma = value; }
        }
        //private Idioma Idioma;
        //public Idioma idioma { get => Idioma; set => Idioma = value; }
    }
}
