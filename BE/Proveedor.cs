using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Proveedor
    {

        private int cod_Proveedor;

        public int cod_proveedor
        {
            get { return cod_Proveedor; }
            set { cod_Proveedor = value; }
        }

        private string p_Nombre;

        public string p_nombre
        {
            get { return p_Nombre; }
            set { p_Nombre = value; }
        }

        private string p_Categoria;

        public string p_categoria
        {
            get { return p_Categoria; }
            set { p_Categoria = value; }
        }

        // ---- Control de cambios (T06b) - misma logica que Producto ----
        private int Cod_Cambio;

        public int cod_cambio
        {
            get { return Cod_Cambio; }
            set { Cod_Cambio = value; }
        }

        private int Status;

        /// <summary>1 = version vigente, 0 = version historica.</summary>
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

        private string Accion;

        /// <summary>ALTA, MODIFICACION, BAJA.</summary>
        public string accion
        {
            get { return Accion; }
            set { Accion = value; }
        }
    }
}
