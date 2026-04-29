using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace BE_H
{
    public class Categoria
    {

		public static List<Categoria> ListarCategoria = new List<Categoria>();	

		private string Cat_Nombre;

		public string cat_nombre
		{
			get { return Cat_Nombre; }
			set { Cat_Nombre = value; }
		}



	}
}