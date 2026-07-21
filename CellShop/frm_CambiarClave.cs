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
    public partial class frm_CambiarClave : FormObserverWraper
    {
        BLL_H.Login Loguear = new BLL_H.Login();
        BLL_H.bUsuario negUsu = new BLL_H.bUsuario();
        Usuario usu = new Usuario();
        public frm_CambiarClave()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string hashingOld = Encriptador.Hash(txtContraseñaActual.Text);


            usu = SessionManager.GetInstance.Usuario; // obtiene usuario actual


            if (Loguear.L_CheckPass(usu, hashingOld) == 1) // compara clave actual ingresada con clave en bdd
            {
                string hashingNew = Encriptador.Hash(txtContraseñaNueva.Text);
                string hashingRep = Encriptador.Hash(txtRepetida.Text);

                if (hashingNew == hashingRep)
                {
                    usu.password = hashingNew;

                    negUsu.CambiarClave(usu);

                    MessageBox.Show(Traductor.T("MSG_CLAVE_ACTUALIZADA", "Su clave fue actualizada correctamente"));
                }
                else
                {

                    MessageBox.Show(Traductor.T("MSG_CLAVES_NO_COINCIDEN", "Las claves nuevas no coinciden"));
                }
            }
            else
            {

                MessageBox.Show(Traductor.T("MSG_CONTRASENA_ACTUAL_INCORRECTA", "Contraseña actual Incorrecta"));
            }





        }

        private void frm_CambiarClave_Load(object sender, EventArgs e)
        {

        }
    }
}
