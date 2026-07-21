using BE_H;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellShop
{
    public partial class frm_AltaUsuario : FormObserverWraper
    {
        //BLL_H.Paciente negPaciente = new BLL_H.Paciente();
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();

        public frm_AltaUsuario()
        {
            InitializeComponent();
        }

        void Listar()
        {
            // dataGridView1.DataSource = null;
            //dataGridView1.DataSource = negPaciente.Listar();

            // dataGridView1.DataSource = null;
            //dataGridView1.DataSource = negAdmin.Listar();
        }
        private void frm_AltaPaciente_Load(object sender, EventArgs e)
        {

            Listar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_alta_Click(object sender, EventArgs e)
        {
            BE_H.Empleado empleado = new BE_H.Empleado();

            try
            {
                string hashing;

                hashing = Encriptador.Hash(txtPassword.Text);

                empleado.password = hashing;
                empleado.username = txtUser.Text;
                empleado.dni = int.Parse(txtDNI.Text);
                empleado.nombre = txtNombre.Text;
                empleado.apellido = txtApellido.Text;
                empleado.fechanacimiento = DateTime.Parse(txtNacimiento.Text);
                empleado.telefono = int.Parse(txtTelefono.Text);
                empleado.intentos = 0;
                empleado.bloqueado = 0;
                empleado.Rol = 0;
                empleado.idioma = "Español";

                int res = negAdmin.Grabar(empleado);
                if (res == 1)
                {

                    Listar();

                    MessageBox.Show(Traductor.T("MSG_USUARIO_CREADO", "Usuario creado"));
                    this.Close();
                }
                else
                {
                    MessageBox.Show(Traductor.T("MSG_DNI_EN_USO", "El DNI ya esta en uso"));
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }




            /*
            BE_H.Paciente paciente= new BE_H.Paciente();
            paciente.nombre = txtNombre.Text;
            paciente.apellido = txtApellido.Text;
            paciente.id = 0;

            negPaciente.Grabar(paciente);
            Listar();
        */
        }

        private void btn_baja_Click(object sender, EventArgs e)
        {/*
            BE_H.Paciente paciente= new BE_H.Paciente();
            paciente.id = int.Parse(txt_id.Text);

            negPaciente.Borrar(paciente);
            Listar();
            */

        }

        private void btn_modificar_Click(object sender, EventArgs e)
        {

            BE_H.Empleado empleado = new BE_H.Empleado();

            try
            {
                string hashing;

                hashing = Encriptador.Hash(txtPassword.Text);

                empleado.password = hashing;
                empleado.username = txtUser.Text;
                empleado.dni = int.Parse(txtDNI.Text);
                empleado.nombre = txtNombre.Text;
                empleado.apellido = txtApellido.Text;
                empleado.fechanacimiento = DateTime.Parse(txtNacimiento.Text);
                empleado.telefono = int.Parse(txtTelefono.Text);
                empleado.intentos = 0;
                empleado.bloqueado = 0;

                negAdmin.Modificar(empleado);

                Listar();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            /* BE_H.Paciente paciente = (BE_H.Paciente)dataGridView1.Rows[e.RowIndex].DataBoundItem;

             txt_id.Text = paciente.id.ToString();
             txtNombre.Text = paciente.nombre;
             txtApellido.Text = paciente.apellido;
         */
        }
    }
}
