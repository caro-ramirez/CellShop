using BE_H;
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
    public partial class frm_Bitacora : FormObserverWraper
    {
        BLL_H.Administrador admin = new BLL_H.Administrador();
        List<BITACORA> listaBitacora; // Lista original sin filtro
        public frm_Bitacora()
        {
            InitializeComponent();
        }

        private void frm_Bitacora_Load(object sender, EventArgs e)
        {
            CargarBitacora();
        }

        private void CargarBitacora()
        {
            listaBitacora = admin.ListarBitacora().OrderBy(b => b.horario).ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaBitacora;
            this.Text = $"Bitacora ({listaBitacora.Count} registros cargados)";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Limpiar filtros y volver a cargar la lista original
            txtUsuario.Clear();
            txtAccion.Clear();
            chkFiltrarHorario.Checked = false;
            dateTimePickerFechaInicial.Value = DateTime.Now;
            dateTimePickerFechaFinal.Value = DateTime.Now;
            CargarBitacora();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Aplicar filtros
            string usuario = txtUsuario.Text.Trim();
            string accion = txtAccion.Text.Trim();
            DateTime? fechaInicial = (chkFiltrarHorario.Checked) ? dateTimePickerFechaInicial.Value : (DateTime?)null;
            DateTime? fechaFinal = (chkFiltrarHorario.Checked) ? dateTimePickerFechaFinal.Value : (DateTime?)null;

            // Filtrar la lista original
            List<BITACORA> listaFiltrada = listaBitacora
                .Where(b => (string.IsNullOrEmpty(usuario) || b.usuario.Contains(usuario))
                            && (string.IsNullOrEmpty(accion) || b.accion.Contains(accion))
                            && (!fechaInicial.HasValue || b.horario.Date >= fechaInicial.Value.Date)
                            && (!fechaFinal.HasValue || b.horario.Date <= fechaFinal.Value.Date))
                .OrderBy(b => b.horario)
                .ToList();

            // Mostrar la lista filtrada en el DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaFiltrada;
        }
    }
}
