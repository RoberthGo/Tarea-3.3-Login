# 🔐 GermanBDPrueba - Sistema de Gestión de Usuarios

Sistema de gestión de usuarios con arquitectura cliente-servidor desarrollado en C# .NET 8.

## 📋 Descripción

Aplicación que permite:
- ✅ Registro de nuevos usuarios
- ✅ Inicio de sesión con autenticación
- ✅ Visualización de usuarios registrados
- ✅ Arquitectura REST API + Windows Forms

## 🏗️ Arquitectura

```
┌─────────────────────┐         HTTP/JSON         ┌──────────────────────┐
│   Windows Forms     │ ◄──────────────────────► │    ASP.NET API       │
│     (Frontend)      │                           │     (Backend)        │
└─────────────────────┘                           └──────────┬───────────┘
                                                              │
                                                              ▼
                                                   ┌──────────────────┐
                                                   │   MySQL Database │
                                                   └──────────────────┘
```

**Frontend (Windows Forms):**
- `Login.cs` - Formulario de inicio de sesión
- `registerUser.cs` - Formulario de registro
- `UsuariosListForm.cs` - Lista de usuarios
- `ApiClientService.cs` - Cliente HTTP para consumir API

**Backend (API REST):**
- `UsuariosController.cs` - Endpoints REST
- `UsuarioService.cs` - Lógica de negocio
- `DatabaseConnection.cs` - Conexión MySQL

## ⚙️ Requisitos

- .NET 8.0 SDK
- Visual Studio 2022
- MySQL Server 8.0+ (Por defecto no utiliza el 3306)

## 🚀 Instalación

### 1. Base de Datos

Ejecuta el script `usuario.sql` en MySQL:

```bash
mysql -u root -p < usuario.sql
```

O impórtalo desde phpMyAdmin.

### 2. Configurar Conexión

Edita `usersLoginApi/Data/DatabaseConnection.cs`:

```csharp
_connectionString = "Server=localhost;Port=3306;Database=GermanBDPrueba;User Id=root;Password=TU_PASSWORD;SslMode=None;";
```

### 3. Ejecutar API

```bash
cd usersLoginApi
dotnet run
```

API disponible en: `http://localhost:5197`
Swagger UI: `http://localhost:5197/swagger`

### 4. Ejecutar Frontend

```bash
cd GermanBDPrueba
dotnet run
```

O presiona **F5** en Visual Studio.

## 📝 Endpoints de la API

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| POST | `/api/Usuarios/Login` | Autenticar usuario |
| POST | `/api/Usuarios/Register` | Registrar nuevo usuario |
| GET | `/api/Usuarios` | Listar todos los usuarios |
| GET | `/api/Usuarios/Test` | Probar conexión a BD |

## 👤 Usuarios de Prueba

| Usuario | Contraseña | Rol |
|---------|-----------|-----|
| admin | admin | Admin |
| demo | demo123 | Learner |

## 🔒 Seguridad

- Contraseñas encriptadas con **SHA256**
- Validación de entrada en frontend y backend
- Prevención de inyección SQL con parámetros
- CORS configurado en la API

## 🗄️ Base de Datos

**Tabla:** `usuarios`

- `id` - INT (Primary Key)
- `nombre` - VARCHAR(100)
- `apellido` - VARCHAR(100)
- `email` - VARCHAR(150) (Único)
- `username` - VARCHAR(50) (Único)
- `password_hash` - VARCHAR(255)
- `estado` - VARCHAR(20) (Active/Inactive)
- `rol` - VARCHAR(20) (Admin/Learner)
- `fecha_creacion` - DATETIME

## 🛠️ Tecnologías

- **.NET 8.0** - Framework
- **Windows Forms** - UI del Frontend
- **ASP.NET Core** - API REST
- **MySQL** - Base de datos
- **Swagger** - Documentación de API
- **HttpClient** - Consumo de API

## 📁 Estructura del Proyecto

```
GermanBDPrueba/                    # Frontend
├── Frontend/
│   ├── Models/ApiDTOs.cs         # DTOs
│   ├── Services/ApiClientService.cs  # Cliente HTTP
│   └── UsuariosListForm.cs       # Lista de usuarios
├── Login.cs                       # Login
├── registerUser.cs                # Registro
└── Program.cs

usersLoginApi/                     # Backend
├── Controllers/UsuariosController.cs  # API REST
├── Models/
│   ├── Usuario.cs
│   └── DTOs/UserDTOs.cs
├── Services/UsuarioService.cs     # Lógica de negocio
├── Data/DatabaseConnection.cs     # Conexión MySQL
└── Program.cs
```

## 🔧 Solución de Problemas

### API no inicia
```bash
# Detener procesos en el puerto 5197
netstat -ano | findstr :5197
taskkill /PID <PID> /F
```

### Error de conexión MySQL
- Verifica que MySQL esté ejecutándose
- Confirma usuario y contraseña en `DatabaseConnection.cs`
- Verifica que el puerto sea correcto

### Frontend no conecta con API
- Verifica que la API esté ejecutándose en `http://localhost:5197`
- Abre `http://localhost:5197/swagger` para confirmar

## 📄 Licencia

Proyecto educativo para práctica de desarrollo en .NET 8.

## 👨‍💻 Autor

Desarrollado como ejercicio de arquitectura cliente-servidor con .NET 8.
