using Yarp.ReverseProxy.Model;
using Yarp.ReverseProxy.Transforms;

namespace Getway
{
    public static class GatewayResponses
    {
        private static async Task SendError(RequestTransformContext context, int statusCode, string message)
        {
            var httpContext = context.HttpContext;

            // ۱. تنظیم پاسخ
            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            // ۲. حذف ویژگی پروکسی از کانتکست (این کار باعث توقف کامل ارسال به مقصد می‌شود)
            httpContext.Features.Set<IReverseProxyFeature>(null);

            // ۳. ارسال پیام خطا
            await httpContext.Response.WriteAsync($"{{\"error\": \"{message}\"}}");
        }

        public static Task HasNullValue(RequestTransformContext context,string valuename)
            => SendError(context, StatusCodes.Status400BadRequest, $"The `{valuename}` has become null.");

        public static Task RouteIdFaild(RequestTransformContext context)
            => SendError(context, StatusCodes.Status502BadGateway, "There is a problem with the route configuration.");

        public static Task Unauthorized(RequestTransformContext context)
            => SendError(context, StatusCodes.Status401Unauthorized, "Unauthorized access.");

        public static Task Forbidden(RequestTransformContext context)
            => SendError(context, StatusCodes.Status403Forbidden, "You do not have permission.");
    }
}