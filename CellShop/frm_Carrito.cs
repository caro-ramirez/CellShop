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
        BLL_H.Ventas negVentas = new BLL_H.Ventas();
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
            dataGridView1.Columns["categoria"].HeaderText = "Categoria";
            dataGridView1.Columns["cod_producto"].HeaderText = "Codigo";
            dataGridView1.Columns["p_nombre"].HeaderText = "Producto";
            dataGridView1.Columns["precio"].HeaderText = "Precio";
            dataGridView1.Columns["stock"].HeaderText = "Stock";

            // Ocultar las columnas no deseadas
            foreach (DataGridViewColumn columna in dataGridView1.Columns)
            {
                if (columna.Name != "categoria" && columna.Name != "cod_producto" &&
                    columna.Name != "p_nombre" && columna.Name != "precio" && columna.Name != "stock")
                    columna.Visible = false;
            }

            dataGridView1.RowHeadersVisible = false;
            dataGridView2.RowHeadersVisible = false;

        }

        private void ColumnasNombre()
        {
            dataGridView2.Columns["categoria"].HeaderText = "Categoria";
            dataGridView2.Columns["cod_producto"].HeaderText = "Codigo";
            dataGridView2.Columns["p_nombre"].HeaderText = "Producto";
            dataGridView2.Columns["precio"].HeaderText = "Precio";
            foreach (DataGridViewColumn columna in dataGridView2.Columns)
            {
                if (columna.Name != "categoria" && columna.Name != "cod_producto" &&
                    columna.Name != "p_nombre" && columna.Name != "precio")
                    columna.Visible = false;
            }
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

                txtCodProd.Text = row.Cells["cod_producto"].Value.ToString();
                txtNombreProd.Text = row.Cells["p_nombre"].Value.ToString();
                txtCategoria.Text = row.Cells["categoria"].Value.ToString();
                txtPrecio.Text = row.Cells["precio"].Value.ToString();
            }
        }

        // T09 - Venta: antes esto llamaba a carrito.ConfeccionarPedido(cliente), que solo
        // guardaba el pedido en una lista estatica en memoria (se perdia al reiniciar la
        // app) y no validaba stock disponible. Ahora valida stock y persiste el pedido
        // (header + detalle) como "Pendiente" en la BD.
        private void button3_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text == "")
            {
                MessageBox.Show(Traductor.T("MSG_SELECCIONE_CLIENTE_PEDIDO", "Debe seleccionar un cliente antes de confeccionar el pedido."));
                return;
            }

            if (carrito.ObtenerProductos().Count == 0)
            {
                MessageBox.Show(Traductor.T("MSG_CARRITO_VACIO_VENTA", "Debe agregar al menos un producto antes de confeccionar el pedido."));
                return;
            }

            Cliente cliente = new Cliente();

            cliente.c_dni = int.Parse(txtDNI.Text);
            cliente.c_nombre = txtNombreCli.Text;
            cliente.c_apellido = txtApellidoCli.Text;

            List<PedidoVentaDetalle> lineas = carrito.ObtenerProductos()
                .GroupBy(p => p.cod_producto)
                .Select(g => new PedidoVentaDetalle
                {
                    codProducto = g.Key,
                    cantidad = g.Count(),
                    precioUnitario = g.First().precio
                })
                .ToList();

            List<string> errores;
            int idPedido = negVentas.GenerarPedido(cliente.c_dni, cliente.c_nombre + " " + cliente.c_apellido, lineas, out errores);

            if (idPedido == -1)
            {
                MessageBox.Show("No se pudo generar el pedido:\n" + string.Join("\n", errores));
                return;
            }

            txtDNI.Text = cliente.c_dni.ToString();
            txtNombreCli.Text = cliente.c_nombre;
            txtApellidoCli.Text = cliente.c_apellido;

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

                txtCodProd.Text = row.Cells["cod_producto"].Value.ToString();
                txtNombreProd.Text = row.Cells["p_nombre"].Value.ToString();
                txtCategoria.Text = row.Cells["categoria"].Value.ToString();
                txtPrecio.Text = row.Cells["precio"].Value.ToString();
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
