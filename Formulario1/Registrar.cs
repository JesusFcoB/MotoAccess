using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica;

namespace Formulario1
{
    public partial class Registrar : Form
    {
        private Logica.Registrar registrar;
        List<TextBox> listTextBox;
        List<Panel> listPanel;

        public Registrar()
        {
            InitializeComponent();
            listTextBox = new List<TextBox>();
            listPanel = new List<Panel>();
            listPanel.Add(lineaNombre);
            listPanel.Add(lineaCorreo);
            listPanel.Add(lineaContraseña);
            listPanel.Add(lineaVerificar);
            listTextBox.Add(txtNombre);
            listTextBox.Add(txtCorreo);
            listTextBox.Add(txtContraseña);
            listTextBox.Add(txtVerificar);
            registrar = new Logica.Registrar();
            txtNombre.Font = new Font("Microsoft Sans Serif", 16);
            txtCorreo.Font = new Font("Microsoft Sans Serif", 16);
            txtContraseña.Font = new Font("Microsoft Sans Serif", 16);
            txtVerificar.Font = new Font("Microsoft Sans Serif", 16);
        }

        private bool EsNombreValido(string nombre)
        {
            // Elimina los espacios al inicio y al final
            nombre = nombre.Trim();

            // Regex para validar una o dos palabras separadas por un solo espacio
            return Regex.IsMatch(nombre, @"^([A-Za-zÁÉÍÓÚáéíóúÑñ]+(?: [A-Za-zÁÉÍÓÚáéíóúÑñ]+)*)$");
        }
        private void Registrar_Load(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals(string.Empty))
            {
                txtContraseña.ForeColor = Color.Gray;
                lineaContraseña.BackColor = Color.Black;

            }
            else if (txtContraseña.Text.Equals("Contraseña invalida"))
            {
                lineaContraseña.BackColor = Color.Red;
            }
            else
            {
                txtContraseña.ForeColor = Color.DarkGreen;
                lineaContraseña.BackColor = Color.DarkGreen;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void grbRegistrar_Enter(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

            if (txtNombre.Text.Equals("Nombre completo") || txtNombre.Text.Equals(string.Empty))
            {
                txtNombre.ForeColor = Color.Gray;
                lineaNombre.BackColor = Color.Black;

            }
            else if (txtNombre.Text.Equals("Nombre invalido"))
            {
                lineaNombre.BackColor = Color.Red;
            }
            else
            {
                txtNombre.ForeColor = Color.DarkGreen;
                lineaNombre.BackColor = Color.DarkGreen;
            }
        }

        private void lblIniciarSesion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Close();

        }

        private void txtCorreo_TextChanged(object sender, EventArgs e)
        {
            if (txtCorreo.Text.Equals("Correo electronico") || txtCorreo.Text.Equals(string.Empty))
            {
                txtCorreo.ForeColor = Color.Gray;
                lineaCorreo.BackColor = Color.Black;

            }
            else if (!registrar.libraries.textBoxEvent.comprobarFormatoEmail(txtCorreo.Text) || txtCorreo.Text.Equals("El correo ya esta registrado"))
            {
                txtCorreo.ForeColor = Color.Red;
                txtCorreo.Font = new Font("Microsoft Sans Serif", 16);
                lineaCorreo.BackColor = Color.Red;
            }
            else
            {
                txtCorreo.ForeColor = Color.DarkGreen;
                txtCorreo.Font = new Font("Microsoft Sans Serif", 16);
                lineaCorreo.BackColor = Color.DarkGreen;
            }
        }

        private void txtVerificar_TextChanged(object sender, EventArgs e)
        {
            if (txtVerificar.Text.Equals("Verificar contraseña") || txtVerificar.Text.Equals(string.Empty))
            {
                txtVerificar.ForeColor = Color.Gray;
                lineaVerificar.BackColor = Color.Black;

            }
            else if (txtVerificar.Text.Equals("Verificacion invalida") || !txtContraseña.Text.Equals(txtVerificar.Text))
            {
                txtVerificar.ForeColor = Color.Red;
                lineaVerificar.BackColor = Color.Red;
            }
            else if (txtContraseña.Text.Equals(txtVerificar.Text))
            {
                txtVerificar.ForeColor = Color.DarkGreen;
                lineaVerificar.BackColor = Color.DarkGreen;
            }
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            registrar.libraries.textBoxEvent.passwordKeyPress(e);
        }

