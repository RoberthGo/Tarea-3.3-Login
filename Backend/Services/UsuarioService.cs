using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;
using usersLoginApi.Data;
using usersLoginApi.Models;

namespace usersLoginApi.Services
{
    /// <summary>
    /// Servicio para gestionar operaciones de usuarios
    /// </summary>
    public class UsuarioService
    {
        private readonly DatabaseConnection _dbConnection;

        public UsuarioService()
        {
            _dbConnection = DatabaseConnection.Instance;
        }

        /// <summary>
        /// Hash de contraseña usando SHA256
        /// </summary>
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Registra un nuevo usuario en la base de datos
        /// </summary>
        public (bool success, string message) RegistrarUsuario(string nombre, string apellido, string email, string username, string password)
        {
            try
            {
                using (var connection = _dbConnection.GetConnection())
                {
                    connection.Open();

                    // Verificar si el username ya existe
                    string checkUsernameQuery = "SELECT COUNT(*) FROM usuarios WHERE username = @username";
                    using (var cmdCheck = new MySqlCommand(checkUsernameQuery, connection))
                    {
                        cmdCheck.Parameters.AddWithValue("@username", username);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count > 0)
                        {
                            return (false, "El nombre de usuario ya existe.");
                        }
                    }

                    // Verificar si el email ya existe
                    string checkEmailQuery = "SELECT COUNT(*) FROM usuarios WHERE email = @email";
                    using (var cmdCheck = new MySqlCommand(checkEmailQuery, connection))
                    {
                        cmdCheck.Parameters.AddWithValue("@email", email);
                        int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (count > 0)
                        {
                            return (false, "El correo electrónico ya está registrado.");
                        }
                    }

                    // Insertar el nuevo usuario
                    string insertQuery = @"INSERT INTO usuarios (nombre, apellido, email, username, password_hash, estado, rol, fecha_creacion) 
                                          VALUES (@nombre, @apellido, @email, @username, @password_hash, 'Active', 'Learner', NOW())";
                    
                    using (var cmd = new MySqlCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@apellido", apellido);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password_hash", HashPassword(password));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            return (true, "Usuario registrado exitosamente.");
                        }
                        else
                        {
                            return (false, "No se pudo registrar el usuario.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al registrar usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Autentica un usuario
        /// </summary>
        public (bool success, Usuario? usuario, string message) AutenticarUsuario(string username, string password)
        {
            try
            {
                using (var connection = _dbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT id, nombre, apellido, email, username, estado, rol, fecha_creacion 
                                    FROM usuarios 
                                    WHERE username = @username AND password_hash = @password_hash AND estado = 'Active'";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password_hash", HashPassword(password));

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                var usuario = new Usuario
                                {
                                    Id = reader.GetInt32("id"),
                                    Nombre = reader.GetString("nombre"),
                                    Apellido = reader.GetString("apellido"),
                                    Email = reader.GetString("email"),
                                    Username = reader.GetString("username"),
                                    Estado = reader.GetString("estado"),
                                    Rol = reader.GetString("rol"),
                                    FechaCreacion = reader.GetDateTime("fecha_creacion")
                                };

                                return (true, usuario, "Autenticación exitosa.");
                            }
                            else
                            {
                                return (false, null, "Usuario o contraseña incorrectos.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, null, $"Error al autenticar: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene todos los usuarios registrados
        /// </summary>
        public List<Usuario> ObtenerTodosUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();

            try
            {
                using (var connection = _dbConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT id, nombre, apellido, email, username, estado, rol, fecha_creacion 
                                    FROM usuarios 
                                    ORDER BY fecha_creacion DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                usuarios.Add(new Usuario
                                {
                                    Id = reader.GetInt32("id"),
                                    Nombre = reader.GetString("nombre"),
                                    Apellido = reader.GetString("apellido"),
                                    Email = reader.GetString("email"),
                                    Username = reader.GetString("username"),
                                    Estado = reader.GetString("estado"),
                                    Rol = reader.GetString("rol"),
                                    FechaCreacion = reader.GetDateTime("fecha_creacion")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios: {ex.Message}");
            }

            return usuarios;
        }
    }
}
