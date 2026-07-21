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
using Vendedor = BLL_H.Vendedor;


namespace CellShop
{
    public partial class frm_Facturar : FormObserverWraper
    {
        BLL_H.Carrito carritoActual = new BLL_H.Carrito();
        Vendedor negVendedor = new BLL_H.Vendedor();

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

            //dataGridView1.DataSource = BLL_H.Carrito.ObtenerCarritos();


        }

        private void ColumnasNombre()
        {

            dataGridView1.Columns[0].HeaderText = "Categoria";
            dataGridView1.Columns[1].HeaderText = "Codigo";
            dataGridView1.Columns[2].HeaderText = "Producto";
            dataGridView1.Columns[3].HeaderText = "Precio";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<BE_H.Carrito> carritosPendientes = BLL_H.Carrito.ObtenerCarritos();

            if (txtDNI.Text != "")
            {
                foreach (BE_H.Carrito c in carritosPendientes)
                {

                    if (c.cliente.c_dni == int.Parse(txtDNI.Text))
                    {

                        txtNombreCli.Text = c.cliente.c_nombre;
                        txtApellidoCli.Text = c.cliente.c_apellido;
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
                    else { MessageBox.Show(Traductor.T("MSG_CLIENTE_SIN_COMPRA_PENDIENTE", "El cliente no tiene una compra pendiente.")); }

                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Venta venta = new Venta();

            MessageBox.Show(string.Format(Traductor.T("MSG_FACTURA_RESUMEN", "\nNombre: {0}\nCantidad de Productos: {1}\nTotal: {2}\nGracias por su compra.\n"), txtNombreCli.Text, cant, total));

            venta.nombrecliente = txtNombreCli.Text;
            txtNombreCli.Clear();
            txtApellidoCli.Clear();
            venta.dnicliente = int.Parse(txtDNI.Text);

            venta.totalventa = int.Parse(lblPrecio.Text);
            lblPrecio.Text = 0.ToString();
            venta.totalproductos = int.Parse(lblProds.Text);
            lblProds.Text = 0.ToString();
            venta.horario = DateTime.Now;


            dataGridView1.DataSource = null;

            negVendedor.GenerarVenta(venta);

            List<BE_H.Carrito> carritosPendientes = BLL_H.Carrito.ObtenerCarritos();


            foreach (BE_H.Carrito c in carritosPendientes)
            {

                if (c.cliente.c_dni == int.Parse(txtDNI.Text))
                {
                    c.productosCliente.Clear();
                }
            }
            txtDNI.Clear();
        }
    }
}
