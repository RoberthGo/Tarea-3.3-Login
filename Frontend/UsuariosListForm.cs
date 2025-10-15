using System;
using System.Linq;
using System.Windows.Forms;
using GermanBDPrueba.Frontend.Models;
using GermanBDPrueba.Frontend.Services;

namespace GermanBDPrueba.Frontend
{
    public partial class UsuariosListForm : Form
    {
        private readonly ApiClientService _apiClient;
        private readonly UsuarioDTO _usuarioActual;

        // Constructor que acepta UsuarioDTO (de la API)
        public UsuariosListForm(UsuarioDTO usuarioActual)
        {
            InitializeComponent();
            _apiClient = new ApiClientService();
            _usuarioActual = usuarioActual;
        }

        private void UsuariosListForm_Load(object sender, EventArgs e)
        {
            // Mostrar mensaje de bienvenida
            lblWelcome.Text = $"Bienvenido/a, {_usuarioActual.NombreCompleto}";
            
            // Configurar el estilo del DataGridView
            ConfigurarDataGridView();
            
            // Cargar los usuarios
            CargarUsuarios();
        }

        private void ConfigurarDataGridView()
        {
            // Estilo de las celdas
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            dgvUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsuarios.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            
            // Estilo de los encabezados
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 122, 204);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvUsuarios.EnableHeadersVisualStyles = false;
            
            // Configuración general
            dgvUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvUsuarios.RowTemplate.Height = 35;
            dgvUsuarios.ColumnHeadersHeight = 40;
        }

        private async void CargarUsuarios()
        {
            try
            {
                // Mostrar indicador de carga
                btnRefresh.Enabled = false;
                btnRefresh.Text = "Cargando...";
                Cursor = Cursors.WaitCursor;

                // Obtener todos los usuarios desde la API
                var usuarios = await _apiClient.GetAllUsersAsync();
                
                // Limpiar el DataGridView
                dgvUsuarios.DataSource = null;
                dgvUsuarios.Columns.Clear();
                
                // Configurar las columnas manualmente para tener control sobre los nombres
                dgvUsuarios.AutoGenerateColumns = false;
                
                // Agregar columnas
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Id",
                    HeaderText = "USER ID",
                    Name = "colId",
                    Width = 80
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Nombre",
                    HeaderText = "FIRST NAME",
                    Name = "colNombre"
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Apellido",
                    HeaderText = "LAST NAME",
                    Name = "colApellido"
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Email",
                    HeaderText = "EMAIL ADDRESS",
                    Name = "colEmail"
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Username",
                    HeaderText = "USERNAME",
                    Name = "colUsername"
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Estado",
                    HeaderText = "USER STATUS",
                    Name = "colEstado",
                    Width = 100
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Rol",
                    HeaderText = "ROLE",
                    Name = "colRol",
                    Width = 100
                });
                
                dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "FechaCreacion",
                    HeaderText = "CREATED DATE",
                    Name = "colFecha",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "MM/dd/yyyy" },
                    Width = 120
                });
                
                // Asignar los datos
                dgvUsuarios.DataSource = usuarios;
                
                // Actualizar el título con el conteo
                lblTitle.Text = $"Listado de Usuarios ({usuarios.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Restaurar estado normal
                btnRefresh.Enabled = true;
                btnRefresh.Text = "Actualizar";
                Cursor = Cursors.Default;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "¿Está seguro que desea cerrar sesión?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
