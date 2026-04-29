using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Proveedor
    {

		private int cod_Proveedor;

		public int cod_proveedor
		{
			get { return cod_Proveedor; }
			set { cod_Proveedor = value; }
		}

		private string p_Nombre;

		public string p_nombre
		{
			get { return p_Nombre; }
			set { p_Nombre = value; }
		}

		private string p_Categoria;

		public string p_categoria
		{
			get { return p_Categoria; }
			set { p_Categoria = value; }
		}


	}
}
