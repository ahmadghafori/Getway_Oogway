namespace Getway.Logger
{
    public class CustomConsoleLoggerProvider : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
        {
            // فقط لاگ‌های ما رو نشون بده
            if (categoryName.StartsWith("Getway") ||
                categoryName.StartsWith("Microsoft.AspNetCore"))
            {
                return new SilentLogger(); // لاگر خاموش
            }

            return new SilentLogger(); // بقیه رو هم خاموش کن
        }

        public void Dispose() { }

        private class SilentLogger : ILogger
        {
            public IDisposable BeginScope<TState>(TState state) => null;
            public bool IsEnabled(LogLevel logLevel) => false; // همیشه غیرفعال
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                var message = formatter(state, exception);
                // هیچ کاری نکن - سکوت کامل
            }
        }
    }
}
