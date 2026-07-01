using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE_H;
using Services;

namespace BLL_H
{
    public class IdiomaService : IdiomaSubject
    {
        private static IdiomaService idiomaService;
        private static List<Idioma> _idiomas;
        private List<IdiomaControl> _traduccionesCacheadas = new List<IdiomaControl>();


        public static IdiomaService GetInstance
        {
            
            get
            {
                if (idiomaService == null)
                {
                    idiomaService = new IdiomaService();
                }
                        
                return idiomaService;
            }
        }

        public void Initialize(List<Idioma> idiomas)
        {
            _idiomas = idiomas;
            if (this.Idioma == null)
            {
                this.GetDefaultIdioma();
            }
        }


        private void GetDefaultIdioma()
        {
            this.Idioma = ((Usuario)SessionManager.GetInstance.Usuario).idioma;
        }


        public List<Idioma> GetIdiomas()
        {
            return _idiomas;
        }

        public string GetTraduccion(string tag)
        {
            if (_traduccionesCacheadas != null && _traduccionesCacheadas.Any(t => t.CodControl == tag))
            {
                var idiomaTag = _traduccionesCacheadas.FirstOrDefault(t => t.CodControl == tag);
                return idiomaTag.Traduccion;
            }
            return null;
        }
        public void RecargarDiccionarioDeTraducciones()
        {
            BLLIdioma bllidioma = new BLLIdioma();
            // Vamos a la base de datos UNA SOLA VEZ y nos guardamos todo el diccionario en la RAM
            _traduccionesCacheadas = bllidioma.RetornarTraducciones(this.Idioma.NombreIdioma);
        }

        protected override void RecargarTraduccionesPreNotify()
        {
            if (this.Idioma != null)
            {
                BLLIdioma bllidioma = new BLLIdioma();
                _traduccionesCacheadas = bllidioma.RetornarTraducciones(this.Idioma.NombreIdioma);
            }
        }
    }
}
