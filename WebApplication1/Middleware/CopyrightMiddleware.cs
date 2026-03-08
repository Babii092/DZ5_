using System.Text;

namespace MiddlewareFiltersApi.Middleware;

public class CopyrightMiddleware
{
    private readonly RequestDelegate _next;

    public CopyrightMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        responseBody.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(responseBody).ReadToEndAsync();

        responseText += "\n\nCopyright by Qwe";

        var modifiedResponse = Encoding.UTF8.GetBytes(responseText);

        context.Response.ContentLength = modifiedResponse.Length;
        context.Response.Body = originalBodyStream;

        await context.Response.Body.WriteAsync(modifiedResponse, 0, modifiedResponse.Length);
    }
}