using API.Infrastructure.Logging;

namespace API.Web.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            Logger.Error("Не удалось обработать запрос.", ex);
            context.Response.StatusCode = 500;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Внутренняя ошибка сервера. Попробуйте позже.");
        }
    }
}