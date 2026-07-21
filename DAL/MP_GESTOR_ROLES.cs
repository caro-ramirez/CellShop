using BE_H;
using Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DAL_H
{
    public class MP_GESTOR_ROLES : MAPPER<BE_H.Directorio>
    {

        Acceso acceso = new Acceso();
        public override int Borrar(Directorio obj)
        {
            throw new NotImplementedException();
        }

        public override int Editar(Directorio obj)
        {
            throw new NotImplementedException();
        }

        public override int Insertar(Directorio obj)
        {
            //ALTA ROL 


            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.CrearParametro("@ID_ROL", obj.IDRol));
            parametros.Add(acceso.CrearParametro("@NombreRol", obj.NombrePermiso));

            // T04 - Rol padre opcional (jerarquia de roles)
            SqlParameter parametroPadre = new SqlParameter("@ID_ROL_PADRE", System.Data.SqlDbType.Int);
            parametroPadre.Value = (object)obj.IDRolPadre ?? DBNull.Value;
            parametros.Add(parametroPadre);

            return acceso.Escribir("REGISTRAR_ROL", parametros);
        }

        /// <summary>
        /// T04 - Cambia el Rol padre de un Rol ya existente (o lo saca de la
        /// jerarquia si se pasa null).
        /// </summary>
        public int AsignarRolPadre(int idRol, int? idRolPadre)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.CrearParametro("@ID_ROL", idRol));

            SqlParameter parametroPadre = new SqlParameter("@ID_ROL_PADRE", System.Data.SqlDbType.Int);
            parametroPadre.Value = (object)idRolPadre ?? DBNull.Value;
            parametros.Add(parametroPadre);

            return acceso.Escribir("ASIGNAR_ROL_PADRE", parametros);
        }


        public List<BE_H.Directorio> ListarRoles()
        {

            List<BE_H.Directorio> Roles = new List<BE_H.Directorio>();


            DataTable tabla = acceso.Leer("LISTAR_ROLES", null); //  "" -> proc almacenado

            foreach (DataRow registro in tabla.Rows)
            {


                BE_H.Directorio rol = new BE_H.Directorio(registro["NombreRol"].ToString(), int.Parse(registro["ID_ROL"].ToString()));

                // T04 - Jerarquia: si tiene Rol padre, lo guardamos para que
                // GestionPermisos pueda armar el arbol Rol-dentro-de-Rol.
                if (tabla.Columns.Contains("ID_ROL_PADRE") && registro["ID_ROL_PADRE"] != DBNull.Value)
                    rol.IDRolPadre = int.Parse(registro["ID_ROL_PADRE"].ToString());

                Roles.Add(rol);

            }

            return Roles;
        }

        /// <summary>
        /// T04 - Devuelve los IDs de los Roles que cuelgan directamente de
        /// idRolPadre (sus hijos inmediatos, no nietos). Necesario para que
        /// un Rol padre "herede hacia abajo" los permisos de sus hijos.
        /// </summary>
        public List<int> ObtenerRolesHijos(int idRolPadre)
        {
            List<int> hijos = new List<int>();

            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.CrearParametro("@ID_ROL_PADRE", idRolPadre));

            DataTable tabla = acceso.Leer("OBTENER_ROLES_HIJOS", parametros);

            foreach (DataRow registro in tabla.Rows)
                hijos.Add(int.Parse(registro["ID_ROL"].ToString()));

            return hijos;
        }

        /// <summary>
        /// T04 - Devuelve el ID del Rol padre de un Rol, o null si no tiene
        /// (es un rol de nivel superior).
        /// </summary>
        public int? ObtenerRolPadre(int idRol)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();
            parametros.Add(acceso.CrearParametro("@ID_ROL", idRol));

            DataTable tabla = acceso.Leer("OBTENER_ROL_PADRE", parametros);

            if (tabla.Rows.Count == 0 || tabla.Rows[0]["ID_ROL_PADRE"] == DBNull.Value)
                return null;

            return int.Parse(tabla.Rows[0]["ID_ROL_PADRE"].ToString());
        }

        public List<String> ListarAccesos(int rol)
        {

            List<String> Accesos = new List<String>();

            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@ID_ROL", rol));


            DataTable tabla = acceso.Leer("LISTAR_ACCESOS", parametros); //  "" -> proc almacenado


            foreach (DataRow registro in tabla.Rows)
            {

                Accesos.Add(registro["ID_PERMISO"].ToString());

                // BE_H.Permiso permiso = new BE_H.Permiso(registro["NombreRol"].ToString(), int.Parse(registro["ID_ROL"].ToString()));

                // rol.AgregarHijo(rol);

                //permisos.Add(permiso);

            }

            return Accesos;
        }

        public List<Usuario> ListarUsuariosYRoles()
        {

            List<Usuario> UsuariosRoles = new List<Usuario>();


            DataTable tabla = acceso.Leer("LISTAR_USUARIOS_ROLES", null); //  "" -> proc almacenado

            foreach (DataRow registro in tabla.Rows)
            {


                Usuario user = new Usuario();

                user.username = registro["username"].ToString();
                user.rolUser = int.Parse(registro["rol"].ToString());

                // rol.AgregarHijo(rol);

                UsuariosRoles.Add(user);

            }

            return UsuariosRoles;

        }

        public int EditarRolUser(Usuario obj)
        {
            List<SqlParameter> parametros = new List<SqlParameter>();

            parametros.Add(acceso.CrearParametro("@username", obj.username));
            parametros.Add(acceso.CrearParametro("@rol", obj.rolUser));



            return acceso.Escribir("EDITAR_ROL_USUARIO", parametros);
        }

        public List<Directorio> ListarRolPermiso()
        {

            List<Directorio> Roles = new List<Directorio>();
            List<Permiso> Permisos = new List<Permiso>();
            List<Directorio> RolPermiso = new List<Directorio>();

            DataTable tabla = acceso.Leer("LISTAR_ROL_PERMISOS", null); //  "" -> proc almacenado

            foreach (DataRow registro in tabla.Rows)
            {


                Directorio dir = new Directorio(registro["NombreRol"].ToString(), int.Parse(registro["ID_ROL"].ToString()));




                // rol.AgregarHijo(rol);

                Roles.Add(dir);

            }

            foreach (DataRow registro in tabla.Rows)
            {

                Permiso per = new Permiso(registro["NombrePermiso"].ToString(), int.Parse(registro["ID_PERMISO"].ToString()));




                // rol.AgregarHijo(rol);

                Permisos.Add(per);

            }

            foreach (DataRow registro in tabla.Rows)
            {

                int idRol = int.Parse(registro["ID_ROL"].ToString());
                int idPermiso = int.Parse(registro["ID_PERMISO"].ToString());

                Directorio rol = Roles.FirstOrDefault(r => r.IDRol == idRol);
                Permiso permiso = Permisos.FirstOrDefault(p => p.IDRol == idPermiso);

                if (rol != null && permiso != null)
                {
                    rol.AgregarHijo(permiso); // Agregar el permiso al rol
                    RolPermiso.Add(rol);
                }
            }



            return RolPermiso;

        }

        /// <summary>
        /// T04 - Devuelve las relaciones Rol-Permiso "crudas" (sin armar nada todavia),
        /// para que quien arme el Composite (GestionPermisos) sea el unico responsable
        /// de decidir como construir el arbol. Evita el bug de ListarRolPermiso(), que
        /// devolvia el mismo Directorio repetido una vez por cada permiso asignado.
        /// </summary>
        public List<(int IdRol, int IdPermiso)> ListarRelacionesRolPermiso()
        {
            List<(int, int)> relaciones = new List<(int, int)>();

            DataTable tabla = acceso.Leer("LISTAR_ROL_PERMISOS", null);

            foreach (DataRow registro in tabla.Rows)
            {
                int idRol = int.Parse(registro["ID_ROL"].ToString());
                int idPermiso = int.Parse(registro["ID_PERMISO"].ToString());
                relaciones.Add((idRol, idPermiso));
            }

            return relaciones;
        }
    }
}
