using BE_H;
using DAL_H;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_H
{
    public class Gerente : Empleado
    {
        public void PagarFactura(Compra compra)
        {

            MP_COMPRAS mp = new MP_COMPRAS();

            mp.Insertar(compra);
        }

    }
}
