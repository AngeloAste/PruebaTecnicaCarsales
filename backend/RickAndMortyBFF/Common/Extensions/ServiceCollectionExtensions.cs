using Polly;
using Polly.Extensions.Http;
using RickAndMortyBFF.Services;
using RickAndMortyBFF.Clients;
using RickAndMortyBFF.Contracts.Common;

namespace RickAndMortyBFF.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IEpisodesService, EpisodesService>();
        return services;
    }

    public static IServiceCollection AddInfrastructureClients(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RickAndMortyOptions>(
            configuration.GetSection(RickAndMortyOptions.SectionName));

        var options = configuration
            .GetSection(RickAndMortyOptions.SectionName)
            .Get<RickAndMortyOptions>()
            ?? throw new InvalidOperationException("RickAndMorty configuration is missing");

        services.AddHttpClient<IRickAndMortyClient, RickAndMortyClient>(client =>
        {
            var baseUrl = options.BaseUrl.TrimEnd('/') + "/";
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("User-Agent", "RickAndMortyBFF/1.0");
        })
        .AddPolicyHandler(GetRetryPolicy(options.RetryCount))
        .AddPolicyHandler(GetCircuitBreakerPolicy());

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(int retryCount)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                retryCount,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    Console.WriteLine($"Retry {retryAttempt} after {timespan.TotalSeconds}s due to: {outcome.Exception?.Message ?? outcome.Result.StatusCode.ToString()}");
                });
    }

    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (outcome, duration) =>
                {
                    Console.WriteLine($"Circuit breaker opened for {duration.TotalSeconds}s");
                },
                onReset: () =>
                {
                    Console.WriteLine("Circuit breaker closed");
                });
    }
}
