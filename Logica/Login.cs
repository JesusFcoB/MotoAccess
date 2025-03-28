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
        private List<Label> listLabel;
        private PictureBox image;
        public Login(List<TextBox> listTextBox, List<Label> listLabel, object[] imagenes)
        {
            this.listTextBox = listTextBox;
            this.listLabel = listLabel;
            image = (PictureBox)imagenes[0];
        }

        public void iniciarSesion()
        {
            if (listTextBox[1].Text.Equals(""))
            {
                listLabel[1].Font = new Font("Microsoft Sans Serif", 14);
                listLabel[1].Text = "La contraseña es requerida";
                listLabel[1].ForeColor = Color.Red;
                listTextBox[1].Focus();
            }
            if (listTextBox[0].Text.Equals(""))
            {
                listLabel[0].Font = new Font("Microsoft Sans Serif", 14);
                listLabel[0].Text = "El Email es requerido";
                listLabel[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
            }
            else if (!textBoxEvent.comprobarFormatoEmail(listTextBox[0].Text))
            {
                listLabel[0].Font = new Font("Microsoft Sans Serif", 14);
                listLabel[0].Text = "El Email no es valido";
                listLabel[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
            }
            else {
                var imageArray = uploadImage.ImageToByte(image.Image);
            }

        }
    }
}
