# Ecommerce-backend

Breve backend para una ecommerce construido con clean architecture, usando .NET 8, Entity Framework Core y JWT para autenticación.

**Tecnologías principales**
- **Framework:** .NET 8 (ASP.NET Core Web API)
- **ORM:** Entity Framework Core
- **Autenticación:** JWT (Bearer)
- **Validación:** FluentValidation
- **Documentación:** Swagger (Swashbuckle)

**Estructura del proyecto**
- `src/MiApp.Application` — Lógica de aplicación, DTOs, interfaces y validadores.
- `src/MiApp.Domain` — Entidades, excepciones y reglas de dominio.
- `src/MiApp.Infrastructure` — Implementaciones de persistencia, proveedores (JWT, hashing), EF Core migrations.
- `src/MiApp.WebApi` — Punto de entrada (API), middlewares y configuración de Swagger.

**Requisitos**
- .NET SDK 8.0 o superior
- (Opcional) `dotnet-ef` si quieres aplicar migraciones desde la CLI: `dotnet tool install --global dotnet-ef`

**Configuración**
Antes de ejecutar la aplicación, añade o actualiza las siguientes configuraciones en `appsettings.Development.json` o `appsettings.json`:

```json
{
	"ConnectionStrings": {
		"Default": "Server=(localdb)\\mssqllocaldb;Database=MiAppDb;Trusted_Connection=True;"
	},
	"JwtSettings": {
		"Key": "TuSecretoMuyLargoAqui",
		"Issuer": "MiApp",
		"Audience": "MiAppUsers",
		"ExpirationHours": "24"
	}
}
```

Reemplaza la `ConnectionStrings:Default` por la cadena de conexión a tu base de datos y `JwtSettings:Key` por una clave segura.

**Instalación y ejecución (local)**
1. Restaurar paquetes:

```
dotnet restore
```

2. (Opcional) Aplicar migraciones y crear la base de datos:

```
dotnet ef database update --project src/MiApp.Infrastructure --startup-project src/MiApp.WebApi
```

3. Ejecutar la API:

```
dotnet run --project src/MiApp.WebApi
```

La API incluye Swagger; por defecto estará disponible en `https://localhost:{puerto}/swagger` cuando la app esté en ejecución.

**Notas sobre migraciones**
- Las migraciones se encuentran en `src/MiApp.Infrastructure/Migrations`.
- Usa la opción `--project` para apuntar al proyecto de infraestructura y `--startup-project` al proyecto WebApi si ejecutas comandos EF desde la raíz.

**Contribuir**
- Fork y PR: por favor abre un pull request explicando el cambio.
- Sigue la convención de código y agrega migraciones cuando haya cambios en los modelos.

---
