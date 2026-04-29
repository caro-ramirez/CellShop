using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Producto
    {

		private int cod_Cambio;

		public int cod_cambio
		{
			get { return cod_Cambio; }
			set { cod_Cambio = value; }
		}



		private int cod_Producto;

		public int cod_producto
		{
			get { return cod_Producto; }
			set { cod_Producto = value; }
		}

		private string p_Nombre;

		public string p_nombre
		{
			get { return p_Nombre; }
			set { p_Nombre = value; }
		}

		private int Precio;

		public int precio
		{
			get { return Precio; }
			set { Precio = value; }
		}

        private string Categoria;

        public string categoria
        {
            get { return Categoria; }
            set { Categoria = value; }
        }
        private int Stock;

		public int stock
		{
			get { return Stock; }
			set { Stock = value; }
		}

		private int Status;

		public int status
		{
			get { return Status; }
			set { Status = value; }
		}


		private string Username;

		public string username
		{
			get { return Username; }
			set { Username = value; }
		}


		private DateTime Fecha;

		public DateTime fecha
		{
			get { return Fecha; }
			set { Fecha = value; }
		}

	}
}
