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

		private string Modelo;

		public string modelo
		{
			get { return Modelo; }
			set { Modelo = value; }
		}


	}
}
