using BE_H;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_H
{
    public class MP_PRODUCTO : MAPPER<BE_H.Producto>
    {
        Acceso acceso = new Acceso();

        public override int Borrar(Producto obj)
        {
            // Baja logica (no DELETE fisico): preserva el historial de versiones anteriores.
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@cod_producto", obj.cod_producto));
            parametros.Add(acceso.CrearParametro("@usuario", obj.username));
            parametros.Add(acceso.CrearParametro("@fecha", DateTime.Now.ToString()));

            return acceso.Escribir("ELIMINAR_PRODUCTO", parametros);
        }

        public override int Editar(Producto obj)
        {
            return EditarProducto(obj);
        }

        public override int Insertar(Producto obj)
        {
            //ALTA PRODUCTO. cod_cambio y accion los resuelve el SP, no hace falta mandarlos.
            obj.status = 1;

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.CrearParametro("@cod_producto", obj.cod_producto));
            parametros.Add(acceso.CrearParametro("@p_nombre", obj.p_nombre));
            parametros.Add(acceso.CrearParametro("@precio", obj.precio));
            parametros.Add(acceso.CrearParametro("@categoria", obj.categoria));
            parametros.Add(acceso.CrearParametro("@stock", obj.stock));
            parametros.Add(acceso.CrearParametro("@status", obj.status));
            parametros.Add(acceso.CrearParametro("@fecha", obj.fecha.ToString()));
            parametros.Add(acceso.CrearParametro("@usuario", obj.username));

            return acceso.Escribir("REGISTRAR_PRODUCTO", parametros);
        }

        public List<Producto> Listar()
        {
            // LISTAR_PRODUCTOS devuelve TODAS las versiones de TODOS los productos (asi esta en la BD real).
            List<Producto> ListaProductos = new List<Producto>();

            DataTable tabla = acceso.Leer("LISTAR_PRODUCTOS", null);

            foreach (DataRow registro in tabla.Rows)
            {
                ListaProductos.Add(MapearFila(registro));
            }

            return ListaProductos;
        }

        /// <summary>
        /// T06b - Control de cambios: historial completo (todas las versiones) de TODOS los productos.
        /// Reutiliza LISTAR_PRODUCTOS porque ya devuelve todas las versiones; no hace falta un SP nuevo.
        /// </summary>
        public List<Producto> ListarHistorialCompleto()
        {
            return Listar();
        }

        /// <summary>
        /// T06b - Control de cambios: historial completo de UN producto puntual, ordenado por version.
        /// Filtra en memoria sobre el mismo listado (evita duplicar un SP que ya existe).
        /// </summary>
        public List<Producto> ListarHistorial(int codProducto)
        {
            return Listar()
                .Where(p => p.cod_producto == codProducto)
                .OrderBy(p => p.cod_cambio)
                .ToList();
        }

        private Producto MapearFila(DataRow registro)
        {
            Producto producto = new Producto();

            producto.cod_producto = int.Parse(registro["cod_producto"].ToString());
            producto.cod_cambio = int.Parse(registro["cod_cambio"].ToString());
            producto.p_nombre = registro["p_nombre"].ToString();
            producto.precio = int.Parse(registro["precio"].ToString());
            producto.categoria = registro["categoria"].ToString();
            producto.stock = int.Parse(registro["stock"].ToString());
            producto.status = int.Parse(registro["status"].ToString());
            producto.fecha = DateTime.Parse(registro["fecha"].ToString());
            producto.username = registro["usuario"].ToString();

            // Este campo solo existe si ya corriste el script T06b_ControlDeCambios_Producto.sql (version corregida)
            if (registro.Table.Columns.Contains("accion"))
                producto.accion = registro["accion"].ToString();

            return producto;
        }

        public List<Producto> ListarProductosVentas()
        {
            List<Producto> ListaProductos = new List<Producto>();

            DataTable tabla = acceso.Leer("LISTAR_PRODUCTOS_VENTA", null);

            foreach (DataRow registro in tabla.Rows)
            {
                Producto producto = new Producto();

                producto.cod_producto = int.Parse(registro["cod_producto"].ToString());
                producto.cod_cambio = int.Parse(registro["cod_cambio"].ToString());
                producto.p_nombre = registro["p_nombre"].ToString();
                producto.precio = int.Parse(registro["precio"].ToString());
                producto.categoria = registro["categoria"].ToString();
                producto.stock = int.Parse(registro["stock"].ToString());
                producto.status = int.Parse(registro["status"].ToString());

                ListaProductos.Add(producto);
            }

            return ListaProductos;
        }

        public int EditarProducto(Producto obj)
        {
            // Genera una NUEVA version del producto (no pisa la anterior). accion lo pone el SP.
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@cod_producto", obj.cod_producto));
            parametros.Add(acceso.CrearParametro("@p_nombre", obj.p_nombre));
            parametros.Add(acceso.CrearParametro("@precio", obj.precio));
            parametros.Add(acceso.CrearParametro("@categoria", obj.categoria));
            parametros.Add(acceso.CrearParametro("@stock", obj.stock));
            parametros.Add(acceso.CrearParametro("@usuario", obj.username));
            parametros.Add(acceso.CrearParametro("@fecha", obj.fecha.ToString()));

            return acceso.Escribir("MODIFICAR_PRODUCTO", parametros);
        }

        /// <summary>
        /// T06b - Recompone el estado anterior (rollback): reactiva la version historica
        /// indicada por cod_cambio y desactiva el resto de versiones de ese producto.
        /// OJO: los parametros van en este orden porque asi esta definido el SP real:
        /// RESTAURAR_ESTADO_PRODUCTO(@cod_cambio, @cod_producto)
        /// </summary>
        public int RestaurarEstado(Producto obj)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@cod_cambio", obj.cod_cambio));
            parametros.Add(acceso.CrearParametro("@cod_producto", obj.cod_producto));

            return acceso.Escribir("RESTAURAR_ESTADO_PRODUCTO", parametros);
        }
    }
}
