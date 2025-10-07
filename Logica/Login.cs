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
    public class Login : Libraries
    {
        private Logica.Login login;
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

        public Usuario entrar(List<TextBox> listTxt)
        {
            string emailInput = listTxt[0].Text.Trim().ToLower();
            string passwordInput = listTxt[1].Text;

            Usuario usuario = _Usuario.FirstOrDefault(u => u.email.ToLower() == emailInput);

            if (usuario == null)
            {
                listTxt[0].Text = "Correo no encontrado";
                return null;
            }

            if (usuario.contraseña == passwordInput)
            {
                return usuario;
            }
            else
            {
                listTxt[1].UseSystemPasswordChar = false;
                listTxt[1].Text = "Contraseña incorrecta";
                return null;
            }
        }
    }
}
