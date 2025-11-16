-- ============================================
-- Script de Configuración MySQL
-- Torneo eSports
-- ============================================

-- 1. Verificar usuario root
SELECT User, Host, plugin FROM mysql.user WHERE User = 'root';

-- 2. Cambiar el método de autenticación a mysql_native_password
-- (Esto soluciona el problema de "Access denied")
ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY 'curso';
FLUSH PRIVILEGES;

-- 3. Verificar que el cambio se aplicó
SELECT User, Host, plugin FROM mysql.user WHERE User = 'root';

-- 4. (Opcional) Crear un usuario específico para la aplicación
-- Esto es más seguro que usar root en producción
CREATE USER IF NOT EXISTS 'esports_admin'@'localhost' IDENTIFIED BY 'curso';
GRANT ALL PRIVILEGES ON torneo_esports.* TO 'esports_admin'@'localhost';
FLUSH PRIVILEGES;

-- 5. Verificar permisos
SHOW GRANTS FOR 'root'@'localhost';
-- SHOW GRANTS FOR 'esports_admin'@'localhost'; -- Descomenta si creaste el usuario

-- 6. Verificar conexión
SELECT 'Conexión exitosa! MySQL está listo para usar.' AS Mensaje;
