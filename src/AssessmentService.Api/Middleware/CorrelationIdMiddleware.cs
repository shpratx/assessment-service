namespace AssessmentService.Api.Middleware;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[Header].FirstOrDefault() ?? Guid.NewGuid().ToString();
        context.Response.Headers[Header] = correlationId;
        context.Items["CorrelationId"] = correlationId;
        await next(context);
    }
}
