using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace usersLoginApi.Data
{
    /// <summary>
    /// Clase para gestionar la conexión a la base de datos MySQL
    /// </summary>
    public class DatabaseConnection
    {
        private readonly string _connectionString;
        private static DatabaseConnection? _instance;

        private DatabaseConnection()
        {
            // Configurar la cadena de conexión
            // IMPORTANTE: Modificar estos valores según tu configuración local
            _connectionString = "Server=localhost;Port=3309;Database=GermanBDPrueba;User Id=root;Password=1234;SslMode=None;";
        }

        /// <summary>
        /// Obtiene la instancia única de la conexión (Patrón Singleton)
        /// </summary>
        public static DatabaseConnection Instance
        {
            get
            {
                _instance ??= new DatabaseConnection();
                return _instance;
            }
        }

        /// <summary>
        /// Crea y retorna una nueva conexión a la base de datos
        /// </summary>
        public MySqlConnection GetConnection()
        {
            try
            {
                MySqlConnection connection = new MySqlConnection(_connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al conectar con la base de datos: {ex.Message}");
            }
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    return connection.State == ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
