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
    public partial class CargarIdioma : FormObserverWraper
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

            // T06 - la seccion de traducciones (antes el formulario ModificarIdioma
            // aparte) ahora vive dentro de este mismo formulario.
            ActualizarComboIdiomasATraducir();
        }

        private void btnAgregarIdioma_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreIdioma.Text))
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_FALTA_NOMBRE", "Por favor, ingrese un nombre para el idioma."));
                return;
            }

            Idioma nuevoIdioma = new Idioma();
            nuevoIdioma.NombreIdioma = txtNombreIdioma.Text.Trim();
            nuevoIdioma.Descripcion = txtDescripcion.Text.Trim();

            bool exito = bllidioma.CargarIdioma(nuevoIdioma);

            if (exito)
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_CREADO", "Idioma creado con éxito. Se clonaron las etiquetas base."));
                (this.MdiParent as frm_Menu)?.CargarComboIdiomas();
                ActualizarGrilla();
                ActualizarComboIdiomasATraducir();
                txtNombreIdioma.Clear();
                txtDescripcion.Clear();
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_YA_EXISTE", "Error: El idioma ya existe en el sistema."));
            }
        }

        private void btnEditarIdioma_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_SELECCIONE_EDITAR", "Seleccione un idioma de la lista para editar."));
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreIdioma.Text))
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_INGRESE_NUEVO_NOMBRE", "Ingrese el nuevo nombre para el idioma seleccionado."));
                return;
            }

            string idiomaActual = dataGridView1.CurrentRow.Cells["Idioma"].Value.ToString();
            string nuevoNombre = txtNombreIdioma.Text.Trim();

            bllidioma.EditarIdioma(idiomaActual, nuevoNombre);

            MessageBox.Show(Traductor.T("MSG_IDIOMA_ACTUALIZADO", "Idioma actualizado correctamente."));
            (this.MdiParent as frm_Menu)?.CargarComboIdiomas();
            ActualizarGrilla();
            ActualizarComboIdiomasATraducir();
            txtNombreIdioma.Clear();
            List<string> listaIdiomasActuales = bllidioma.DevolverIdiomas();
        }

        private void btnBorrarIdioma_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_SELECCIONE_BORRAR", "Seleccione un idioma de la lista para borrar."));
                return;
            }

            string idiomaABorrar = dataGridView1.CurrentRow.Cells["Idioma"].Value.ToString();

            DialogResult resultado = MessageBox.Show(
                string.Format(Traductor.T("MSG_IDIOMA_CONFIRMAR_BORRADO", "¿Está seguro de borrar el idioma {0}? Esta acción no se puede deshacer."), idiomaABorrar),
                Traductor.T("MSG_IDIOMA_CONFIRMAR_BORRADO_TITULO", "Confirmar borrado"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                bllidioma.BorrarIdioma(idiomaABorrar);

                MessageBox.Show(Traductor.T("MSG_IDIOMA_ELIMINADO", "Idioma eliminado del sistema."));
                (this.MdiParent as frm_Menu)?.CargarComboIdiomas();
                ActualizarGrilla();
                ActualizarComboIdiomasATraducir();
                List<string> listaIdiomasActuales = bllidioma.DevolverIdiomas();
            }
        }
        private void ActualizarGrilla()
        {
            dataGridView1.DataSource = bllidioma.RetornarIdiomas();
        }

        // ---------------------------------------------------------------
        // T06 - Seccion de traducciones (antes era el formulario aparte
        // "ModificarIdioma"; ahora vive en este mismo formulario, junto con
        // el alta/edicion/borrado de idiomas de arriba).
        // ---------------------------------------------------------------

        private void ActualizarComboIdiomasATraducir()
        {
            string idiomaSeleccionadoPrevio = cmbIdiomaTraducir.SelectedItem as string;

            cmbIdiomaTraducir.DataSource = bllidioma.DevolverIdiomas();

            if (idiomaSeleccionadoPrevio != null && cmbIdiomaTraducir.Items.Contains(idiomaSeleccionadoPrevio))
            {
                cmbIdiomaTraducir.SelectedItem = idiomaSeleccionadoPrevio;
            }
            else if (cmbIdiomaTraducir.Items.Count > 0)
            {
                cmbIdiomaTraducir.SelectedIndex = 0;
            }
            else
            {
                dataGridViewTraducciones.DataSource = null;
            }
        }

        private void ActualizarGrillaTraducciones()
        {
            if (cmbIdiomaTraducir.SelectedItem == null)
            {
                dataGridViewTraducciones.DataSource = null;
                return;
            }

            dataGridViewTraducciones.DataSource = bllidioma.RetornarTablaIdioma(cmbIdiomaTraducir.SelectedItem.ToString());
            dataGridViewTraducciones.AutoResizeColumns();
            dataGridViewTraducciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            txtTraduccion.Clear();
        }

        private void cmbIdiomaTraducir_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarGrillaTraducciones();
        }

        private void dataGridViewTraducciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridViewTraducciones.CurrentRow == null)
            {
                return;
            }

            // Columnas devueltas por RetornarTablaIdioma: CodControl(0), Descripcion(1), CodIdioma(2), Traduccion(3)
            txtTraduccion.Text = dataGridViewTraducciones.CurrentRow.Cells[3].Value?.ToString() ?? string.Empty;
            txtTraduccion.Focus();
            txtTraduccion.SelectionStart = txtTraduccion.Text.Length;
        }

        private void btnTraducir_Click(object sender, EventArgs e)
        {
            if (dataGridViewTraducciones.CurrentRow == null)
            {
                MessageBox.Show(Traductor.T("MSG_IDIOMA_SELECCIONE_ETIQUETA", "Seleccione una etiqueta de la grilla para traducir."));
                return;
            }

            string codControl = dataGridViewTraducciones.CurrentRow.Cells[0].Value.ToString();
            string codIdioma = dataGridViewTraducciones.CurrentRow.Cells[2].Value.ToString();

            bllidioma.EditarTraduccion(codControl, txtTraduccion.Text, codIdioma);

            MessageBox.Show(Traductor.T("MSG_TRADUCCION_GUARDADA", "Traducción guardada con éxito."));

            ActualizarGrillaTraducciones();
        }
    }
}
