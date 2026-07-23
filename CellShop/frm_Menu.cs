using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;
using BE_H;
using Services;
using BLL_H;
using System.Net.Security;


namespace CellShop
{
    public partial class frm_Menu : FormObserverWraper
    {
        private static List<Cliente> clientes = new List<Cliente>();
        BE_H.Administrador admin = new BE_H.Administrador();
        Usuario usu = new Usuario();
        List<ToolStripMenuItem> bllBotones = new List<ToolStripMenuItem>();
        BLL_H.GestionPermisos gestor = new GestionPermisos();
        List<string> listaNombres = new List<string>();
        private MenuTranslatorBLL menuTranslatorBLL;
        private MenuStrip originalMenuStrip;
        BLLIdioma idioma = new BLLIdioma();
        Usuario aux;
        public frm_Menu()
        {
            // IdiomaService.GetInstance.Idioma = Services.SessionManager.GetInstance.idioma;
            Usuario usuario = Services.SessionManager.GetInstance.Usuario;
            Program.usuariox = usuario;
            aux = usuario;
            InitializeComponent();
            IdiomaService.GetInstance.Idioma = Program.usuariox.idioma;

        }

        void SincronizarUser()
        {
            Usuario usuario = Services.SessionManager.GetInstance.Usuario;
            aux = usuario;
            IdiomaService.GetInstance.Idioma = Program.usuariox.idioma;

        }
        //****************************

        //public  void MenuTranslatorUI(MenuTranslatorBLL bll, MenuStrip originalMenu)
        //{
        //    menuTranslatorBLL = bll;
        //    menuTranslatorBLL.RegisterObserver(this);
        //    originalMenuStrip = originalMenu;
        //}
        public void TranslateMenu(string language)
        {
            menuTranslatorBLL.TranslateMenu(language, originalMenuStrip);
        }

        public void OnMenuTranslated(string language, MenuStrip translatedMenuStrip)
        {
            // Actualizar el MenuStrip original con el MenuStrip traducido
            originalMenuStrip.Items.Clear();
            foreach (ToolStripMenuItem item in translatedMenuStrip.Items)
            {
                originalMenuStrip.Items.Add(item);
            }

            // Mostrar el MenuStrip traducido
            Console.WriteLine($"Menú traducido en {language}:");
            foreach (ToolStripMenuItem item in originalMenuStrip.Items)
            {
                Console.WriteLine($"- {item.Text}");
            }
        }

        //****************************

        private void altaMedicoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void especialidadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*frm_AltaEspecialidad frm = new frm_AltaEspecialidad();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();*/
        }

