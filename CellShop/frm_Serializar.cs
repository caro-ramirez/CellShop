using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE_H;
using iTextSharp.text.xml;
using Newtonsoft.Json;

namespace CellShop
{
    public partial class frm_Serializar : FormObserverWraper
    {
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();

        public frm_Serializar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Serializar la lista a JSON
            string json = SerializacionHelper.SerializarAJson(negAdmin.ListarProductos());

            // Mostrar el cuadro de diálogo para guardar archivo
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
                saveFileDialog.Title = "Guardar archivo JSON";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Obtener la ruta seleccionada por el usuario
                    string rutaArchivo = saveFileDialog.FileName;

                    // Guardar el JSON en el archivo
                    File.WriteAllText(rutaArchivo, json);

                    MessageBox.Show($"Archivo guardado en: {rutaArchivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        public static class SerializacionHelper
        {
            public static string SerializarAJson<T>(List<T> lista)
            {
                return JsonConvert.SerializeObject(lista);
            }

            public static List<T> DeserializarDesdeJson<T>(string json)
            {
                return JsonConvert.DeserializeObject<List<T>>(json);
            }
        }

        private void frm_Serializar_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = negAdmin.ListarProductos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Mostrar el cuadro de diálogo para seleccionar archivo
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
                openFileDialog.Title = "Seleccionar archivo JSON";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Obtener la ruta seleccionada por el usuario
                    string rutaArchivo = openFileDialog.FileName;

                    // Leer el contenido del archivo
                    string contenidoArchivo = File.ReadAllText(rutaArchivo);

                    // Deserializar el contenido a una lista de productos
                    List<Producto> listaDeserializada = SerializacionHelper.DeserializarDesdeJson<Producto>(contenidoArchivo);

                    // Hacer algo con la lista deserializada, por ejemplo, mostrarla en un DataGridView
                    dataGridView2.DataSource = listaDeserializada;
                }
            }
        }
    }
}
