# Guía para agentes

Este archivo explica cómo trabajar en este repositorio. Leelo completo antes de hacer cambios.

## Objetivo y forma de trabajo

- El objetivo principal es que el usuario aprenda a trabajar con agentes. La aplicación es el medio, no el fin.
- El usuario tiene poca experiencia en Angular. Explicar los conceptos con claridad, sin darlos por sabidos y sin abrumar con teoría.
- Responder en español. La interfaz y la documentación van en español; los identificadores del código van en inglés.
- Trabajar de a un paso por vez siguiendo `plan.md`. No adelantar tareas de pasos posteriores sin pedirlo.
- Antes de modificar archivos, indicar brevemente el objetivo, qué se va a tocar y cómo se va a verificar.
- Al terminar un paso, entregar: qué cambió, resultado de las verificaciones, cómo probarlo el usuario, concepto aprendido y commit realizado y subido a GitHub.
- No avanzar al paso siguiente sin la confirmación del usuario.
- Verificar ejecutando, no solo leyendo código. No afirmar que algo funciona sin evidencia.
- Si algo falla, mostrar el error relevante y explicarlo antes de seguir.
- Al cerrar un paso, marcar `[x]` en `plan.md`, actualizar la sección «Estado actual» de este archivo y subir el commit a GitHub con `git push origin main`.

## Cuidado del contexto y comandos ruidosos

- Ejecutar comandos ruidosos en modo silencioso: `--nologo -v q` o `--verbosity quiet` en .NET, filtros y `--tail` en Docker, salidas HTTP resumidas.
- Redirigir salidas largas (descargas de Docker, migraciones, compilaciones) a archivos en `/tmp/opencode/` y mostrar solo el código de salida, el resumen o las últimas líneas relevantes.
- Ante un error, ampliar únicamente la parte necesaria; no volcar logs completos.
- No imprimir archivos generados extensos ni migraciones completas si alcanza con revisar partes puntuales.
- Nunca ocultar errores ni secretos: si un comando falla, mostrar la porción relevante del log.

## Seguridad y secretos

- Las contraseñas y cadenas de conexión no se commitean, no se imprimen en la salida y no se muestran en resúmenes.
- La contraseña local de SQL Server vive en `.env` (ignorado por Git); `.env.example` solo tiene un placeholder.
- La cadena de conexión de la API vive en user-secrets de .NET, fuera del repositorio.
- No ejecutar `docker compose down -v` sin autorización explícita: borra el volumen y las bases.
- Los secretos reales no se pegan en el chat.

## Entorno

Verificado el 28/12/2026 en Ubuntu 24.04:

- .NET SDK 10.0.405 (LTS), instalado en `/home/german/.dotnet`. Si `dotnet` no está en el `PATH` del shell de herramientas, usar `/home/german/.dotnet/dotnet` o exportar `PATH="$HOME/.dotnet:$PATH"`.
- Node.js 22.22.0 y npm 10.9.4; Angular CLI 21.2.34 vía `npx @angular/cli`.
  - Con npm 10.9.4, `npm install` falla al resolver peers de Angular 21/Vitest (`Cannot read properties of null (reading 'edgesOut')`). En `frontend/` usar `npm install --legacy-peer-deps` (el `package-lock.json` queda versionado).
- Docker 29.1.3 y Docker Compose 2.40.3, instalados desde los repositorios oficiales de Ubuntu.
- El usuario `german` pertenece al grupo `docker`. Si la sesión no se reinició después de agregarlo, usar `sg docker -c '...'` para los comandos de Docker.
- La raíz del proyecto tiene espacios en la ruta: citar las rutas en los comandos.
- `apt update` puede fallar por repositorios de terceros (por ejemplo, VSCodium sin clave). No modificarlos sin permiso; si hiciera falta instalar algo con apt, usar solo las fuentes oficiales de Ubuntu en un directorio aislado.
- Git: usuario `German`, correo `53455140+Gero315@users.noreply.github.com` (noreply de GitHub). Remoto `origin`: `git@github.com:Gero315/FirstProyect_AgentsIA.git`. Autenticación con GitHub por clave SSH (`~/.ssh/id_ed25519`).

## Arquitectura y estructura

