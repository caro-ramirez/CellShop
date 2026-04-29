using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Carrito
    {
		private Cliente Cliente;

		public Cliente cliente
		{
			get { return Cliente; }
			set { Cliente = value; }
		}

        private List<Producto> productos;

        public List<Producto> productosCliente
        {
            get { return productos; }
            set { productos = value; }
        }

		private Proveedor Proveedor;

		public Proveedor proveedor
		{
			get { return Proveedor; }
			set { Proveedor = value; }
		}

	}
}
