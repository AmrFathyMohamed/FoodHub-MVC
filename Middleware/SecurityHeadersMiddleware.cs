namespace FoodHub.Middleware;

// Custom Middleware = البديل الحديث لـ HTTP Module
// بيشتغل على كل request (صفحات + API + ملفات static) — مش Actions بس زي الـ Filter
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        // OnStarting: قبل ما أول byte من الرد يتبعت (بعد كده الـ headers مبتتغيرش)
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";                          // متخمّنش نوع الملف
            headers.XFrameOptions = "DENY";                                   // ممنوع حد يحط موقعنا في iframe (Clickjacking)
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            return Task.CompletedTask;
        });

        return _next(context);   // كمّل للـ Middleware اللي بعده
    }
}

public static class SecurityHeadersExtensions
{
    // app.UseSecurityHeaders() بدل app.UseMiddleware<SecurityHeadersMiddleware>()
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.UseMiddleware<SecurityHeadersMiddleware>();
}