        private void estudiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*frm_AltaEstudio frm = new frm_AltaEstudio();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();*/
        }

        private void derivacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*frm_AltaDerivacion frm = new frm_AltaDerivacion();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();*/
        }

        private void pacientesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public void MostrarPermisos()
        {
            if (Services.SessionManager.GetInstance != null)
            {
                Program.usuariox = Services.SessionManager.GetInstance.Usuario;

                listaNombres = gestor.DevolverAccesos(Services.SessionManager.GetInstance.Rol);
            }
            //dataGridView2.DataSource = null;
            //dataGridView2.DataSource = listaNombres.Select(x => new { ID_PERMISO = x }).ToList();
        }

        public void VisualizarPermisos()
        {

            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                VisualizarPermisosRecursivo(item);
            }
        }

        /// <summary>
        /// T07 - Antes esto solo miraba el primer nivel del menu (menuStrip1.Items),
        /// por lo que un item anidado (como DV, dentro de "Administrador") no podia
        /// tener su propio permiso independiente: solo heredaba el Enabled de su padre.
        /// Ahora se recorre el menu completo de forma recursiva, habilitando cualquier
        /// item (a cualquier profundidad) cuyo Tag figure en los accesos del rol.
        /// </summary>
        private void VisualizarPermisosRecursivo(ToolStripMenuItem item)
        {
            // T05 - Algunos items (DV, Re-verificar integridad) necesitaban un Tag
            // propio para traduccion, distinto del permiso que los habilita. En esos
            // casos, el ID de permiso se guarda en AccessibleDescription en vez de Tag.
            // El resto de los items del menu sigue usando Tag como siempre.
            string idPermisoRequerido = !string.IsNullOrEmpty(item.AccessibleDescription)
                ? item.AccessibleDescription
                : item.Tag?.ToString();

            if (idPermisoRequerido != null)
            {
                foreach (string mostrar in listaNombres)
                {
                    if (idPermisoRequerido == mostrar)
                    {
                        item.Enabled = true;
                    }
                }
            }

            foreach (ToolStripItem hijo in item.DropDownItems)
            {
                if (hijo is ToolStripMenuItem hijoMenu)
                {
                    VisualizarPermisosRecursivo(hijoMenu);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {


            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            //frm_Login login = new frm_Login();
            //login.StartPosition = FormStartPosition.CenterParent;
            //login.ShowDialog();

            MostrarPermisos();
            VisualizarPermisos();

            //*******Inicio Idioma *******//

            toolStripStatusLabel1.Text = "User: " + Program.usuariox.username;
            CargarComboIdiomas();

            //*******Fin Idioma*******//
        }

        /// <summary>
        /// T05 - Antes el combo de idiomas se cargaba UNA sola vez al abrir el
        /// menu. Si despues creabas un idioma nuevo desde "Cargar Idioma", esa
        /// pantalla nunca le avisaba a frm_Menu, asi que el idioma nuevo no
        /// aparecia hasta reiniciar la app. Este metodo se puede volver a llamar
        /// (por ejemplo, cuando frm_Menu recupera el foco) para traer la lista
        /// de idiomas actualizada sin perder el que esta seleccionado.
        /// </summary>
        public void CargarComboIdiomas()
        {
            // Si el combo ya tiene algo seleccionado (ej. refresco en caliente
            // tras crear un idioma nuevo), lo respetamos. Si es la PRIMERA vez
            // (recien logueado, combo todavia vacio), usamos el idioma guardado
            // del usuario - antes esto quedaba en null y el combo caia en el
            // primer idioma de la lista (por eso aparecia "chino" sin haberlo
            // elegido).
            string idiomaActual = comboBox1.SelectedItem?.ToString()
                ?? Program.usuariox?.idioma?.NombreIdioma;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DataSource = null;
            comboBox1.DataSource = idioma.DevolverIdiomas();

            if (idiomaActual != null && comboBox1.Items.Contains(idiomaActual))
                comboBox1.SelectedItem = idiomaActual;
        }

        /// <summary>
        /// T05 - Refresca la lista de idiomas cada vez que el menu recupera el
        /// foco (por ejemplo, al volver de la pantalla "Cargar Idioma" despues
        /// de crear uno nuevo).
        /// </summary>
        private void frm_Menu_Activated(object sender, EventArgs e)
        {
            CargarComboIdiomas();
        }

        private void altaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_CambiarClave frm = new frm_CambiarClave();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        private void especialidadesToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void estudiosToolStripMenuItem1_Click(object sender, EventArgs e)
        {




        }

        private void derivacionesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
        }

        private void altaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frm_Carrito frm = new frm_Carrito();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void gestionGeneralToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        // D02 - Ayuda en Linea: abre el archivo de ayuda HTML local (organizado por
        // funcionalidad) en el navegador predeterminado del usuario.
        private void ayudaEnLineaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string rutaAyuda = System.IO.Path.Combine(Application.StartupPath, "ayuda.html");

                if (System.IO.File.Exists(rutaAyuda))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = rutaAyuda,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show(Traductor.T("MSG_AYUDA_NO_ENCONTRADA",
                        "No se encontro el archivo de ayuda. Verifique que la carpeta 'Ayuda' este junto al ejecutable."));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Traductor.T("MSG_ERROR_ABRIR_AYUDA", "No se pudo abrir la ayuda: ") + ex.Message);
            }
        }

        private void medicoClinicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Compra frm = new frm_Compra();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void Form1_Enter(object sender, EventArgs e)
        {
            MostrarPermisos();
            VisualizarPermisos();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void estudiosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void gestionDeTurnosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*frm_Turnos frm = new frm_Turnos();
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();*/
        }

        private void estudiosRealizadosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void turnosPacienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // frm_TurnosPaciente frm = new frm_TurnosPaciente();
            //frm.ShowDialog();
        }

        private void turnosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void iniciarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Program.usuariox != null)
            {

                MessageBox.Show(Traductor.T("MSG_SESION_YA_INICIADA", "Sesion ya iniciada"));


            }
            else
            {
                frm_Login login = new frm_Login();
                login.StartPosition = FormStartPosition.CenterParent;
                login.FormClosed += FrmLogin_FormClosed;
                login.ShowDialog();
            }
        }

        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            MostrarPermisos();
            VisualizarPermisos();
        }
        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ToolStripMenuItem item in menuStrip1.Items)
            {
                if (item.Tag == null) continue;

                string tagStr = item.Tag.ToString();

                foreach (string mostrar in listaNombres)
                {
                    if (tagStr == mostrar)
                    {
                        item.Enabled = false;
                    }

                    int codigoTag;
                    if (int.TryParse(tagStr, out codigoTag))
                    {
                        if (codigoTag == 1)
                        {
                            item.Enabled = true;
                        }
                    }
                }
            }

            if (SessionManager.GetInstance.Usuario == null)
            {
                MessageBox.Show(Traductor.T("MSG_SESION_NO_INICIADA", "Sesión no iniciada"));
            }
            else
            {
                BLL_H.Login login = new BLL_H.Login();

                login.cierroSesion(Program.usuariox);

                SessionManager.Logout();

                MessageBox.Show(Traductor.T("MSG_SESION_CERRADA", "Se cerró la sesión correctamente."));

                this.Close();
                frm_Login frm = new frm_Login();
                frm.Show();
            }
        }


        private void crearModificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_AltaUsuario frm = new frm_AltaUsuario();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void desbloquearToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frm_Desbloqueo frm = new frm_Desbloqueo();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Productos frm = new frm_Productos();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Clientes frm = new frm_Clientes();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void proveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Proveedores frm = new frm_Proveedores();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void facturarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Facturar frm = new frm_Facturar();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void gestionPermisosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_GestionRoles frm = new frm_GestionRoles();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void frm_Menu_VisibleChanged(object sender, EventArgs e)
        {

        }
        private void AbrirFormularioHijo(frm_Login form)
        {

        }

        public void OnTranslationCompleted(string language, string translatedText)
        {
            throw new NotImplementedException();
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Idioma idiomaa = new Idioma("", "");
            idiomaa.NombreIdioma = comboBox1.SelectedItem.ToString();

            BLL_H.IdiomaService.GetInstance.Idioma = idiomaa;

            // T05 - antes esto solo vivia en memoria y se perdia al cerrar sesion.
            // Ahora se persiste en USUARIO.Idioma y se sincroniza la sesion actual.
            Program.usuariox.idioma = idiomaa;
            Services.SessionManager.GetInstance.idioma = idiomaa;

            BLL_H.Login loguearBLL = new BLL_H.Login();
            loguearBLL.GuardarIdiomaUsuario(Program.usuariox.username, idiomaa.NombreIdioma);
        }

        private void cargarIdiomaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarIdioma frm = new CargarIdioma();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void cambiarIdiomaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void despacharToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void verBitacoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Bitacora frm = new frm_Bitacora();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void rep1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Reporte1_Ventas frm = new frm_Reporte1_Ventas();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void facturasRecibidasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_FacturasProveedor frm = new frm_FacturasProveedor();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void respaldosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Respaldo frm = new frm_Respaldo();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void dVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_DV frm = new frm_DV();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void reverificarIntegridadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // T07 - Reutiliza la misma pantalla/logica de verificacion del arranque,
            // pero en modo "no es inicio de app": no navega al login, solo informa.
            frm_DV_Start frm = new frm_DV_Start(false);
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void rep3ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void rep2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Reporte_Compras frm = new frm_Reporte_Compras();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void serializarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Serializar frm = new frm_Serializar();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }

        private void bitacoraCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_BitacoraCambios frm = new frm_BitacoraCambios();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void comisionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_Comisiones frm = new frm_Comisiones();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Text = "";
            frm.Show();
        }
    }
}
