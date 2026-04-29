using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BE_H
{
    public class Especialidad
    {

        private int Id;

        public int id
        {
            get { return Id; }
            set { Id = value; }
        }

        private string Nombre;

        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }
        public override string ToString()
        {
            return nombre;
        }

    }
}