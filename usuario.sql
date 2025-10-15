-- =============================================
-- Base de Datos: GermanBDPrueba
-- Descripción: Sistema de Gestión de Usuarios
-- =============================================

-- Crear la base de datos
CREATE DATABASE IF NOT EXISTS GermanBDPrueba;
USE GermanBDPrueba;

-- Tabla de Usuarios
CREATE TABLE IF NOT EXISTS usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    apellido VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    estado VARCHAR(20) DEFAULT 'Active',
    rol VARCHAR(20) DEFAULT 'Learner',
    fecha_creacion DATETIME DEFAULT CURRENT_TIMESTAMP,
    fecha_actualizacion DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_username (username),
    INDEX idx_email (email),
    INDEX idx_estado (estado)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insertar usuario de prueba (admin/admin)
-- Nota: En producción, las contraseñas deben estar hasheadas con SHA1 o SHA256
INSERT INTO usuarios (nombre, apellido, email, username, password_hash, estado, rol) VALUES
('Administrador', 'Sistema', 'admin@germanbdprueba.com', 'admin', SHA2('admin', 256), 'Active', 'Admin'),
('Usuario', 'Demo', 'demo@germanbdprueba.com', 'demo', SHA2('demo123', 256), 'Active', 'Learner');

-- Vista para reportes de usuarios (como se muestra en el enunciado)
CREATE VIEW vw_reporte_usuarios AS
SELECT 
    id AS 'USER ID',
    nombre AS 'FIRST NAME',
    apellido AS 'LAST NAME',
    email AS 'EMAIL ADDRESS',
    estado AS 'USER STATUS',
    rol AS 'ROLE',
    DATE_FORMAT(fecha_creacion, '%m/%d/%Y') AS 'CREATED DATE'
FROM usuarios
ORDER BY fecha_creacion DESC;

-- Procedimiento almacenado para registrar usuarios
DELIMITER //
CREATE PROCEDURE sp_registrar_usuario(
    IN p_nombre VARCHAR(100),
    IN p_apellido VARCHAR(100),
    IN p_email VARCHAR(150),
    IN p_username VARCHAR(50),
    IN p_password VARCHAR(255),
    OUT p_resultado INT
)
BEGIN
    DECLARE v_username_exists INT;
    DECLARE v_email_exists INT;
    
    -- Verificar si el username ya existe
    SELECT COUNT(*) INTO v_username_exists 
    FROM usuarios 
    WHERE username = p_username;
    
    -- Verificar si el email ya existe
    SELECT COUNT(*) INTO v_email_exists 
    FROM usuarios 
    WHERE email = p_email;
    
    IF v_username_exists > 0 THEN
        SET p_resultado = -1; -- Username ya existe
    ELSEIF v_email_exists > 0 THEN
        SET p_resultado = -2; -- Email ya existe
    ELSE
        -- Insertar nuevo usuario con contraseña hasheada
        INSERT INTO usuarios (nombre, apellido, email, username, password_hash)
        VALUES (p_nombre, p_apellido, p_email, p_username, SHA2(p_password, 256));
        
        SET p_resultado = 1; -- Éxito
    END IF;
END //
DELIMITER ;

-- Procedimiento almacenado para autenticar usuarios
DELIMITER //
CREATE PROCEDURE sp_autenticar_usuario(
    IN p_username VARCHAR(50),
    IN p_password VARCHAR(255),
    OUT p_resultado INT,
    OUT p_nombre VARCHAR(100),
    OUT p_apellido VARCHAR(100)
)
BEGIN
    DECLARE v_password_hash VARCHAR(255);
    
    -- Obtener el hash de la contraseña almacenada
    SELECT password_hash, nombre, apellido 
    INTO v_password_hash, p_nombre, p_apellido
    FROM usuarios 
    WHERE username = p_username AND estado = 'Active'
    LIMIT 1;
    
    -- Verificar si se encontró el usuario y la contraseña coincide
    IF v_password_hash IS NOT NULL AND v_password_hash = SHA2(p_password, 256) THEN
        SET p_resultado = 1; -- Autenticación exitosa
    ELSE
        SET p_resultado = 0; -- Credenciales incorrectas
        SET p_nombre = NULL;
        SET p_apellido = NULL;
    END IF;
END //
DELIMITER ;

-- Procedimiento almacenado para listar todos los usuarios
DELIMITER //
CREATE PROCEDURE sp_listar_usuarios()
BEGIN
    SELECT 
        id,
        nombre,
        apellido,
        email,
        username,
        estado,
        rol,
        fecha_creacion
    FROM usuarios
    ORDER BY fecha_creacion DESC;
END //
DELIMITER ;
