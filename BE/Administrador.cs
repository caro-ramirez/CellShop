using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Administrador : Empleado
    {

        private bool Admin;

        public bool admin
        {
            get { return Admin; }
            set { Admin = true; }
        }



    }
}
