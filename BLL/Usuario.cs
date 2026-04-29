using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services;

namespace BLL_H
{
    public class bUsuario
    {

        public int CambiarClave(Usuario usu)
        {

            int res = 0;

            DAL_H.MP_USUARIO mp_usu = new DAL_H.MP_USUARIO();

            res = mp_usu.CambiarClave(usu);

            return res;
        }
    }
}
