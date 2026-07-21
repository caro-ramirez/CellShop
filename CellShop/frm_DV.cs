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
using BLL_H;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CellShop
{
    public partial class frm_DV : FormObserverWraper
    {
        List<(string Tabla, string Digito, string Fecha)> ListaDigitos = new List<(string Tabla, string Digito, string Fecha)>();
        List<(string Tabla, string Digito, string Fecha)> ListaDigitosMemoria = new List<(string Tabla, string Digito, string Fecha)>();
        List<(string Tabla, string Digito, string Fecha)> ListaComparacion = new List<(string Tabla, string Digito, string Fecha)>();


        BLL_H.Administrador bllAdmin = new Administrador();
        string valorSeleccionado;
        public frm_DV()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        void ListarDigitos()
        {

            dataGridView3.DataSource = null;
            dataGridView3.DataSource = bllAdmin.ListarTablas();
            dataGridView3.Columns.Clear();

            ListaDigitos = bllAdmin.ListarDigitos();

            dataGridView3.DataSource = ListaDigitos.Select(d => new { d.Tabla, d.Digito, d.Fecha }).ToList();


        }

        void ListarDigitosMemoria()
        {

            dataGridView2.DataSource = null;
            dataGridView2.DataSource = ListaDigitosMemoria;
            dataGridView2.Columns.Clear();


            dataGridView2.DataSource = ListaDigitosMemoria.Select(d => new { d.Tabla, d.Digito, d.Fecha }).ToList();


        }

        private void frm_DV_Load(object sender, EventArgs e)
        {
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
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Obtener todos los datos horizontales y verticales del DataGridView
            StringBuilder datos = new StringBuilder();

            // Obtener datos horizontales (por fila)
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    datos.Append(celda.Value?.ToString() ?? string.Empty);
                }
            }

            // Obtener datos verticales (por columna)
            for (int col = 0; col < dataGridView1.Columns.Count; col++)
            {
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    datos.Append(fila.Cells[col].Value?.ToString() ?? string.Empty);
                }
            }

            // Calcular el hash SHA256
            string hash = CalculateSHA256Hash(datos.ToString());

            // Convertir a Base64
            string resultadoBase64 = ConvertToBase64(hash);

            // Hacer algo con resultadoBase64, como mostrarlo en un TextBox, guardarlo en un archivo, etc.
            txtResultado.Text = resultadoBase64;

            bllAdmin.GuardarDV(valorSeleccionado, resultadoBase64, DateTime.Now.ToString());
        }

        void CalcularDV()
        {
            // Obtener todos los datos horizontales y verticales del DataGridView
            StringBuilder datos = new StringBuilder();

            // Obtener datos horizontales (por fila)
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    datos.Append(celda.Value?.ToString() ?? string.Empty);
                }
            }

            // Obtener datos verticales (por columna)
            for (int col = 0; col < dataGridView1.Columns.Count; col++)
            {
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    datos.Append(fila.Cells[col].Value?.ToString() ?? string.Empty);
                }
            }

            // Calcular el hash SHA256
            string hash = CalculateSHA256Hash(datos.ToString());

            // Convertir a Base64
            string resultadoBase64 = ConvertToBase64(hash);

            // Hacer algo con resultadoBase64, como mostrarlo en un TextBox, guardarlo en un archivo, etc.
            txtResultado.Text = resultadoBase64;


        }

        void hacerDV()
        {

            // Obtener todos los datos horizontales y verticales del DataGridView
            StringBuilder datos = new StringBuilder();

            // Obtener datos horizontales (por fila)
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    datos.Append(celda.Value?.ToString() ?? string.Empty);
                }
            }

            // Obtener datos verticales (por columna)
            for (int col = 0; col < dataGridView1.Columns.Count; col++)
            {
                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    datos.Append(fila.Cells[col].Value?.ToString() ?? string.Empty);
                }
            }

            // Calcular el hash SHA256
            string hash = CalculateSHA256Hash(datos.ToString());

            // Convertir a Base64
            string resultadoBase64 = ConvertToBase64(hash);

            // Hacer algo con resultadoBase64, como mostrarlo en un TextBox, guardarlo en un archivo, etc.
            txtResultado.Text = resultadoBase64;

            string fech = DateTime.Now.ToString();

            ListaDigitosMemoria.Add((valorSeleccionado, resultadoBase64, fech));


            dataGridView2.DataSource = null;
            dataGridView2.DataSource = ListaDigitosMemoria;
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

        private void comboBox1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ListarDigitos();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            valorSeleccionado = comboBox1.SelectedValue.ToString();
        }



        private void button3_Click(object sender, EventArgs e)
        {
            //List<dynamic> list = new List<dynamic>();
            //list = bllAdmin.ListarTablaEspecifica(valorSeleccionado);

            //dataGridView1.Columns.Clear(); // Limpiar columnas existentes

            //if (list.Count > 0)
            //{
            //    var primerObjeto = list[0] as IDictionary<string, object>;

            //    foreach (var propiedad in primerObjeto.Keys)
            //    {
            //        dataGridView1.Columns.Add(propiedad, propiedad);
            //    }

            //    dataGridView1.DataSource = null;
            //    dataGridView1.DataSource = list;
            //}

            DataTable dt = new DataTable();
            dt = bllAdmin.ListarTablaEspecifica(valorSeleccionado);

            // Limpiar columnas y datos existentes
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            if (dt.Rows.Count > 0)
            {
                // Asumimos que todas las columnas tienen el mismo tipo de datos
                foreach (DataColumn columna in dt.Columns)
                {
                    dataGridView1.Columns.Add(columna.ColumnName, columna.ColumnName);
                }

                foreach (DataRow row in dt.Rows)
                {
                    List<string> values = new List<string>();
                    foreach (DataColumn column in dt.Columns)
                    {
                        values.Add(row[column].ToString());
                    }

                    dataGridView1.Rows.Add(values.ToArray());
                }
            }

            CalcularDV();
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
            //ListaComparacion = diferencias;
        }
        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //hacerDV();
            //ListarDigitosMemoria();

            GenerarDvs();
        }



        private void button5_Click(object sender, EventArgs e)
        {
            ComprobarDvs();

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

        private void button6_Click(object sender, EventArgs e)
        {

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
    }
}
