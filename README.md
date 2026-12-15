# Manaos.WebApi

API de gestión de stock y operaciones de Manaos (ASP.NET Core + Entity Framework Core + SQL Server).

## Requisitos

- .NET 10 SDK
- SQL Server (por ejemplo SQL Server Express)
- Herramienta `dotnet-ef`:

```bash
dotnet tool install --global dotnet-ef
```

## Cómo ejecutar

1. Cambiar la cadena `DefaultConnection` en `Manaos.WebApi/appsettings.json` para que apunte a tu SQL Server.

2. Crear la base de datos aplicando las migraciones:

```bash
dotnet ef database update --project Manaos.WebApi
```

3. Levantar la API:

```bash
dotnet run --project Manaos.WebApi --launch-profile https
```

   Swagger queda disponible en `https://localhost:5001/swagger`.

4. Iniciar sesión con `POST api/Auth/login` (por ejemplo con el administrador, ver abajo) y pegar el token en el botón **Authorize** de Swagger.

## Usuarios y roles

Todo se maneja con los managers nativos de ASP.NET Core Identity: `UserManager<User>` y `RoleManager<Role>`.

- Al iniciar, la API crea los roles **Administrador** y **Operador** si no existen, y el usuario administrador configurado en `UsuarioAdministrador` de `appsettings.json`:
  - Email: `admin@manaos.com`
  - Contraseña: `Admin123!`
- Los usuarios que ya existían sin rol pasan a **Operador**.
- El registro público (`POST api/Auth/Register`) crea siempre usuarios **Operador**.
- El login devuelve los roles del usuario (`roles`) y los incluye en el token. Un usuario bloqueado no puede iniciar sesión.
- Los endpoints de `api/Usuarios` (alta, baja, modificación, listado, cambio de contraseña, bloqueo y desbloqueo) y `api/Roles` (alta, baja, modificación y listado) requieren el rol **Administrador**.
- Protecciones: el rol Administrador no se puede renombrar ni eliminar; un rol con usuarios no se puede eliminar; el administrador logueado no puede eliminarse, bloquearse ni quitarse el rol, y tampoco se puede hacer con el último administrador.
- Los mensajes de error de Identity se devuelven en español.

## Frontend

El frontend (Quasar) está en [Manaos.FrontEnd](https://github.com/FacundoCandermo/Manaos.FrontEnd).
