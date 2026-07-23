using BE_H;
using DAL_H;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL_H
{
    public class Comisiones
    {
        MP_COMISIONES mp = new MP_COMISIONES();

        public List<EscalaComision> ListarEscala()
        {
            return mp.ListarEscala();
        }

        private int CalcularPorcentaje(int totalVendido, List<EscalaComision> escala)
        {
            EscalaComision tramo = escala.FirstOrDefault(t =>
                totalVendido >= t.montoDesde &&
                (t.montoHasta == null || totalVendido <= t.montoHasta));

            return tramo?.porcentaje ?? 0;
        }

        // Genera una liquidacion por cada vendedor con ventas pagadas en el periodo
        // que todavia no tenga una liquidacion generada para ese mismo periodo.
        // Devuelve cuantas liquidaciones nuevas genero.
        public int GenerarLiquidaciones(string periodo)
        {
            List<EscalaComision> escala = mp.ListarEscala();
            List<(string usuario, int totalVendido)> ventas = mp.ListarVentasPorVendedor(periodo);
            List<string> yaLiquidados = mp.ListarLiquidaciones(periodo).Select(l => l.usuario).ToList();

            int generadas = 0;
            foreach (var (usuario, totalVendido) in ventas)
            {
                if (yaLiquidados.Contains(usuario)) continue;

                int porcentaje = CalcularPorcentaje(totalVendido, escala);

                LiquidacionComision liq = new LiquidacionComision
                {
                    usuario = usuario,
                    periodo = periodo,
                    totalVendido = totalVendido,
                    porcentaje = porcentaje,
                    montoComision = totalVendido * porcentaje / 100,
                    fechaGeneracion = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
                };

                mp.RegistrarLiquidacion(liq);
                generadas++;
            }
            return generadas;
        }

        public List<LiquidacionComision> ListarLiquidaciones(string periodo = null)
        {
            return mp.ListarLiquidaciones(periodo);
        }

        public int MarcarPagada(int idLiquidacion)
        {
            return mp.MarcarPagada(idLiquidacion, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
        }
    }
}