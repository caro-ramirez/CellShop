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
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProductos();

        }

        private void Listar() {

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProductos();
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

                MessageBox.Show("Producto Registrado");
                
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
                producto.username = Program.usuariox.username;
                producto.fecha = DateTime.Now;

                negAdmin.ModificarProducto(producto);
                Listar();

                MessageBox.Show("Producto Modificado");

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

                negAdmin.EliminarProducto(producto);

                Listar();

                MessageBox.Show("Producto Eliminado");
            }
            else
            {
                MessageBox.Show("Debe ingresar el Codigo de Producto para eliminar un producto.");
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

                // Obtener los valores de las celdas de la fila
                string cod_cambio = row.Cells[0].Value.ToString();
                string cod_producto = row.Cells[1].Value.ToString();
                string nombre_producto = row.Cells[2].Value.ToString();
                string precio = row.Cells[3].Value.ToString();
                string categoria = row.Cells[4].Value.ToString();
                string stock = row.Cells[5].Value.ToString();



                // Asignar los valores a los campos de texto correspondientes
                txtCodCambio.Text = cod_cambio;
                txtCodProd.Text = cod_producto;
                txtNombreProd.Text = nombre_producto;
                txtPrecio.Text = precio;
                txtCategoria.Text = categoria;
                txtStock.Text = stock;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BE_H.Producto producto = new BE_H.Producto();

            try
            {
                //string hashing;

                //hashing = Encriptador.Hash(txtPassword.Text);

                producto.cod_cambio = int.Parse(txtCodCambio.Text);
                producto.cod_producto = int.Parse(txtCodProd.Text);

                negAdmin.RestaurarProducto(producto);
                Listar();

                MessageBox.Show("Estado de Producto Restaurado");

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }
        }
    }
}
