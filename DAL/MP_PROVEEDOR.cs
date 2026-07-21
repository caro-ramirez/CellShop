using BE_H;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_H
{
    public class MP_PROVEEDOR : MAPPER<Proveedor>
    {
        Acceso acceso = new Acceso();

        public override int Borrar(Proveedor obj)
        {
            // Baja logica (no DELETE fisico): preserva el historial.
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@cod_proveedor", obj.cod_proveedor));
            parametros.Add(acceso.CrearParametro("@usuario", obj.username));
            parametros.Add(acceso.CrearParametro("@fecha", DateTime.Now.ToString()));

            return acceso.Escribir("ELIMINAR_PROVEEDOR", parametros);
        }

        public override int Editar(Proveedor obj)
        {
            // Genera una NUEVA version (no pisa la anterior).
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@cod_proveedor", obj.cod_proveedor));
            parametros.Add(acceso.CrearParametro("@p_nombre", obj.p_nombre));
            parametros.Add(acceso.CrearParametro("@p_categoria", obj.p_categoria));
            parametros.Add(acceso.CrearParametro("@usuario", obj.username));
            parametros.Add(acceso.CrearParametro("@fecha", DateTime.Now.ToString()));

            return acceso.Escribir("MODIFICAR_PROVEEDOR", parametros);
        }

        public override int Insertar(Proveedor obj)
        {
            //ALTA PROVEEDOR -> primera version

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.CrearParametro("@cod_proveedor", obj.cod_proveedor));
            parametros.Add(acceso.CrearParametro("@p_nombre", obj.p_nombre));
            parametros.Add(acceso.CrearParametro("@p_categoria", obj.p_categoria));
            parametros.Add(acceso.CrearParametro("@usuario", obj.username));
            parametros.Add(acceso.CrearParametro("@fecha", DateTime.Now.ToString()));

            return acceso.Escribir("REGISTRAR_PROVEEDOR", parametros);
        }

        public List<Proveedor> Listar()
        {
            // LISTAR_PROVEEDORES devuelve TODAS las versiones de TODOS los proveedores.
            List<Proveedor> ListaProveedor = new List<Proveedor>();

            DataTable tabla = acceso.Leer("LISTAR_PROVEEDORES", null);

            foreach (DataRow registro in tabla.Rows)
            {
                ListaProveedor.Add(MapearFila(registro));
            }

            return ListaProveedor;
        }

        /// <summary>
        /// Para pantallas de negocio (frm_Proveedores): solo la version VIGENTE
        /// de cada proveedor, sin el historial completo. El historial completo
        /// (para auditoria/rollback) vive en frm_BitacoraCambios, no aca.
        /// </summary>
        public List<Proveedor> ListarVigentes()
        {
            List<Proveedor> lista = new List<Proveedor>();

            DataTable tabla = acceso.Leer("LISTAR_PROVEEDORES_VIGENTES", null);

            foreach (DataRow registro in tabla.Rows)
            {
                lista.Add(MapearFila(registro));
            }

            return lista;
        }

        /// <summary>
        /// T06b - Control de cambios: historial completo (todas las versiones) de TODOS los proveedores.
        /// </summary>
        public List<Proveedor> ListarHistorialCompleto()
        {
            return Listar();
        }

        /// <summary>
        /// T06b - Historial completo de UN proveedor puntual, ordenado por version.
        /// </summary>
        public List<Proveedor> ListarHistorial(int codProveedor)
        {
            return Listar()
                .Where(p => p.cod_proveedor == codProveedor)
                .OrderBy(p => p.cod_cambio)
                .ToList();
        }

        /// <summary>
        /// T06b - Recompone el estado anterior (rollback): reactiva la version historica
        /// indicada por cod_cambio y desactiva el resto de versiones de ese proveedor.
        /// </summary>
        public int RestaurarEstado(Proveedor obj)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@cod_cambio", obj.cod_cambio));
            parametros.Add(acceso.CrearParametro("@cod_proveedor", obj.cod_proveedor));

            return acceso.Escribir("RESTAURAR_ESTADO_PROVEEDOR", parametros);
        }

        private Proveedor MapearFila(DataRow registro)
        {
            Proveedor proveedor = new Proveedor();

            proveedor.cod_proveedor = int.Parse(registro["cod_proveedor"].ToString());
            proveedor.p_nombre = registro["p_nombre"].ToString();
            proveedor.p_categoria = registro["p_categoria"].ToString();

            if (registro.Table.Columns.Contains("cod_cambio"))
                proveedor.cod_cambio = int.Parse(registro["cod_cambio"].ToString());

            if (registro.Table.Columns.Contains("status"))
                proveedor.status = int.Parse(registro["status"].ToString());

            if (registro.Table.Columns.Contains("usuario"))
                proveedor.username = registro["usuario"].ToString();

            if (registro.Table.Columns.Contains("fecha") && registro["fecha"] != DBNull.Value)
                proveedor.fecha = DateTime.Parse(registro["fecha"].ToString());

            if (registro.Table.Columns.Contains("accion"))
                proveedor.accion = registro["accion"].ToString();

            return proveedor;
        }
    }
}
