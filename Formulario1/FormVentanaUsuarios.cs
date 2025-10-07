using Data;
using Formulario1;
using Logica;
using Logica.Library;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;


namespace Login
{

    public partial class FormVentanaUsuarios : Form
    {
        private Logica.Library.TextBoxEvent textBoxEvent;  // Instancia de TextBoxEvent
        private LUsuarios usuario;
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private List<RadioButton> listRadio;
        private List<CheckBox> listCheckBox;
        private Usuario usuarioActual;
        private HashSet<string> permisosUsuario;
        public FormVentanaUsuarios(Usuario usuario)
        {

            InitializeComponent();
            // Instanciamos la clase TextBoxEvent dentro del constructor
            textBoxEvent = new Logica.Library.TextBoxEvent();
            
            listTextBox = new List<TextBox>();
            listTextBox.Add(txtNombreU); 
            listTextBox.Add(txtEmail);
            listTextBox.Add(txtContraseña);
            listLabel = new List<Label>();
            listLabel.Add(lblNombreU);   
            listLabel.Add(lblEmail);
            listLabel.Add(lblContraseña);
            listLabel.Add(lblRoles);
            listLabel.Add(lblPermisos);
            listLabel.Add(lblTotalUsuarios);
             listRadio = new List<RadioButton>();
            listRadio.Add(rdbAdministrador);
            listRadio.Add(rdbVendedor);
            listRadio.Add(rdbDistribuidor);
            listRadio.Add(rdbAlmacen);  
            listCheckBox = new List<CheckBox>();
            listCheckBox.Add(chkVentas);
            listCheckBox.Add(chkStock);
            listCheckBox.Add(chkCotizaciones);
            listCheckBox.Add(chkPromociones);
            listCheckBox.Add(chkClientes);
            listCheckBox.Add(chkUsuarios);
            listCheckBox.Add(chkProductos);

            usuarioActual = usuario;

            permisosUsuario = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (usuario.permisos == "Todos")
                permisosUsuario.Add("Todos");
            else if (usuario.permisos != "Sin permisos")
            {
                var separados = usuario.permisos.Split(',').Select(p => p.Trim());
                foreach (var p in separados)
                    permisosUsuario.Add(p);
            }
            this.usuario = new LUsuarios(listTextBox, listLabel, dataGridView1, 
                listRadio, listCheckBox);


            // Asociar eventos a los CheckBox
            foreach (var check in listCheckBox)
            {
                check.CheckedChanged += chkPermisos_CheckedChanged;
            }

            // Asociar eventos a los RadioButton
            foreach (var radio in listRadio)
            {
                radio.CheckedChanged += rdbRoles_CheckedChanged;
            }
        }

