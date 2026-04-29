using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public class Rol : Menu
    {
        /// 
        /// ////// ROL USER
        /// 
        private List<Menu> permisos = new List<Menu>();

        public List<Menu> Permisos
        {
            get { return permisos; }
        }

        public override bool Validar(Menu permiso)
        {
            bool encontrado = false;
            if (permisos.Count > 0)
            {
                int indice = 0;
                do
                {
                    encontrado = permisos[indice].Validar(permiso);
                    indice++;
                } while (encontrado && indice < permisos.Count);
            }
            return encontrado;
        }

        public int id_permiso { get; set; }
        public List<Menu> Menus { get; set; }
    }
}
