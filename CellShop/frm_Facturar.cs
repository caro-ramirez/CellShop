using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE_H;
using BLL_H;

namespace CellShop
{
    public partial class frm_Facturar : FormObserverWraper
    {
        BLL_H.Ventas negVentas = new BLL_H.Ventas();
        int idPedidoActual;

        int total = 0;
        int cant = 0;

        public frm_Facturar()
        {
            InitializeComponent();
        }

        private void frm_Facturar_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.RowHeadersVisible = false;
        }

        private void ColumnasNombre()
        {
            dataGridView1.Columns["codProducto"].HeaderText = "Codigo";
            dataGridView1.Columns["nombreProducto"].HeaderText = "Producto";
            dataGridView1.Columns["cantidad"].HeaderText = "Cantidad";
            dataGridView1.Columns["precioUnitario"].HeaderText = "Precio Unitario";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text == "") return;

            int codCliente = int.Parse(txtDNI.Text);
            List<PedidoVenta> pendientes = negVentas.ListarPendientes(codCliente);

            if (pendientes.Count == 0)
            {
                MessageBox.Show(Traductor.T("MSG_CLIENTE_SIN_COMPRA_PENDIENTE", "El cliente no tiene una compra pendiente."));
                return;
            }

            PedidoVenta pedido = pendientes.First();
            idPedidoActual = pedido.idPedido;

            List<PedidoVentaDetalle> detalle = negVentas.ListarDetalle(idPedidoActual);

            txtNombreCli.Text = pedido.nombreCliente;
            dataGridView1.DataSource = detalle;
            ColumnasNombre();

            total = pedido.total;
            cant = detalle.Sum(d => d.cantidad);
            lblPrecio.Text = total.ToString();
            lblProds.Text = cant.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<string> errores = negVentas.CobrarPedido(idPedidoActual);

            if (errores.Count > 0)
            {
                MessageBox.Show("No se pudo cobrar la venta:\n" + string.Join("\n", errores));
                return;
            }

            MessageBox.Show(string.Format(Traductor.T("MSG_FACTURA_RESUMEN",
                "\nNombre: {0}\nCantidad de Productos: {1}\nTotal: {2}\nGracias por su compra.\n"),
                txtNombreCli.Text, cant, total));

            dataGridView1.DataSource = null;
            total = 0;
            cant = 0;
            lblPrecio.Text = 0.ToString();
            lblProds.Text = 0.ToString();
            txtNombreCli.Clear();
            txtApellidoCli.Clear();
            txtDNI.Clear();
        }
    }
}