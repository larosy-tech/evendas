using LarosyPosVenda.Domain.Exceptions;
using System.Text.Json;

namespace LarosyPosVenda.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Exceção de domínio capturada: {Message}", ex.Message);
            await WriteResponseAsync(context, ex.StatusCode, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado: {Message}", ex.Message);
            await WriteResponseAsync(context, 500, null, "Ocorreu um erro interno. Tente novamente mais tarde.");
        }
    }

    private static async Task WriteResponseAsync(
        HttpContext context,
        int statusCode,
        DomainException? domainEx = null,
        string? genericMessage = null)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        object body;

        if (domainEx is ValidationException validationEx)
        {
            body = new
            {
                status = statusCode,
                error = "Erro de Validação",
                messages = validationEx.Errors
            };
        }
        else if (domainEx is BusinessRuleException businessEx)
        {
            body = new
            {
                status = statusCode,
                error = "Regra de Negócio Violada",
                rule = businessEx.RuleName,
                message = businessEx.Message
            };
        }
        else
        {
            body = new
            {
                status = statusCode,
                error = domainEx?.Message ?? genericMessage
            };
        }

        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}