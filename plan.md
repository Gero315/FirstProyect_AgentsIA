# Plan de trabajo

Marcadores: `[x]` paso terminado y verificado; `[ ]` paso pendiente o en curso.

Las reglas de trabajo, decisiones y detalles del entorno están en `AGENTS.md`.

## [x] Paso 0 — Preparar herramientas y acuerdos

- Instalar .NET SDK LTS y Docker en Ubuntu 24.04.
- Verificar Node, npm y Git.
- Inicializar el repositorio y la estructura base.
- Dejar las decisiones acordadas en el README.

**Listo cuando:** las herramientas responden y el repositorio existe.

**Por qué:** separar problemas de instalación de problemas de la aplicación.

## [x] Paso 1 — Esqueleto del backend

- Crear la solución y el proyecto ASP.NET Core Web API con controladores.
- Configurar Swagger en desarrollo.
- Agregar el endpoint de salud `GET /health`.
- Fijar el puerto de desarrollo en `http://localhost:5080`.

**Listo cuando:** la API compila y `/health` y `/swagger` responden.

**Por qué:** Swagger sirve como consola de pruebas antes de tener frontend.

## [x] Paso 2 — Modelo y base de datos

- Crear `plan.md` y `AGENTS.md`.
- Definir `compose.yaml`, `.env.example` y `.env` para SQL Server 2022 Developer en Docker, con volumen persistente.
- Agregar EF Core SQL Server, Design y la herramienta local `dotnet-ef`.
- Crear `Ticket`, `TicketStatus` y `TicketsDbContext`; registrar el contexto.
- Guardar la cadena de conexión en user-secrets.
- Generar y aplicar la migración `InitialCreate`.
- Verificar tabla, restricciones, persistencia y compilación.

**Listo cuando:** la tabla `Tickets` existe en `TicketsDb`, la migración figura como aplicada y los datos sobreviven a un reinicio del contenedor.

**Por qué:** Code First permite versionar el esquema desde el código y mantener las contraseñas fuera del repositorio.

## [x] Paso 3 — Endpoints de tickets

- Crear DTOs de entrada y salida, separados de la entidad.
- Implementar `GET /api/tickets`, `POST /api/tickets` y `PATCH /api/tickets/{id}/status`.
- Validar título y descripción; un ticket nuevo empieza en `New`.
- Devolver errores con ProblemDetails.
- Probar el flujo completo desde Swagger.

**Listo cuando:** se crea un ticket, aparece en la lista y cambia de estado; los errores de validación y el ticket inexistente responden correctamente.

**Por qué:** definir un contrato chico y estable antes de construir la interfaz.

## [x] Paso 4 — Pruebas del backend

- Agregar pruebas de integración para crear, listar y cambiar estado.
- Cubrir validaciones y recurso inexistente.
- Usar una base de pruebas separada.

**Listo cuando:** todas las pruebas pasan.

**Por qué:** es la red de seguridad para modificar el backend sin romper lo existente.

## [x] Paso 5 — Base de Angular y listado

- Crear la aplicación Angular y configurar el reenvío de `/api` al backend.
- Definir el modelo `Ticket` y `TicketService` con signals.
- Mostrar el listado con estados de carga, lista vacía y error con reintento.
- Explicar componente, servicio, signal, template y HttpClient.

**Listo cuando:** la pantalla muestra los tickets reales de la API.

**Por qué:** es la primera porción vertical completa y permite aprender Angular con datos reales.

## [x] Paso 6 — Crear tickets desde Angular

- Construir el formulario reactivo con validaciones equivalentes a las del backend.
- Exigir al menos una letra en título y descripción, además de los límites de longitud.
- Deshabilitar el botón mientras guarda y mostrar errores.
- Agregar el ticket nuevo a la lista sin recargar.

**Listo cuando:** un formulario inválido no llama a la API y uno válido persiste tras recargar.

**Por qué:** la validación del navegador mejora la experiencia; la del backend garantiza los datos.

## [ ] Paso 7 — Cambiar estado

- Agregar un selector de estado por ticket con etiquetas en español.
- Enviar la actualización y deshabilitar el selector mientras guarda.
- Actualizar la lista al confirmar el servidor; revertir y mostrar error si falla.

**Listo cuando:** el cambio persiste al recargar y un fallo deja la pantalla coherente.

**Por qué:** esperar la confirmación del servidor es más simple y confiable que actualizar antes de saber si funcionó.

## [ ] Paso 8 — Pulido y entrega

- Unificar estilos simples, fechas locales, mensajes en español y estados de carga y error.
- Evitar envíos duplicados y cuidar etiquetas accesibles.
- Completar el README con requisitos y orden de arranque.
- Compilar Angular para producción y hacer una prueba completa desde cero.

**Listo cuando:** otra persona puede levantar la app siguiendo el README y completar todo el flujo.

**Por qué:** cerrar un MVP reproducible sin seguir agregando funciones.

## Después del MVP

Posibles mejoras, fuera del alcance actual: detalle del ticket con rutas, filtros y paginación, login y roles, historial de cambios y despliegue.
