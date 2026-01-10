namespace RickAndMortyBFF.Common.Errors;

public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class ApiException : Exception
{
    public int StatusCode { get; }

    public ApiException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public ApiException(int statusCode, string message, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}

public class ExternalApiException : Exception
{
    public string ApiName { get; }
    public int? StatusCode { get; }

    public ExternalApiException(string apiName, string message)
        : base(message)
    {
        ApiName = apiName;
    }

    public ExternalApiException(string apiName, string message, int statusCode)
        : base(message)
    {
        ApiName = apiName;
        StatusCode = statusCode;
    }

    public ExternalApiException(string apiName, string message, Exception innerException)
        : base(message, innerException)
    {
        ApiName = apiName;
    }

    public ExternalApiException(string apiName, string message, int statusCode, Exception innerException)
        : base(message, innerException)
    {
        ApiName = apiName;
        StatusCode = statusCode;
    }
}
