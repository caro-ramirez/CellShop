using BE_H;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_H
{
    public class Empleado
    {
        public List<BE_H.Venta> ListarVentas()
        {

            DAL_H.MP_VENTAS mp = new DAL_H.MP_VENTAS();

            return mp.ListarVentas();

        }
        public List<BE_H.Venta> ListarVentasHorario(DateTime horario, DateTime horario2)
        {

            DAL_H.MP_VENTAS mp = new DAL_H.MP_VENTAS();

            return mp.ListarVentasHorario(horario, horario2);

        }
    }
}
