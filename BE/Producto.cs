using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Producto
    {

        private int cod_Cambio;

        public int cod_cambio
        {
            get { return cod_Cambio; }
            set { cod_Cambio = value; }
        }



        private int cod_Producto;

        public int cod_producto
        {
            get { return cod_Producto; }
            set { cod_Producto = value; }
        }

        private string p_Nombre;

        public string p_nombre
        {
            get { return p_Nombre; }
            set { p_Nombre = value; }
        }

        private int Precio;

        public int precio
        {
            get { return Precio; }
            set { Precio = value; }
        }

        private string Categoria;

        public string categoria
        {
            get { return Categoria; }
            set { Categoria = value; }
        }
        private int Stock;

        public int stock
        {
            get { return Stock; }
            set { Stock = value; }
        }

        private int Status;

        public int status
        {
            get { return Status; }
            set { Status = value; }
        }


        private string Username;

        public string username
        {
            get { return Username; }
            set { Username = value; }
        }


        private DateTime Fecha;

        public DateTime fecha
        {
            get { return Fecha; }
            set { Fecha = value; }
        }

        // ---- Control de cambios (T06b) ----
        // Cada fila de la tabla PRODUCTO representa una VERSION del producto.
        // cod_producto identifica al producto logico (se repite en todas sus versiones).
        // cod_cambio es un correlativo GLOBAL de versiones (no reinicia por producto).
        // status ya cumple el rol de "vigente": 1 = version activa, 0 = version historica.

        private string Accion;

        /// <summary>
        /// Tipo de operacion que generó esta version: ALTA, MODIFICACION, BAJA o RESTAURACION.
        /// </summary>
        public string accion
        {
            get { return Accion; }
            set { Accion = value; }
        }

    }
}