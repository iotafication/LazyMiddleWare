using Microsoft.AspNetCore.Http;

namespace LazyMiddleWare.Middleware
{
    public abstract class AfterControllerMiddlewareBase
    {
        private readonly RequestDelegate _next;
        public AfterControllerMiddlewareBase(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);
            await InvokeAfterAsync(context);
        }

        protected abstract Task InvokeAfterAsync(HttpContext context);
    }
}