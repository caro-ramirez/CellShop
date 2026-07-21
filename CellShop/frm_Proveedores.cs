using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_H;

namespace CellShop
{
    public partial class frm_Proveedores : FormObserverWraper
    {
        Administrador negAdmin = new Administrador();
        public frm_Proveedores()
        {
            InitializeComponent();
        }

        private void frm_Proveedores_Load(object sender, EventArgs e)
        {
            // El rollback en si se hace desde "Bitacora Cambios" (Producto y
            // Proveedor por igual). El campo de version ya no hace falta aca,
            // pero dejamos el boton como acceso directo a esa pantalla.
            labelCodCambio.Visible = false;
            txtCodCambio.Visible = false;
            btnRestaurar.Text = "Bitacora Cambios";

            Listar();
        }

        /// <summary>
        /// Refresca la lista cada vez que la ventana vuelve a tener foco.
        /// </summary>
        private void frm_Proveedores_Activated(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {

            dataGridView1.DataSource = null;

            // Solo la version VIGENTE de cada proveedor (sin accion/usuario/fecha,
            // que son datos de auditoria y le corresponden a Bitacora Cambios).
            var vista = negAdmin.ListarProveedoresVigentes()
                .Select(p => new
                {
                    Codigo = p.cod_proveedor,
                    Nombre = p.p_nombre,
                    Categoria = p.p_categoria
                })
                .ToList();

            dataGridView1.DataSource = vista;
        }

        private void btn_alta_Click(object sender, EventArgs e)
        {
            BE_H.Proveedor proveedor = new BE_H.Proveedor();

            try
            {
                proveedor.cod_proveedor = int.Parse(txtCodProv.Text);
                proveedor.p_nombre = txtNombreProv.Text;
                proveedor.p_categoria = txtCatProv.Text;
                proveedor.username = Program.usuariox.username;

                negAdmin.RegistrarProveedor(proveedor);
                Listar();

                MessageBox.Show(Traductor.T("MSG_PROVEEDOR_REGISTRADO", "Proveedor Registrado"));

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BE_H.Proveedor proveedor = new BE_H.Proveedor();

            proveedor.cod_proveedor = int.Parse(txtCodProv.Text);
            proveedor.p_nombre = txtNombreProv.Text;
            proveedor.p_categoria = txtCatProv.Text;
            proveedor.username = Program.usuariox.username;

            negAdmin.ModificarProveedor(proveedor);
            Listar();

            MessageBox.Show(Traductor.T("MSG_PROVEEDOR_MODIFICADO", "Proveedor Modificado"));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BE_H.Proveedor proveedor = new BE_H.Proveedor();

            if (txtCodProv.Text != "")
            {

                proveedor.cod_proveedor = int.Parse(txtCodProv.Text);
                proveedor.username = Program.usuariox.username;

                negAdmin.EliminarProveedor(proveedor);

                Listar();

                MessageBox.Show(Traductor.T("MSG_PROVEEDOR_ELIMINADO", "Proveedor Eliminado"));
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_FALTA_COD_PROVEEDOR", "Debe ingresar el Codigo de Proveedor para eliminar un proveedor."));
            }
        }

        /// <summary>
        /// T06b - Al hacer clic en una fila del historial, cargamos sus datos y
        /// guardamos el numero de version (cod_cambio) por si se quiere restaurar.
        /// </summary>
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            txtCodProv.Text = row.Cells["Codigo"].Value.ToString();
            txtNombreProv.Text = row.Cells["Nombre"].Value.ToString();
            txtCatProv.Text = row.Cells["Categoria"].Value.ToString();
        }

        /// <summary>
        /// T06b - Rollback: recompone el estado del proveedor a la version seleccionada.
        /// </summary>
        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            // Antes intentaba restaurar aca mismo, pero esta pantalla ya no
            // muestra el historial (solo lo vigente), asi que no hay como elegir
            // que version restaurar. El rollback ahora vive en Bitacora Cambios.
            frm_BitacoraCambios frm = new frm_BitacoraCambios();
            frm.MdiParent = this.MdiParent;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
    }
}
