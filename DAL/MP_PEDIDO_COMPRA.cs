using BE_H;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL_H
{
    // No hereda de MAPPER<T>: el flujo header + detalle de un pedido de compra
    // no encaja con el contrato Insertar/Editar/Borrar de una sola entidad.
    // Mismo criterio que ya usa MP_LOGIN.
    public class MP_PEDIDO_COMPRA
    {
        Acceso acceso = new Acceso();

        public int RegistrarPedido(PedidoCompra pedido)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@cod_proveedor", pedido.codProveedor),
                acceso.CrearParametro("@fecha", pedido.fecha),
                acceso.CrearParametro("@total", pedido.total)
            };

            DataTable tabla = acceso.Leer("REGISTRAR_PEDIDO_COMPRA", parametros);
            return int.Parse(tabla.Rows[0]["ID_PEDIDO"].ToString());
        }

        public void RegistrarDetalle(int idPedido, PedidoCompraDetalle linea)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@ID_PEDIDO", idPedido),
                acceso.CrearParametro("@cod_producto", linea.codProducto),
                acceso.CrearParametro("@cantidad", linea.cantidad),
                acceso.CrearParametro("@precio_unitario", linea.precioUnitario)
            };
            acceso.Escribir("REGISTRAR_PEDIDO_COMPRA_DETALLE", parametros);
        }

        public List<PedidoCompra> ListarPendientes(int? codProveedor = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            if (codProveedor.HasValue)
                parametros.Add(acceso.CrearParametro("@cod_proveedor", codProveedor.Value));

            DataTable tabla = acceso.Leer("LISTAR_PEDIDOS_COMPRA_PENDIENTES", parametros);
            List<PedidoCompra> lista = new List<PedidoCompra>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new PedidoCompra
                {
                    idPedido = int.Parse(fila["ID_PEDIDO"].ToString()),
                    codProveedor = int.Parse(fila["cod_proveedor"].ToString()),
                    fecha = fila["fecha"].ToString(),
                    estado = fila["estado"].ToString(),
                    total = int.Parse(fila["total"].ToString())
                });
            }
            return lista;
        }

        public List<PedidoCompraDetalle> ListarDetalle(int idPedido)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@ID_PEDIDO", idPedido)
            };

            DataTable tabla = acceso.Leer("LISTAR_PEDIDO_COMPRA_DETALLE", parametros);
            List<PedidoCompraDetalle> lista = new List<PedidoCompraDetalle>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new PedidoCompraDetalle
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
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@ID_PEDIDO", idPedido)
            };
            return acceso.Escribir("MARCAR_PEDIDO_COMPRA_PAGADO", parametros);
        }
    }
}