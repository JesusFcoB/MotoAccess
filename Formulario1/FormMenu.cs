using Data;
using Login;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Formulario1
{
    public partial class FormMenu : Form
    {
        private Usuario usuarioActual;
        private HashSet<string> permisosUsuario;
        public FormMenu(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            lblCuenta.Text = usuario.nombre;
            // Agregar tooltip para mostrar el nombre completo
            ToolTip tooltip = new ToolTip();
            tooltip.SetToolTip(lblCuenta, usuario.nombre);
            permisosUsuario = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            btnInicio.Enabled = false;
            if (usuario.permisos == "Todos")
            {
                permisosUsuario.Add("Todos");
            }
            else if (usuario.permisos != "Sin permisos")
            {
                var permisosSeparados = usuario.permisos.Split(',')
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p));

                foreach (var permiso in permisosSeparados)
                {
                    permisosUsuario.Add(permiso);
                }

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
                    // Abrir el formulario que ya tienes implementado
                    this.Hide();
                    FormVentanaUsuarios formUsuarios = new FormVentanaUsuarios(usuarioActual);
                    formUsuarios.FormClosed += (s, args) => this.Show(); // Cuando cierren formUsuarios, vuelve a mostrar menú
                    formUsuarios.Text = permiso;
                    formUsuarios.Show();
                    break;

                default:
                    // Los demás formularios aún no están implementados
                    MessageBox.Show("Función disponible próximamente. Contenido no disponible.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void gBTop_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Ventas");
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Gestion de Clientes");
        }
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Gestion de Usuarios");
        }

        private void btnCotizaciones_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Cotizaciones");
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {

        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Gestion de Productos");
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Stock");
        }

        private void btnPromociones_Click(object sender, EventArgs e)
        {
            ValidarPermiso("Promociones");
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Application.Restart(); // Reinicia toda la aplicación
        }

        private void lblCuenta_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblFecha.Text = Utilidades.ObtenerFechaActual();
            lblHora.Text = Utilidades.ObtenerHoraActual();
        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {

        }
    }
}
