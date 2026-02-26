using System;

namespace Getway.Logger
{
    public class CustomLoggerFactory : ILoggerFactory
    {
        private readonly List<ILoggerProvider> providers = new();

        public void AddProvider(ILoggerProvider provider)
        {
            ASIConsole.LogSystem($"Logger provider added: {provider.GetType().Name}");
            providers.Add(provider);
        }

        public ILogger CreateLogger(string categoryname)
        {
            return new SilentLogger(categoryname);
        }

        public void Dispose()
        {
            foreach (var provider in providers)
            {
                provider.Dispose();
            }
        }

        private class SilentLogger(string categoryname) : ILogger
        {
            public IDisposable BeginScope<TState>(TState state) => null;
            public bool IsEnabled(LogLevel logLevel) => true;

            private string[] filter = { "Microsoft.Hosting", "Yarp.ReverseProxy" };
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,Exception exception, Func<TState, Exception, string> formatter)
            {
                if (filter.Where(W => categoryname.StartsWith(W)).Count() > 0)
                {
                    var message = formatter(state, exception);
                    switch (logLevel)
                    {
                        case LogLevel.Debug:
                            ASIConsole.LogSystem(categoryname, message);
                            break;
                        case LogLevel.Warning:
                            ASIConsole.LogWarning(categoryname, message);
                            break;
                        case LogLevel.Error:
                            ASIConsole.LogError(categoryname, message);
                            break;
                        case LogLevel.Information:
                            ASIConsole.LogInfo(categoryname, message);
                            break;
                        default:
                            ASIConsole.LogSystem(message);
                            break;
                    }
                }
            }
        }
    }
}