```text
compose.yaml                 SQL Server en Docker
.env.example / .env          Variables locales de Docker (.env no se commitea)
plan.md                      Pasos con estado [x] / [ ]
AGENTS.md                    Esta guía
dotnet-tools.json            Herramienta local dotnet-ef
backend/
  Tickets.sln
  Tickets.Api/               ASP.NET Core Web API (.NET 10)
    Controllers/             Controladores
    Data/                    DbContext y migraciones
    Domain/                  Entidades y enums
    Dtos/                    Contratos de entrada y salida de la API
  Tickets.Api.Tests/         Pruebas de integración (xUnit + WebApplicationFactory)
frontend/                    Angular 21 (componentes standalone, signals)
  proxy.conf.json            Reenvía /api a http://localhost:5080 en desarrollo
  src/app/
    models/ticket.ts         Interface Ticket, CreateTicketRequest, tipo TicketStatus y etiquetas en español
    services/ticket.service.ts  HttpClient, estado con signals, loadTickets() y createTicket()
    app.ts / app.html / app.css  Pantalla principal con formulario reactivo y listado
```

- Backend: ASP.NET Core Web API con controladores, EF Core Code First y SQL Server.
- API de desarrollo: `http://localhost:5080` (perfil `http`, sin HTTPS).
- Swagger: `/swagger` y `/swagger/v1/swagger.json`, solo en entorno Development.
- Salud: `GET /health`.
- Base: `TicketsDb` en SQL Server, contenedor `tickets-sqlserver`, puerto local `1433` (configurable con `MSSQL_PORT`).
- Base de pruebas: `TicketsDb_Tests` en la misma instancia; la crea y migra el proyecto de pruebas. Los tests nunca deben usar `TicketsDb`.

## Decisiones del producto

- MVP sin inicio de sesión; todos los tickets son compartidos.
- Campos de `Ticket`: `Id`, `Title`, `Description`, `Status`, `CreatedAt`, `UpdatedAt`.
- `Title` es obligatorio, máximo 120 caracteres y debe contener al menos una letra. `Description` es obligatoria, máximo 2000 caracteres y debe contener al menos una letra.
- Estados (`TicketStatus`): `New`, `InProgress`, `Resolved`, `Closed`. En la interfaz se muestran como Nuevo, En progreso, Resuelto y Cerrado.
- En el MVP se puede cambiar a cualquier estado válido. Un ticket nuevo siempre empieza en `New`.
- En la base, el estado se guarda como texto, no como número.
- Las fechas se manejan en UTC con `DateTimeOffset`.
- Endpoints previstos: `GET /api/tickets`, `POST /api/tickets`, `PATCH /api/tickets/{id}/status`.
- Las respuestas usan DTOs; las entidades no se exponen directamente.
- Validación en el backend con DataAnnotations y errores con ProblemDetails.
- No hay paginación, filtros, prioridad, adjuntos, comentarios ni eliminación en el MVP.

## Decisiones de Angular

- Usar la versión estable actual de Angular con componentes standalone.
- Estado con signals; no usar NgRx en el MVP.
- Formularios reactivos para crear tickets.
- CSS simple; no usar Angular Material en el MVP.
- Sin router al principio: una sola pantalla con formulario y listado. Se agrega si aparece una vista de detalle u otra pantalla.
- Sin SSR.
- `TicketService` centraliza las llamadas HTTP y el estado compartido de tickets, carga y error. Los componentes llaman a métodos simples del servicio y no manejan HTTP directamente.
- `TicketService` expone `tickets`, `loading` y `error` como signals de solo lectura, `loadTickets()` para cargar o reintentar y `createTicket()` para enviar el `POST` y agregar el ticket creado al inicio de la lista; devuelve el `Observable` para que el componente limpie el formulario o muestre el error de envío.
- El formulario de creación usa `NonNullableFormBuilder`, validaciones equivalentes al backend (texto obligatorio sin contar espacios, al menos una letra y máximos de 120/2000 caracteres) y deshabilita el botón mientras guarda.
- El modelo `Ticket` usa `TicketStatus` como unión de strings (`'New' | 'InProgress' | 'Resolved' | 'Closed'`) y las fechas llegan como strings ISO desde la API.
- El proxy de desarrollo de Angular reenvía `/api` al backend para evitar CORS en desarrollo.
- Al cambiar el estado, esperar la confirmación del servidor antes de actualizar la pantalla; no hacer actualizaciones optimistas.
- El objetivo es introducir pocos conceptos nuevos por paso y explicar cada uno.

## Pruebas y calidad

