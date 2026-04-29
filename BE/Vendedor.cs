using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Vendedor : Empleado
    {

        private int IdVendedor;

        public int matricula
        {
            get { return IdVendedor; }
            set { IdVendedor = value; }
        }



    }
}
