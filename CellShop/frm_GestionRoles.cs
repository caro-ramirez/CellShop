using BE_H;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellShop
{
    public partial class frm_GestionRoles : FormObserverWraper
    {
        Componente archivo1 = new Permiso("archivo1", 1);
        Componente dir1 = new Directorio("dir 1", 1);
        Componente root = new Directorio("Root", 1); // Jerarquia General
        TreeNode rootNode = new TreeNode("Jerarquia de Roles y Permisos");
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
            //treeView1.Nodes.Clear();  
            //treeView1.Nodes.Add(gestor.ListarNodos());
            //treeView1.ExpandAll();
        }

        void ListarTreeNodes() {

            treeView1.Nodes.Clear();
            treeView1.Nodes.Add(gestor.ListarNodos());
            treeView1.ExpandAll();

        }

        void ListarJerarquia() {
            TreeNode nod = gestor.ListarNodos();

            nod.Nodes.Clear();
            treeView1.Nodes.Clear(); // Limpiar los nodos existentes en el TreeView
            treeView1.Nodes.Add(nod);

            if (root is Directorio rootDirectory)
            {

                foreach (Componente child in rootDirectory.ObtenerHijos())
                {

                    gestor.AddRoles(rootNode, child);

                }
            }

            treeView1.ExpandAll();        
        }
        void Listar() {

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
            Directorio dir = new Directorio(txtRol.Text, int.Parse(txtIDRol.Text));

            gestor.AgregarRol(dir);
            
            ListarTreeNodes();
            Listar();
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

            gestor.AgregarPermiso(int.Parse(txtAddRol.Text), int.Parse(txtAddPermiso.Text));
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

                if (cell != null) {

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


        void CargarPermisos() {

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
            ListarJerarquia();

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
            Usuario user = new Usuario();
            user.username = txtUsername.Text;
            user.rolUser = int.Parse(txtUserRol.Text);

            int check = gestor.CambiarRolUsuario(user);

            if (check == 1) {

                MessageBox.Show("Rol asignado con éxito");
            } else
            {
                MessageBox.Show("Ocurrio un error");
            }

            Listar();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
