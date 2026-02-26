using Microsoft.Extensions.Configuration;

namespace Persistence
{
    public class ConfigFile
    {
        public class Database
        {
            public string Server { get; set; }
            public string DatabaseName { get; set; }
            public string UserID { get; set; }
            public string Password { get; set; }

            public string GetConnection
            {
                get
                {
                    string con = string.Format("Server={0};Database={1};User Id={2};Password={3};TrustServerCertificate=True;MultipleActiveResultSets=True", Server, DatabaseName, UserID, Password);
                    return con;
                }
            }
        }

        public class Storage
        {
            public string Directory { get; set; }
        }

        public class RabitMQ
        {
            public string Server { set; get; }
            public string Username { set; get; }
            public string Password { set; get; }
            public string QueueName { set; get; }
            public string Exchange { set; get; }
            public string MicroService { set; get; }
        }

        public class SMS
        {
            public string Service { set; get; }
            public string ApiKey { set; get; }
            public string SecureCode { set; get; }
            public string TemplateId { set; get; }
        }

        public Database database { get; set; }

        public RabitMQ rabitmq { get; set; }

        public Storage storage { get; set; }
        public SMS sms { get; set; }
    }

    public class Config
    {
        private static bool IsDevelopment = false;

        public static void SetIsDevelopment(bool status) => IsDevelopment = status;

        public static ConfigFile configfile { get; set; }

        public Config(IConfiguration configuration)
        {
            string ConfigName = "Implement";
            if (IsDevelopment)
                ConfigName = "Developer";

            var config = configuration.GetSection("Config");
            var Database = config.GetSection(ConfigName).GetSection("SQLServer");
            var Storage = config.GetSection(ConfigName).GetSection("Storage");
            var Rabit = config.GetSection(ConfigName).GetSection("RabitMQ");
            var SMS = config.GetSection(ConfigName).GetSection("SMS");

            Config.configfile = new ConfigFile()
            {
                database = new ConfigFile.Database()
                {
                    Server = Database["Server"],
                    DatabaseName = Database["Database"],
                    UserID = Database["UserID"],
                    Password = Database["Password"],
                },
                rabitmq =new ConfigFile.RabitMQ()
                {
                    Server = Rabit["Server"],
                    Password = Rabit["Password"],
                    Username = Rabit["Username"],
                    Exchange = Rabit["Exchange"],
                    QueueName = Rabit["QueueName"],
                    MicroService = Rabit["MicroService"],
                },
                storage = new ConfigFile.Storage()
                {
                    Directory = Storage["Directory"]
                },
                sms = new ConfigFile.SMS()
                {
                    Service = SMS["Service"],
                    ApiKey = SMS["ApiKey"],
                    SecureCode = SMS["SecureCode"],
                    TemplateId = SMS["TemplateId"]
                }
            };
        }
    }
}
