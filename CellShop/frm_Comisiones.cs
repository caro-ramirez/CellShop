using BE_H;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CellShop
{
    public partial class frm_Comisiones : FormObserverWraper
    {
        BLL_H.Comisiones negComisiones = new BLL_H.Comisiones();

        public frm_Comisiones()
        {
            InitializeComponent();
        }

        private void frm_Comisiones_Load(object sender, EventArgs e)
        {
            txtPeriodo.Text = DateTime.Now.ToString("yyyy-MM");
            MostrarEscala();
            CargarGrilla();
        }

        private void MostrarEscala()
        {
            var escala = negComisiones.ListarEscala();
            lblEscala.Text = string.Join("   |   ", escala.Select(t =>
                "$" + t.montoDesde + "-" + (t.montoHasta.HasValue ? "$" + t.montoHasta : "en adelante") + ": " + t.porcentaje + "%"));
        }

        private void CargarGrilla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negComisiones.ListarLiquidaciones(txtPeriodo.Text);
            if (dataGridView1.Columns.Count > 0)
                dataGridView1.RowHeadersVisible = false;
        }

        // T10 - Liquidacion de Comisiones: agrupa PEDIDO_VENTA.usuario por el periodo
        // ingresado (solo pedidos con estado 'Pagada'), calcula el tramo de ESCALA_COMISION
        // que corresponde a cada vendedor segun su total vendido, y genera una fila en
        // LIQUIDACION_COMISION por vendedor (una sola vez por periodo).
        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPeriodo.Text))
            {
                MessageBox.Show(Traductor.T("MSG_INGRESE_PERIODO", "Ingrese un periodo (formato YYYY-MM)."));
                return;
            }

            int generadas = negComisiones.GenerarLiquidaciones(txtPeriodo.Text);
            CargarGrilla();

            MessageBox.Show(Traductor.T("MSG_LIQUIDACIONES_GENERADAS",
                "Se generaron " + generadas + " liquidaciones nuevas para el periodo " + txtPeriodo.Text + "."));
        }

        private void btnMarcarPagada_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(Traductor.T("MSG_SELECCIONE_LIQUIDACION", "Seleccione una liquidacion de la grilla."));
                return;
            }

            LiquidacionComision liq = dataGridView1.CurrentRow.DataBoundItem as LiquidacionComision;
            if (liq == null || liq.estado == "Pagada")
            {
                MessageBox.Show(Traductor.T("MSG_LIQUIDACION_YA_PAGADA", "Esa liquidacion ya esta pagada."));
                return;
            }

            negComisiones.MarcarPagada(liq.idLiquidacion);
            CargarGrilla();

            MessageBox.Show(Traductor.T("MSG_LIQUIDACION_PAGADA", "Liquidacion marcada como pagada."));
        }
    }
}