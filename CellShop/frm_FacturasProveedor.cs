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
    public partial class frm_FacturasProveedor : FormObserverWraper
    {
        int total, cant;
        BLL_H.Compras negCompras = new BLL_H.Compras();
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();
        int idPedidoActual;

        public frm_FacturasProveedor()
        {
            InitializeComponent();
        }

        private void frm_FacturasProveedor_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.RowHeadersVisible = false;
            CargarPedidosPendientes();
        }

        // T08 - Compra: antes habia que escribir el codigo del proveedor de memoria y
        // hacer clic en "Buscar Factura". Ahora el combo lista TODOS los pedidos
        // pendientes (de cualquier proveedor), mostrando nombre + numero de pedido + total,
        // para elegir de una lista en vez de recordar codigos.
        private void CargarPedidosPendientes()
        {
            List<PedidoCompra> pendientes = negCompras.ListarPendientes();
            List<Proveedor> proveedores = negAdmin.ListarProveedores();

            var items = pendientes.Select(p => new
            {
                p.idPedido,
                Texto = (proveedores.FirstOrDefault(pr => pr.cod_proveedor == p.codProveedor)?.p_nombre
                            ?? ("Proveedor " + p.codProveedor))
                        + " - Pedido #" + p.idPedido + " - $" + p.total
            }).ToList();

            cmbPedidosPendientes.DataSource = null;
            cmbPedidosPendientes.DisplayMember = "Texto";
            cmbPedidosPendientes.ValueMember = "idPedido";
            cmbPedidosPendientes.DataSource = items;

            bool hayPendientes = items.Count > 0;
            button3.Enabled = hayPendientes;

            if (!hayPendientes)
            {
                LimpiarDetalle();
            }
        }

        private void LimpiarDetalle()
        {
            dataGridView1.DataSource = null;
            txtDNI.Clear();
            txtNombreCli.Clear();
            txtApellidoCli.Clear();
            total = 0;
            cant = 0;
            lblPrecio.Text = "0";
            lblProds.Text = "0";
        }

        private void cmbPedidosPendientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPedidosPendientes.SelectedValue == null) return;

            idPedidoActual = Convert.ToInt32(cmbPedidosPendientes.SelectedValue);

            PedidoCompra pedido = negCompras.ListarPendientes().FirstOrDefault(p => p.idPedido == idPedidoActual);
            if (pedido == null) return;

            Proveedor proveedor = negAdmin.ListarProveedores().FirstOrDefault(pr => pr.cod_proveedor == pedido.codProveedor);

            txtDNI.Text = pedido.codProveedor.ToString();
            txtNombreCli.Text = proveedor != null ? proveedor.p_nombre : "";
            txtApellidoCli.Text = proveedor != null ? proveedor.p_categoria : "";

            List<PedidoCompraDetalle> detalle = negCompras.ListarDetalle(idPedidoActual);
            dataGridView1.DataSource = detalle;
            ColumnasNombre();

            total = pedido.total;
            cant = detalle.Sum(d => d.cantidad);
            lblPrecio.Text = total.ToString();
            lblProds.Text = cant.ToString();
        }

        private void ColumnasNombre()
        {
            dataGridView1.Columns["codProducto"].HeaderText = "Codigo";
            dataGridView1.Columns["nombreProducto"].HeaderText = "Producto";
            dataGridView1.Columns["cantidad"].HeaderText = "Cantidad";
            dataGridView1.Columns["precioUnitario"].HeaderText = "Precio Unitario";
        }

        // T08 - Compra: antes pagaba armando un Compra a mano y llamando a
        // negGerente.PagarFactura(compra), que solo insertaba un resumen en
        // FacturasPagadas sin tocar el stock. Ahora cierra el pedido pendiente real
        // y ModificarProducto (dentro de PagarPedido) actualiza el stock producto por
        // producto, versionando (T06b) y dejando registro en bitacora (T06a).
        private void button3_Click(object sender, EventArgs e)
        {
            if (cmbPedidosPendientes.SelectedValue == null)
            {
                MessageBox.Show(Traductor.T("MSG_SELECCIONE_PEDIDO_PAGAR", "Seleccione un pedido pendiente para pagar."));
                return;
            }

            negCompras.PagarPedido(idPedidoActual);

            MessageBox.Show(Traductor.T("MSG_FACTURA_ABONADA", "La factura ha sido abonada con éxito. Stock actualizado."));

            CargarPedidosPendientes();
        }

        // Se deja sin usar (button2 ahora esta oculto): la busqueda manual por codigo
        // fue reemplazada por el combo de pedidos pendientes.
        private void button2_Click(object sender, EventArgs e)
        {
        }
    }
}
