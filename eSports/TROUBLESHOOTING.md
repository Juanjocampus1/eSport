# ?? Solución Rápida - Error de Conexión MySQL

## Error Actual
```
Access denied for user 'root'@'localhost' (using password: YES)
```

## Causa
La contraseña configurada en `appsettings.json` no coincide con la contraseña real de MySQL.

---

## ? Soluciones (Elige UNA)

### Opción 1: Cambiar la contraseña en la configuración (RECOMENDADO)

1. Abre `appsettings.json`
2. Cambia la contraseña en la cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=torneo_esports;User=root;Password=TU_PASSWORD_REAL;"
  }
}
```

**Reemplaza `TU_PASSWORD_REAL`** con tu contraseña actual de MySQL.

### Opción 2: Cambiar la contraseña de MySQL

Ejecuta estos comandos en MySQL Workbench o terminal:

```sql
ALTER USER 'root'@'localhost' IDENTIFIED BY 'curso';
FLUSH PRIVILEGES;
```

### Opción 3: Usar usuario sin contraseña (Solo desarrollo local)

En `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=torneo_esports;User=root;Password=;"
  }
}
```

**Nota**: Deja `Password=;` vacío si tu MySQL no tiene contraseña.

---

## ?? ¿Cómo saber cuál es tu contraseña?

### Método 1: Probar contraseñas comunes
Prueba estas contraseñas en orden:
1. (vacía) - `Password=;`
2. `root` - `Password=root;`
3. `curso` - `Password=curso;` (ya probada)
4. `password` - `Password=password;`
5. `admin` - `Password=admin;`

### Método 2: Restablecer la contraseña de MySQL

**Windows:**
```cmd
# Detener MySQL
net stop MySQL80

# Iniciar MySQL sin autenticación
mysqld --skip-grant-tables

# En otra terminal
mysql -u root
```

```sql
USE mysql;
ALTER USER 'root'@'localhost' IDENTIFIED BY 'curso';
FLUSH PRIVILEGES;
EXIT;
```

**Linux/macOS:**
```bash
sudo systemctl stop mysql
sudo mysqld_safe --skip-grant-tables &
mysql -u root
```

```sql
USE mysql;
ALTER USER 'root'@'localhost' IDENTIFIED BY 'curso';
FLUSH PRIVILEGES;
EXIT;
```

---

## ?? Pasos Rápidos (2 minutos)

1. **Abre MySQL Workbench** o tu cliente MySQL
2. **Conéctate** con tu contraseña actual
3. Si te conectas, esa es tu contraseña ? Úsala en `appsettings.json`
4. Si no te conectas, cambia la contraseña a `curso` usando los comandos SQL arriba

---

## ? Después de Corregir

1. **Guarda** `appsettings.json`
2. **Detén** la aplicación (Ctrl+C)
3. **Ejecuta** de nuevo: `dotnet run`
4. Verás el mensaje: **"Base de datos creada exitosamente con datos de prueba"**

---

## ?? ¿Aún tienes problemas?

### Verifica el puerto de MySQL

Puede que MySQL esté usando un puerto diferente:

```bash
# Windows
netstat -an | findstr 3306

# Linux/macOS
sudo netstat -tlnp | grep mysql
```

Si MySQL usa otro puerto (ej: 3307), actualiza `appsettings.json`:

```json
"DefaultConnection": "Server=localhost;Port=3307;Database=torneo_esports;User=root;Password=curso;"
```

### Verifica que MySQL esté corriendo

**Windows:**
```cmd
net start MySQL80
```

**Linux:**
```bash
sudo systemctl start mysql
sudo systemctl status mysql
```

**macOS:**
```bash
brew services start mysql
```

---

## ?? Configuración Final Recomendada

**appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=torneo_esports;User=root;Password=curso;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

## ? Confirmación de Éxito

Cuando funcione correctamente, verás en la consola:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7xxx
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5xxx
Base de datos creada exitosamente con datos de prueba.
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

Luego abre tu navegador en `https://localhost:7xxx` y verás la aplicación funcionando! ??

---

**¿Necesitas más ayuda?** 
- Revisa `MYSQL_SETUP.md` para guía completa de MySQL
- Revisa `README.md` para documentación del proyecto
