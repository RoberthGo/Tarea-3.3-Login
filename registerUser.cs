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
using GermanBDPrueba.Frontend.Services;

namespace GermanBDPrueba
{
    public partial class registerUser : Form
    {
        private readonly ApiClientService _apiClient;

        public registerUser()
        {
            InitializeComponent();
            _apiClient = new ApiClientService();
        }

        private void registerUser_Load(object sender, EventArgs e)
        {
            // Configurar el foco inicial en el campo de nombre
            txtName.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Mostrar u ocultar las contraseñas
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '●';
                txtConfirmPassword.PasswordChar = '●';
            }
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            // Validar todos los campos
            if (!ValidateFields())
            {
                return;
            }

            // Si todas las validaciones pasan, proceder con el registro
            string name = txtName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Deshabilitar botones mientras se procesa
            btnRegister.Enabled = false;
            btnCancel.Enabled = false;
            btnRegister.Text = "Registrando...";
            Cursor = Cursors.WaitCursor;

            try
            {
                // Registrar usuario usando la API
                var (success, message) = await _apiClient.RegisterAsync(name, lastName, email, username, password);

                if (success)
                {
                    MessageBox.Show(
                        $"¡Registro exitoso!\n\n" +
                        $"Bienvenido/a {name} {lastName}\n" +
                        $"Usuario: {username}\n" +
                        $"Email: {email}\n\n" +
                        $"Ahora puedes iniciar sesión con tus credenciales.",
                        "Registro Completado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Limpiar los campos después del registro exitoso
                    ClearFields();

                    // Regresar al formulario de login
                    this.Close();
                }
                else
                {
                    MessageBox.Show(message,
                        "Error en el registro",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Rehabilitar botones
                btnRegister.Enabled = true;
                btnCancel.Enabled = true;
                btnRegister.Text = "Registrar";
                Cursor = Cursors.Default;
            }
        }

        private bool ValidateFields()
        {
            // Validar nombre
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Por favor, ingrese su nombre.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            // Validar apellido
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Por favor, ingrese su apellido.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtLastName.Focus();
                return false;
            }

            // Validar email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, ingrese su correo electrónico.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Validar formato de email
            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Por favor, ingrese un correo electrónico válido.",
                    "Email inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Validar nombre de usuario
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Por favor, ingrese un nombre de usuario.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            // Validar longitud mínima del usuario
            if (txtUsername.Text.Trim().Length < 4)
            {
                MessageBox.Show("El nombre de usuario debe tener al menos 4 caracteres.",
                    "Usuario muy corto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            // Validar contraseña
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Por favor, ingrese una contraseña.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // Validar fortaleza de la contraseña
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.",
                    "Contraseña muy corta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            // Validar confirmación de contraseña
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Por favor, confirme su contraseña.",
                    "Campo requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return false;
            }

            // Validar que las contraseñas coincidan
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden. Por favor, verifique.",
                    "Contraseñas diferentes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            // Patrón regex para validar email
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            chkShowPassword.Checked = false;
            txtName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Confirmar antes de cancelar
            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea cancelar el registro?",
                "Confirmar cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Regresar al formulario de login
            this.Close();
            Login loginForm = new Login();
            loginForm.Show();
        }
    }
}