        private readonly HashSet<string> formulariosImplementados = new HashSet<string>
    {
        "Gestion de Usuarios",

    };
        private void ValidarPermiso(string nombrePermiso)
        {
            if (permisosUsuario.Contains("Todos") || permisosUsuario.Contains(nombrePermiso))
            {
                if (formulariosImplementados.Contains(nombrePermiso))
                {
                    AbrirFormulario(nombrePermiso); // Solo abre si está implementado
                }
                else
                {
                    MessageBox.Show("Función disponible próximamente. Contenido no disponible.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Acceso denegado. No tienes permiso para entrar.",
                                "Permiso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AbrirFormulario(string permiso)
        {
            switch (permiso)
            {
                case "Gestion de Usuarios":
                    // Ya estás en este formulario
                    MessageBox.Show("Ya estás en la Gestión de Usuarios.",
                                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                default:
                    // Los demás formularios aún no están implementados
                    MessageBox.Show("Función disponible próximamente. Contenido no disponible.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private bool EsNombreValido(string nombre)
        {
            // Elimina espacios al inicio y final
            nombre = nombre.Trim();

            // Regex para validar una o dos palabras separadas por un solo espacio
            return Regex.IsMatch(nombre, @"^([A-Za-zÁÉÍÓÚáéíóúÑñ]+(?: [A-Za-zÁÉÍÓÚáéíóúÑñ]+)*)$");
        }
        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var ubicacion = Utilidades.ObtenerUbicacion();
                lblUbicacion.Text = $"Ubicación: {ubicacion.city}, {ubicacion.regionName}\n{ubicacion.country}";
            }
            catch
            {
                lblUbicacion.Text = "Ubicación no disponible";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pBLogo_Click(object sender, EventArgs e)
        {

        }

        
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Si hay un usuario cargado y los campos coinciden con él, no permitir insertar duplicado
            if (!string.IsNullOrEmpty(txtEmail.Text))
            {
                if (!EsNombreValido(txtNombreU.Text))
                {
                    lblNombreU.Text = "El Nombre es invalido";
                    lblNombreU.ForeColor = Color.Red;
                    lblNombreU.Focus();
                    return;
                }

                var correoEnFormulario = txtEmail.Text.Trim();
                if (!string.IsNullOrEmpty(usuario.EmailUsuarioActual) &&
                    usuario.EmailUsuarioActual == correoEnFormulario)
                {
                    MessageBox.Show("Ya estás editando este usuario. Usa 'Modificar' si quieres actualizarlo.",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    usuario.Reestablecer();
                    return;
                }
            }
            usuario.Insertar();

        }

        private void txtBuscarUsuario_TextChanged(object sender, EventArgs e)
        {
            usuario.SearchUsuario(txtBuscarUsuario.Text);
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
                lblEmail.Text = "Email:";
            }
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
                lblContraseña.Text = "Contraseña:";
            }
        }

        private void rdbVendedor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbDistribuidor_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdbAlmacen_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkProductos_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            usuario.textBoxEvent.passwordKeyPress(e);
        }

        private void txtNombreU_TextChanged(object sender, EventArgs e)
        {
            if (txtNombreU.Text.Equals(""))
            {
                lblNombreU.ForeColor = Color.LightSlateGray;

            }
            else
            {
                lblNombreU.ForeColor = Color.DarkGreen;
                lblNombreU.Text = "Nombre:";
            }
        }

        private void chkUsuarios_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblPermisos_Click(object sender, EventArgs e)
        {

        }

        private void grBRoles_Enter(object sender, EventArgs e)
        {

        }

        private void rdbAdministrador_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkVentas_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void chkPermisos_CheckedChanged(object sender, EventArgs e)
        {
            // Contar los CheckBox seleccionados
            int seleccionados = listCheckBox.Count(c => c.Checked);

            if (seleccionados == 0)
            {
                // Si no hay ningún permiso seleccionado.
                listLabel[4].ForeColor = Color.LightSlateGray;
            }
            else if (seleccionados == listCheckBox.Count)
            {
                // Si todos los permisos están seleccionados, color verde
                listLabel[4].ForeColor = Color.DarkGreen;
            }
            else
            {
                // Si hay algunos permisos seleccionados, color verde
                listLabel[4].ForeColor = Color.DarkGreen;
            }
        }

        private void rdbRoles_CheckedChanged(object sender, EventArgs e)
        {
            // Verificar si un RadioButton está seleccionado
            var radioSeleccionado = listRadio.FirstOrDefault(r => r.Checked);

            if (radioSeleccionado != null)
            {
                // Cambiar color de texto a verde si hay un rol seleccionado
                listLabel[3].ForeColor = Color.DarkGreen;
                listLabel[3].Text = "Roles:";
            }
        }

        private void txtNombreU_KeyPress(object sender, KeyPressEventArgs e)
        {
            usuario.textBoxEvent.textKeyPress(e);
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            usuario.Eliminar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            usuario.Reestablecer();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // EVENTO CLICK EN CELDA
            if (dataGridView1.Rows.Count != 0)
                usuario.GetUsuario();

        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {
            if (dataGridView1.Rows.Count != 0)
                usuario.GetUsuario();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {// Verifica si el email del usuario actual está vacío (no cargaste un usuario desde la tabla)
            if (string.IsNullOrEmpty(usuario.EmailUsuarioActual))
            {
                // Si los campos están vacíos, simplemente pide seleccionar
                if (string.IsNullOrWhiteSpace(txtNombreU.Text) &&
                    string.IsNullOrWhiteSpace(txtEmail.Text) &&
                    string.IsNullOrWhiteSpace(txtContraseña.Text))
                {
                    MessageBox.Show("Seleccione un usuario de la tabla para modificar.",
                                    "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    // Si hay campos llenos pero no es un usuario existente
                    MessageBox.Show("No ha seleccionado un usuario existente.\nUse el botón 'Agregar' para crear uno nuevo.",
                                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            // Validar nombre solo si hay un usuario seleccionado
            if (!EsNombreValido(txtNombreU.Text))
            {
                lblNombreU.Text = "El nombre es inválido";
                lblNombreU.ForeColor = Color.Red;
                lblNombreU.Focus();
                return;
            }

            // Si hay un usuario cargado, procede con la actualización
            usuario.Actualizar();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Gestion de Clientes");
        }

        private void btnPromo_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Promociones");
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Gestion de Usuarios");

        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Gestion de Productos");
        }

        private void btnCotizaciones_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Cotizaciones");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = Utilidades.ObtenerFechaActual();
            lblHora.Text = Utilidades.ObtenerHoraActual();
        }
    }
}
