using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formulario1
{
    public class Utilidades 
    {
        public static string ObtenerFechaActual()
        {
            return DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        public static string ObtenerHoraActual()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }


        public class Ubicacion
        {
            public string city { get; set; }
            public string regionName { get; set; }
            public string country { get; set; }
            public string query { get; set; }
        }

        public static Ubicacion ObtenerUbicacion()
        {
            using (WebClient wc = new WebClient())
            {
                string json = wc.DownloadString("http://ip-api.com/json/");
                return JsonConvert.DeserializeObject<Ubicacion>(json);
            }
        }

    }
}
