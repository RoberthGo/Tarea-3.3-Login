using System;
using System.Windows.Forms;
using GermanBDPrueba.Frontend.Services;
using GermanBDPrueba.Frontend.Models;

namespace GermanBDPrueba
{
    public partial class Login : Form
    {
        private readonly ApiClientService _apiClient;

        public Login()
        {
            InitializeComponent();
            _apiClient = new ApiClientService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configurar el foco inicial en el campo de usuario
            txtUsername.Focus();
            
            // Agregar evento KeyPress para permitir login con Enter
            txtPassword.KeyPress += TxtPassword_KeyPress;
        }

        private void TxtPassword_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Si se presiona Enter en el campo de contraseña, ejecutar login
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validar que los campos no estén vacíos
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Por favor, ingrese un nombre de usuario.", 
                    "Campo requerido", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor, ingrese una contraseña.", 
                    "Campo requerido", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Deshabilitar botones mientras se procesa
            btnLogin.Enabled = false;
            btnCancel.Enabled = false;
            btnLogin.Text = "Autenticando...";
            Cursor = Cursors.WaitCursor;

            try
            {
                // Autenticar usuario usando la API
                var (success, usuario, message) = await _apiClient.LoginAsync(username, password);

                if (success && usuario != null)
                {
                    MessageBox.Show($"¡Bienvenido, {usuario.NombreCompleto}!", 
                        "Login exitoso", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Information);
                    
                    // Abrir el formulario de visualización de usuarios
                    this.Hide();
                    Frontend.UsuariosListForm usuariosForm = new Frontend.UsuariosListForm(usuario);
                    usuariosForm.FormClosed += (s, args) => {
                        txtPassword.Clear();
                        txtUsername.Clear();
                        txtUsername.Focus();
                        this.Show();
                    };
                    usuariosForm.Show();
                }
                else
                {
                    MessageBox.Show(message, 
                        "Error de autenticación", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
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
                btnLogin.Enabled = true;
                btnCancel.Enabled = true;
                btnLogin.Text = "Iniciar Sesión";
                Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Confirmar antes de cerrar
            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea salir?", 
                "Confirmar salida", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Abrir el formulario de registro
            this.Hide();
            registerUser registerForm = new registerUser();
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
        }
    }
}
