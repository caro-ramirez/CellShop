using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Pedido
    {
		public static List<Pedido> Pedidos = new List<Pedido>();

		private Cliente Clientec;

		public Cliente cliente
		{
			get { return Clientec; }
			set { Clientec = value; }
		}

		private Detalle_Pedido Detalle_Pedido;

		public Detalle_Pedido detalle_pedido
		{
			get { return Detalle_Pedido; }
			set { Detalle_Pedido = value; }
		}

		private DateTime FechaPedido;

		public DateTime fechapedido
		{
			get { return FechaPedido; }
			set { FechaPedido = value; }
		}

		private Producto Producto;

		public Producto producto
		{
			get { return Producto; }
			set { Producto = value; }
		}


	}
}
