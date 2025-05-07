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
        private Logica.Login login;
        public frmLogin()
        {
            InitializeComponent();

            List<TextBox> listTextBox = new List<TextBox>();
            listTextBox.Add(txtEmail);
            listTextBox.Add(txtContraseña);
            object[] imagenes = { pbxUsuario };
            login = new Logica.Login(listTextBox, imagenes);
            txtContraseña.Font = new Font("Microsoft Sans Serif", 16);
            txtEmail.Font = new Font("Microsoft Sans Serif", 16);

        }

        private void grbDatos_Enter(object sender, EventArgs e)
        {

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals(string.Empty))
            {
                txtContraseña.ForeColor = Color.Gray;
                lineaContra.BackColor = Color.Black;

            } else if (txtContraseña.Text.Equals("La contraseña es requerida")) {
                lineaContra.BackColor = Color.Red;
            }
            else
            {
                txtContraseña.ForeColor = Color.DarkGreen;
                lineaContra.BackColor = Color.DarkGreen;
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
            if (txtEmail.Text.Equals("Email") || txtEmail.Text.Equals(string.Empty))
            {
                txtEmail.ForeColor = Color.Gray;
                lineaEmail.BackColor = Color.Black;

            }
            else if (!login.textBoxEvent.comprobarFormatoEmail(txtEmail.Text))
            {
                txtEmail.ForeColor = Color.Red;
                txtEmail.Font = new Font("Microsoft Sans Serif", 16);
                lineaEmail.BackColor = Color.Red;
            }
            else { 
                txtEmail.ForeColor = Color.DarkGreen;
                txtEmail.Font = new Font("Microsoft Sans Serif", 16);
                lineaEmail.BackColor = Color.DarkGreen;            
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

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEmail.Text)) {
                txtEmail.Text = "Email";
                txtEmail.ForeColor = Color.Gray;
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            txtEmail.SelectionStart = txtEmail.Text.Length;
            txtEmail.SelectionLength = 0;
            if (txtEmail.Text.Equals("Email") || txtEmail.Text.Equals("El email no es valido")) {
                txtEmail.Text = "";
            }
        }

        private void frmLogin_Activated(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void txtContraseña_Enter(object sender, EventArgs e)
        {
            txtContraseña.SelectionStart = txtContraseña.Text.Length;
            txtContraseña.SelectionLength = 0;
            if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals("La contraseña es requerida")) {
                txtContraseña.Text = "";
                txtContraseña.UseSystemPasswordChar = true;
            }
        }

        private void txtContraseña_Leave(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Equals(""))
            {
                txtContraseña.UseSystemPasswordChar = false;
                txtContraseña.Text = "Contraseña";
                txtContraseña.ForeColor = Color.Gray;
                lineaContra.ForeColor = Color.Black;
            }
        }

        private void lblRegistrarse_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registrar registrar = new Registrar();
            registrar.Show();
            this.Hide();

        }
    }
}
