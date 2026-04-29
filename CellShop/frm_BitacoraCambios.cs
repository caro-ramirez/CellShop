using BE_H;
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
    public partial class frm_BitacoraCambios : Form

    {

        BLL_H.Administrador admin = new BLL_H.Administrador();
        List<Producto> listaProductos; // Lista original sin filtro

        public frm_BitacoraCambios()
        {
            InitializeComponent();
        }

        private void frm_BitacoraCambios_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void CargarProductos()
        {
            listaProductos = admin.ListarProductos();
            MostrarListaEnDataGridView(listaProductos);
        }

        private void MostrarListaEnDataGridView(List<Producto> lista)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Aplicar filtros
            string usuario = txtUsername.Text.Trim();
            int codProducto = 0;

            if (!string.IsNullOrEmpty(txtCodProducto.Text.Trim()))
                int.TryParse(txtCodProducto.Text.Trim(), out codProducto);

            DateTime? fechaInicial = (chkFiltrarHorario.Checked) ? dateTimePickerFechaInicial.Value : (DateTime?)null;
            DateTime? fechaFinal = (chkFiltrarHorario.Checked) ? dateTimePickerFechaFinal.Value : (DateTime?)null;

            // Filtrar la lista original
            List<Producto> listaFiltrada = listaProductos
                .Where(b => (codProducto == 0 || b.cod_producto == codProducto)
                            && (string.IsNullOrEmpty(usuario) || b.username.Contains(usuario))
                            && (!fechaInicial.HasValue || b.fecha.Date >= fechaInicial.Value.Date)
                            && (!fechaFinal.HasValue || b.fecha.Date <= fechaFinal.Value.Date))
                .ToList();

            // Mostrar la lista filtrada en el DataGridView
            MostrarListaEnDataGridView(listaFiltrada);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Limpiar filtros y volver a cargar la lista original
            txtUsername.Clear();
            txtCodProducto.Clear();
            chkFiltrarHorario.Checked = false;
            dateTimePickerFechaInicial.Value = DateTime.Now;
            dateTimePickerFechaFinal.Value = DateTime.Now;
            CargarProductos();
        }
    }
}
