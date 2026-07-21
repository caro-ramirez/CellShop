using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE_H;
using BLL_H;
using Services;

namespace CellShop
{
    public partial class frm_Login : FormObserverWraper
    {
        BLL_H.Login Loguear = new BLL_H.Login();
        Services.Usuario usuario = new Services.Usuario();
        GestionPermisos gestor = new GestionPermisos();

        int intentos;

        public frm_Login()
        {
            InitializeComponent();
        }

        private void btn_iniciar_Click(object sender, EventArgs e)
        {
            string hashing = Encriptador.Hash(txt_password.Text);

            usuario.username = txt_user.Text;
            usuario.password = hashing;
            usuario.rolUser = Loguear.AsignarRol(usuario);
            usuario.idioma = Loguear.AsignarIdiomal(usuario);

            int res = Loguear.Loguear(usuario); // valida credenciales

            try
            {
                if (res == 1)
                {
                    SessionManager.Login(usuario); // singleton valida si el usuario ya esta logueado

                    MessageBox.Show(Traductor.T("MSG_SESION_INICIADA", "Sesión Iniciada"));

                    //MessageBox.Show(gestor.DevolverAccesos(SessionManager.GetInstance.Usuario.rolUser).ToString());

                    this.Hide();
                    frm_Menu frmMenu = new frm_Menu();
                    frmMenu.Show();
                }
                else
                {

                    if (Loguear.L_CheckBloq(usuario, intentos) == 1)
                    {

                        MessageBox.Show(Traductor.T("MSG_USUARIO_BLOQUEADO", "El usuario está bloqueado. Contacte un administrador"));
                    }
                    else
                    {

                        MessageBox.Show(Traductor.T("MSG_CREDENCIALES_INCORRECTAS", "Credenciales Incorrectas"));
                    }

                }

                intentos++;
                Loguear.L_CheckBloq(usuario, intentos);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error al iniciar sesion", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
