using BE_H;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellShop
{
    public partial class frm_GestionRoles : FormObserverWraper
    {
        Usuario user = new Usuario();

        public frm_GestionRoles()
        {
            InitializeComponent();
        }

        BLL_H.GestionPermisos gestor = new BLL_H.GestionPermisos();

        private void frm_GestionRoles_Load(object sender, EventArgs e)
        {

            //cada archivo es un permiso simple, cada uno tiene un acceso a un form

            //gestor.NuevoPermiso("PermisoSimple1", 1); // archivo 1 es un rol, tiene permiso simple y tiene acceso a un form simple
            //gestor.NuevoPermiso("PermisoSimple2", 1);
            //gestor.NuevoPermiso("PermisoSimple3", 1);


            ////cada directorio es un permiso compuesto, que tiene muchos permisos simples

            //gestor.NuevoRol("dir 1",2);
            //gestor.NuevoRol("dir 2",3);
            //gestor.NuevoRol("dir 3",4);


            //Componente archivo2 = new Permiso("archivo2", 1);
            //Componente archivo3 = new Permiso("archivo3", 3);
            //Componente archivo4 = new Permiso("archivo4", 4);


            //Componente dir3 = new Directorio("dir3", 1);
            //Componente dir2 = new Directorio("dir2", 1);

            //dir1.AgregarHijo(archivo1); // a cada permiso compuesto le agregamos 1 o muchos permisos simples
            //dir1.AgregarHijo(archivo2);
            //dir1.AgregarHijo(archivo3);
            //dir1.AgregarHijo(archivo4);
            //dir2.AgregarHijo(archivo1);
            //dir3.AgregarHijo(archivo2);
            //dir1.AgregarHijo(archivo4); // cada permiso compuesto puede tener otros permisos compuestos 

            //gestor.AgregarPermiso(1, 2);
            //gestor.AgregarPermiso(1, 3);
            //gestor.AgregarPermiso(1, 4);
            //gestor.AgregarPermiso(1, 2);
            //gestor.AgregarPermiso(1, 2);
            //gestor.AgregarPermiso(1, 2);

            ////el directorio raiz es el que tiene todos los permisos y se le pueden agregar nuevos permisos simples o compuestos

            //root.AgregarHijo(dir1);
            //root.AgregarHijo(dir2);
            //root.AgregarHijo(dir3);

            ////*************************************************

            //root.AgregarHijo(dir);

            //**************

            //TreeNode rootNode = new TreeNode("Root");

            //AddRoles(rootNode, root);

            // TreeNode componentNode = new TreeNode(root.NombrePermiso);

            //rootNode.Nodes.Add(componentNode);

            // ListarJerarquia();
            //CargarRoles(); //migrar a bll y a dal  - migrador
            //CargarPermisos(); //migrar a bll y a dal
            Listar();
            ListarTreeNodes();
            CargarComboRolPadre();
        }

        void ListarTreeNodes()
        {

            treeView1.Nodes.Clear();
            treeView1.Nodes.Add(gestor.ListarNodos());
            treeView1.ExpandAll();

        }

        /// <summary>
        /// T04 - Jerarquia de Roles: carga el combo de "Rol padre" con los roles
        /// existentes, para poder crear un Rol que cuelgue de otro Rol.
        /// </summary>
        void CargarComboRolPadre()
        {
            var roles = gestor.CargarRoles()
                .Select(r => new { r.IDRol, r.NombrePermiso })
                .ToList();

            roles.Insert(0, new { IDRol = 0, NombrePermiso = "(Ninguno - rol de nivel superior)" });

            cmbRolPadre.DataSource = null;
            cmbRolPadre.DataSource = roles;
            cmbRolPadre.DisplayMember = "NombrePermiso";
            cmbRolPadre.ValueMember = "IDRol";

            // T04 - mismo listado de roles reales, ahora tambien para elegir
            // que Rol asignarle a un Usuario (reemplaza el textbox libre).
            var rolesParaUsuario = gestor.CargarRoles()
                .Select(r => new { r.IDRol, r.NombrePermiso })
                .ToList();

            cmbUserRol.DataSource = null;
            cmbUserRol.DataSource = rolesParaUsuario;
            cmbUserRol.DisplayMember = "NombrePermiso";
            cmbUserRol.ValueMember = "IDRol";
        }

        // ListarJerarquia() se elimino: operaba sobre un Directorio local ("root")
        // que nunca se poblaba desde la BD, por lo que siempre armaba un arbol vacio.
        // La construccion real y recursiva del arbol ahora vive en
        // GestionPermisos.ListarNodos() (ver ListarTreeNodes() mas abajo).
        void Listar()
        {

            /*********Listar Permisos*********///

            dataGridPermisos.DataSource = null;
            //  dataGridPermisos.DataSource = gestor.ListarPermisos();
            dataGridPermisos.AutoGenerateColumns = false;
            dataGridPermisos.Columns.Clear();
            DataGridViewTextBoxColumn nombreColumna = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn nombreColumna1 = new DataGridViewTextBoxColumn();
            nombreColumna.DataPropertyName = "NombrePermiso"; // Nombre de la propiedad que contiene el nombre del objeto
            nombreColumna1.DataPropertyName = "IDRol"; // Nombre de la propiedad que contiene el nombre del objeto
            nombreColumna.HeaderText = "Nombre";
            nombreColumna1.HeaderText = "ID";
            nombreColumna.Name = "NombrePermiso";
            nombreColumna1.Name = "ID";

            // Agregar la columna al DataGridView
            dataGridPermisos.Columns.Add(nombreColumna);
            dataGridPermisos.Columns.Add(nombreColumna1);

            // Asignar la lista de objetos al DataGridView
            dataGridPermisos.DataSource = gestor.CargarPermisos();

            dataGridPermisos.RowHeadersVisible = false;

            ///*********Listar Roles*********///

            dataGridRoles.DataSource = null;
            //  dataGridPermisos.DataSource = gestor.ListarPermisos();
            dataGridRoles.AutoGenerateColumns = false;
            dataGridRoles.Columns.Clear();
            DataGridViewTextBoxColumn nombreColumna2 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn nombreColumna3 = new DataGridViewTextBoxColumn();
            nombreColumna2.DataPropertyName = "NombrePermiso"; // Nombre de la propiedad que contiene el nombre del objeto
            nombreColumna3.DataPropertyName = "IDRol"; // Nombre de la propiedad que contiene el nombre del objeto
            nombreColumna2.HeaderText = "Nombre";
            nombreColumna3.HeaderText = "ID";
            nombreColumna2.Name = "NombrePermiso";
            nombreColumna3.Name = "ID";

            // Agregar la columna al DataGridView Roles
            dataGridRoles.Columns.Add(nombreColumna2);
            dataGridRoles.Columns.Add(nombreColumna3);

            // Asignar la lista de objetos al DataGridView
            dataGridRoles.DataSource = gestor.CargarRoles();
            dataGridRoles.RowHeadersVisible = false;


            ///*********Listar Usuarios y Roles*********///

            dataGridView2.DataSource = null;
            //  dataGridPermisos.DataSource = gestor.ListarPermisos();
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Columns.Clear();
            DataGridViewTextBoxColumn nombreColumna4 = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn nombreColumna5 = new DataGridViewTextBoxColumn();
            nombreColumna4.DataPropertyName = "username"; // Nombre de la propiedad que contiene el nombre del objeto
            nombreColumna5.DataPropertyName = "rolUser"; // Nombre de la propiedad que contiene el nombre del objeto
            nombreColumna4.HeaderText = "Usuario";
            nombreColumna5.HeaderText = "ID Rol";
            nombreColumna4.Name = "Usuario";
            nombreColumna5.Name = "ID Rol";

            // Agregar la columna al DataGridView Roles
            dataGridView2.Columns.Add(nombreColumna4);
            dataGridView2.Columns.Add(nombreColumna5);
            dataGridView2.RowHeadersVisible = false;

            //Asignar Usuarios y Roles al DataGridView
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = gestor.ListarUsuariosRoles();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Permiso permiso = new Permiso(txtPermiso.Text, int.Parse(txtID.Text));

            gestor.AgregarPermiso(permiso);
            dataGridPermisos.DataSource = null;
            ListarTreeNodes();
            Listar();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void PermisoCompuesto1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRol.Text) || string.IsNullOrWhiteSpace(txtIDRol.Text))
            {
                MessageBox.Show(Traductor.T("MSG_ROL_DATOS_INCOMPLETOS", "Ingresá un Nombre y un ID de Rol."));
                return;
            }

            if (!int.TryParse(txtIDRol.Text, out int idRolNuevo))
            {
                MessageBox.Show(Traductor.T("MSG_ROL_ID_INVALIDO", "El ID de Rol debe ser un número."));
                return;
            }

            Directorio dir = new Directorio(txtRol.Text.Trim(), idRolNuevo);

            // T04 - si se eligio un Rol padre (distinto de "Ninguno" = 0), el
            // nuevo Rol queda anidado dentro de ese otro Rol.
            int idRolPadreSeleccionado = (int)cmbRolPadre.SelectedValue;
            int? idRolPadre = idRolPadreSeleccionado == 0 ? (int?)null : idRolPadreSeleccionado;

            // T06 - AgregarRol ahora devuelve el resultado de la insercion en BD:
            // <= 0 significa que REGISTRAR_ROL rechazo el alta porque ya existe
            // un Rol con ese ID o ese Nombre (ver validacion agregada en el SP).
            int resultado = gestor.AgregarRol(dir, idRolPadre);

            if (resultado > 0)
            {
                MessageBox.Show(Traductor.T("MSG_ROL_CREADO", "Rol creado con éxito"));
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_ROL_DUPLICADO", "Ya existe un Rol con ese ID o ese Nombre."));
            }

            ListarTreeNodes();
            Listar();
            CargarComboRolPadre();
        }

        /// <summary>
        /// T04 - Cambia el Rol padre de un Rol que YA EXISTE. El rol a modificar
        /// es el que se selecciono en la grilla de roles (dataGridRoles_CellClick
        /// lo carga en txtAddRol); el nuevo padre es el elegido en cmbRolPadre.
        /// </summary>
        private void btnAsignarRolPadre_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddRol.Text))
            {
                MessageBox.Show("Primero seleccioná un Rol de la grilla (columna Rol).");
                return;
            }

            int idRol = int.Parse(txtAddRol.Text);
            int idRolPadreSeleccionado = (int)cmbRolPadre.SelectedValue;
            int? idRolPadre = idRolPadreSeleccionado == 0 ? (int?)null : idRolPadreSeleccionado;

            if (idRolPadre == idRol)
            {
                MessageBox.Show("Un rol no puede ser padre de si mismo.");
                return;
            }

            try
            {
                gestor.AsignarRolPadre(idRol, idRolPadre);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "No se puede asignar ese Rol padre");
                return;
            }

            ListarTreeNodes();
            Listar();
            CargarComboRolPadre();

            MessageBox.Show(Traductor.T("MSG_ROL_ASIGNADO", "Rol asignado con éxito"));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //if (dataGridRoles.SelectedRows.Count > 0)
            //{
            //    DataGridViewRow selectedRow = dataGridRoles.SelectedRows[0];

            //    if (selectedRow.DataBoundItem is Directorio rol) {

            //        if (dataGridPermisos.SelectedRows.Count > 0) {

            //            DataGridViewRow selectedRow1 = dataGridPermisos.SelectedRows[0];

            //            if (selectedRow1.DataBoundItem is Permiso permiso) {

            //                gestor.AgregarPermiso(rol, permiso);
            //            }

            //        }

            //    }

            //}

            //DataGridViewRow selectedRoleRow = dataGridRoles.SelectedRows[0];
            //Directorio selectedDirectory = selectedRoleRow.DataBoundItem as Directorio;

            //DataGridViewRow selectedPermisoRow = dataGridPermisos.SelectedRows[0];
            //Permiso selectedPermiso = selectedPermisoRow.DataBoundItem as Permiso;

            //if (selectedDirectory != null && selectedPermiso != null)
            //{

            //    gestor.AgregarPermiso(selectedDirectory, selectedPermiso);
            //}

            if (string.IsNullOrWhiteSpace(txtAddRol.Text) || string.IsNullOrWhiteSpace(txtAddPermiso.Text))
            {
                MessageBox.Show(Traductor.T("MSG_PERMISO_DATOS_INCOMPLETOS", "Seleccioná un Rol y un Permiso."));
                return;
            }

            if (!int.TryParse(txtAddRol.Text, out int idRolPermiso) || !int.TryParse(txtAddPermiso.Text, out int idPermisoNuevo))
            {
                MessageBox.Show(Traductor.T("MSG_ROL_ID_INVALIDO", "El ID de Rol debe ser un número."));
                return;
            }

            // T06 - AgregarPermiso ahora devuelve el resultado de la insercion en
            // BD: <= 0 significa que AGREGAR_PERMISO rechazo la operacion porque
            // ese Permiso ya estaba asignado a ese Rol (ver validacion agregada
            // en el SP), o que el Rol/Permiso indicado no existe.
            int resultado = gestor.AgregarPermiso(idRolPermiso, idPermisoNuevo);

            if (resultado > 0)
            {
                MessageBox.Show(Traductor.T("MSG_PERMISO_ASIGNADO", "Permiso asignado con éxito"));
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_PERMISO_DUPLICADO", "Ese Permiso ya está asignado a ese Rol."));
            }

            Listar();
            ListarTreeNodes();


            //ListarJerarquia();


        }

        private void dataGridPermisos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridPermisos.Rows[e.RowIndex];

                DataGridViewCell cell = row.Cells[1];

                if (cell != null)
                {

                    string idpermiso = cell.Value.ToString();
                    txtAddPermiso.Text = idpermiso;

                }

                //if (row.Cells.Count > 1) { 

                //// Obtener los valores de las celdas de la fila
                //string idpermiso = row.Cells[1].Value.ToString();



                //// Asignar los valores a los campos de texto correspondientes
                //txtAddPermiso.Text = idpermiso;
                //}
            }
        }

        private void dataGridRoles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridRoles.Rows[e.RowIndex];

                // Obtener los valores de las celdas de la fila
                string idrol = row.Cells[1].Value.ToString();



                // Asignar los valores a los campos de texto correspondientes
                txtAddRol.Text = idrol;

            }
        }

        private void dataGridPermisos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridRoles.Rows[e.RowIndex];

                // Obtener los valores de las celdas de la fila
                string idrol = row.Cells[1].Value.ToString();



                // Asignar los valores a los campos de texto correspondientes
                txtAddRol.Text = idrol;
                txtUserRol.Text = idrol;

            }
        }

        void CargarRoles()
        {

            Random random = new Random();

            //gestor.NuevoRol("Administrador", random.Next());

        }


        void CargarPermisos()
        {

            Random random = new Random();

            List<String> nombreControles = new List<String>();

            foreach (Control C in Controls)
            {

                gestor.NuevoPermiso(C.Name, random.Next(1, 100));

                nombreControles.Add(C.Name);
            }
        }

        private void PermisoSimple1_Click(object sender, EventArgs e)
        {


            //user.rolUser = int.Parse(textBox1.Text);


            //label10.Text = gestor.BuscarPermiso(user.rolUser);

            //dataGridView1.DataSource = null;
            //dataGridView1.DataSource = gestor.ListarAccesosRol(user.rolUser);

            //foreach (Control C in Controls) {

            //    foreach (Componente Co in gestor.ListarAccesosRol(user.rolUser)) { 


            //        if (C.Name == Co.NombrePermiso) {

            //            C.BackColor = Color.Red;

            //        }
            //    }

            //}

            Listar();
            ListarTreeNodes();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // ListarJerarquia() quedo obsoleto: operaba sobre un Directorio local
            // ("root") que nunca se poblaba. ListarNodos() ahora arma el Composite
            // correctamente y lo recorre con la funcion recursiva AddRoles.
            ListarTreeNodes();

        }

        private void limpiar_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridRoles_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }

        private void dataGridPermisos_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];

                // Obtener los valores de las celdas de la fila
                string username = row.Cells[0].Value.ToString();



                // Asignar los valores a los campos de texto correspondientes
                txtUsername.Text = username;

            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (cmbUserRol.SelectedValue == null || string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Elegí un Rol del desplegable y un usuario (hacé clic en una fila de la grilla de usuarios).");
                return;
            }

            Usuario user = new Usuario();
            user.username = txtUsername.Text;
            user.rolUser = (int)cmbUserRol.SelectedValue;

            int check = gestor.CambiarRolUsuario(user);

            if (check == 1)
            {

                MessageBox.Show(Traductor.T("MSG_ROL_ASIGNADO", "Rol asignado con éxito"));
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_ERROR_GENERICO", "Ocurrio un error"));
            }

            Listar();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}