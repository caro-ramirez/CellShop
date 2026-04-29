using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Venta
    {
        private string NombreCliente;

        public string nombrecliente
        {
            get { return NombreCliente; }
            set { NombreCliente = value; }
        }

        private int DNICliente;

        public int dnicliente
        {
            get { return DNICliente; }
            set { DNICliente = value; }
        }

        private int TotalVenta;

        public int totalventa
        {
            get { return TotalVenta; }
            set { TotalVenta = value; }
        }

        private int TotalProductos;

        public int totalproductos
        {
            get { return TotalProductos; }
            set { TotalProductos = value; }
        }

        private DateTime Horario;

        public DateTime horario
        {
            get { return Horario; }
            set { Horario = value; }
        }



    }
}
