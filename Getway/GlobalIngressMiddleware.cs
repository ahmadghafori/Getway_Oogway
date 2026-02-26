namespace Getway
{
    public class GlobalIngressMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalIngressMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Request.Headers.TryGetValue("X-Realm-ID", out var RealmID);
            context.Request.Headers.TryGetValue("X-Tenant-ID", out var TenantID);

            string Token = null;
            if (context.Request.Cookies.TryGetValue("Authorization", out var cookieToken))
            {
                Token = cookieToken;
            }
            else if (context.Request.Headers.TryGetValue("Authorization", out var headerToken))
            {
                Token = headerToken.ToString().Replace("Bearer ", "");
            }

            //context.Items["Authorization"] = Token;

            // --- تشخیص HTTP یا HTTPS
            var isHttps = context.Request.IsHttps; // true اگر HTTPS هست
            var scheme = context.Request.Scheme;   // "http" یا "https"

            // --- دامنه / هاست
            var host = context.Request.Host.Host;   // فقط دامنه بدون پورت
            var port = context.Request.Host.Port;   // پورت، ممکنه null باشه

            Console.WriteLine($"[{RealmID}/{TenantID}] Request: {scheme}://{host}{(port.HasValue ? ":" + port : "")}{context.Request.Path}");

            try
            {
                await _next(context); // عبور به لایه بعدی
            }
            catch (Exception ex)
            {
                // 3️⃣ Exception Handling پایه
                //Console.WriteLine($"[{correlationId}] Error: {ex.Message}");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Internal server error");
            }
        }
    }
}
