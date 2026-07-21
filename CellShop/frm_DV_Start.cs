using BLL_H;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CellShop
{
    public partial class frm_DV_Start : FormObserverWraper
    {
        List<(string Tabla, string Digito, string Fecha)> ListaDigitos = new List<(string Tabla, string Digito, string Fecha)>();
        List<(string Tabla, string Digito, string Fecha)> ListaDigitosMemoria = new List<(string Tabla, string Digito, string Fecha)>();
        List<(string Tabla, string Digito, string Fecha)> ListaComparacion = new List<(string Tabla, string Digito, string Fecha)>();


        BLL_H.Administrador bllAdmin = new Administrador();

        // T07 - Si es true, este form actua como el "portón" de arranque de la app
        // (se muestra antes del login y, si todo esta bien, pasa solo a frm_Login).
        // Si es false, se abrio manualmente desde el menu (post-login) solo para
        // re-chequear la integridad puntualmente, sin tocar el flujo de login.
        private readonly bool esInicioApp;

        public frm_DV_Start() : this(true)
        {
        }

        public frm_DV_Start(bool esInicioApp)
        {
            InitializeComponent();
            this.esInicioApp = esInicioApp;

            // Suscribir el evento RowPrePaint al DataGridView
        }

        /// <summary>
        /// T05 - Las columnas de estas grillas se auto-generan en tiempo de ejecucion
        /// (AutoGenerateColumns) a partir de tipos anonimos, asi que no se les puede
        /// poner Tag desde el Designer. Hay que hacerlo aca, despues de cada binding,
        /// para que el Observador las pueda traducir igual que cualquier otro control.
        /// </summary>
        private void EtiquetarColumnasDV(DataGridView grid)
        {
            if (grid.Columns.Contains("Tabla")) grid.Columns["Tabla"].Tag = "DV_COL_TABLA";
            if (grid.Columns.Contains("Digito")) grid.Columns["Digito"].Tag = "DV_COL_DIGITO";
            if (grid.Columns.Contains("Fecha")) grid.Columns["Fecha"].Tag = "DV_COL_FECHA";
            if (grid.Columns.Contains("Diferencia")) grid.Columns["Diferencia"].Tag = "DV_COL_DIFERENCIA";
        }


        void ListarDigitos()
        {

            dataGridView3.DataSource = null;
            dataGridView3.DataSource = bllAdmin.ListarTablas();
            dataGridView3.Columns.Clear();

            ListaDigitos = bllAdmin.ListarDigitos();

            dataGridView3.DataSource = ListaDigitos.Select(d => new { d.Tabla, d.Digito, d.Fecha }).ToList();
            EtiquetarColumnasDV(dataGridView3);


        }

        void ListarDigitosMemoria()
        {

            dataGridView2.DataSource = null;
            dataGridView2.DataSource = ListaDigitosMemoria;
            dataGridView2.Columns.Clear();


            dataGridView2.DataSource = ListaDigitosMemoria.Select(d => new { d.Tabla, d.Digito, d.Fecha }).ToList();
            EtiquetarColumnasDV(dataGridView2);


        }

        void GenerarDvs()
        {

            // Limpiar la lista de DV en memoria
            ListaDigitosMemoria.Clear();

            // Iterar sobre cada elemento en el ComboBox
            foreach (var item in comboBox1.Items)
            {
                // Obtener el nombre de la tabla actual
                string nombreTabla = item.ToString();

                // Obtener los datos desde la base de datos para la tabla actual
                DataTable dt = bllAdmin.ListarTablaEspecifica(nombreTabla);

                // Calcular el DV
                string dv = CalcularDVParaTabla(dt);

                // Obtener la fecha actual
                string fecha = DateTime.Now.ToString();

                // Agregar el DV a la lista en memoria
                ListaDigitosMemoria.Add((nombreTabla, dv, fecha));
            }

            // Mostrar los DV en dataGridView2
            ListarDigitosMemoria();


        }
        private string CalcularDVParaTabla(DataTable dt)
        {
            StringBuilder datos = new StringBuilder();

            // Obtener datos horizontales (por fila)
            foreach (DataRow fila in dt.Rows)
            {
                foreach (var item in fila.ItemArray)
                {
                    datos.Append(item?.ToString() ?? string.Empty);
                }
            }

            // Obtener datos verticales (por columna)
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                foreach (DataRow fila in dt.Rows)
                {
                    datos.Append(fila[col]?.ToString() ?? string.Empty);
                }
            }

            // Calcular el hash SHA256
            string hash = CalculateSHA256Hash(datos.ToString());

            // Convertir a Base64
            return ConvertToBase64(hash);
        }

        private string ConvertToBase64(string input)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            return Convert.ToBase64String(bytes);
        }

        private string CalculateSHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashedBytes).Replace("-", string.Empty);
            }
        }

        public void MostrarComparacionesEnDataGridView(List<(string Tabla, string Digito, string Fecha)> listaActual, List<(string Tabla, string Digito, string Fecha)> listaMemoria)
        {
            // Crear una lista para almacenar las diferencias
            List<(string Tabla, string Diferencia)> diferencias = new List<(string Tabla, string Diferencia)>();

            // Comparar las listas usando foreach
            foreach (var itemActual in listaActual)
            {
                // Buscar el mismo elemento en la lista de memoria
                var itemMemoria = listaMemoria.FirstOrDefault(item => item.Tabla == itemActual.Tabla && item.Digito == itemActual.Digito);

                // Verificar si se encontró un elemento equivalente en la lista de memoria
                if (itemMemoria == default((string, string, string)))
                {
                    // No se encontró un elemento equivalente, hay una diferencia
                    diferencias.Add((itemActual.Tabla, "SI"));
                    lblCheck.Text = Traductor.T("DV_LBL_HAY_ERRORES", "Hay errores.");
                    lblCheck.BackColor = Color.Red;
                    lblCheck.ForeColor = Color.White;

                }
                else
                {
                    // Se encontró un elemento equivalente, no hay diferencia
                    diferencias.Add((itemActual.Tabla, "NO"));

                }
            }

            // Crear una DataTable para el DataGridView
            DataTable dt = new DataTable();
            dt.Columns.Add("Tabla", typeof(string));
            dt.Columns.Add("Check", typeof(string)); // Cambiando el tipo a string

            // Agregar las filas al DataTable
            foreach (var diferencia in diferencias)
            {
                dt.Rows.Add(diferencia.Tabla, diferencia.Diferencia);
            }

            // Enlazar el DataTable al DataGridView
            dataGridView4.DataSource = dt;
            dataGridView4.DataSource = diferencias.Select(d => new { d.Tabla, d.Diferencia }).ToList();
            EtiquetarColumnasDV(dataGridView4);
            //ListaComparacion = diferencias;


        }



        void ComprobarDvs()
        {

            // Hacer las comparaciones solo si ambas listas tienen elementos
            if (ListaDigitosMemoria.Count > 0 && ListaDigitos.Count > 0)
            {
                MostrarComparacionesEnDataGridView(ListaDigitosMemoria, ListaDigitos);
            }
            else
            {
                MessageBox.Show(Traductor.T("MSG_DV_NO_HAY_DATOS_COMPARAR", "No hay datos para comparar."));
            }

            //dataGridView4.DataSource = null;
            //dataGridView4.DataSource = ListaComparacion;

            //dataGridView3.DataSource = ListaDigitosMemoria.Select(d => new { d.Tabla, d.Digito, d.Fecha }).ToList();

        }
        private void frm_DV_Start_Load(object sender, EventArgs e)
        {

            lblCheck.Text = Traductor.T("DV_LBL_NO_HAY_ERRORES", "No hay errores.");
            lblCheck.BackColor = Color.Green;
            lblCheck.ForeColor = Color.White;

            dataGridView1.DataSource = null;
            dataGridView3.DataSource = null;
            ListarDigitos();

            //dataGridView1.DataSource = bllAdmin.ListarProductos();

            comboBox1.DataSource = null;
            comboBox1.DataSource = bllAdmin.ListarTablas();
            comboBox1.DisplayMember = "TABLE_NAME";

            dataGridView1.AllowUserToAddRows = false;
            dataGridView3.AllowUserToAddRows = false;

            GenerarDvs(); // agrega todos los dvs en memoria a la tabla
            ComprobarDvs(); // comprueba todos los dvs en memoria contra los dvs en bdd

            bool hayErrores = lblCheck.BackColor == Color.Red;

            if (hayErrores)
            {
                // T07 - "En caso de error, se debera informar al administrador para que tome las medidas adecuadas"
                MessageBox.Show(
                    Traductor.T("MSG_DV_INCONSISTENCIAS", "Se detectaron inconsistencias de integridad en la base de datos (los datos no coinciden con su digito verificador). Revise el detalle en esta pantalla antes de continuar."),
                    Traductor.T("MSG_DV_TITULO_VERIFICACION", "Verificación de integridad - CellShop"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            if (esInicioApp)
            {
                // Si estamos re-chequeando desde el menu (post-login) no tiene sentido
                // seguir mostrando el boton que lleva al login.
                button1.Visible = false;

                if (!hayErrores)
                {
                    // Todo OK: pasamos solos a la ventana de login, sin que el usuario
                    // tenga que tocar nada (la app "arranca con el login").
                    this.Hide();
                    frm_Login frm = new frm_Login();
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog();
                }
                // Si hay errores, la pantalla se queda visible para que el Administrador
                // pueda revisar el detalle; puede continuar manualmente con el boton
                // "Continuar de todos modos" si decide asumir el riesgo.
            }
            else
            {
                // Reutilizado desde el menu post-login: no hay boton de "ir al login".
                button1.Visible = false;
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            ComprobarDvs();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GenerarDvs();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView3.DataSource = null;
            ListarDigitos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            frm_Login frm = new frm_Login();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();

        }
    }
}
