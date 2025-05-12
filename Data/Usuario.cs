using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;

namespace Data
{
    public class Usuario
    {
        [PrimaryKey, Identity]
        public int ID { set; get; }
        public string nombre { set; get; }
        public string email { set; get; }
        public string rol { set; get; }
        public string permisos { set; get; }
        public string contraseña { set; get; }
        public DateTime FechaRegistro { set; get; }
        public DateTime FechaModificacion { set; get; }


    }
}
