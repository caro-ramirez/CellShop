using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public abstract class Componente
    {

        //string _nombre;

        string _nombre_permiso; // nombre formulario
        int _id_rol; // nombre formulario

        // Form _permiso; // formulario

        public Componente(string nombrePermiso, int idRol)
        {  //ROL - Atributo Concreto

            _nombre_permiso = nombrePermiso;
            _id_rol = idRol;
        }


        //public string Nombre { get { return _nombre; } } // Acceso al ROL
        public string NombrePermiso { get { return _nombre_permiso; } }
        public int IDRol { get { return _id_rol; } }

        public abstract void AgregarHijo(Componente c);

        public abstract List<Componente> ObtenerHijos();

        public abstract int ObtenerTamaño { get; }

        //public Form Formulario { get { return _permiso; } } // acceso al formulario
    }
}
