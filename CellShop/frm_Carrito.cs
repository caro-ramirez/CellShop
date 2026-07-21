using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_H;
using BE_H;

namespace CellShop
{
    public partial class frm_Carrito : FormObserverWraper
    {
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();
        BLL_H.Carrito carrito = new BLL_H.Carrito();
        public static List<Cliente> clientes = new List<Cliente>();
        public static List<Producto> productos = new List<Producto>();


        Producto producto = new Producto();
        public frm_Carrito()
        {
            InitializeComponent();
        }

        private void Listar()
        {

            clientes = negAdmin.ListarClientes();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int encontrado = 0;
            Cliente cliente = new Cliente();

            if (txtDNI.Text != "")
            {
                cliente.c_dni = int.Parse(txtDNI.Text);
            }
            else { MessageBox.Show(Traductor.T("MSG_INGRESE_DNI_BUSCAR", "Ingrese un DNI a buscar.")); }

            foreach (Cliente c in clientes)
            {
                if (cliente.c_dni == c.c_dni)
                {
                    cliente = c;
                    encontrado = 1;
                }

            }
            if (encontrado == 1)
            {
                txtDNI.Text = cliente.c_dni.ToString();
                txtNombreCli.Text = cliente.c_nombre;
                txtApellidoCli.Text = cliente.c_apellido;
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_CLIENTE_NO_REGISTRADO", "El cliente no está registrado"));
            }
        }


        private void frm_Carrito_Load(object sender, EventArgs e)
        {
            clientes = negAdmin.ListarClientes();
            productos = negAdmin.ListarProductosVentas();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProductosVentas();
            dataGridView1.Columns[0].HeaderText = "Categoria";
            dataGridView1.Columns[1].HeaderText = "Codigo";
            dataGridView1.Columns[2].HeaderText = "Producto";
            dataGridView1.Columns[3].HeaderText = "Precio";

            // Ocultar las columnas no deseadas
            dataGridView1.Columns["username"].Visible = false;
            dataGridView1.Columns["fecha"].Visible = false;
            dataGridView1.Columns["status"].Visible = false;


            dataGridView1.RowHeadersVisible = false;
            dataGridView2.RowHeadersVisible = false;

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

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {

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

        private void button3_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();

            cliente.c_dni = int.Parse(txtDNI.Text);
            cliente.c_nombre = txtNombreCli.Text;
            cliente.c_apellido = txtApellidoCli.Text;

            txtDNI.Text = cliente.c_dni.ToString();
            txtNombreCli.Text = cliente.c_nombre;
            txtApellidoCli.Text = cliente.c_apellido;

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

            MessageBox.Show(Traductor.T("MSG_PEDIDO_GENERADO", "Pedido generado. Acerquese a la caja."));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frm_Clientes frm = new frm_Clientes();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
