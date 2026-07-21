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
    public partial class frm_Clientes : FormObserverWraper
    {
        Administrador negAdmin = new Administrador();

        public frm_Clientes()
        {
            InitializeComponent();
        }

        private void frm_Clientes_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarClientes();
        }
        private void Listar()
        {

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarClientes();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            BE_H.Cliente cliente = new BE_H.Cliente();

            if (txtDNI.Text != "")
            {
                cliente.c_dni = int.Parse(txtDNI.Text);
                cliente.c_nombre = txtNombreCli.Text;
                cliente.c_apellido = txtApellidoCli.Text;

                MessageBox.Show(Traductor.T("MSG_CLIENTE_MODIFICADO", "Cliente Modificado"));

                negAdmin.ModificarCliente(cliente);
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_DNI_CLIENTE_MODIFICAR", "Debe ingresar el DNI del cliente a modificar"));
            }

            Listar();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            BE_H.Cliente cliente = new BE_H.Cliente();
            int res;

            if (txtDNI.Text != "")
            {

                cliente.c_dni = int.Parse(txtDNI.Text);

                res = negAdmin.EliminarCliente(cliente);

                if (res == 1)
                {

                    Listar();

                    MessageBox.Show(Traductor.T("MSG_CLIENTE_ELIMINADO", "Cliente Eliminado"));
                }
                else
                {

                    MessageBox.Show(Traductor.T("MSG_CLIENTE_NO_ENCONTRADO", "Cliente no encontrado"));
                }
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_DNI_CLIENTE_ELIMINAR", "Debe ingresar el DNI para eliminar un cliente."));
            }

        }

        private void btn_alta_Click(object sender, EventArgs e)
        {
            BE_H.Cliente cliente = new BE_H.Cliente();

            try
            {
                //string hashing;

                //hashing = Encriptador.Hash(txtPassword.Text);

                cliente.c_dni = int.Parse(txtDNI.Text);
                cliente.c_nombre = txtNombreCli.Text;
                cliente.c_apellido = txtApellidoCli.Text;


                negAdmin.RegistrarCliente(cliente);
                Listar();

                MessageBox.Show(Traductor.T("MSG_CLIENTE_REGISTRADO", "Cliente Registrado"));

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }
        }
    }
}
