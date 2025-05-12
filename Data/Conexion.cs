using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using LinqToDB;
using LinqToDB.Data;

namespace Data
{
    public class Conexion : DataConnection
    {
        public Conexion() : base("motos") { }

        public ITable<Usuario> _Usuario { get { return this.GetTable<Usuario>(); } }
    }
}
