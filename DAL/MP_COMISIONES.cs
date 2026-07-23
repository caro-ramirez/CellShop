using BE_H;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL_H
{
    public class MP_COMISIONES
    {
        Acceso acceso = new Acceso();

        public List<EscalaComision> ListarEscala()
        {
            DataTable tabla = acceso.Leer("LISTAR_ESCALA_COMISION", null);
            List<EscalaComision> lista = new List<EscalaComision>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new EscalaComision
                {
                    idTramo = int.Parse(fila["ID_TRAMO"].ToString()),
                    montoDesde = int.Parse(fila["monto_desde"].ToString()),
                    montoHasta = fila["monto_hasta"] == DBNull.Value ? (int?)null : int.Parse(fila["monto_hasta"].ToString()),
                    porcentaje = int.Parse(fila["porcentaje"].ToString())
                });
            }
            return lista;
        }

        // Devuelve (usuario, totalVendido) por cada vendedor con ventas pagadas en el periodo.
        public List<(string usuario, int totalVendido)> ListarVentasPorVendedor(string periodo)
        {
            List<SqlParameter> parametros = new List<SqlParameter> {
                acceso.CrearParametro("@periodo", periodo)
            };
            DataTable tabla = acceso.Leer("LISTAR_VENTAS_POR_VENDEDOR_PERIODO", parametros);
            List<(string, int)> lista = new List<(string, int)>();

            foreach (DataRow fila in tabla.Rows)
                lista.Add((fila["usuario"].ToString(), int.Parse(fila["total_vendido"].ToString())));

            return lista;
        }

        public int RegistrarLiquidacion(LiquidacionComision liq)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@usuario", liq.usuario),
                acceso.CrearParametro("@periodo", liq.periodo),
                acceso.CrearParametro("@total_vendido", liq.totalVendido),
                acceso.CrearParametro("@porcentaje", liq.porcentaje),
                acceso.CrearParametro("@monto_comision", liq.montoComision),
                acceso.CrearParametro("@fecha_generacion", liq.fechaGeneracion)
            };
            return acceso.Escribir("REGISTRAR_LIQUIDACION_COMISION", parametros);
        }

        public List<LiquidacionComision> ListarLiquidaciones(string periodo = null)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            if (!string.IsNullOrEmpty(periodo))
                parametros.Add(acceso.CrearParametro("@periodo", periodo));

            DataTable tabla = acceso.Leer("LISTAR_LIQUIDACIONES_COMISION", parametros);
            List<LiquidacionComision> lista = new List<LiquidacionComision>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new LiquidacionComision
                {
                    idLiquidacion = int.Parse(fila["ID_LIQUIDACION"].ToString()),
                    usuario = fila["usuario"].ToString(),
                    periodo = fila["periodo"].ToString(),
                    totalVendido = int.Parse(fila["total_vendido"].ToString()),
                    porcentaje = int.Parse(fila["porcentaje"].ToString()),
                    montoComision = int.Parse(fila["monto_comision"].ToString()),
                    estado = fila["estado"].ToString(),
                    fechaGeneracion = fila["fecha_generacion"].ToString(),
                    fechaPago = fila["fecha_pago"] == DBNull.Value ? null : fila["fecha_pago"].ToString()
                });
            }
            return lista;
        }

        public int MarcarPagada(int idLiquidacion, string fechaPago)
        {
            List<SqlParameter> parametros = new List<SqlParameter>
            {
                acceso.CrearParametro("@ID_LIQUIDACION", idLiquidacion),
                acceso.CrearParametro("@fecha_pago", fechaPago)
            };
            return acceso.Escribir("MARCAR_LIQUIDACION_COMISION_PAGADA", parametros);
        }
    }
}