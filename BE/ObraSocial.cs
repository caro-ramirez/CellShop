using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class ObraSocial
    {

		public static List<ObraSocial> Social = new List<ObraSocial>();

		private string o_Nombre;

		public string o_nombre
		{
			get { return o_Nombre; }
			set { o_Nombre = value; }
		}

		private int o_Numero;

		public int o_numero
		{
			get { return o_Numero; }
			set { o_Numero = value; }
		}




	}
}