        private void txtNombre_MouseEnter(object sender, EventArgs e)
        {

        }

        private void txtNombre_MouseLeave(object sender, EventArgs e)
        {

        }

        private void txtNombre_Enter(object sender, EventArgs e)
        {
            txtNombre.SelectionStart = txtNombre.Text.Length;
            txtNombre.SelectionLength = 0;
            if (txtNombre.Text.Equals("Nombre completo") || txtNombre.Text.Equals("Nombre invalido"))
            {
                txtNombre.Text = "";
            }
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            if (txtNombre.Text.Equals(""))
            {
                txtNombre.Text = "Nombre completo";
                txtNombre.ForeColor = Color.Gray;
                lineaNombre.ForeColor = Color.Black;
            }
        }

        private void txtCorreo_Enter(object sender, EventArgs e)
        {
            txtCorreo.SelectionStart = txtCorreo.Text.Length;
            txtCorreo.SelectionLength = 0;
            if (txtCorreo.Text.Equals("Correo electronico") || txtCorreo.Text.Equals("Correo invalido")
                                            || txtCorreo.Text.Equals("El correo ya esta registrado"))
            {
                txtCorreo.Text = "";
            }
        }

        private void txtCorreo_Leave(object sender, EventArgs e)
        {
            if (txtCorreo.Text.Equals(""))
            {
                txtCorreo.Text = "Correo electronico";
                txtCorreo.ForeColor = Color.Gray;
                lineaCorreo.ForeColor = Color.Black;
            }
        }

        private void txtContraseña_Enter(object sender, EventArgs e)
        {
            txtContraseña.SelectionStart = txtContraseña.Text.Length;
            txtContraseña.SelectionLength = 0;
            if (txtContraseña.Text.Equals("Contraseña") || txtContraseña.Text.Equals("Contraseña invalida"))
            {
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
                lineaContraseña.ForeColor = Color.Black;

            }
        }

        private void txtVerificar_Enter(object sender, EventArgs e)
        {
            txtVerificar.SelectionStart = txtVerificar.Text.Length;
            txtVerificar.SelectionLength = 0;
            if (txtVerificar.Text.Equals("Verificar contraseña") || txtVerificar.Text.Equals("Verificacion invalida"))
            {
                txtVerificar.Text = "";
                txtVerificar.UseSystemPasswordChar = true;
            }
        }

        private void txtVerificar_Leave(object sender, EventArgs e)
        {
            if (txtVerificar.Text.Equals(""))
            {
                txtVerificar.UseSystemPasswordChar = false;
                txtVerificar.Text = "Verificar contraseña";
                txtVerificar.ForeColor = Color.Gray;
                lineaVerificar.ForeColor = Color.Black;
            }
        }

        private void lblBienvenida_Click(object sender, EventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (!EsNombreValido(txtNombre.Text))
            {
                txtNombre.Text = "Nombre invalido";
                txtNombre.ForeColor = Color.Red;
                lineaNombre.BackColor = Color.Red;
                return;
            }
            // Elimina espacios en blanco al inicio y final
            foreach (var txt in listTextBox)
            {
                txt.Text = txt.Text.Trim();
            }

            // Verifica si alguno quedó vacío después del trim
            if (listTextBox.Any(txt => string.IsNullOrWhiteSpace(txt.Text)))
            {
                MessageBox.Show("No se permiten campos vacíos ni compuestos solo por espacios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (registrar.verificar(listTextBox) == 0)
            {
                if (!registrar.existeCorreo(listTextBox[1].Text))
                {
                    registrar.save(listTextBox);
                    restablecer();
                }
                else
                {
                    txtCorreo.Text = "El correo ya está registrado";
                    txtCorreo.ForeColor = Color.Red;
                    lineaCorreo.BackColor = Color.Red;
                }


            }
        }

        public void restablecer() {
            txtNombre.Text = "Nombre completo";
            txtCorreo.Text = "Correo electronico";
            txtContraseña.UseSystemPasswordChar = false;
            txtContraseña.Text = "Contraseña";
            txtVerificar.UseSystemPasswordChar = false;
            txtVerificar.Text = "Verificar contraseña";

        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            registrar.libraries.textBoxEvent.textKeyPress(e);
        }
    }
}
