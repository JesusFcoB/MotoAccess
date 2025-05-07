using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica.Library;

namespace Logica
{
    public class Login : Libraries
    {

        private List<TextBox> listTextBox;
        private PictureBox image;
        public Login(List<TextBox> listTextBox, object[] imagenes)
        {
            this.listTextBox = listTextBox;
            image = (PictureBox)imagenes[0];
        }

        public void iniciarSesion()
        {
            if (listTextBox[1].Text.Equals("") || listTextBox[1].Text.Equals("Contraseña"))
            {
                listTextBox[1].Font = new Font("Microsoft Sans Serif", 16);
                listTextBox[1].Text = "La contraseña es requerida";
                listTextBox[1].ForeColor = Color.Red;
                
            }
            if (listTextBox[0].Text.Equals(""))
            {
                listTextBox[0].Font = new Font("Microsoft Sans Serif", 16);
                listTextBox[0].Text = "El Email es requerido";
                listTextBox[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
            }
            else if (!textBoxEvent.comprobarFormatoEmail(listTextBox[0].Text))
            {
                listTextBox[0].Font = new Font("Microsoft Sans Serif", 16);
                listTextBox[0].Text = "El email no es valido";
                listTextBox[0].ForeColor = Color.Red;
            }
            else {
                var imageArray = uploadImage.ImageToByte(image.Image);
            }

        }
    }
}
