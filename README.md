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

4. Crear un usuario con `POST api/Auth/Register`, iniciar sesión con `POST api/Auth/login` y pegar el token en el botón **Authorize** de Swagger.

## Frontend

El frontend (Quasar) está en [Manaos.FrontEnd](https://github.com/FacundoCandermo/Manaos.FrontEnd).
