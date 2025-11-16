# ?? Configuración de MySQL para Torneo eSports

## Instalación de MySQL

### Windows
1. Descarga MySQL Installer desde [mysql.com](https://dev.mysql.com/downloads/installer/)
2. Ejecuta el instalador y selecciona "MySQL Server"
3. Durante la instalación, configura la contraseña del usuario root
4. Completa la instalación

### Linux (Ubuntu/Debian)
```bash
sudo apt update
sudo apt install mysql-server
sudo mysql_secure_installation
```

### macOS
```bash
brew install mysql
brew services start mysql
mysql_secure_installation
```

## Configuración Inicial

### 1. Iniciar Sesión en MySQL
```bash
mysql -u root -p
```

### 2. Crear Usuario (Opcional)
```sql
CREATE USER 'esports_user'@'localhost' IDENTIFIED BY 'esports_password';
GRANT ALL PRIVILEGES ON torneo_esports.* TO 'esports_user'@'localhost';
FLUSH PRIVILEGES;
```

### 3. Verificar Configuración
```sql
SELECT User, Host FROM mysql.user;
SHOW DATABASES;
```

## Configuración en la Aplicación

### Opción 1: Usuario Root
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=torneo_esports;User=root;Password=tu_password_root;"
  }
}
```

### Opción 2: Usuario Personalizado
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=torneo_esports;User=esports_user;Password=esports_password;"
  }
}
```

### Opción 3: Puerto Personalizado
Si MySQL usa un puerto diferente:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3307;Database=torneo_esports;User=root;Password=tu_password;"
  }
}
```

## Comandos Útiles MySQL

### Verificar si MySQL está corriendo
```bash
# Windows
services.msc
# Buscar "MySQL80"

# Linux/macOS
sudo systemctl status mysql
# o
brew services list
```

### Iniciar/Detener MySQL
```bash
# Windows
net start MySQL80
net stop MySQL80

# Linux
sudo systemctl start mysql
sudo systemctl stop mysql

# macOS
brew services start mysql
brew services stop mysql
```

### Consultar la Base de Datos
```sql
USE torneo_esports;
SHOW TABLES;
SELECT COUNT(*) FROM jugador;
SELECT COUNT(*) FROM partida;
```

### Ver Datos
```sql
-- Ver todos los jugadores
SELECT * FROM jugador;

-- Ver todas las partidas
SELECT * FROM partida;

-- Ver partidas con información del jugador
SELECT 
    p.id_partida,
    j.nickname,
    p.fecha_partida,
    p.mapa,
    p.puntuacion
FROM partida p
INNER JOIN jugador j ON p.id_jugador = j.id_jugador;
```

### Backup de la Base de Datos
```bash
# Exportar
mysqldump -u root -p torneo_esports > backup_torneo_esports.sql

# Importar
mysql -u root -p torneo_esports < backup_torneo_esports.sql
```

## Solución de Problemas

### Error: "Access denied for user"
**Solución**: Verifica usuario y contraseña en `appsettings.json`

### Error: "Unknown database 'torneo_esports'"
**Solución**: La aplicación crea automáticamente la BD. Asegúrate de que el usuario tenga permisos.

### Error: "Unable to connect to any of the specified MySQL hosts"
**Solución**: 
1. Verifica que MySQL esté corriendo
2. Verifica el puerto en la cadena de conexión
3. Verifica el firewall

### Error: "The server requested authentication method unknown to the client"
**Solución**: Cambia el método de autenticación en MySQL
```sql
ALTER USER 'root'@'localhost' IDENTIFIED WITH mysql_native_password BY 'tu_password';
FLUSH PRIVILEGES;
```

## Modo de Desarrollo vs Producción

### Desarrollo (Actual)
- La BD se **ELIMINA y RECREA** cada vez que se inicia la aplicación
- Incluye datos de prueba automáticamente
- Ubicación del código: `Program.cs`
```csharp
await context.Database.EnsureDeletedAsync();
await context.Database.EnsureCreatedAsync();
```

### Producción (Modificar)
Para mantener los datos entre reinicios, modifica `Program.cs`:
```csharp
// Comentar o eliminar esta línea:
// await context.Database.EnsureDeletedAsync();

// Mantener solo:
await context.Database.EnsureCreatedAsync();
```

## Usar Migraciones (Recomendado para Producción)

### 1. Instalar herramientas EF
```bash
dotnet tool install --global dotnet-ef
```

### 2. Crear migración inicial
```bash
cd eSports
dotnet ef migrations add InitialCreate
```

### 3. Aplicar migración
```bash
dotnet ef database update
```

### 4. Modificar Program.cs
Reemplaza:
```csharp
await context.Database.EnsureDeletedAsync();
await context.Database.EnsureCreatedAsync();
```

Con:
```csharp
await context.Database.MigrateAsync();
```

## Información Adicional

### Versiones Compatibles
- MySQL: 5.7, 8.0, 8.1
- MariaDB: 10.3+

### Puerto por Defecto
- MySQL: 3306
- MariaDB: 3306

### Herramientas Recomendadas
- **MySQL Workbench**: GUI oficial de MySQL
- **phpMyAdmin**: Interfaz web
- **DBeaver**: Cliente universal de bases de datos
- **HeidiSQL**: Cliente ligero para Windows

### Links Útiles
- [MySQL Downloads](https://dev.mysql.com/downloads/)
- [MySQL Documentation](https://dev.mysql.com/doc/)
- [Pomelo EF Core Provider](https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql)
