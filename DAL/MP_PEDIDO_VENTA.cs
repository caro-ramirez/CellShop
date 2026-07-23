using BE_H;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL_H
{
    // No hereda de MAPPER<T>: mismo criterio que MP_PEDIDO_COMPRA.
    public class MP_PEDIDO_VENTA
    {
        Acceso acceso = new Acceso();

        public int RegistrarPedido(PedidoVenta pedido)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@cod_cliente", pedido.codCliente),
                acceso.CrearParametro("@nombrecliente", pedido.nombreCliente),
                acceso.CrearParametro("@usuario", pedido.usuario),
                acceso.CrearParametro("@fecha", pedido.fecha),
                acceso.CrearParametro("@total", pedido.total)
            };

            DataTable tabla = acceso.Leer("REGISTRAR_PEDIDO_VENTA", parametros);
            return int.Parse(tabla.Rows[0]["ID_PEDIDO"].ToString());
        }

        public void RegistrarDetalle(int idPedido, PedidoVentaDetalle linea)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@ID_PEDIDO", idPedido),
                acceso.CrearParametro("@cod_producto", linea.codProducto),
                acceso.CrearParametro("@cantidad", linea.cantidad),
                acceso.CrearParametro("@precio_unitario", linea.precioUnitario)
            };
            acceso.Escribir("REGISTRAR_PEDIDO_VENTA_DETALLE", parametros);
        }

        public List<PedidoVenta> ListarPendientes(int? codCliente = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            if (codCliente.HasValue)
                parametros.Add(acceso.CrearParametro("@cod_cliente", codCliente.Value));

            DataTable tabla = acceso.Leer("LISTAR_PEDIDOS_VENTA_PENDIENTES", parametros);
            return MapearPedidos(tabla);
        }

        public PedidoVenta ObtenerPedido(int idPedido)
        {
            List<SqlParameter> parametros = new List<SqlParameter> {
                acceso.CrearParametro("@ID_PEDIDO", idPedido)
            };
            DataTable tabla = acceso.Leer("OBTENER_PEDIDO_VENTA", parametros);
            List<PedidoVenta> lista = MapearPedidos(tabla);
            return lista.Count > 0 ? lista[0] : null;
        }

        private List<PedidoVenta> MapearPedidos(DataTable tabla)
        {
            List<PedidoVenta> lista = new List<PedidoVenta>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new PedidoVenta
                {
                    idPedido = int.Parse(fila["ID_PEDIDO"].ToString()),
                    codCliente = int.Parse(fila["cod_cliente"].ToString()),
                    nombreCliente = fila["nombrecliente"].ToString(),
                    usuario = fila["usuario"].ToString(),
                    fecha = fila["fecha"].ToString(),
                    estado = fila["estado"].ToString(),
                    total = int.Parse(fila["total"].ToString())
                });
            }
            return lista;
        }

        public List<PedidoVentaDetalle> ListarDetalle(int idPedido)
        {
            List<SqlParameter> parametros = new List<SqlParameter> {
                acceso.CrearParametro("@ID_PEDIDO", idPedido)
            };
            DataTable tabla = acceso.Leer("LISTAR_PEDIDO_VENTA_DETALLE", parametros);
            List<PedidoVentaDetalle> lista = new List<PedidoVentaDetalle>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new PedidoVentaDetalle
                {
                    codProducto = int.Parse(fila["cod_producto"].ToString()),
                    nombreProducto = fila["p_nombre"].ToString(),
                    cantidad = int.Parse(fila["cantidad"].ToString()),
                    precioUnitario = int.Parse(fila["precio_unitario"].ToString())
                });
            }
            return lista;
        }

        public int MarcarPagado(int idPedido)
        {
            List<SqlParameter> parametros = new List<SqlParameter> {
                acceso.CrearParametro("@ID_PEDIDO", idPedido)
            };
            return acceso.Escribir("MARCAR_PEDIDO_VENTA_PAGADO", parametros);
        }
    }
}
