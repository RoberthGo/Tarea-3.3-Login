using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GermanBDPrueba.Frontend.Models;

namespace GermanBDPrueba.Frontend.Services
{
    /// <summary>
    /// Servicio para consumir la API REST de usuarios
    /// </summary>
    public class ApiClientService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:5197/api/Usuarios";

        public ApiClientService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        /// <summary>
        /// Autentica un usuario contra la API
        /// </summary>
        public async Task<(bool success, UsuarioDTO? usuario, string message)> LoginAsync(string username, string password)
        {
            try
            {
                var request = new LoginRequest
                {
                    Username = username,
                    Password = password
                };

                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/Login", request);

                if (response.IsSuccessStatusCode)
                {
                    var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    
                    if (loginResponse != null && loginResponse.Success)
                    {
                        return (true, loginResponse.Usuario, loginResponse.Message);
                    }
                    else
                    {
                        return (false, null, loginResponse?.Message ?? "Error desconocido");
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return (false, null, "Usuario o contraseña incorrectos.");
                }
                else
                {
                    return (false, null, $"Error en la solicitud: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                return (false, null, $"Error de conexión con la API: {ex.Message}. Asegúrate de que la API esté ejecutándose en {_baseUrl}");
            }
            catch (Exception ex)
            {
                return (false, null, $"Error inesperado: {ex.Message}");
            }
        }

        /// <summary>
        /// Registra un nuevo usuario a través de la API
        /// </summary>
        public async Task<(bool success, string message)> RegisterAsync(string nombre, string apellido, string email, string username, string password)
        {
            try
            {
                var request = new RegisterRequest
                {
                    Nombre = nombre,
                    Apellido = apellido,
                    Email = email,
                    Username = username,
                    Password = password
                };

                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/Register", request);

                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>();

                if (apiResponse != null)
                {
                    return (apiResponse.Success, apiResponse.Message);
                }
                else
                {
                    return (false, "Error al procesar la respuesta del servidor.");
                }
            }
            catch (HttpRequestException ex)
            {
                return (false, $"Error de conexión con la API: {ex.Message}. Asegúrate de que la API esté ejecutándose en {_baseUrl}");
            }
            catch (Exception ex)
            {
                return (false, $"Error inesperado: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene la lista de todos los usuarios desde la API
        /// </summary>
        public async Task<List<UsuarioDTO>> GetAllUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);

                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>();

                    if (apiResponse != null && apiResponse.Success && apiResponse.Data != null)
                    {
                        // Deserializar la propiedad Data como lista de UsuarioDTO
                        var jsonData = JsonSerializer.Serialize(apiResponse.Data);
                        var usuarios = JsonSerializer.Deserialize<List<UsuarioDTO>>(jsonData, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        return usuarios ?? new List<UsuarioDTO>();
                    }
                }

                return new List<UsuarioDTO>();
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Error de conexión con la API: {ex.Message}. Asegúrate de que la API esté ejecutándose en {_baseUrl}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios: {ex.Message}");
            }
        }

        /// <summary>
        /// Prueba la conexión con la API
        /// </summary>
        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/Test");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
