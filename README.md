# Tickets de soporte

Aplicación para crear tickets de soporte, listarlos y cambiar su estado.

- **Backend:** ASP.NET Core Web API + Entity Framework Core + SQL Server.
- **Frontend:** Angular.

## Repositorio

Proyecto oficial en GitHub: [Gero315/FirstProyect_AgentsIA](https://github.com/Gero315/FirstProyect_AgentsIA).

- Clonar por SSH: `git clone git@github.com:Gero315/FirstProyect_AgentsIA.git`
- Rama de trabajo: `main`
- Cada paso verificado se commitea y se sube a GitHub con `git push origin main`.

## Estado del proyecto

En construcción. Completados: **Paso 0 (entorno y estructura base)**, **Paso 1 (esqueleto del backend)**, **Paso 2 (modelo y base de datos)**, **Paso 3 (endpoints de tickets)**, **Paso 4 (pruebas del backend)**, **Paso 5 (base de Angular y listado)** y **Paso 6 (crear tickets desde Angular)**.

El recorrido paso a paso y su estado están en [`plan.md`](plan.md). Las reglas de trabajo y decisiones técnicas están en [`AGENTS.md`](AGENTS.md).

## Decisiones acordadas

- **Alcance del MVP:** tickets compartidos, sin inicio de sesión.
- **Campos del ticket:** título, descripción, estado, fecha de creación y fecha de actualización. Título y descripción deben contener al menos una letra.
- **Estados:** Nuevo, En progreso, Resuelto y Cerrado. En el MVP se puede cambiar a cualquier estado válido; el flujo estricto queda para más adelante.
- **API:** listar tickets, crear un ticket y cambiar el estado de un ticket. Un ticket nuevo siempre empieza en «Nuevo».
- **Base de datos:** SQL Server en Docker durante el desarrollo. La cadena de conexión no se guarda en el repositorio.
- **Frontend:** componentes standalone, signals, formularios reactivos y CSS simple. Sin router, NgRx ni Angular Material en el MVP.
- **Pruebas:** integración en el backend; compilación de producción y prueba manual guiada en el frontend.

## Estructura

```text
compose.yaml            SQL Server 2022 Developer en Docker
.env.example            Plantilla de variables locales (.env no se versiona)
plan.md                 Pasos del proyecto y su estado
AGENTS.md               Guía de trabajo para agentes
dotnet-tools.json       Herramienta local dotnet-ef
backend/
  Tickets.sln
  Tickets.Api/          API ASP.NET Core
    Controllers/        Controladores HTTP
    Data/               DbContext y migraciones de EF Core
    Domain/             Entidad Ticket y enum TicketStatus
    Dtos/               Contratos de entrada y salida de la API
  Tickets.Api.Tests/    Pruebas de integración con xUnit y base TicketsDb_Tests
frontend/               Aplicación Angular 21 (componentes standalone y signals)
  proxy.conf.json       Reenvía /api al backend en desarrollo
  src/app/
    models/ticket.ts    Modelo Ticket, CreateTicketRequest, estado y etiquetas en español
    services/ticket.service.ts  Llamadas HTTP, estado con signals y alta de tickets
    app.ts/.html/.css   Pantalla principal con formulario reactivo y listado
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

La base de datos, el backend, las pruebas y el frontend ya están documentados en las secciones siguientes. El orden de arranque completo se cierra en el Paso 8.

### Base de datos (SQL Server en Docker)

`compose.yaml` levanta SQL Server 2022 Developer en `localhost:1433`, con un volumen persistente llamado `sqlserver_data`. La contraseña local de `sa` vive en `.env`, que no se versiona; `.env.example` es la plantilla.

Desde la raíz del repositorio:

```bash
docker compose up -d      # arranca SQL Server (la primera vez descarga la imagen)
docker compose ps         # muestra el estado del contenedor
docker compose stop       # detiene el contenedor sin borrar datos
docker compose start      # lo vuelve a arrancar
docker compose down       # borra el contenedor y la red, pero conserva el volumen
```

No usar `docker compose down -v` salvo que se quiera borrar también la base de datos.

La API lee la cadena de conexión desde user-secrets (`ConnectionStrings:DefaultConnection`), fuera del repositorio. El formato es:

```text
Server=localhost,1433;Database=TicketsDb;User Id=sa;Password=<contraseña>;TrustServerCertificate=True;Encrypt=True
```

Las migraciones se aplican con:

```bash
dotnet ef database update --project backend/Tickets.Api
```

### Backend

Desde la raíz del repositorio:

```bash
dotnet run --project backend/Tickets.Api --launch-profile http
```

La API queda escuchando en `http://localhost:5080`:

- Salud: `http://localhost:5080/health`
- Swagger (solo en desarrollo): `http://localhost:5080/swagger`

El archivo [`backend/Tickets.Api/Tickets.Api.http`](backend/Tickets.Api/Tickets.Api.http) contiene peticiones de ejemplo (salud, listado, creación y cambio de estado) listas para ejecutar desde Rider/Visual Studio o la extensión **REST Client** de VS Code. El PATCH de ejemplo usa el id `1`; hay que cambiarlo por el id de un ticket existente, que se obtiene con el GET.

### Pruebas del backend

Las pruebas de integración están en `backend/Tickets.Api.Tests` (xUnit + `WebApplicationFactory`) y levantan la API real sobre una base separada, `TicketsDb_Tests`, en la misma instancia de SQL Server. La cadena se reutiliza de los user-secrets de la API (o de la variable `ConnectionStrings__DefaultConnection`); las pruebas solo cambian el nombre de la base y nunca tocan `TicketsDb`.

Con el contenedor de SQL Server en marcha:

```bash
dotnet test backend/Tickets.sln
```

La primera ejecución crea `TicketsDb_Tests` y aplica la migración inicial. La tabla de tickets se vacía antes y después de cada prueba, por lo que son independientes y repetibles. La suite cubre la salud de la API (`GET /health`), crear, listar y cambiar estado, además de las validaciones (título/descripción) y el ticket inexistente (404).

### Frontend (Angular)

Con SQL Server y la API en marcha, en otra terminal:

```bash
cd frontend
npm install --legacy-peer-deps   # solo la primera vez
npm start                        # http://localhost:4200
```

`npm install --legacy-peer-deps` evita un fallo de resolución de peers de npm 10.9.4 con Angular 21/Vitest.

El servidor de desarrollo reenvía `/api` a `http://localhost:5080` mediante `frontend/proxy.conf.json`, así que no hace falta configurar CORS. La pantalla pide `GET /api/tickets` al abrirse y muestra carga, lista vacía, error con botón «Reintentar» o el listado real con estados en español. El formulario «Nuevo ticket» valida título (obligatorio, hasta 120 caracteres) y descripción (obligatoria, hasta 2000 caracteres), exige al menos una letra en ambos campos, muestra los errores por campo y de envío, deshabilita «Crear ticket» mientras guarda y agrega el ticket creado al inicio de la lista sin recargar.

Para compilar producción desde `frontend/`: `npm run build`.
