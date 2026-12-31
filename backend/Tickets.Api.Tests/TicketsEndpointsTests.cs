using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tickets.Api.Domain;
using Tickets.Api.Dtos;

namespace Tickets.Api.Tests;

// xUnit crea una instancia de esta clase por cada [Fact] y comparte la misma factory
// (y el mismo host) gracias a IClassFixture. IAsyncLifetime funciona como un "setUp":
// InitializeAsync se ejecuta antes de cada prueba.
public sealed class TicketsEndpointsTests : IClassFixture<TicketsApiFactory>, IAsyncLifetime
{
    // Copia de las opciones JSON de la API: enum como texto y nombres en camelCase.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private const string TicketsRoute = "/api/tickets";
    private const int NonexistentTicketId = 999_999;

    private readonly TicketsApiFactory _factory;
    private readonly HttpClient _client;

    public TicketsEndpointsTests(TicketsApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // Antes de cada prueba: nos aseguramos de que el esquema exista y la tabla esté vacía.
    public async Task InitializeAsync()
    {
        await _factory.EnsureDatabaseAsync();
        await _factory.ResetDatabaseAsync();
    }

    // Después de cada prueba: limpiamos los datos generados para no dejar residuos.
    public Task DisposeAsync() => _factory.ResetDatabaseAsync();

    // ---------- GET /health ----------

    [Fact]
    public async Task Health_ReturnsOkWithServiceInfo()
    {
        HttpResponseMessage response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        string raw = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(raw);

        Assert.Equal("ok", document.RootElement.GetProperty("status").GetString());
        Assert.Equal("Tickets.Api", document.RootElement.GetProperty("service").GetString());
        Assert.True(document.RootElement.TryGetProperty("timestampUtc", out _));
    }

    // ---------- GET /api/tickets ----------

    [Fact]
    public async Task GetAll_WhenDatabaseIsEmpty_ReturnsEmptyList()
    {
        HttpResponseMessage response = await _client.GetAsync(TicketsRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        List<TicketResponse>? tickets =
            await response.Content.ReadFromJsonAsync<List<TicketResponse>>(JsonOptions);

        Assert.NotNull(tickets);
        Assert.Empty(tickets);
    }

    [Fact]
    public async Task GetAll_WithTickets_ReturnsNewestFirst()
    {
        TicketResponse first = await CreateTicketAsync("Primer ticket", "Primera descripción");
        TicketResponse second = await CreateTicketAsync("Segundo ticket", "Segunda descripción");

        List<TicketResponse>? tickets =
            await _client.GetFromJsonAsync<List<TicketResponse>>(TicketsRoute, JsonOptions);

        Assert.NotNull(tickets);
        Assert.Equal(2, tickets.Count);
        // El más reciente (id mayor) va primero, tal como define el controlador.
        Assert.Equal(second.Id, tickets[0].Id);
        Assert.Equal(first.Id, tickets[1].Id);
        Assert.Equal("Segundo ticket", tickets[0].Title);
    }

    // ---------- POST /api/tickets ----------

    [Fact]
    public async Task Create_WithValidData_Returns201AndPersistsTicket()
    {
        var request = new CreateTicketRequest
        {
            Title = "  Ticket de prueba  ",
            Description = "  Descripción de prueba  "
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));
        string raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        TicketResponse? created = JsonSerializer.Deserialize<TicketResponse>(raw, JsonOptions);
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal("Ticket de prueba", created.Title); // espacios recortados
        Assert.Equal("Descripción de prueba", created.Description);
        Assert.Equal(TicketStatus.New, created.Status); // siempre empieza en New
        Assert.Equal(created.CreatedAt, created.UpdatedAt);

        // El contrato expone el estado como texto, no como número.
        Assert.Contains("\"status\":\"New\"", raw);

        // El ticket quedó persistido y aparece en el listado.
        List<TicketResponse>? tickets =
            await _client.GetFromJsonAsync<List<TicketResponse>>(TicketsRoute, JsonOptions);
        Assert.NotNull(tickets);
        TicketResponse listed = Assert.Single(tickets);
        Assert.Equal(created.Id, listed.Id);
    }

    [Fact]
    public async Task Create_WithLettersNumbersAndSymbols_Returns201()
    {
        TicketResponse created = await CreateTicketAsync(
            "Error 001 @soporte",
            "Revisar caso #42 (urgente)");

        Assert.Equal("Error 001 @soporte", created.Title);
        Assert.Equal("Revisar caso #42 (urgente)", created.Description);
    }

    [Fact]
    public async Task Create_WithEmptyTitle_Returns400ValidationProblem()
    {
        var request = new CreateTicketRequest
        {
            Title = string.Empty,
            Description = "Descripción"
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));

        await AssertValidationProblemAsync(response, "Title");
    }

    [Fact]
    public async Task Create_WithTitleLongerThan120_Returns400ValidationProblem()
    {
        var request = new CreateTicketRequest
        {
            Title = new string('a', 121),
            Description = "Descripción"
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));

