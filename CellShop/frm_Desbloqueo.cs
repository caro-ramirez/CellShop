using Services;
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
    public partial class frm_Desbloqueo : FormObserverWraper
    {
        BLL_H.Administrador negAdmin = new BLL_H.Administrador();
        public frm_Desbloqueo()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Usuario usu = new Usuario();

            usu.username = txtUser.Text;

            int res = negAdmin.Desbloquear(usu);

            if (res == 1)
            {
                MessageBox.Show(Traductor.T("MSG_USUARIO_DESBLOQUEADO", "Usuario Desbloqueado"));
            }
            else
            {

                MessageBox.Show(Traductor.T("MSG_USUARIO_NO_ENCONTRADO", "Usuario no encontrado"));
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
