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
    public partial class frm_FacturasProveedor : FormObserverWraper
    {
        int total, cant;
        BLL_H.Gerente negGerente = new BLL_H.Gerente();

        public frm_FacturasProveedor()
        {
            InitializeComponent();
        }

        private void frm_FacturasProveedor_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.RowHeadersVisible = false;
        }
        private void ColumnasNombre()
        {

            dataGridView1.Columns[0].HeaderText = "Categoria";
            dataGridView1.Columns[1].HeaderText = "Codigo";
            dataGridView1.Columns[2].HeaderText = "Producto";
            dataGridView1.Columns[3].HeaderText = "Precio";

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Compra venta = new Compra();

            MessageBox.Show(string.Format(Traductor.T("MSG_FACTURA_RESUMEN", "\nNombre: {0}\nCantidad de Productos: {1}\nTotal: {2}\nGracias por su compra.\n"), txtNombreCli.Text, cant, total));

            venta.nombreproveedor = txtNombreCli.Text;
            txtNombreCli.Clear();
            txtApellidoCli.Clear();
            venta.codproveedor = int.Parse(txtDNI.Text);

            venta.totalventa = int.Parse(lblPrecio.Text);
            lblPrecio.Text = 0.ToString();
            venta.totalproductos = int.Parse(lblProds.Text);
            lblProds.Text = 0.ToString();
            venta.horario = DateTime.Now;


            dataGridView1.DataSource = null;

            negGerente.PagarFactura(venta);

            List<BE_H.Carrito> carritosPendientes = BLL_H.Carrito.ObtenerCarritosProveedor();


            foreach (BE_H.Carrito c in carritosPendientes)
            {

                if (c.proveedor.cod_proveedor == int.Parse(txtDNI.Text))
                {

                    c.productosCliente.Clear();

                }

            }

            txtDNI.Clear();
            MessageBox.Show(Traductor.T("MSG_FACTURA_ABONADA", "La factura ha sido abonada con éxito."));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<BE_H.Carrito> carritosPendientes = BLL_H.Carrito.ObtenerCarritosProveedor();


            if (txtDNI.Text != "")
            {
                foreach (BE_H.Carrito c in carritosPendientes)
                {

                    if (c.proveedor.cod_proveedor == int.Parse(txtDNI.Text))
                    {


                        txtNombreCli.Text = c.proveedor.p_nombre;
                        txtApellidoCli.Text = c.proveedor.p_categoria;
                        dataGridView1.DataSource = c.productosCliente;

                        foreach (Producto p in c.productosCliente)
                        {
                            total += p.precio;
                            cant++;

                        }
                        lblPrecio.Text = total.ToString();
                        lblProds.Text = cant.ToString();
                        ColumnasNombre();
                    }
                    else { MessageBox.Show(Traductor.T("MSG_PROVEEDOR_SIN_FACTURAS_PENDIENTES", "El Proveedor no tiene facturas pendientes.")); }

                }
            }
        }
    }
}
