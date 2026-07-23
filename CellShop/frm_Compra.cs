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
        BLL_H.Compras negCompras = new BLL_H.Compras();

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
            // Solo la version activa de cada producto (status = 1): antes se mostraba
            // TODO el historial (incluidas versiones viejas), y ademas las columnas se
            // renombraban por posicion, lo cual quedo mal cuando se agrego cod_cambio
            // como primer campo de Producto (por eso aparecia "Categoria" duplicada).
            productos = negAdmin.ListarProductos().Where(p => p.status == 1).ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = productos;
            dataGridView1.Columns["categoria"].HeaderText = "Categoria";
            dataGridView1.Columns["cod_producto"].HeaderText = "Codigo";
            dataGridView1.Columns["p_nombre"].HeaderText = "Producto";
            dataGridView1.Columns["precio"].HeaderText = "Precio";
            dataGridView1.Columns["stock"].HeaderText = "Stock";
            foreach (DataGridViewColumn columna in dataGridView1.Columns)
            {
                if (columna.Name != "categoria" && columna.Name != "cod_producto" &&
                    columna.Name != "p_nombre" && columna.Name != "precio" && columna.Name != "stock")
                    columna.Visible = false;
            }

            dataGridView1.RowHeadersVisible = false;
            dataGridView2.RowHeadersVisible = false;

            // Grilla de Proveedores: permite elegir de una lista en vez de
            // escribir el codigo de memoria (antes solo se podia buscar por
            // codigo exacto, sin ninguna forma de ver quienes existian).
            dataGridViewProveedores.DataSource = null;
            dataGridViewProveedores.DataSource = clientes;
            dataGridViewProveedores.Columns["cod_proveedor"].HeaderText = "Codigo";
            dataGridViewProveedores.Columns["p_nombre"].HeaderText = "Proveedor";
            dataGridViewProveedores.Columns["p_categoria"].HeaderText = "Categoria";
            foreach (DataGridViewColumn columna in dataGridViewProveedores.Columns)
            {
                if (columna.Name != "cod_proveedor" && columna.Name != "p_nombre" && columna.Name != "p_categoria")
                    columna.Visible = false;
            }
            dataGridViewProveedores.RowHeadersVisible = false;
        }

        private void dataGridViewProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewProveedores.Rows[e.RowIndex];

                txtDNI.Text = row.Cells["cod_proveedor"].Value.ToString();
                txtNombreCli.Text = row.Cells["p_nombre"].Value.ToString();
                txtApellidoCli.Text = row.Cells["p_categoria"].Value.ToString();
            }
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

        // T08 - Compra: antes esto llamaba a carrito.ConfeccionarPedido(cliente), que solo
        // guardaba la cotizacion en una lista estatica en memoria (se perdia al reiniciar
        // la app). Ahora persiste el pedido (header + detalle) como "Pendiente" en la BD.
        private void button3_Click(object sender, EventArgs e)
        {
            if (txtDNI.Text == "")
            {
                MessageBox.Show(Traductor.T("MSG_SELECCIONE_PROVEEDOR_PEDIDO", "Debe seleccionar un proveedor antes de confeccionar el pedido."));
                return;
            }

            if (carrito.ObtenerProductos().Count == 0)
            {
                MessageBox.Show(Traductor.T("MSG_CARRITO_VACIO_COMPRA", "Debe agregar al menos un producto antes de confeccionar el pedido."));
                return;
            }

            Proveedor cliente = new Proveedor();

            cliente.cod_proveedor = int.Parse(txtDNI.Text);
            cliente.p_nombre = txtNombreCli.Text;
            cliente.p_categoria = txtApellidoCli.Text;

            txtDNI.Text = cliente.cod_proveedor.ToString();
            txtNombreCli.Text = cliente.p_nombre;
            txtApellidoCli.Text = cliente.p_categoria;

            List<PedidoCompraDetalle> lineas = carrito.ObtenerProductos()
                .GroupBy(p => p.cod_producto)
                .Select(g => new PedidoCompraDetalle
                {
                    codProducto = g.Key,
                    cantidad = g.Count(),
                    precioUnitario = g.First().precio
                })
                .ToList();

            int idPedido = negCompras.GenerarPedido(cliente.cod_proveedor, lineas);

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

            MessageBox.Show(Traductor.T("MSG_PEDIDO_COMPRA_GENERADO",
                $"Pedido #{idPedido} generado. Queda pendiente de pago."));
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
    }
}