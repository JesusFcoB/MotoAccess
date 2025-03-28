using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica;

namespace Formulario1
{
    public partial class frmLogin : Form
    {
        private Login login;
        public frmLogin()
        {
            InitializeComponent();

            List<TextBox> listTextBox = new List<TextBox>();
            listTextBox.Add(txtEmail);
            listTextBox.Add(txtContraseña);
            List<Label> listLabel = new List<Label>();
            listLabel.Add(lblEmail);
            listLabel.Add(lblContraseña);
            object[] imagenes = { pbxUsuario };
            login = new Login(listTextBox, listLabel, imagenes);
        }

        private void grbDatos_Enter(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Equals(""))
            {
                lblContraseña.ForeColor = Color.LightSlateGray;
            }     
            else  
            {     
                lblContraseña.ForeColor = Color.DarkGreen;
                lblContraseña.Font = new Font("Microsoft Sans Serif", 20);
                lblContraseña.Text = "Contraseña";
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            login.iniciarSesion();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.Text.Equals(""))
            {
                lblEmail.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblEmail.ForeColor = Color.DarkGreen;
                lblEmail.Font = new Font("Microsoft Sans Serif", 20);
                lblEmail.Text = "Email";
            }
        }

        private void pbxUsuario_Click(object sender, EventArgs e)
        {
            login.uploadImage.cargarImagen(pbxUsuario);
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            login.textBoxEvent.textKeyPress(e);
        }

        private void gbxImg_Enter(object sender, EventArgs e)
        {

        }

        private void lblSalir_MouseClick(object sender, MouseEventArgs e)
        {
            this.Close();
        }

        private void lblSalir_MouseEnter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Hand;
            this.lblSalir.BackColor = Color.FromArgb(255, 49, 49);
            this.lblSalir.ForeColor = Color.FromArgb(250, 249, 248);
        }

        private void lblSalir_MouseLeave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
            this.lblSalir.BackColor = Color.FromArgb(250, 249, 248);
            this.lblSalir.ForeColor = Color.FromArgb(255, 49, 49);
        }

        private void lblBienvenida_Click(object sender, EventArgs e)
        {

        }
    }
}
