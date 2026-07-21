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
using Services;

namespace CellShop
{
    public partial class frm_Productos : FormObserverWraper
    {
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();
        BLL_H.Carrito negCarrito = new BLL_H.Carrito();



        public frm_Productos()
        {
            InitializeComponent();
        }

        private void frm_Productos_Load(object sender, EventArgs e)
        {
            // El rollback en si se hace desde "Bitacora Cambios" (Producto y
            // Proveedor por igual). El campo de version ya no hace falta aca,
            // pero dejamos el boton como acceso directo a esa pantalla.
            label6.Visible = false;
            txtCodCambio.Visible = false;
            button3.Text = "Bitacora Cambios";

            Listar();
        }

        /// <summary>
        /// Refresca la lista cada vez que la ventana vuelve a tener foco (por
        /// ejemplo, despues de restaurar un producto desde Bitacora Cambios en
        /// otra ventana). Sin esto, la grilla quedaba con datos viejos hasta
        /// cerrar y volver a abrir la pantalla.
        /// </summary>
        private void frm_Productos_Activated(object sender, EventArgs e)
        {
            Listar();
        }

        private void Listar()
        {

            dataGridView1.DataSource = null;

            // Solo la version VIGENTE de cada producto (sin accion/usuario/fecha,
            // que son datos de auditoria y le corresponden a Bitacora Cambios).
            var vista = negAdmin.ListarProductosVentas()
                .Select(p => new
                {
                    Codigo = p.cod_producto,
                    Nombre = p.p_nombre,
                    Precio = p.precio,
                    Categoria = p.categoria,
                    Stock = p.stock
                })
                .ToList();

            dataGridView1.DataSource = vista;
        }

        private void btn_alta_Click(object sender, EventArgs e)
        {
            BE_H.Producto producto = new BE_H.Producto();

            try
            {
                //string hashing;

                //hashing = Encriptador.Hash(txtPassword.Text);

                producto.cod_producto = int.Parse(txtCodProd.Text);
                producto.p_nombre = txtNombreProd.Text;
                producto.precio = int.Parse(txtPrecio.Text);
                producto.categoria = txtCategoria.Text;
                producto.stock = int.Parse(txtStock.Text);
                producto.username = Program.usuariox.username;
                producto.fecha = DateTime.Now;

                negAdmin.RegistrarProducto(producto);
                Listar();

                MessageBox.Show(Traductor.T("MSG_PRODUCTO_REGISTRADO", "Producto Registrado"));

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BE_H.Producto producto = new BE_H.Producto();

            //try
            //{
            //string hashing;

            //hashing = Encriptador.Hash(txtPassword.Text);

            producto.cod_producto = int.Parse(txtCodProd.Text);
            producto.p_nombre = txtNombreProd.Text;
            producto.precio = int.Parse(txtPrecio.Text);
            producto.categoria = txtCategoria.Text;
            producto.stock = int.Parse(txtStock.Text);
            producto.username = Program.usuariox.username;
            producto.fecha = DateTime.Now;

            negAdmin.ModificarProducto(producto);
            Listar();

            MessageBox.Show(Traductor.T("MSG_PRODUCTO_MODIFICADO", "Producto Modificado"));

            //}
            //catch (Exception ex)
            //{

            //    MessageBox.Show(ex.ToString());

            //}
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtNombreProd_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtCodProd_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            BE_H.Producto producto = new BE_H.Producto();

            if (txtCodProd.Text != "")
            {

                producto.cod_producto = int.Parse(txtCodProd.Text);
                producto.username = Program.usuariox.username;

                negAdmin.EliminarProducto(producto);

                Listar();

                MessageBox.Show(Traductor.T("MSG_PRODUCTO_ELIMINADO", "Producto Eliminado"));
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_FALTA_COD_PRODUCTO", "Debe ingresar el Codigo de Producto para eliminar un producto."));
            }
        }

        private void txtCategoria_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Verificar que se haya seleccionado una fila válida
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtCodProd.Text = row.Cells["Codigo"].Value.ToString();
                txtNombreProd.Text = row.Cells["Nombre"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                txtCategoria.Text = row.Cells["Categoria"].Value.ToString();
                txtStock.Text = row.Cells["Stock"].Value.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Antes intentaba restaurar aca mismo, pero esta pantalla ya no
            // muestra el historial (solo lo vigente), asi que no hay como elegir
            // que version restaurar. El rollback ahora vive en Bitacora Cambios.
            frm_BitacoraCambios frm = new frm_BitacoraCambios();
            frm.MdiParent = this.MdiParent;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
    }
}
