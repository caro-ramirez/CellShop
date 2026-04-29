using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Articulo
    {

		public static List<Producto> Productos = new List<Producto>();

		private DateTime Fecha_De_Vencimiento;

		public DateTime fecha_de_vencimiento
		{
			get { return Fecha_De_Vencimiento; }
			set { Fecha_De_Vencimiento = value; }
		}

		private string Marca;

		public string marca
		{
			get { return Marca; }
			set { Marca = value; }
		}


	}
}
