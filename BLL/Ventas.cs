using BE_H;
using DAL_H;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL_H
{
    public class Ventas
    {
        MP_PEDIDO_VENTA mp = new MP_PEDIDO_VENTA();
        Administrador admin = new Administrador();

        // Devuelve la lista de problemas encontrados (vacia = stock OK).
        public List<string> ValidarStock(List<PedidoVentaDetalle> lineas)
        {
            List<string> errores = new List<string>();
            List<Producto> productos = admin.ListarProductos().Where(p => p.status == 1).ToList();

            foreach (PedidoVentaDetalle linea in lineas)
            {
                Producto producto = productos.FirstOrDefault(p => p.cod_producto == linea.codProducto);

                if (producto == null)
                    errores.Add($"Producto {linea.codProducto} no encontrado.");
                else if (producto.stock < linea.cantidad)
                    errores.Add($"{producto.p_nombre}: stock disponible {producto.stock}, solicitado {linea.cantidad}.");
            }
            return errores;
        }

        // Devuelve el ID del pedido generado, o -1 si no se pudo por falta de stock
        // (en ese caso "errores" trae el detalle para mostrarle al vendedor).
        public int GenerarPedido(int codCliente, string nombreCliente, List<PedidoVentaDetalle> lineas, out List<string> errores)
        {
            errores = ValidarStock(lineas);
            if (errores.Count > 0) return -1;

            int total = lineas.Sum(l => l.cantidad * l.precioUnitario);

            PedidoVenta pedido = new PedidoVenta
            {
                codCliente = codCliente,
                nombreCliente = nombreCliente,
                usuario = SessionManager.GetInstance.Usuario.username,
                fecha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), // formato fijo: lo necesita LISTAR_VENTAS_POR_VENDEDOR_PERIODO (Comisiones)
                total = total
            };

            int idPedido = mp.RegistrarPedido(pedido);

            foreach (PedidoVentaDetalle linea in lineas)
                mp.RegistrarDetalle(idPedido, linea);

            return idPedido;
        }

        public List<PedidoVenta> ListarPendientes(int? codCliente = null)
        {
            return mp.ListarPendientes(codCliente);
        }

        public List<PedidoVentaDetalle> ListarDetalle(int idPedido)
        {
            return mp.ListarDetalle(idPedido);
        }

        // Al cobrar: revalida stock (pudo cambiar desde que se genero el pedido),
        // descuenta stock de cada producto reutilizando ModificarProducto (versiona
        // -T06b- y escribe en bitacora -T06a-), inserta el resumen en VENTAS
        // (de ahi lee el reporte de ventas existente) y cierra el pedido.
        public List<string> CobrarPedido(int idPedido)
        {
            List<PedidoVentaDetalle> lineas = mp.ListarDetalle(idPedido);
            List<string> errores = ValidarStock(lineas);
            if (errores.Count > 0) return errores;

            List<Producto> productos = admin.ListarProductos().Where(p => p.status == 1).ToList();

            foreach (PedidoVentaDetalle linea in lineas)
            {
                Producto producto = productos.FirstOrDefault(p => p.cod_producto == linea.codProducto);
                if (producto == null) continue;

                producto.stock -= linea.cantidad;
                producto.username = SessionManager.GetInstance.Usuario.username;
                producto.fecha = DateTime.Now;
                admin.ModificarProducto(producto);
            }

            PedidoVenta pedido = mp.ObtenerPedido(idPedido);
            if (pedido != null)
            {
                Venta venta = new Venta
                {
                    dnicliente = pedido.codCliente,
                    nombrecliente = pedido.nombreCliente,
                    totalventa = pedido.total,
                    totalproductos = lineas.Sum(l => l.cantidad),
                    horario = DateTime.Now
                };
                new Vendedor().GenerarVenta(venta);
            }

            mp.MarcarPagado(idPedido);
            return errores; // vacia = OK
        }
    }
}
