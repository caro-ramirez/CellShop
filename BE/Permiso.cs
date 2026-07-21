using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Permiso : Componente // Archivo
    {
        int _id;

        public Permiso(string nombre, int id) : base(nombre, id)
        { // creamos un archivo, solicitando nombre y tamaño. podria ser acceso?


            _id = id;
        }


        public int Tamaño { get { return _id; } } // obtener tamaño / accesos ? 

        public override void AgregarHijo(Componente c)
        {
            // es vacio por que los archivos no tienen hijos. permisos simple
        }

        public override List<Componente> ObtenerHijos()
        {

            return new List<Componente>();  // una hoja no tiene hijos, pero devolvemos lista vacia (no null) para que cualquier recorrido que llame ObtenerHijos() sin chequear el tipo no rompa con NullReferenceException.
        }

        public override int ObtenerTamaño
        { // devuelve el tamaño del archivo

            get
            {

                return _id;

            }

        }
    }
}