- Backend: proyecto `backend/Tickets.Api.Tests` (xUnit + `Microsoft.AspNetCore.Mvc.Testing`). Las pruebas son de integración y levantan la API real con `WebApplicationFactory<Program>`.
- Usan la base separada `TicketsDb_Tests` (misma instancia SQL Server). `TicketsApiFactory` reutiliza la cadena de user-secrets, cambia el nombre de la base, aplica migraciones y limpia `Tickets` antes y después de cada prueba; incluye un guardia que aborta si el contexto apunta a `TicketsDb`.
- Comando: `dotnet test backend/Tickets.sln` (con el contenedor de SQL Server arriba).
- Frontend: compilación de producción y prueba manual guiada en el MVP; no se prioriza una suite de tests de UI.
- Cada paso debe compilar y las pruebas del backend deben pasar antes de hacer commit.

## Git

- Un commit por paso verificado.
- Ramas: trabajar en `main` mientras el proyecto sea de un solo autor.
- El remoto oficial es `origin` (`git@github.com:Gero315/FirstProyect_AgentsIA.git`). Cada paso cerrado se sube a GitHub con `git push origin main`; no alcanza con commitear solo en local.
- La autenticación con GitHub usa una clave SSH local. La clave privada (`~/.ssh/id_ed25519`) nunca se comparte ni se copia al repositorio; solo la pública se agrega a GitHub.
- No reescribir historial ya publicado ni descartar cambios del usuario sin permiso.

## Estado actual

- Repositorio oficial en GitHub: [Gero315/FirstProyect_AgentsIA](https://github.com/Gero315/FirstProyect_AgentsIA) (remoto `origin`, rama `main`).
- Paso 0 completado: entorno instalado, repositorio inicializado.
- Paso 1 completado: solución, API con controladores, `/health`, Swagger y README.
- Paso 2 completado: `plan.md`, `AGENTS.md`, SQL Server 2022 Developer en Docker (`compose.yaml`, `.env`, `.env.example`), EF Core 10.0.16, `Ticket`, `TicketStatus`, `TicketsDbContext`, user-secrets, migración `InitialCreate` aplicada y persistencia verificada.
- Paso 3 completado: DTOs en `Dtos/`, `TicketsController` con `GET /api/tickets`, `POST /api/tickets` y `PATCH /api/tickets/{id}/status`, validación con DataAnnotations, estados en JSON como texto y errores con ProblemDetails; flujo verificado contra SQL Server y Swagger.
- Paso 4 completado: proyecto xUnit `Tickets.Api.Tests` con `WebApplicationFactory<Program>`, 13 pruebas de integración (salud, listar vacío/orden, crear con éxito y validaciones, cambiar estado con éxito/salto/404/estado inválido/sin estado), base separada `TicketsDb_Tests` creada por migraciones y limpiada antes y después de cada prueba; las 13 pruebas pasan y se verificó que `TicketsDb` queda intacta. Tras una revisión de código se aplicó una limpieza conservadora (quitar `AsNoTracking` redundante, añadir prueba de `/health` y documentar `Tickets.Api.http`).
- Paso 5 completado: aplicación Angular 21 en `frontend/` (componentes standalone y signals, sin SSR ni router), proxy `proxy.conf.json` para `/api`, modelo `Ticket` con estados en español, `TicketService` con `tickets`, `loading` y `error` como signals y `loadTickets()`, pantalla con listado y estados de carga, lista vacía y error con reintento. Verificado con compilación de producción, 2 pruebas unitarias, proxy contra la API real y prueba en navegador de los cuatro estados.
- Paso 6 completado: formulario reactivo en `App` (`NonNullableFormBuilder`, `ReactiveFormsModule`) con validaciones de título y descripción equivalentes al backend (obligatorios sin espacios y máximos de 120/2000), mensajes de error por campo y de envío, botón deshabilitado mientras guarda, `TicketService.createTicket()` con `POST /api/tickets` y alta inmediata en el signal `tickets`; el formulario se limpia al confirmar el servidor. Verificado con compilación de producción, 7 pruebas unitarias del frontend, 13 pruebas de integración del backend y prueba real en navegador (formulario vacío sin POST, creación válida, alta sin recargar y persistencia tras recargar).
- Ajuste posterior al Paso 6: se reforzó la validación de creación para exigir al menos una letra en título y descripción, tanto en backend (`RegularExpression` con `\p{L}`) como en frontend (`containsLetter` con `/\p{L}/u`), con mensajes en español y pruebas para textos de solo números/símbolos y textos mixtos. Verificado con 20 pruebas de integración del backend, 10 pruebas unitarias del frontend y compilación de producción.
- Próximo paso: Paso 7 (cambiar estado).
