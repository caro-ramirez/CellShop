using BE_H;
using DAL_H;
using Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace BLL_H
{
    public class GestionPermisos
    {
        Componente rootComp = new Directorio("Root", 1); // Jerarquia General
        List<ToolStripMenuItem> bllStrip = new List<ToolStripMenuItem>();
        List<Componente> ListaPermiso = new List<Componente>(); // permisos simples
        List<Directorio> ListaRol = new List<Directorio>(); // roles compuestos por permisos
        public static List<BE_H.Directorio> Roles = new List<BE_H.Directorio>();


        void ObtenerControles(MenuStrip MenuUI)
        {

            foreach (ToolStripMenuItem item in MenuUI.Items)
            {

                bllStrip.Add(item);

            }

        }
        public TreeNode ListarJerarquia(Componente componente, TreeNode parentNode)
        {

            if (componente is Directorio directory)
            {

                foreach (Componente child in directory.ObtenerHijos())
                {
                    TreeNode comp = new TreeNode(child.NombrePermiso);
                    parentNode.Nodes.Add(comp);
                    ListarJerarquia(child, parentNode);

                }
            }

            return parentNode;
        }

        public List<Componente> ListarPermisos()
        {

            return ListaPermiso;

        }

        public List<Componente> ListarAccesosRol(int rol)
        {


            foreach (Componente c in rootComp.ObtenerHijos())
            {

                if (c.IDRol == rol)
                {

                    return c.ObtenerHijos();
                }

            }
            //si el rol no se encuentra, devuelve lista vacia
            return new List<Componente>();

        }

        public List<Componente> ListarRoles()
        {
            if (rootComp is Directorio rootDirectory)
            {

                return rootDirectory.ObtenerHijos();
            }

            //si el rol no se encuentra, devuelve lista vacia
            return new List<Componente>();

        }

        public void NuevoPermiso(string permisoNombre, int id)
        {

            Permiso permiso = new Permiso(permisoNombre, id); // archivo 1 es un permiso simple y tiene acceso a un form simple

            ListaPermiso.Add(permiso);

        }

        public void ListarRolesBDD() // carga los roles que hay en la BDD
        {
            DAL_H.MP_GESTOR_ROLES mp = new MP_GESTOR_ROLES();

            foreach (Directorio dir in mp.ListarRoles())
            {


                Directorio Rol = new Directorio(dir.NombrePermiso, dir.IDRol);
                ListaRol.Add(Rol);
                rootComp.AgregarHijo(Rol);

            }

            //ListaRol.Add(Rol);

        }

        /// <summary>
        /// T04/T06 - Da de alta un Rol. idRolPadre es opcional: si se pasa, el nuevo
        /// Rol queda colgado de ese otro Rol (jerarquia); si no, es un rol de
        /// nivel superior (se cuelga de la raiz). Devuelve el resultado de la operacion en BD
        /// (mp.Insertar -> Acceso.Escribir): mayor a 0 si se inserto correctamente,
        /// -1 si REGISTRAR_ROL rechazo el alta (ID o Nombre de Rol duplicado, ver
        /// el RAISERROR agregado en el stored procedure). El formulario usa este
        /// valor para mostrar el mensaje de exito o de error correspondiente.
        /// </summary>
        public int AgregarRol(Directorio rol, int? idRolPadre = null)
        {

            DAL_H.MP_GESTOR_ROLES mp = new MP_GESTOR_ROLES();

            rol.IDRolPadre = idRolPadre;

            int resultado = mp.Insertar(rol);

            if (resultado <= 0)
            {
                // No se pudo insertar en la BD (rol duplicado): no lo agregamos
                // tampoco al arbol en memoria para no mostrar un rol "fantasma"
                // en el TreeView hasta que se recargue desde la BD.
                return resultado;
            }

            if (idRolPadre.HasValue)
            {
                Componente padre = rootComp.ObtenerHijos().FirstOrDefault(r => r.IDRol == idRolPadre.Value);
                if (padre != null)
                    padre.AgregarHijo(rol);      // <- Rol dentro de Rol
                else
                    rootComp.AgregarHijo(rol);   // padre no encontrado en memoria, va a la raiz
            }
            else
            {
                rootComp.AgregarHijo(rol);
            }

            return resultado;
        }

        /// <summary>
        /// T04 - Cambia el Rol padre de un Rol que YA EXISTE (a diferencia de
        /// AgregarRol, que lo hace en el momento de crear un rol nuevo).
        ///
        /// Antes de persistir, se verifica que esto no forme un CICLO (por
        /// ejemplo: A es padre de B, B es padre de C, y ahora se intenta poner
        /// a C como padre de A). Un ciclo deja a esos roles sin conexion con la
        /// raiz del arbol, y por eso desaparecian completamente del TreeView.
        /// </summary>
        public int AsignarRolPadre(int idRol, int? idRolPadre)
        {
            DAL_H.MP_GESTOR_ROLES mp = new MP_GESTOR_ROLES();

            if (idRolPadre.HasValue && FormariaUnCiclo(idRol, idRolPadre.Value, mp))
            {
                throw new InvalidOperationException(
                    $"No se puede asignar ese Rol padre: formaria un ciclo (el Rol {idRolPadre.Value} ya es descendiente del Rol {idRol}).");
            }

            return mp.AsignarRolPadre(idRol, idRolPadre);
        }

        /// <summary>
        /// Devuelve true si idRolPadreCandidato ya es (directa o indirectamente)
        /// descendiente de idRol -> es decir, si asignarlo como padre cerraria
        /// un ciclo. Sube por la cadena de ancestros de idRolPadreCandidato
        /// buscando si en algun punto aparece idRol.
        /// </summary>
        private bool FormariaUnCiclo(int idRol, int idRolPadreCandidato, DAL_H.MP_GESTOR_ROLES mp)
        {
            if (idRolPadreCandidato == idRol) return true; // padre de si mismo

            HashSet<int> visitados = new HashSet<int>();
            int? actual = mp.ObtenerRolPadre(idRolPadreCandidato);

            while (actual.HasValue)
            {
                if (actual.Value == idRol) return true;      // encontramos a idRol subiendo -> ciclo
                if (!visitados.Add(actual.Value)) break;      // ya habia un ciclo previo, cortamos igual
                actual = mp.ObtenerRolPadre(actual.Value);
            }

            return false;
        }

        public void AgregarPermiso(Permiso permiso)
        {

            DAL_H.MP_GESTOR_PERMISOS mp = new MP_GESTOR_PERMISOS();
            rootComp.AgregarHijo(permiso);

            mp.Insertar(permiso);


        }

        public void ListarPermisosBDD() // carga los permisos que hay en la BDD
        {
            DAL_H.MP_GESTOR_PERMISOS mp = new MP_GESTOR_PERMISOS();


            foreach (Permiso per in mp.ListarPermisos())
            {


                Permiso permiso = new Permiso(per.NombrePermiso, per.IDRol);
                ListaPermiso.Add(permiso);

                Directorio directorioPadre = (Directorio)rootComp.ObtenerHijos().FirstOrDefault(d => d.IDRol == permiso.IDRol);
                if (directorioPadre != null && directorioPadre is Directorio)
                {

                    directorioPadre.AgregarHijo(permiso);
                    // rootComp.AgregarHijo(permiso);
                }

            }

            //ListaRol.Add(Rol);

        }

        /// <summary>
        /// T04/T06 - Asigna un Permiso a un Rol y devuelve el resultado de la
        /// operacion en BD: mayor a 0 si se asigno correctamente, -1 si
        /// AGREGAR_PERMISO rechazo la operacion (ese Permiso ya estaba asignado
        /// a ese Rol, ver el RAISERROR agregado en el stored procedure), o si
        /// el Rol/Permiso indicado no existe.
        /// </summary>
        public int AgregarPermiso(int idRol, int idPermiso)
        {

            Componente rol = CargarRoles().FirstOrDefault(r => r.IDRol == idRol);
            Componente permiso = CargarPermisos().FirstOrDefault(p => p.IDRol == idPermiso);

            if (rol == null || permiso == null)
            {
                return -1;
            }

            int resultado = AsignarPermiso(rol.IDRol, permiso.IDRol); // actualiza DB

            if (resultado > 0)
            {
                rol.AgregarHijo(permiso); // actualiza composite solo si se persistio bien
            }

            return resultado;
        }

        public string BuscarPermiso(int idRol)
        {
            string Rol;

            Componente rol = ListarRoles().FirstOrDefault(r => r.IDRol == idRol);
            //Permiso permiso = ListaPermiso.FirstOrDefault(p => p.IDRol == idPermiso);

            if (rol != null)
            {

                Rol = rol.NombrePermiso;
            }
            else
            {

                Rol = "N/A";
            }

            return Rol;
        }

        /// <summary>
        /// T04 - Herencia de permisos: un Rol tiene sus propios permisos MAS
        /// los de TODOS sus roles hijos, nietos, etc. (recursivo hacia abajo
        /// en el arbol, igual que Componente.ObtenerTamaño recorre hijos).
        /// Se protege contra ciclos con un set de roles ya visitados.
        /// </summary>
        public List<String> DevolverAccesos(int rol)
        {

            DAL_H.MP_GESTOR_ROLES mp = new DAL_H.MP_GESTOR_ROLES();
            HashSet<string> accesos = new HashSet<string>();
            HashSet<int> rolesVisitados = new HashSet<int>();

            RecolectarAccesosDescendientes(rol, mp, accesos, rolesVisitados);

            return accesos.ToList();

        }

        private void RecolectarAccesosDescendientes(int rol, DAL_H.MP_GESTOR_ROLES mp, HashSet<string> accesos, HashSet<int> rolesVisitados)
        {
            if (!rolesVisitados.Add(rol)) return; // ya visitado -> corta el ciclo

            foreach (string acceso in mp.ListarAccesos(rol))
                accesos.Add(acceso);

            foreach (int idRolHijo in mp.ObtenerRolesHijos(rol))
                RecolectarAccesosDescendientes(idRolHijo, mp, accesos, rolesVisitados); // baja un nivel
        }

        /// <summary>
        /// T04 - Arma el arbol Rol -> Permisos (patron Composite) a partir de la BD y
        /// devuelve el TreeNode raiz. A diferencia de la version anterior, ahora:
        ///   1) Construye el Composite UNA sola vez y de forma correcta (usando la
        ///      relacion real ROL_PERMISOS, no comparando IDs de tablas distintas).
        ///   2) El TreeView se puebla con la funcion RECURSIVA AddRoles (antes esta
        ///      funcion existia pero no la llamaba nadie: el arbol se armaba a mano
        ///      con loops de 2 niveles fijos, sin usar el polimorfismo del Composite).
        /// </summary>
        public TreeNode ListarNodos()
        {
            DAL_H.MP_GESTOR_ROLES mpRoles = new MP_GESTOR_ROLES();
            DAL_H.MP_GESTOR_PERMISOS mpPermisos = new MP_GESTOR_PERMISOS();

            // 1) Reconstruimos el Composite desde cero para evitar arrastrar estado de una carga anterior.
            rootComp = new Directorio("Root", 0);
            ListaRol.Clear();
            ListaPermiso.Clear();

            Dictionary<int, Directorio> rolesPorId = new Dictionary<int, Directorio>();
            foreach (Directorio rolBD in mpRoles.ListarRoles())
            {
                Directorio rolNodo = new Directorio(rolBD.NombrePermiso, rolBD.IDRol);
                rolNodo.IDRolPadre = rolBD.IDRolPadre;
                rolesPorId[rolBD.IDRol] = rolNodo;
                ListaRol.Add(rolNodo);
            }

            // T04 - Jerarquia de Roles: un Rol puede tener como hijo tanto Permisos
            // (mas abajo) como OTROS Roles. Si un rol tiene ID_ROL_PADRE, se cuelga
            // del Directorio de su padre en vez de ir directo a la raiz.
            foreach (Directorio rolNodo in rolesPorId.Values)
            {
                if (rolNodo.IDRolPadre.HasValue && rolesPorId.TryGetValue(rolNodo.IDRolPadre.Value, out Directorio rolPadre))
                {
                    rolPadre.AgregarHijo(rolNodo); // <- Rol dentro de Rol (Composite anidado)
                }
                else
                {
                    rootComp.AgregarHijo(rolNodo); // rol de nivel superior
                }
            }

            // T04 - Red de seguridad: si por algun dato viejo/inconsistente se
            // hubiera formado un ciclo (A es ancestro de B y a la vez B es
            // ancestro de A), esos roles quedarian sin conexion con rootComp y
            // desaparecerian del TreeView sin ningun aviso. Los detectamos
            // (son los que AddRoles nunca visitaria) y los mostramos igual,
            // colgados de la raiz, en vez de perderlos silenciosamente.
            HashSet<int> alcanzables = new HashSet<int>();
            foreach (Componente rolTope in rootComp.ObtenerHijos())
                MarcarAlcanzables(rolTope, alcanzables);

            foreach (Directorio rolNodo in rolesPorId.Values)
            {
                if (!alcanzables.Contains(rolNodo.IDRol))
                {
                    rootComp.AgregarHijo(rolNodo);
                }
            }

            Dictionary<int, string> nombrePorPermiso = mpPermisos.ListarPermisos()
                .ToDictionary(p => p.IDRol, p => p.NombrePermiso); // en Permiso, IDRol guarda el ID_PERMISO

            // 2) Asignamos cada Permiso a su Rol usando la relacion real (tabla ROL_PERMISOS),
            //    en vez de comparar por casualidad el ID del permiso contra el ID del rol.
            foreach (var (idRol, idPermiso) in mpRoles.ListarRelacionesRolPermiso())
            {
                if (rolesPorId.TryGetValue(idRol, out Directorio rolNodo) &&
                    nombrePorPermiso.TryGetValue(idPermiso, out string nombrePermiso))
                {
                    Permiso permiso = new Permiso(nombrePermiso, idPermiso);
                    ListaPermiso.Add(permiso);
                    rolNodo.AgregarHijo(permiso); // <- operacion real del Composite
                }
            }

            // 3) Recorrido RECURSIVO real del Composite para poblar el TreeView.
            TreeNode rootNode = new TreeNode("Jerarquia de Roles y Permisos");
            foreach (Componente rol in rootComp.ObtenerHijos())
            {
                AddRoles(rootNode, rol);
            }

            return rootNode;
        }

        /// <summary>
        /// Marca recursivamente el Rol dado y todos sus descendientes como
        /// "alcanzables desde la raiz" (usado por ListarNodos para detectar
        /// roles que quedaron fuera del arbol por un ciclo).
        /// </summary>
        private void MarcarAlcanzables(Componente c, HashSet<int> alcanzables)
        {
            if (c is Directorio d)
            {
                alcanzables.Add(d.IDRol);
                foreach (Componente hijo in d.ObtenerHijos())
                    MarcarAlcanzables(hijo, alcanzables);
            }
        }

        private bool ExistePermisoEnRol(TreeNode rolNode, Permiso permiso)
        {
            // Ya no se usa: ListarNodos() ahora arma el arbol una sola vez de forma
            // correcta (ver mas arriba), asi que no hace falta des-duplicar nodos.
            foreach (TreeNode childNode in rolNode.Nodes)
            {
                if (childNode.Text == permiso.NombrePermiso)
                {
                    return true;
                }
            }
            return false;
        }

        public void AddRoles(TreeNode parentNode, Componente componente)
        {

            TreeNode componentNode = new TreeNode(componente.NombrePermiso);

            parentNode.Nodes.Add(componentNode);

            if (componente is Directorio directory)
            {

                foreach (Componente child in directory.ObtenerHijos())
                {

                    AddRoles(componentNode, child);

                }
            }

        }

        public List<BE_H.Directorio> CargarRoles()
        {

            DAL_H.MP_GESTOR_ROLES mp = new DAL_H.MP_GESTOR_ROLES();

            return mp.ListarRoles();

        }

        public List<BE_H.Permiso> CargarPermisos()
        {

            DAL_H.MP_GESTOR_PERMISOS mp = new DAL_H.MP_GESTOR_PERMISOS();

            return mp.ListarPermisos();

        }

        public int AsignarPermiso(int rol, int permiso)
        {

            DAL_H.MP_GESTOR_PERMISOS mp = new MP_GESTOR_PERMISOS();

            return mp.InsertarPermisoNuevo(rol, permiso);

        }

        public List<Usuario> ListarUsuariosRoles() // carga los permisos que hay en la BDD
        {
            DAL_H.MP_GESTOR_ROLES mp = new MP_GESTOR_ROLES();


            return mp.ListarUsuariosYRoles();



        }

        public int CambiarRolUsuario(Usuario user)
        {

            DAL_H.MP_GESTOR_ROLES mp = new MP_GESTOR_ROLES();

            return mp.EditarRolUser(user);
        }

    }
}
