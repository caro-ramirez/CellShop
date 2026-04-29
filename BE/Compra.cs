using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Compra
    {
		private string NombreProveedor;

		public string nombreproveedor
		{
			get { return NombreProveedor; }
			set { NombreProveedor = value; }
		}

		private int CodProveedor;

		public int codproveedor
		{
			get { return CodProveedor; }
			set { CodProveedor = value; }
		}

		private int totalVenta;

		public int totalventa
		{
			get { return totalVenta; }
			set { totalVenta = value; }
		}
		private int totalProductos;

		public int totalproductos
		{
			get { return totalProductos; }
			set { totalProductos = value; }
		}

		private DateTime Horario;

		public DateTime horario
		{
			get { return Horario; }
			set { Horario = value; }
		}


	}
}
