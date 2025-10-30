using Microsoft.AspNetCore.Builder;

namespace LazyMiddleWare.ExtensionFunction
{
    public static class MiddlewareExtension
    {
        public static IApplicationBuilder UseBeforeController<T>(this IApplicationBuilder app) where T : class
            => app.UseMiddleware<T>();

        public static IApplicationBuilder UseAfterController<T>(this IApplicationBuilder app) where T : class
            => app.UseMiddleware<T>();

    }
}