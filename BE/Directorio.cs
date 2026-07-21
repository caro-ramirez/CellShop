using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Directorio : Componente // Permiso Compuesto
    {
        private List<Componente> _hijos; // Directorio tiene muchos componentes

        /// <summary>
        /// T04 - Un Rol puede tener un Rol padre (jerarquia de roles).
        /// null = es un rol de nivel superior (no cuelga de otro rol).
        /// </summary>
        public int? IDRolPadre { get; set; }

        public Directorio(string nombre, int id) : base(nombre, id)
        {  // nombre para crear un nuevo componente

            _hijos = new List<Componente>(); // instanciar la lista de hijos, para cuando creamos un nuevo directorio podemos acceder y manipular
        }

        public override void AgregarHijo(Componente c)
        {
            _hijos.Add(c); // se puede agregar un directorio o un archivo, se puede validar si ya existe un nombre repetido

        }

        public override List<Componente> ObtenerHijos()
        {

            return _hijos; // devuelve lista de componentes, una copia de lista de hijos  
        }

        public override int ObtenerTamaño
        { // devuelve todos los componentes, directorios y archivos

            get
            {

                int t = 0;
                foreach (var item in _hijos)
                {

                    t += item.ObtenerTamaño;

                }

                return t;
            }
        }

    }
}
