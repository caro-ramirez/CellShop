using BE_H;
using BLL_H;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellShop
{
    /// <summary>
    /// T06.a - Control de cambios (auditoria) sobre Producto Y Proveedor.
    ///
    /// Un selector permite elegir sobre cual de las dos entidades versionadas
    /// se quiere ver el historial. Antes esta pantalla solo conocia Producto;
    /// Proveedor tenia su propio control de cambios pero solo desde su propia
    /// pantalla de gestion (frm_Proveedores), nunca aca.
    /// </summary>
    public partial class frm_BitacoraCambios : FormObserverWraper
    {
        BLL_H.Administrador admin = new BLL_H.Administrador();

        List<Producto> historialProductos;
        List<Proveedor> historialProveedores;

        private bool EsProducto => cmbEntidad.SelectedItem?.ToString() == "Producto";

        public frm_BitacoraCambios()
        {
            InitializeComponent();
        }

        private void frm_BitacoraCambios_Load(object sender, EventArgs e)
        {
            cmbEntidad.SelectedIndex = 0; // Producto por defecto -> dispara CargarHistorial() via SelectedIndexChanged
        }

        /// <summary>
        /// Refresca el historial cada vez que la ventana vuelve a tener foco
        /// (por ejemplo, si modificaste un producto/proveedor en otra ventana
        /// mientras esta pantalla ya estaba abierta con datos viejos en memoria).
        /// </summary>
        private void frm_BitacoraCambios_Activated(object sender, EventArgs e)
        {
            if (cmbEntidad.SelectedItem != null)
                CargarHistorial();
        }

        private void cmbEntidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCodProducto.Clear();
            txtUsername.Clear();
            chkFiltrarHorario.Checked = false;
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            if (EsProducto)
            {
                historialProductos = admin.ListarHistorialProductos();
                MostrarProductosEnGrid(historialProductos);
            }
            else
            {
                historialProveedores = admin.ListarHistorialProveedores();
                MostrarProveedoresEnGrid(historialProveedores);
            }
        }

        private void MostrarProductosEnGrid(List<Producto> lista)
        {
            dataGridView1.DataSource = null;

            // Orden de creacion: por fecha y hora (mas antiguo primero).
            var vista = lista
                .OrderBy(p => p.fecha)
                .Select(p => new
                {
                    Version = p.cod_cambio,
                    Codigo = p.cod_producto,
                    Nombre = p.p_nombre,
                    Precio = p.precio,
                    Categoria = p.categoria,
                    Stock = (int?)p.stock,
                    Accion = p.accion,
                    Vigente = p.status == 1 ? "Si" : "No",
                    Usuario = p.username,
                    Fecha = p.fecha
                })
                .ToList();

            dataGridView1.DataSource = vista;
            txtDetalleCambio.Clear();
            this.Text = $"Bitacora Cambios - Producto ({vista.Count} registros cargados)";
        }

        private void MostrarProveedoresEnGrid(List<Proveedor> lista)
        {
            dataGridView1.DataSource = null;

            // Orden de creacion: por fecha y hora (mas antiguo primero).
            var vista = lista
                .OrderBy(p => p.fecha)
                .Select(p => new
                {
                    Version = p.cod_cambio,
                    Codigo = p.cod_proveedor,
                    Nombre = p.p_nombre,
                    Precio = (int?)null,
                    Categoria = p.p_categoria,
                    Stock = (int?)null,
                    Accion = p.accion,
                    Vigente = p.status == 1 ? "Si" : "No",
                    Usuario = p.username,
                    Fecha = p.fecha
                })
                .ToList();

            dataGridView1.DataSource = vista;
            txtDetalleCambio.Clear();
            this.Text = $"Bitacora Cambios - Proveedor ({vista.Count} registros cargados)";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Aplicar filtros
            string usuario = txtUsername.Text.Trim();
            int codigo = 0;

            if (!string.IsNullOrEmpty(txtCodProducto.Text.Trim()))
                int.TryParse(txtCodProducto.Text.Trim(), out codigo);

            DateTime? fechaInicial = (chkFiltrarHorario.Checked) ? dateTimePickerFechaInicial.Value : (DateTime?)null;
            DateTime? fechaFinal = (chkFiltrarHorario.Checked) ? dateTimePickerFechaFinal.Value : (DateTime?)null;

            if (EsProducto)
            {
                var filtrado = historialProductos
                    .Where(b => (codigo == 0 || b.cod_producto == codigo)
                                && (string.IsNullOrEmpty(usuario) || (b.username ?? "").IndexOf(usuario, StringComparison.OrdinalIgnoreCase) >= 0)
                                && (!fechaInicial.HasValue || b.fecha.Date >= fechaInicial.Value.Date)
                                && (!fechaFinal.HasValue || b.fecha.Date <= fechaFinal.Value.Date))
                    .ToList();
                MostrarProductosEnGrid(filtrado);
            }
            else
            {
                var filtrado = historialProveedores
                    .Where(b => (codigo == 0 || b.cod_proveedor == codigo)
                                && (string.IsNullOrEmpty(usuario) || (b.username ?? "").IndexOf(usuario, StringComparison.OrdinalIgnoreCase) >= 0)
                                && (!fechaInicial.HasValue || b.fecha.Date >= fechaInicial.Value.Date)
                                && (!fechaFinal.HasValue || b.fecha.Date <= fechaFinal.Value.Date))
                    .ToList();
                MostrarProveedoresEnGrid(filtrado);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Limpiar filtros y volver a cargar el historial completo
            txtUsername.Clear();
            txtCodProducto.Clear();
            chkFiltrarHorario.Checked = false;
            dateTimePickerFechaInicial.Value = DateTime.Now;
            dateTimePickerFechaFinal.Value = DateTime.Now;
            CargarHistorial();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            int codigo = int.Parse(row.Cells["Codigo"].Value.ToString());
            int codCambio = int.Parse(row.Cells["Version"].Value.ToString());

            if (EsProducto)
                MostrarDetalleCambioProducto(codigo, codCambio);
            else
                MostrarDetalleCambioProveedor(codigo, codCambio);
        }

        /// <summary>
        /// Calcula y muestra QUE cambio en esa version, comparandola campo a campo
        /// contra la version inmediatamente anterior del mismo producto.
        /// </summary>
        private void MostrarDetalleCambioProducto(int codProducto, int codCambio)
        {
            List<Producto> versiones = historialProductos
                .Where(p => p.cod_producto == codProducto)
                .OrderBy(p => p.cod_cambio)
                .ToList();

            Producto actual = versiones.FirstOrDefault(p => p.cod_cambio == codCambio);
            Producto anterior = versiones.LastOrDefault(p => p.cod_cambio < codCambio);

            if (actual == null)
            {
                txtDetalleCambio.Text = "No se encontro esa version.";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Producto {actual.cod_producto} - Version {actual.cod_cambio} ({actual.accion})");
            sb.AppendLine($"Quien: {actual.username}    Cuando: {actual.fecha:dd/MM/yyyy HH:mm:ss}");

            if (anterior == null)
            {
                sb.AppendLine("Que: alta inicial del producto.");
                sb.AppendLine($"  Nombre: {actual.p_nombre} | Precio: {actual.precio} | Categoria: {actual.categoria} | Stock: {actual.stock}");
            }
            else
            {
                sb.AppendLine("Que cambio respecto de la version anterior:");

                AgregarDiff(sb, "Nombre", anterior.p_nombre, actual.p_nombre);
                AgregarDiff(sb, "Precio", anterior.precio.ToString(), actual.precio.ToString());
                AgregarDiff(sb, "Categoria", anterior.categoria, actual.categoria);
                AgregarDiff(sb, "Stock", anterior.stock.ToString(), actual.stock.ToString());
                AgregarDiff(sb, "Status", anterior.status.ToString(), actual.status.ToString());

                if (sb.ToString().EndsWith("version anterior:" + Environment.NewLine))
                    sb.AppendLine("  (sin diferencias en los campos controlados)");
            }

            txtDetalleCambio.Text = sb.ToString();
        }

        private void MostrarDetalleCambioProveedor(int codProveedor, int codCambio)
        {
            List<Proveedor> versiones = historialProveedores
                .Where(p => p.cod_proveedor == codProveedor)
                .OrderBy(p => p.cod_cambio)
                .ToList();

            Proveedor actual = versiones.FirstOrDefault(p => p.cod_cambio == codCambio);
            Proveedor anterior = versiones.LastOrDefault(p => p.cod_cambio < codCambio);

            if (actual == null)
            {
                txtDetalleCambio.Text = "No se encontro esa version.";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Proveedor {actual.cod_proveedor} - Version {actual.cod_cambio} ({actual.accion})");
            sb.AppendLine($"Quien: {actual.username}    Cuando: {actual.fecha:dd/MM/yyyy HH:mm:ss}");

            if (anterior == null)
            {
                sb.AppendLine("Que: alta inicial del proveedor.");
                sb.AppendLine($"  Nombre: {actual.p_nombre} | Categoria: {actual.p_categoria}");
            }
            else
            {
                sb.AppendLine("Que cambio respecto de la version anterior:");

                AgregarDiff(sb, "Nombre", anterior.p_nombre, actual.p_nombre);
                AgregarDiff(sb, "Categoria", anterior.p_categoria, actual.p_categoria);
                AgregarDiff(sb, "Status", anterior.status.ToString(), actual.status.ToString());

                if (sb.ToString().EndsWith("version anterior:" + Environment.NewLine))
                    sb.AppendLine("  (sin diferencias en los campos controlados)");
            }

            txtDetalleCambio.Text = sb.ToString();
        }

        private void AgregarDiff(StringBuilder sb, string campo, string valorAnterior, string valorNuevo)
        {
            if (valorAnterior != valorNuevo)
                sb.AppendLine($"  - {campo}: \"{valorAnterior}\" -> \"{valorNuevo}\"");
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(Traductor.T("MSG_SELECCIONE_VERSION_RESTAURAR", "Selecciona primero la version que queres restaurar."));
                return;
            }

            int codigo = int.Parse(dataGridView1.CurrentRow.Cells["Codigo"].Value.ToString());
            int codCambio = int.Parse(dataGridView1.CurrentRow.Cells["Version"].Value.ToString());

            var confirmacion = MessageBox.Show(
                string.Format(Traductor.T("MSG_CONFIRMAR_RESTAURAR_PRODUCTO", "Se va a crear una nueva version de {0} con los valores de la version {1}.\nEsto no borra el historial existente. ¿Confirmas?"), codigo, codCambio),
                Traductor.T("MSG_RESTAURAR_TITULO", "Restaurar estado anterior"),
                MessageBoxButtons.YesNo);

            if (confirmacion != DialogResult.Yes) return;

            if (EsProducto)
            {
                BE_H.Producto producto = new BE_H.Producto
                {
                    cod_producto = codigo,
                    cod_cambio = codCambio,
                    username = Program.usuariox.username
                };
                admin.RestaurarProducto(producto);
            }
            else
            {
                BE_H.Proveedor proveedor = new BE_H.Proveedor
                {
                    cod_proveedor = codigo,
                    cod_cambio = codCambio,
                    username = Program.usuariox.username
                };
                admin.RestaurarProveedor(proveedor);
            }

            MessageBox.Show(Traductor.T("MSG_PRODUCTO_RESTAURADO_HISTORIAL", "Estado restaurado. Se genero una nueva version en el historial."));

            CargarHistorial();
        }
    }
}
