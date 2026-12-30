using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tickets.Api.Data;

namespace Tickets.Api.Tests;

/// <summary>
/// Levanta la API completa (controladores, DbContext, migraciones) con
/// WebApplicationFactory, pero apuntando a una base de datos de pruebas separada.
/// </summary>
public sealed class TicketsApiFactory : WebApplicationFactory<Program>
{
    public const string TestDatabaseName = "TicketsDb_Tests";

    private readonly string _testConnectionString;

    public TicketsApiFactory()
    {
        // Reutilizamos la misma cadena de desarrollo guardada en user-secrets
        // (o la variable de entorno ConnectionStrings__DefaultConnection),
        // sin copiar ni imprimir la contraseña.
        IConfiguration configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .AddEnvironmentVariables()
            .Build();

        string? baseConnectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(baseConnectionString))
        {
            throw new InvalidOperationException(
                "No se encontró ConnectionStrings:DefaultConnection. " +
                "Configúrala en los user-secrets de Tickets.Api o en la variable de entorno " +
                "ConnectionStrings__DefaultConnection.");
        }

        // Cambiamos únicamente el nombre de la base; usuario, contraseña, servidor y
        // certificado se mantienen. Así las pruebas usan una base distinta (TicketsDb_Tests).
        _testConnectionString = new SqlConnectionStringBuilder(baseConnectionString)
        {
            InitialCatalog = TestDatabaseName
        }.ConnectionString;

        // La configuración por defecto de la API agrega las variables de entorno después
        // de los user-secrets, por lo que este valor reemplaza al de desarrollo antes de
        // que Program.cs registre el DbContext.
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection",
            _testConnectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Durante las pruebas nos quedamos con advertencias y errores; así los comandos
        // SQL informativos de EF Core no tapan el resumen de xUnit.
        builder.ConfigureLogging(logging =>
            logging.AddFilter("Microsoft", LogLevel.Warning));
    }

    /// <summary>
    /// Verifica que el contexto resuelto apunte a la base de pruebas y aplica las
    /// migraciones (crea la base si todavía no existe).
    /// </summary>
    public async Task EnsureDatabaseAsync()
    {
        using IServiceScope scope = Services.CreateScope();
        TicketsDbContext dbContext = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();

        // Guardia de seguridad: si el cableado fallara y el contexto apuntara a la base de
        // desarrollo, abortamos antes de crear, migrar o borrar nada.
        string currentDatabase = new SqlConnectionStringBuilder(
            dbContext.Database.GetConnectionString()).InitialCatalog;

        if (!string.Equals(currentDatabase, TestDatabaseName, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Las pruebas deben usar la base '{TestDatabaseName}', pero el contexto apunta a " +
                $"'{currentDatabase}'. Se abortan para proteger los datos de desarrollo.");
        }

        await dbContext.Database.MigrateAsync();
    }

    /// <summary>
    /// Vacía la tabla de tickets. Se llama antes de cada prueba para que ninguna dependa
    /// de los datos que dejó la anterior.
    /// </summary>
    public async Task ResetDatabaseAsync()
    {
        using IServiceScope scope = Services.CreateScope();
        TicketsDbContext dbContext = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();

        await dbContext.Tickets.ExecuteDeleteAsync();
    }
}
