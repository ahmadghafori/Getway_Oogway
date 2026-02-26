using System;
using System.IO;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Getway.Logger
{
    public static class ASIConsole
    {
        private static readonly object _lock = new();

        public static readonly string Header = @"
          ██████╗ ███████╗████████╗██╗    ██╗ █████╗ ██╗   ██╗
         ██╔════╝ ██╔════╝╚══██╔══╝██║    ██║██╔══██╗╚██╗ ██╔╝
         ██║  ███╗█████╗     ██║   ██║ █╗ ██║███████║ ╚████╔╝ 
         ██║   ██║██╔══╝     ██║   ██║███╗██║██╔══██║  ╚██╔╝  
         ╚██████╔╝███████╗   ██║   ╚███╔███╔╝██║  ██║   ██║ ASI
          ╚═════╝ ╚══════╝   ╚═╝    ╚══╝╚══╝ ╚═╝  ╚═╝   ╚═╝ Version 1.0.0
         =================================================================";

        public static void WriteHeader()
        {
            lock (_lock)
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.Clear();
                Console.Title = "🚀 Custom Gateway";

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.SetCursorPosition(0, 0);
                Console.WriteLine(Header);
                Console.ResetColor();
            }
        }


        public static void LogRequest(string method, string path, string clientIp, string destination)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("[REQ] ");
                Console.ResetColor();

                Console.Write($"{DateTime.Now:HH:mm:ss} ");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{method} ");
                Console.ResetColor();

                Console.Write($"{path} ");

                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine($"from {clientIp} → {destination}");
                Console.ResetColor();
            }
        }

        public static void LogResponse(string method, string path, int statusCode, long durationMs)
        {
            lock (_lock)
            {
                var color = statusCode switch
                {
                    >= 200 and < 300 => ConsoleColor.Green,
                    >= 300 and < 400 => ConsoleColor.Cyan,
                    >= 400 and < 500 => ConsoleColor.Yellow,
                    >= 500 => ConsoleColor.Red,
                    _ => ConsoleColor.White
                };

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write("[RES] ");
                Console.ResetColor();

                Console.Write($"{DateTime.Now:HH:mm:ss} ");

                Console.ForegroundColor = color;
                Console.Write($"{statusCode} ");
                Console.ResetColor();

                Console.Write($"{method} {path} ");

                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"[{durationMs}ms]");
                Console.ResetColor();
            }
        }



        public static void LogError(string path, string error)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[ERR] {DateTime.Now:HH:mm:ss} {path}:{error}");
                Console.ResetColor();
            }
        }

        public static void LogInfo(string path, string error)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss} {path}:{error}");
                Console.ResetColor();
            }
        }

        public static void LogWarning(string path, string error)
        {
            lock (_lock)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[WAR] {DateTime.Now:HH:mm:ss} {path}:{error}");
                Console.ResetColor();
            }
        }

        public static void LogSystem(string path, string error)
        {
            //lock (_lock)
            //{
            //    Console.ForegroundColor = ConsoleColor.White;
            //    Console.WriteLine($"[SYS] {DateTime.Now:HH:mm:ss} {path}:{error}");
            //    Console.ResetColor();
            //}
        }

        public static void LogSystem(string error)
        {
            //lock (_lock)
            //{
            //    Console.ForegroundColor = ConsoleColor.White;
            //    Console.WriteLine($"[SYS] {DateTime.Now:HH:mm:ss} : {error}");
            //    Console.ResetColor();
            //}
        }
    }
}
