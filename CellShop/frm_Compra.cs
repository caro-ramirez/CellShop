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
    public partial class frm_Compra : FormObserverWraper
    {

        public static List<Proveedor> clientes = new List<Proveedor>();
        public static List<Producto> productos = new List<Producto>();
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();
        BLL_H.Carrito carrito = new BLL_H.Carrito();

        public frm_Compra()
        {
            InitializeComponent();
        }

        private void Listar()
        {

            clientes = negAdmin.ListarProveedores();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int encontrado = 0;
            Proveedor cliente = new Proveedor();

            if (txtDNI.Text != "")
            {
                cliente.cod_proveedor = int.Parse(txtDNI.Text);
            }
            else { MessageBox.Show(Traductor.T("MSG_INGRESE_PROVEEDOR_BUSCAR", "Ingrese un Proveedor a buscar.")); }

            foreach (Proveedor c in clientes)
            {
                if (cliente.cod_proveedor == c.cod_proveedor)
                {
                    cliente = c;
                    encontrado = 1;
                }

            }
            if (encontrado == 1)
            {
                txtDNI.Text = cliente.cod_proveedor.ToString();
                txtNombreCli.Text = cliente.p_nombre;
                txtApellidoCli.Text = cliente.p_categoria;
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_PROVEEDOR_NO_REGISTRADO", "El Proveedor no está registrado"));
            }
        }

        private void frm_Compra_Load(object sender, EventArgs e)
        {
            clientes = negAdmin.ListarProveedores();
            productos = negAdmin.ListarProductos();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProductos();
            dataGridView1.Columns[0].HeaderText = "Categoria";
            dataGridView1.Columns[1].HeaderText = "Codigo";
            dataGridView1.Columns[2].HeaderText = "Producto";
            dataGridView1.Columns[3].HeaderText = "Precio";

            dataGridView1.RowHeadersVisible = false;
            dataGridView2.RowHeadersVisible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int encontrado = 0;
            Producto producto = new Producto();
            producto.cod_producto = int.Parse(txtCodProd.Text);

            foreach (Producto p in productos)
            {
                if (producto.cod_producto == p.cod_producto)
                {
                    producto = p;
                    encontrado = 1;
                }

            }
            if (encontrado == 1)
            {

                txtNombreProd.Text = producto.p_nombre;
                txtCategoria.Text = producto.categoria;
                txtPrecio.Text = producto.precio.ToString();

            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_PRODUCTO_NO_REGISTRADO", "El producto no está registrado"));
            }
        }

        private void ColumnasNombre()
        {

            dataGridView2.Columns[0].HeaderText = "Categoria";
            dataGridView2.Columns[1].HeaderText = "Codigo";
            dataGridView2.Columns[2].HeaderText = "Producto";
            dataGridView2.Columns[3].HeaderText = "Precio";

        }

        private void btn_alta_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text != "")
            {
                try
                {

                    Producto producto = new Producto();

                    producto.p_nombre = txtNombreProd.Text;
                    producto.precio = int.Parse(txtPrecio.Text.ToString());
                    producto.cod_producto = int.Parse(txtCodProd.Text.ToString());
                    producto.categoria = txtCategoria.Text;

                    carrito.AgregarProducto(producto);

                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = carrito.ObtenerProductos();
                    ColumnasNombre();
                }
                catch { MessageBox.Show(Traductor.T("MSG_COMPLETE_CAMPOS", "Complete todos los campos")); }
            }
            else { MessageBox.Show(Traductor.T("MSG_SELECCIONE_CLIENTE_VENTA", "Debe seleccionar un cliente antes de generar una venta.")); }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtCodProd.Text != "")
            {
                int codigoProducto = int.Parse(txtCodProd.Text);

                for (int i = carrito.ObtenerProductos().Count - 1; i >= 0; i--)
                {
                    Producto p = carrito.ObtenerProductos()[i];

                    if (p.cod_producto == codigoProducto)
                    {
                        carrito.ObtenerProductos().RemoveAt(i);
                    }
                }

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = carrito.ObtenerProductos();
            }
            else { MessageBox.Show(Traductor.T("MSG_SELECCIONE_PRODUCTO_ELIMINAR", "Debe seleccionar un producto a eliminar.")); }

            ColumnasNombre();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Proveedor cliente = new Proveedor();

            cliente.cod_proveedor = int.Parse(txtDNI.Text);
            cliente.p_nombre = txtNombreCli.Text;
            cliente.p_categoria = txtApellidoCli.Text;

            txtDNI.Text = cliente.cod_proveedor.ToString();
            txtNombreCli.Text = cliente.p_nombre;
            txtApellidoCli.Text = cliente.p_categoria;

            carrito.ConfeccionarPedido(cliente);

            //Limpia campos
            txtDNI.Clear();
            txtNombreCli.Clear();
            txtApellidoCli.Clear();
            txtCodProd.Clear();
            txtPrecio.Clear();
            txtCategoria.Clear();
            txtNombreProd.Clear();
            dataGridView2.DataSource = null;
            //**************

            MessageBox.Show(Traductor.T("MSG_COTIZACION_GENERADA", "Cotizacion generada. Recibirá la factura para realizar el pago."));
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Obtener los valores de las celdas de la fila
                string categoriaProd = row.Cells[0].Value.ToString();
                string codProd = row.Cells[1].Value.ToString();
                string nombreProd = row.Cells[2].Value.ToString();
                string precioProd = row.Cells[3].Value.ToString();


                // Asignar los valores a los campos de texto correspondientes
                txtCodProd.Text = codProd;
                txtNombreProd.Text = nombreProd;
                txtCategoria.Text = categoriaProd;
                txtPrecio.Text = precioProd;

            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];

                // Obtener los valores de las celdas de la fila
                string categoriaProd = row.Cells[0].Value.ToString();
                string codProd = row.Cells[1].Value.ToString();
                string nombreProd = row.Cells[2].Value.ToString();
                string precioProd = row.Cells[3].Value.ToString();


                // Asignar los valores a los campos de texto correspondientes
                txtCodProd.Text = codProd;
                txtNombreProd.Text = nombreProd;
                txtCategoria.Text = categoriaProd;
                txtPrecio.Text = precioProd;

            }
        }
    }
}
