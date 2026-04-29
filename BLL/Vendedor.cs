using BE_H;
using DAL_H;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_H
{
    public class Vendedor
    {
        public void GenerarVenta(Venta venta) { 
        
            MP_VENTAS mp = new MP_VENTAS();

            mp.Insertar(venta);
        }

    }
}
