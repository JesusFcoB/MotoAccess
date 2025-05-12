using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using Data;
using LinqToDB;
using Logica.Library;
using Microsoft.Win32;
using static System.Net.Mime.MediaTypeNames;

namespace Logica
{
    public class Registrar : Conexion
    {
        public Libraries libraries = new Libraries();
        public int verificar(List<TextBox> listTxt) {
            int codigo = 0;
            if (listTxt[0].Text.Equals("") || listTxt[0].Text.Equals("Nombre completo")) {
                listTxt[0].ForeColor = Color.Red;
                listTxt[0].Text = "Nombre invalido";
                codigo = 1;
            }
            if (listTxt[1].Text.Equals("") || listTxt[1].Text.Equals("Correo electronico") || !libraries.textBoxEvent.comprobarFormatoEmail(listTxt[1].Text)) {
                listTxt[1].ForeColor = Color.Red;
                listTxt[1].Text = "Correo invalido";
                codigo = 1;
            }
            if (listTxt[2].Text.Equals("") || listTxt[2].Text.Equals("Contraseña")) {
                listTxt[2].ForeColor = Color.Red;
                listTxt[2].Text = "Contraseña invalida";
                codigo = 1;
            }
            if (listTxt[3].Text.Equals("") || listTxt[3].Text.Equals("Verificar contraseña")
                || !listTxt[2].Text.Equals(listTxt[3].Text)) {
                listTxt[3].UseSystemPasswordChar = false;
                listTxt[3].ForeColor = Color.Red;
                listTxt[3].Text = "Verificacion invalida";
                codigo = 1;
            }            
            return codigo;
        }

        public bool existeCorreo(string email) {
            var user = _Usuario.Where(u => u.email.Equals(email)).ToList();
            return user.Count > 0;
        }

        public void save(List<TextBox> listTxt) {
            string contraseña = BCrypt.Net.BCrypt.HashPassword(listTxt[2].Text);
            BeginTransactionAsync();
            try
            {
                _Usuario.Value(e => e.nombre, listTxt[0].Text)
                                .Value(e => e.email, listTxt[1].Text)
                                .Value(e => e.contraseña, contraseña)
                                .Value(e => e.FechaRegistro, DateTime.Now)
                                .Value(e => e.FechaModificacion, DateTime.Now)
                .Insert();
                MessageBox.Show("Usuario registrado", "Registro valido");
                CommitTransaction();
            }
            catch (Exception ex)
            {
                RollbackTransaction();
                MessageBox.Show("Error", ex.Message);
            }
        }
    }
}