        await AssertValidationProblemAsync(response, "Title");
    }

    [Theory]
    [InlineData("001")]
    [InlineData("@@@")]
    [InlineData("  123  ")]
    public async Task Create_WithTitleWithoutLetters_Returns400ValidationProblem(string title)
    {
        var request = new CreateTicketRequest
        {
            Title = title,
            Description = "Descripción válida"
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));

        await AssertValidationProblemAsync(response, "Title");
    }

    [Fact]
    public async Task Create_WithEmptyDescription_Returns400ValidationProblem()
    {
        var request = new CreateTicketRequest
        {
            Title = "Título",
            Description = string.Empty
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));

        await AssertValidationProblemAsync(response, "Description");
    }

    [Fact]
    public async Task Create_WithDescriptionLongerThan2000_Returns400ValidationProblem()
    {
        var request = new CreateTicketRequest
        {
            Title = "Título",
            Description = new string('b', 2001)
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));

        await AssertValidationProblemAsync(response, "Description");
    }

    [Theory]
    [InlineData("001")]
    [InlineData("@@@")]
    [InlineData("  123  ")]
    public async Task Create_WithDescriptionWithoutLetters_Returns400ValidationProblem(string description)
    {
        var request = new CreateTicketRequest
        {
            Title = "Título válido",
            Description = description
        };

        HttpResponseMessage response = await _client.PostAsync(TicketsRoute, BuildJsonContent(request));

        await AssertValidationProblemAsync(response, "Description");
    }

    // ---------- PATCH /api/tickets/{id}/status ----------

    [Fact]
    public async Task UpdateStatus_WithValidStatus_Returns200AndPersistsChange()
    {
        TicketResponse created = await CreateTicketAsync("Ticket a actualizar", "Descripción");

        var request = new UpdateTicketStatusRequest { Status = TicketStatus.InProgress };
        HttpResponseMessage response = await _client.PatchAsync(
            $"{TicketsRoute}/{created.Id}/status",
            BuildJsonContent(request));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        TicketResponse? updated =
            await response.Content.ReadFromJsonAsync<TicketResponse>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal(TicketStatus.InProgress, updated.Status);
        Assert.True(updated.UpdatedAt >= created.UpdatedAt);

        // El cambio quedó persistido y el listado lo refleja.
        List<TicketResponse>? tickets =
            await _client.GetFromJsonAsync<List<TicketResponse>>(TicketsRoute, JsonOptions);
        Assert.NotNull(tickets);
        TicketResponse listed = Assert.Single(tickets);
        Assert.Equal(TicketStatus.InProgress, listed.Status);
    }

    [Fact]
    public async Task UpdateStatus_CanJumpDirectlyFromNewToClosed()
    {
        TicketResponse created = await CreateTicketAsync("Ticket a cerrar", "Descripción");

        var request = new UpdateTicketStatusRequest { Status = TicketStatus.Closed };
        HttpResponseMessage response = await _client.PatchAsync(
            $"{TicketsRoute}/{created.Id}/status",
            BuildJsonContent(request));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        TicketResponse? updated =
            await response.Content.ReadFromJsonAsync<TicketResponse>(JsonOptions);
        Assert.NotNull(updated);
        Assert.Equal(TicketStatus.Closed, updated.Status);
    }

    [Fact]
    public async Task UpdateStatus_WithNonexistentTicket_Returns404Problem()
    {
        var request = new UpdateTicketStatusRequest { Status = TicketStatus.Resolved };

        HttpResponseMessage response = await _client.PatchAsync(
            $"{TicketsRoute}/{NonexistentTicketId}/status",
            BuildJsonContent(request));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        string raw = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(raw);

        Assert.Equal(404, document.RootElement.GetProperty("status").GetInt32());
        Assert.Contains("no encontrado", raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateStatus_WithUnknownStatusText_Returns400()
    {
        TicketResponse created = await CreateTicketAsync("Estado inválido", "Descripción");
        using var body = new StringContent(
            """{"status":"NoExiste"}""",
            Encoding.UTF8,
            "application/json");

        HttpResponseMessage response = await _client.PatchAsync(
            $"{TicketsRoute}/{created.Id}/status",
            body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateStatus_WithoutStatus_Returns400ValidationProblem()
    {
        TicketResponse created = await CreateTicketAsync("Sin estado", "Descripción");
        using var body = new StringContent("{}", Encoding.UTF8, "application/json");

        HttpResponseMessage response = await _client.PatchAsync(
            $"{TicketsRoute}/{created.Id}/status",
            body);

        await AssertValidationProblemAsync(response, "Status");
    }

    // ---------- Utilidades ----------

    private static StringContent BuildJsonContent<T>(T value) =>
        new(JsonSerializer.Serialize(value, JsonOptions), Encoding.UTF8, "application/json");

    private async Task<TicketResponse> CreateTicketAsync(string title, string description)
    {
        var request = new CreateTicketRequest { Title = title, Description = description };

        HttpResponseMessage response =
            await _client.PostAsync(TicketsRoute, BuildJsonContent(request));
        response.EnsureSuccessStatusCode();

        string raw = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<TicketResponse>(raw, JsonOptions)!;
    }

    private static async Task AssertValidationProblemAsync(
        HttpResponseMessage response,
        string expectedField)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        string raw = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(raw);

        Assert.Equal(400, document.RootElement.GetProperty("status").GetInt32());

        JsonElement errors = document.RootElement.GetProperty("errors");
        Assert.Equal(JsonValueKind.Object, errors.ValueKind);

        // La clave puede ser "Title" o "request.Title" según el enlace del cuerpo.
        bool hasExpectedField = errors.EnumerateObject().Any(property =>
            property.Name.EndsWith(expectedField, StringComparison.OrdinalIgnoreCase));

        Assert.True(
            hasExpectedField,
            $"Se esperaba un error de validación para el campo '{expectedField}'. Cuerpo: {raw}");
    }
}
