using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_H;

namespace CellShop
{
    public partial class frm_Respaldo : FormObserverWraper
    {
        BLL_H.Administrador bllAdmin = new Administrador();
        string ruta;


        private string rutaBackup = @"C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\asd.bak";  // Reemplaza con tu ruta de respaldo


        public frm_Respaldo()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialogoCarpeta = new FolderBrowserDialog())
            {
                dialogoCarpeta.Description = "Selecciona una carpeta";

                DialogResult resultado = dialogoCarpeta.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    string rutaSeleccionada = dialogoCarpeta.SelectedPath;

                    rutaSeleccionada = rutaSeleccionada.Replace('\\', '/');

                    // textBox1.Text = rutaSeleccionada;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int res;
            string nombreBackup;

            nombreBackup = textBox3.Text + ".bak";

            //MessageBox.Show(ruta);

            res = bllAdmin.GuardarBD(nombreBackup);



            MessageBox.Show(Traductor.T("MSG_RESPALDO_GUARDADO", "El respaldo se ha guardado con éxito"));
            string rutaCarpeta = "C:\\Program Files\\Microsoft SQL Server\\MSSQL15.SQLEXPRESS\\MSSQL\\Backup";


            AbrirCarpeta(rutaCarpeta);


        }

        static void AbrirCarpeta(string ruta)
        {
            try
            {
                // Verificar si la carpeta existe antes de intentar abrirla
                if (System.IO.Directory.Exists(ruta))
                {
                    // Utilizar Process.Start para abrir la carpeta con el explorador de archivos predeterminado
                    Process.Start("explorer.exe", ruta);
                }
                else
                {
                    Console.WriteLine("La carpeta no existe.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al intentar abrir la carpeta: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //try
            //{
            //    // Conexión a la base de datos master (donde se ejecutará el comando RESTORE)
            //    using (SqlConnection conexionMaster = new SqlConnection("Data Source=DESKTOP-GH3C8I6\\SQLEXPRESS;Initial Catalog=CellShop;Integrated Security=True"))
            //    {
            //        conexionMaster.Open();

            //        //// Comando para poner la base de datos en modo de usuario único
            //        //using (SqlCommand comandoSingleUser = new SqlCommand("ALTER DATABASE CellShop SET SINGLE_USER WITH ROLLBACK IMMEDIATE", conexionMaster))
            //        //{
            //        //    comandoSingleUser.ExecuteNonQuery();
            //        //}

            //        //// Comando para restaurar la base de datos desde el archivo de respaldo
            //        //using (SqlCommand comandoRestore = new SqlCommand($"RESTORE DATABASE CellShop FROM DISK = '{rutaBackup}' WITH REPLACE", conexionMaster))
            //        //{
            //        //    comandoRestore.ExecuteNonQuery();
            //        //}

            //        //// Comando para poner la base de datos de nuevo en modo multiusuario
            //        //using (SqlCommand comandoMultiUser = new SqlCommand("ALTER DATABASE CellShop SET MULTI_USER", conexionMaster))
            //        //{
            //        //    comandoMultiUser.ExecuteNonQuery();
            //        //}


            //        using (SqlCommand comandoMultiUser = new SqlCommand($"USE MASTER ALTER DATABASE CellShop SET OFFLINE WITH ROLLBACK IMMEDIATE; RESTORE DATABASE CellShop FROM DISK= '{rutaBackup}' WITH REPLACE; ALTER DATABASE CellShop SET ONLINE WITH ROLLBACK IMMEDIATE", conexionMaster))
            //        {
            //            comandoMultiUser.ExecuteNonQuery();
            //        }

            //        MessageBox.Show("Restauración completada con éxito.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error al restaurar la base de datos: " + ex.Message);
            //}

            string res;
            ruta = textBox2.Text;
            //ruta = textBox2.Text;

            //MessageBox.Show(ruta);
            res = bllAdmin.RestaurarBD(ruta);

            if (res == "1")
            {

                MessageBox.Show(Traductor.T("MSG_BD_RESTAURADA", "La base de datos se ha restaurado."));

            }
            else
            {

                MessageBox.Show(res);

            }

            //MessageBox.Show(Traductor.T("MSG_BD_RESTAURADA", "La base de datos se ha restaurado."));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogoArchivo = new OpenFileDialog())
            {
                dialogoArchivo.Title = "Selecciona un archivo de respaldo";
                dialogoArchivo.Filter = "Archivos de respaldo (*.bak)|*.bak|Todos los archivos (*.*)|*.*";

                DialogResult resultado = dialogoArchivo.ShowDialog();

                if (resultado == DialogResult.OK)
                {
                    string rutaArchivoSeleccionado = dialogoArchivo.FileName;
                    rutaArchivoSeleccionado = rutaArchivoSeleccionado.Replace('\\', '/');

                    textBox2.Text = rutaArchivoSeleccionado;
                }
            }

        }
    }
}
