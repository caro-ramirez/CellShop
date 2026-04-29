using BE_H;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_H
{
    public class Carrito
    {
        public static List<BE_H.Carrito> Carritos = new List<BE_H.Carrito>();
        public static List<BE_H.Carrito> CarritosProveedor = new List<BE_H.Carrito>();


        public static List<BE_H.Carrito> ObtenerCarritos()
        {
            return Carritos;
        }
        public static List<BE_H.Carrito> ObtenerCarritosProveedor()
        {
            return CarritosProveedor;
        }
        public Carrito()
        {
            productos = new List<Producto>();
        }
        private List<Producto> productos;

        public List<Producto> ObtenerProductos()
        {
            return productos;
        }
        public void AgregarProducto(Producto producto)
        {
            productos.Add(producto);
        }

        public void ConfeccionarPedido(Cliente _cliente) {

            BE_H.Carrito carrito = new BE_H.Carrito();

            carrito.cliente = _cliente;
            carrito.productosCliente = productos;

            Carritos.Add(carrito);

            productos = null;
        }

        public void ConfeccionarPedido(Proveedor _cliente) // Cotizaciones Proveedor
        {

            BE_H.Carrito carrito = new BE_H.Carrito();

            carrito.proveedor = _cliente;
            carrito.productosCliente = productos;

            CarritosProveedor.Add(carrito);

            productos = null;
        }
    }
}
