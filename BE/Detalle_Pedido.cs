using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Detalle_Pedido
    {

		private string Estado;

		public string estado
		{
			get { return Estado; }
			set { Estado = value; }
		}

		private int Num_Pedido;

		public int num_pedido
		{
			get { return Num_Pedido; }
			set { Num_Pedido = value; }
		}

		public Pedido CargarNumeroPedido(int BuscarPedido) {

			Pedido pedido = null;

			foreach ( Pedido p in Pedido.Pedidos) {

				if (BuscarPedido == p.detalle_pedido.Num_Pedido) {

					pedido = p;
				}

			}

			return pedido;
		
		}

	}
}
