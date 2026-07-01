using BE_H;
using BLL_H;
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
    public partial class CargarIdioma : Form
    {
        BLLIdioma bllidioma = new BLLIdioma();

        public CargarIdioma()
        {
            InitializeComponent();
        }

        private void CargarIdioma_Load(object sender, EventArgs e)
        {
            ActualizarGrilla();
            dataGridView1.AutoResizeColumns();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void btnAgregarIdioma_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreIdioma.Text))
            {
                MessageBox.Show("Por favor, ingrese un nombre para el idioma.");
                return;
            }

            Idioma nuevoIdioma = new Idioma();
            nuevoIdioma.NombreIdioma = txtNombreIdioma.Text.Trim();
            nuevoIdioma.Descripcion = txtDescripcion.Text.Trim();

            bool exito = bllidioma.CargarIdioma(nuevoIdioma);

            if (exito)
            {
                MessageBox.Show("Idioma creado con éxito. Se clonaron las etiquetas base.");
                ActualizarGrilla();
                txtNombreIdioma.Clear();
                txtDescripcion.Clear();
            }
            else
            {
                MessageBox.Show("Error: El idioma ya existe en el sistema.");
            }
        }

        private void btnEditarIdioma_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un idioma de la lista para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreIdioma.Text))
            {
                MessageBox.Show("Ingrese el nuevo nombre para el idioma seleccionado.");
                return;
            }

            string idiomaActual = dataGridView1.CurrentRow.Cells["Idioma"].Value.ToString();
            string nuevoNombre = txtNombreIdioma.Text.Trim();

            bllidioma.EditarIdioma(idiomaActual, nuevoNombre);

            MessageBox.Show("Idioma actualizado correctamente.");
            ActualizarGrilla();
            txtNombreIdioma.Clear();
            List<string> listaIdiomasActuales = bllidioma.DevolverIdiomas();
        }

        private void btnBorrarIdioma_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un idioma de la lista para borrar.");
                return;
            }

            string idiomaABorrar = dataGridView1.CurrentRow.Cells["Idioma"].Value.ToString();

            DialogResult resultado = MessageBox.Show($"¿Está seguro de borrar el idioma {idiomaABorrar}? Esta acción no se puede deshacer.", "Confirmar borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                bllidioma.BorrarIdioma(idiomaABorrar);

                MessageBox.Show("Idioma eliminado del sistema.");
                ActualizarGrilla();
                List<string> listaIdiomasActuales = bllidioma.DevolverIdiomas();
            }
        }
        private void ActualizarGrilla()
        {
            dataGridView1.DataSource = bllidioma.RetornarIdiomas();
        }
    }
}
