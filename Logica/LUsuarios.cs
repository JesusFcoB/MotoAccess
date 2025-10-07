using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica.Library;
using Data;
using LinqToDB;
using System.Linq.Expressions;
using static System.Net.Mime.MediaTypeNames;

namespace Logica
{
    public class LUsuarios : Libraries
    {
        public string EmailUsuarioActual => _emailUsuario;
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private DataGridView _dataGridView;
        private List<RadioButton> listRadio;
        private List<CheckBox> listCheckBox;
        private string _accion = "insert";
        //private Librarys librarys;

        public LUsuarios(List<TextBox> listTextBox, List<Label> listLabel,
                    DataGridView dataGridView, List<RadioButton> listRadio,
                    List<CheckBox> listCheckBox)
        {
            this.listTextBox = listTextBox;
            this.listLabel = listLabel;
            this._dataGridView = dataGridView;
            this.listRadio = listRadio;
            this.listCheckBox = listCheckBox;
            Reestablecer();

        }

        public void Registrar()
        {
            bool valido = true;

            // Validar nombre
            if (string.IsNullOrWhiteSpace(listTextBox[0].Text))
            {
                listLabel[0].Text = "El nombre es requerido";
                listLabel[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
                valido = false;
            }

            // Validar email
            if (string.IsNullOrWhiteSpace(listTextBox[1].Text))
            {
                listLabel[1].Text = "El email es requerido";
                listLabel[1].ForeColor = Color.Red;
                if (valido) listTextBox[1].Focus();
                valido = false;
            }
            else if (!textBoxEvent.comprobarFormatoEmail(listTextBox[1].Text))
            {
                listLabel[1].Text = "Formato de email inválido";
                listLabel[1].ForeColor = Color.Red;
                if (valido) listTextBox[1].Focus();
                valido = false;
            }

            // Validar contraseña
            if (string.IsNullOrWhiteSpace(listTextBox[2].Text))
            {
                listLabel[2].Text = "La contraseña es requerida";
                listLabel[2].ForeColor = Color.Red;
                if (valido) listTextBox[2].Focus();
                valido = false;
            }

            // Validar rol
            var radioSeleccionado = listRadio.FirstOrDefault(r => r.Checked);
            if (radioSeleccionado == null)
            {
                listLabel[3].Text = "Debe seleccionar un rol";
                listLabel[3].ForeColor = Color.Red;
                valido = false;
            }

            if (!valido)
                return;

            // Verificar si el email ya está registrado
            var user = _Usuario.Where(e => e.email.Equals(listTextBox[1].Text)).ToList();
            if (user.Count == 0)
            {
                Save();
            }
            else
            {
                if (user[0].email.Equals(_emailUsuario))
                {
                    Save(); // Es el mismo usuario: se permite actualizar
                }
                else
                {
                    listLabel[1].Text = "El Email ya está registrado";
                    listLabel[1].ForeColor = Color.Red;
                    listTextBox[1].Focus();
                    return;
                }
            }
        }
        private void Save()
        {
            BeginTransactionAsync();
            try
            {
                //    using (var db = new Conexion()) {
                //        db.Insert(new Estudiante()
                //        {
                //            nid = listTextBox[0].Text,
                //            nombre = listTextBox[1].Text,
                //           apellido = listTextBox[2].Text,
                //            email = listTextBox[3].Text
                //        });
                //      }

                string rol = listRadio.FirstOrDefault(r => r.Checked)?.Text ?? "";
                string permisos = "";
                int totalChecks = listCheckBox.Count;
                int seleccionados = listCheckBox.Count(c => c.Checked);

                if (seleccionados == totalChecks)
                    permisos = "Todos";
                else if (seleccionados == 0)
                    permisos = "Sin permisos";
                else
                    permisos = string.Join(",", listCheckBox.Where(c => c.Checked).Select(c => c.Text));

                switch (_accion)
                {
                    case "insert":
                        _Usuario.Value(u => u.nombre, listTextBox[0].Text)
                              .Value(u => u.email, listTextBox[1].Text)
                              .Value(u => u.rol, rol)
                              .Value(u => u.permisos, permisos)
                              .Value(u => u.contraseña, listTextBox[2].Text)
                              .Value(u => u.FechaRegistro, DateTime.Now)
                              .Insert();
                        MessageBox.Show("Usuario registrado", "Registro valido");
                        break;

                    case "update":
                        var usuarioActual = _Usuario.FirstOrDefault(u => u.email == _emailUsuario);
                        if (usuarioActual == null)
                            return;
                        // Comparar si hay cambios reales
                        bool hayCambios =
                            usuarioActual.nombre != listTextBox[0].Text ||
                            usuarioActual.email != listTextBox[1].Text ||
                            usuarioActual.rol != rol ||
                            usuarioActual.permisos != permisos ||
                            usuarioActual.contraseña != listTextBox[2].Text;

                        if (hayCambios)
                        {
                            _Usuario.Where(e => e.email.Equals(_emailUsuario))
                                  .Set(u => u.nombre, listTextBox[0].Text)
                                  .Set(u => u.email, listTextBox[1].Text)
                                  .Set(u => u.rol, rol)
                                  .Set(u => u.permisos, permisos)
                                  .Set(u => u.contraseña, listTextBox[2].Text)
                                  .Set(u => u.FechaModificacion, DateTime.Now)
                                  .Update();

                            MessageBox.Show("Usuario actualizado", "Registro válido");
                        }
                        else
                        {
                            MessageBox.Show("No se realizaron cambios.", "Sin modificaciones");
                        }
                        break;
                }

                CommitTransaction();
                Reestablecer();
            }
            catch (Exception)
            {
                RollbackTransaction();
                MessageBox.Show("Error en la insercion", "Error");
            }

        }
        public void Insertar()
        {
            _accion = "insert";
            Registrar(); // Reutiliza tu validación y lógica, pero fuerza el modo insertar
        }

        public void Actualizar()
        {
            _accion = "update";
            Registrar(); // Igual, reutiliza validación pero fuerza actualización
        }

        public void SearchUsuario(string campo)
        {
            if (_dataGridView == null)
                return;

            List<Usuario> query;

            if (string.IsNullOrEmpty(campo))
            {
                query = _Usuario.ToList();
            }
            else
            {
                query = _Usuario.Where(c => c.nombre.StartsWith(campo) || c.email.StartsWith(campo) 
                ||c.rol.StartsWith(campo) || c.permisos.StartsWith(campo)).ToList();
            }

            var resultado = query.Select(c => new {c.nombre, c.email, c.rol, 
                c.permisos, c.contraseña , c.FechaRegistro, c.FechaModificacion
            }).ToList();

            _dataGridView.DataSource = resultado;

            foreach (DataGridViewColumn col in _dataGridView.Columns)
            {
                col.DefaultCellStyle.BackColor = Color.WhiteSmoke;
            }
            listLabel[5].Text = $"Total de usuarios: {resultado.Count}";
        }

        private string _emailUsuario = "";
        public void GetUsuario()
        {
            _accion = "update";

            listTextBox[0].Text = Convert.ToString(_dataGridView.CurrentRow.Cells[0].Value); // Nombre
            _emailUsuario = Convert.ToString(_dataGridView.CurrentRow.Cells[1].Value); // Email
            listTextBox[1].Text = _emailUsuario;
            string rol = Convert.ToString(_dataGridView.CurrentRow.Cells[2].Value); // Rol
            string permisos = Convert.ToString(_dataGridView.CurrentRow.Cells[3].Value); // Permisos
            listTextBox[2].Text = Convert.ToString(_dataGridView.CurrentRow.Cells[4].Value); // Contraseña

            // Establecer rol en RadioButtons
            foreach (var radio in listRadio)
            {
                radio.Checked = radio.Text.Equals(rol, StringComparison.OrdinalIgnoreCase);
            }

            // Establecer permisos en CheckBoxes
            var permisosList = permisos.Split(',').Select(p => p.Trim()).ToList();
            foreach (var check in listCheckBox)
            {
              check.Checked = permisos == "Todos"
              ||(permisosList.Contains(check.Text) && permisos != "Sin permisos");
            }
        }   

        public void Eliminar()
        {
            if (string.IsNullOrEmpty(_emailUsuario))
            {
                MessageBox.Show("Seleccione un usuario", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (MessageBox.Show("¿Está seguro de eliminar este usuario?",
                    "Eliminar usuario",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _Usuario.Where(c => c.email.Equals(_emailUsuario)).Delete();
                    Reestablecer();

                    MessageBox.Show("El usuario fue eliminado correctamente.",
                        "Eliminación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        

        public void Reestablecer()
        {
            _accion = "insert";
            _emailUsuario = "";

            listLabel[0].Text = "Nombre:";
                listLabel[1].Text = "Email:";
                listLabel[2].Text = "Contraseña:";
                listLabel[3].Text = "Roles:";
                listLabel[4].Text = "Permisos:";
                listLabel[0].ForeColor = Color.LightSlateGray;
                listLabel[1].ForeColor = Color.LightSlateGray;
                listLabel[2].ForeColor = Color.LightSlateGray;
                listLabel[3].ForeColor = Color.LightSlateGray;
                listLabel[4].ForeColor = Color.LightSlateGray;
                listTextBox[0].Text = "";
                listTextBox[1].Text = "";
                listTextBox[2].Text = "";
                listRadio[0].Checked = false;
                listRadio[1].Checked = false;
                listRadio[2].Checked = false;
                listRadio[3].Checked = false;
                listCheckBox[0].Checked = false;
                listCheckBox[1].Checked = false;
                listCheckBox[2].Checked = false;    
                listCheckBox[3].Checked = false;
                listCheckBox[4].Checked = false;
                listCheckBox[5].Checked = false;
                listCheckBox[6].Checked = false;    
            SearchUsuario("");
        }
    }
}
