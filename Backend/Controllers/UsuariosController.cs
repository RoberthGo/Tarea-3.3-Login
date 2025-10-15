using Microsoft.AspNetCore.Mvc;
using usersLoginApi.Models;
using usersLoginApi.Models.DTOs;
using usersLoginApi.Services;

namespace usersLoginApi.Controllers
{
    /// <summary>
    /// Controlador para la gestión de usuarios
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;

        public UsuariosController()
        {
            _usuarioService = new UsuarioService();
        }

        /// <summary>
        /// Autentica un usuario con username y password
        /// </summary>
        /// <param name="request">Credenciales de login</param>
        /// <returns>Información del usuario autenticado</returns>
        /// <response code="200">Usuario autenticado exitosamente</response>
        /// <response code="401">Credenciales incorrectas</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <remarks>
        /// Ejemplo de request:
        /// 
        ///     POST /api/Usuarios/Login
        ///     {
        ///        "username": "admin",
        ///        "password": "admin"
        ///     }
        ///     
        /// Usuarios de prueba:
        /// - admin / admin (Rol: Admin)
        /// - demo / demo123 (Rol: Learner)
        /// </remarks>
        [HttpPost("Login")]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Usuario y contraseña son requeridos."
                });
            }

            var (success, usuario, message) = _usuarioService.AutenticarUsuario(request.Username, request.Password);

            if (success && usuario != null)
            {
                var usuarioDTO = new UsuarioDTO
                {
                    Id = usuario.Id,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Email = usuario.Email,
                    Username = usuario.Username,
                    Estado = usuario.Estado,
                    Rol = usuario.Rol,
                    FechaCreacion = usuario.FechaCreacion
                };

                return Ok(new LoginResponse
                {
                    Success = true,
                    Message = message,
                    Usuario = usuarioDTO
                });
            }
            else
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = message,
                    Usuario = null
                });
            }
        }

        /// <summary>
        /// Registra un nuevo usuario en el sistema
        /// </summary>
        /// <param name="request">Datos del nuevo usuario</param>
        /// <returns>Resultado de la operación de registro</returns>
        /// <response code="200">Usuario registrado exitosamente</response>
        /// <response code="400">Datos inválidos o usuario ya existe</response>
        /// <remarks>
        /// Ejemplo de request:
        /// 
        ///     POST /api/Usuarios/Register
        ///     {
        ///        "nombre": "Juan",
        ///        "apellido": "Pérez",
        ///        "email": "juan.perez@example.com",
        ///        "username": "juanp",
        ///        "password": "123456"
        ///     }
        /// 
        /// Validaciones:
        /// - Nombre: Requerido
        /// - Apellido: Requerido
        /// - Email: Requerido y formato válido
        /// - Username: Mínimo 4 caracteres, único
        /// - Password: Mínimo 6 caracteres
        /// </remarks>
        [HttpPost("Register")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(request.Nombre))
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "El nombre es requerido."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Apellido))
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "El apellido es requerido."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "El email es requerido."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Username) || request.Username.Length < 4)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "El usuario debe tener al menos 4 caracteres."
                });
            }

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "La contraseña debe tener al menos 6 caracteres."
                });
            }

            var (success, message) = _usuarioService.RegistrarUsuario(
                request.Nombre,
                request.Apellido,
                request.Email,
                request.Username,
                request.Password
            );

            if (success)
            {
                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = message
                });
            }
            else
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = message
                });
            }
        }

        /// <summary>
        /// Obtiene la lista de todos los usuarios registrados
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        /// <response code="200">Lista obtenida exitosamente</response>
        /// <response code="500">Error al obtener usuarios</response>
        /// <remarks>
        /// Este endpoint retorna todos los usuarios registrados en el sistema,
        /// excluyendo información sensible como contraseñas.
        /// 
        /// Ejemplo de response:
        /// 
        ///     {
        ///       "success": true,
        ///       "message": "Se encontraron 2 usuarios.",
        ///       "data": [
        ///         {
        ///           "id": 1,
        ///           "nombre": "Administrador",
        ///           "apellido": "Sistema",
        ///           "email": "admin@germanbdprueba.com",
        ///           "username": "admin",
        ///           "estado": "Active",
        ///           "rol": "Admin",
        ///           "fechaCreacion": "2025-01-10T10:00:00"
        ///         }
        ///       ]
        ///     }
        /// </remarks>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult GetAll()
        {
            try
            {
                var usuarios = _usuarioService.ObtenerTodosUsuarios();

                var usuariosDTO = usuarios.Select(u => new UsuarioDTO
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Apellido = u.Apellido,
                    Email = u.Email,
                    Username = u.Username,
                    Estado = u.Estado,
                    Rol = u.Rol,
                    FechaCreacion = u.FechaCreacion
                }).ToList();

                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = $"Se encontraron {usuariosDTO.Count} usuarios.",
                    Data = usuariosDTO
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = $"Error al obtener usuarios: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        /// <returns>Estado de la conexión</returns>
        /// <response code="200">Conexión exitosa</response>
        /// <response code="500">Error de conexión</response>
        /// <remarks>
        /// Este endpoint es útil para verificar que la API puede conectarse
        /// correctamente a la base de datos MySQL.
        /// </remarks>
        [HttpGet("Test")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public IActionResult TestConnection()
        {
            try
            {
                var dbConnection = Data.DatabaseConnection.Instance;
                bool isConnected = dbConnection.TestConnection();

                if (isConnected)
                {
                    return Ok(new ApiResponse
                    {
                        Success = true,
                        Message = "Conexión a la base de datos exitosa."
                    });
                }
                else
                {
                    return StatusCode(500, new ApiResponse
                    {
                        Success = false,
                        Message = "No se pudo conectar a la base de datos."
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }
    }
}
