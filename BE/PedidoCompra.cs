using System;
using System.Collections.Generic;

namespace BE_H
{
    public class PedidoCompra
    {
        public int idPedido { get; set; }
        public int codProveedor { get; set; }
        public string fecha { get; set; }
        public string estado { get; set; }
        public int total { get; set; }
    }
}
