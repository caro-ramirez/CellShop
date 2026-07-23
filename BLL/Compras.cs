using BE_H;
using DAL_H;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL_H
{
    public class Compras
    {
        MP_PEDIDO_COMPRA mp = new MP_PEDIDO_COMPRA();
        Administrador admin = new Administrador();

        public int GenerarPedido(int codProveedor, List<PedidoCompraDetalle> lineas)
        {
            int total = lineas.Sum(l => l.cantidad * l.precioUnitario);

            PedidoCompra pedido = new PedidoCompra
            {
                codProveedor = codProveedor,
                fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), // formato fijo, consistente con Ventas
                total = total
            };

            int idPedido = mp.RegistrarPedido(pedido);

            foreach (PedidoCompraDetalle linea in lineas)
                mp.RegistrarDetalle(idPedido, linea);

            return idPedido;
        }

        public List<PedidoCompra> ListarPendientes(int? codProveedor = null)
        {
            return mp.ListarPendientes(codProveedor);
        }

        public List<PedidoCompraDetalle> ListarDetalle(int idPedido)
        {
            return mp.ListarDetalle(idPedido);
        }

        // Al pagar: sube el stock de cada producto reutilizando ModificarProducto
        // (que ya versiona -T06b- y escribe en bitacora -T06a-), y cierra el pedido.
        public int PagarPedido(int idPedido)
        {
            List<PedidoCompraDetalle> lineas = mp.ListarDetalle(idPedido);
            // OJO: ListarProductos() devuelve TODO el historial (activos e inactivos),
            // porque tambien alimenta Control de Cambios. Si no filtramos por la
            // version activa, FirstOrDefault puede agarrar una version vieja y
            // corromper el stock (sumar sobre un valor historico, no el actual).
            List<Producto> productos = admin.ListarProductos().Where(p => p.status == 1).ToList();

            foreach (PedidoCompraDetalle linea in lineas)
            {
                Producto producto = productos.FirstOrDefault(p => p.cod_producto == linea.codProducto);
                if (producto == null) continue;

                producto.stock += linea.cantidad;
                producto.username = SessionManager.GetInstance.Usuario.username;
                producto.fecha = DateTime.Now;

                admin.ModificarProducto(producto);
            }

            return mp.MarcarPagado(idPedido);
        }
    }
}
