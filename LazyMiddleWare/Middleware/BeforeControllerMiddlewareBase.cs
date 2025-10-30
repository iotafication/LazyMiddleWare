using Microsoft.AspNetCore.Http;

namespace LazyMiddleWare.Middleware
{
    public abstract class BeforeControllerMiddlewareBase
    {
        private readonly RequestDelegate _next;
        public BeforeControllerMiddlewareBase(RequestDelegate next) 
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {

            await InvokeBeforeAsync(context);
            await _next(context);
        }
        protected abstract Task InvokeBeforeAsync(HttpContext context);
    }
}