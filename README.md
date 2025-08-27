# Contacto Fotografia

Sitio web en ASP.NET Core 8 (Razor Pages) para ver, filtrar y pedir fotos de partidos de fútbol.

## Funcionalidades
- Registro e inicio de sesión (correo, nombre y apellido)
- Perfiles de jugador (múltiples categorías, equipos y número de camiseta)
- Catálogo de fotos con filtros por categoría, equipo y fecha
- Carrito de compras y pedido
- Estilo en turquesa y blanco

## Tech
- .NET 8, Razor Pages
- Entity Framework Core + SQLite
- Bootstrap 5

## Ejecución local
1. Instala .NET 8 SDK.
2. Desde la carpeta del proyecto:
   ```bash
   dotnet restore
   dotnet ef database update
   dotnet run
   ```
3. Abre `http://localhost:5010` (o el puerto mostrado).

## Publicación
- Base de datos SQLite (`app.db`) ignorada por git por defecto.
- Para publicar en GitHub, configura `GITHUB_TOKEN` o `GH_TOKEN` y crea el repo:
   ```bash
   export GITHUB_TOKEN=YOUR_TOKEN
   ```