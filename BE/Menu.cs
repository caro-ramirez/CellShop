using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Menu
    { 
        ///
        /// MENU USER
        ///
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<Menu> SubMenues { get; set; }

        public virtual bool TienePermiso(string nombrePermiso)
        {
            if (Nombre == nombrePermiso)
            {
                return true;
            }

            foreach (Menu permiso in SubMenues)
            {
                if (permiso.TienePermiso(nombrePermiso))
                {
                    return true;
                }
            }

            return false;
        }
        public Menu()
        {
            SubMenues = new List<Menu>();
        }

        public void AgregarPermisoHijo(Menu permiso)
        {
            SubMenues.Add(permiso);
        }

        public void QuitarPermisoHijo(Menu permiso)
        {
            SubMenues.Remove(permiso);
        }

     

        private string descripcion;

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
        public virtual bool Validar(Menu permiso)
        {
            return (permiso.Id == this.Id);
        }

      
        public string nombre_Menu { get; set; }
        public bool Visible { get; set; }
        public List<Menu> SubMenus { get; set; }

    }
}
