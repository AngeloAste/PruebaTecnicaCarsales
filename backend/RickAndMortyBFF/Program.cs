/*
 * ═══════════════════════════════════════════════════════════════════════════
 * CONFIGURACIÓN DEL PROYECTO - BUENAS PRÁCTICAS APLICADAS
 * ═══════════════════════════════════════════════════════════════════════════
 *
 * 1. OPTIONS PATTERN:
 *    - Configuración fuertemente tipada desde appsettings.json
 *    - Permite validación y type-safety
 *
 * 2. RESILIENCE PATTERNS (Polly):
 *    - Retry Policy: Reintentos automáticos con backoff exponencial
 *    - Circuit Breaker: Protección contra cascada de fallos
 *    - Mejora la disponibilidad y estabilidad del sistema
 *
 * 3. HEALTH CHECKS:
 *    - Monitoreo del estado de la aplicación y dependencias externas
 *    - Útil para orquestadores (Kubernetes, Docker Swarm)
 *
 * 4. DEPENDENCY INJECTION:
 *    - HttpClient factory con configuración centralizada
 *    - Previene socket exhaustion
 *    - Facilita testing con mocks
 *
 * 5. MIDDLEWARE PIPELINE:
 *    - Error handling centralizado
 *    - CORS para seguridad cross-origin
 *    - Orden correcto del pipeline
 *
 * 6. API DOCUMENTATION (Swagger/OpenAPI):
 *    - Documentación automática de la API
 *    - Incluye comentarios XML
 *    - Facilita integración con clientes
 *
 * ═══════════════════════════════════════════════════════════════════════════
 */

using Polly;
using Polly.Extensions.Http;
using RickAndMortyBFF.Configuration;
using RickAndMortyBFF.Constants;
using RickAndMortyBFF.Middleware;
using RickAndMortyBFF.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuración de opciones fuertemente tipadas (Options Pattern)
builder.Services.Configure<RickAndMortyApiOptions>(
    builder.Configuration.GetSection(RickAndMortyApiOptions.SectionName));

builder.Services.Configure<CorsOptions>(
    builder.Configuration.GetSection(CorsOptions.SectionName));

// Configuración de servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Rick and Morty BFF API",
        Version = "v1",
        Description = "Backend for Frontend para consumir la API de Rick and Morty"
    });

    // Incluir comentarios XML en Swagger
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Configuración de HttpClient con políticas de resiliencia (Polly)
var apiOptions = builder.Configuration
    .GetSection(RickAndMortyApiOptions.SectionName)
    .Get<RickAndMortyApiOptions>()
    ?? throw new InvalidOperationException("RickAndMortyApi configuration is missing");

builder.Services.AddHttpClient<IRickAndMortyService, RickAndMortyService>(client =>
{
    // Asegurar que la BaseAddress termine con "/" para rutas relativas
    var baseUrl = apiOptions.BaseUrl.TrimEnd('/') + "/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(apiOptions.TimeoutSeconds);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("User-Agent", "RickAndMortyBFF/1.0");
})
.AddPolicyHandler(GetRetryPolicy(apiOptions.RetryCount))
.AddPolicyHandler(GetCircuitBreakerPolicy());

// Configuración de CORS
var corsOptions = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>()
    ?? new CorsOptions { AllowedOrigins = new[] { "http://localhost:4200" } };

builder.Services.AddCors(options =>
{
    options.AddPolicy(ApiConstants.CorsPolicyName, policy =>
    {
        policy.WithOrigins(corsOptions.AllowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("*");
    });
});

// Health Checks
// Verifica la disponibilidad de la API usando su endpoint raíz
// Responde con: {"characters":"...","locations":"...","episodes":"..."}
builder.Services.AddHealthChecks()
    .AddUrlGroup(new Uri(apiOptions.BaseUrl), "RickAndMortyAPI");

var app = builder.Build();

// Configuración del pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rick and Morty BFF API v1");
        options.RoutePrefix = "swagger";
    });
}

// Middleware de manejo de errores global
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseCors(ApiConstants.CorsPolicyName);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

app.Run();

/// <summary>
/// Política de reintentos con backoff exponencial
/// </summary>
static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(int retryCount)
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(
            retryCount,
            retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
            onRetry: (outcome, timespan, retryAttempt, context) =>
            {
                Console.WriteLine($"Reintento {retryAttempt} después de {timespan.TotalSeconds}s debido a: {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}");
            });
}

/// <summary>
/// Política de Circuit Breaker
/// </summary>
static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(
            handledEventsAllowedBeforeBreaking: 5,
            durationOfBreak: TimeSpan.FromSeconds(30),
            onBreak: (outcome, duration) =>
            {
                Console.WriteLine($"Circuit breaker abierto por {duration.TotalSeconds}s debido a: {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}");
            },
            onReset: () =>
            {
                Console.WriteLine("Circuit breaker cerrado, conexión restaurada");
            });
}
