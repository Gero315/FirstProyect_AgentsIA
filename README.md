# Tickets de soporte

Aplicación para crear tickets de soporte, listarlos y cambiar su estado.

- **Backend:** ASP.NET Core Web API + Entity Framework Core + SQL Server.
- **Frontend:** Angular.

## Estado del proyecto

En construcción. Completados: **Paso 0 (entorno y estructura base)** y **Paso 1 (esqueleto del backend)**.

## Decisiones acordadas

- **Alcance del MVP:** tickets compartidos, sin inicio de sesión.
- **Campos del ticket:** título, descripción, estado, fecha de creación y fecha de actualización.
- **Estados:** Nuevo, En progreso, Resuelto y Cerrado. En el MVP se puede cambiar a cualquier estado válido; el flujo estricto queda para más adelante.
- **API:** listar tickets, crear un ticket y cambiar el estado de un ticket. Un ticket nuevo siempre empieza en «Nuevo».
- **Base de datos:** SQL Server en Docker durante el desarrollo. La cadena de conexión no se guarda en el repositorio.
- **Frontend:** componentes standalone, signals, formularios reactivos y CSS simple. Sin router, NgRx ni Angular Material en el MVP.
- **Pruebas:** integración en el backend; compilación de producción y prueba manual guiada en el frontend.

## Estructura

```text
backend/
  Tickets.sln
  Tickets.Api/          API ASP.NET Core
frontend/               aplicación Angular (se crea en el Paso 5)
```

La estructura se completa en los pasos siguientes.

## Entorno de desarrollo

Verificado el 28/12/2026 en Ubuntu 24.04:

- .NET SDK 10.0.405 (LTS), instalado en `~/.dotnet`
- Node.js 22.22.0 y npm 10.9.4
- Docker 29.1.3 y Docker Compose 2.40.3
- Git 2.43.0

Si `docker` pide permisos de administrador, hay que cerrar sesión y volver a entrar para que se aplique la pertenencia al grupo `docker`. Mientras tanto se puede usar `sg docker -c '...'`.

## Cómo ejecutar la aplicación

Pendiente: el orden de arranque completo (base de datos, backend y frontend) se documenta a medida que avanzan los pasos.

### Backend

Desde la raíz del repositorio:

```bash
dotnet run --project backend/Tickets.Api --launch-profile http
```

La API queda escuchando en `http://localhost:5080`:

- Salud: `http://localhost:5080/health`
- Swagger (solo en desarrollo): `http://localhost:5080/swagger`
