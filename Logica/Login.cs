using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using Data;
using Logica.Library;

namespace Logica
{
    public class Login : Conexion
    {

        private List<TextBox> listTextBox;
        private PictureBox image;
        public Libraries libraries;
        public Login(List<TextBox> listTextBox, object[] imagenes)
        {
            this.listTextBox = listTextBox;
            image = (PictureBox)imagenes[0];
            libraries = new Libraries();
        }

        public bool iniciarSesion()
        {
            bool continuar = true;
            if (listTextBox[1].Text.Equals("") || listTextBox[1].Text.Equals("Contraseña"))
            {
                listTextBox[1].Font = new Font("Microsoft Sans Serif", 16);
                listTextBox[1].Text = "La contraseña es requerida";
                listTextBox[1].ForeColor = Color.Red;
                continuar = false;
            }
            if (listTextBox[0].Text.Equals(""))
            {
                listTextBox[0].Font = new Font("Microsoft Sans Serif", 16);
                listTextBox[0].Text = "El Email es requerido";
                listTextBox[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
                continuar = false;
            }
            else if (!libraries.textBoxEvent.comprobarFormatoEmail(listTextBox[0].Text))
            {
                listTextBox[0].Font = new Font("Microsoft Sans Serif", 16);
                listTextBox[0].Text = "El email no es valido";
                listTextBox[0].ForeColor = Color.Red;
                continuar = false;
            }

            return continuar;
        }

        public void entrar(List<TextBox> listTxt) {

            Usuario usuario = _Usuario.FirstOrDefault(u => u.email.Equals(listTxt[0].Text));
            if (usuario == null)
            {
                listTxt[0].Text = "Correo no encontrado";
            }
            else {

                if (BCrypt.Net.BCrypt.Verify(listTxt[1].Text, usuario.contraseña))
                {
                    // aqui quitas lo de abajo y abres la nueva ventana ya con la sesion iniciada, pasas el usuario por parametro o algo asi
                    MessageBox.Show($"Bienvenido {usuario.nombre}", "Sesion iniciada");
                }
                else {
                    listTxt[1].UseSystemPasswordChar = false;
                    listTxt[1].Text = "Contraseña incorrecta";
                }
            }
            
        }
    }
}
