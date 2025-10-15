using System;

namespace usersLoginApi.Models
{
    /// <summary>
    /// Modelo de Usuario para la API
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Estado { get; set; } = "Active";
        public string Rol { get; set; } = "Learner";
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }

        /// <summary>
        /// Obtiene el nombre completo del usuario
        /// </summary>
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}
