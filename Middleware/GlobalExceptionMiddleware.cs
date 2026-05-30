using Oracle.ManagedDataAccess.Client;
using System.Net;

namespace Secury.Cardif.Api.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OracleException ex)
        {
            _logger.LogError(
                ex,
                "Oracle Error. Code: {Code}",
                ex.Number);

            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;

            if (_environment.IsDevelopment())
            {
                await context.Response.WriteAsJsonAsync(new
                {
                    oracleCode = ex.Number,
                    oracleMessage = ex.Message
                });

                return;
            }

            await context.Response.WriteAsJsonAsync(new
            {
                code = "ORACLE_ERROR",
                message = "Error de base de datos"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception");

            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;

            if (_environment.IsDevelopment())
            {
                await context.Response.WriteAsJsonAsync(new
                {
                    exception = ex.GetType().Name,
                    message = ex.Message
                });

                return;
            }

            await context.Response.WriteAsJsonAsync(new
            {
                code = "INTERNAL_ERROR",
                message = "Error interno del sistema"
            });
        }
    }
}