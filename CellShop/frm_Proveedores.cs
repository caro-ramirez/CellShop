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
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProveedores();

        }

        private void Listar() {

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProveedores();
        }

        private void btn_alta_Click(object sender, EventArgs e)
        {
            BE_H.Proveedor proveedor = new BE_H.Proveedor();

            try
            {
                //string hashing;

                //hashing = Encriptador.Hash(txtPassword.Text);

                proveedor.cod_proveedor = int.Parse(txtCodProv.Text);
                proveedor.p_nombre = txtNombreProv.Text;
                proveedor.p_categoria = txtCatProv.Text;


                negAdmin.RegistrarProveedor(proveedor);
                Listar();

                MessageBox.Show("Proveedor Registrado");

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



            negAdmin.ModificarProveedor(proveedor);
            Listar();

            MessageBox.Show("Proveedor Modificado");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BE_H.Proveedor proveedor = new BE_H.Proveedor();

            if (txtCodProv.Text != "")
            {

                proveedor.cod_proveedor = int.Parse(txtCodProv.Text);

                negAdmin.EliminarProveedor(proveedor);

                Listar();

                MessageBox.Show("Proveedor Eliminado");
            }
            else
            {
                MessageBox.Show("Debe ingresar el Codigo de Proveedor para eliminar un proveedor.");
            }
        }
    }
}
