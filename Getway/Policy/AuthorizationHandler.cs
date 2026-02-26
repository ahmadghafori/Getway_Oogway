using System.Text;
using System.Text.Json;

namespace Getway.Policy
{
    public class AuthorizationHandler
    {
        public class AccessDTO
        {
            public string Project { get; set; }
            public string MicroService { get; set; }
            public string ControllerName { get; set; }
            public string method { get; set; }
            public string token { get; set; }
        }

        // این کلاس را بسازید تا ساختار پاسخ سرور را دریافت کند
        public class AccessResponse
        {
            public bool Result { get; set; } // یا هر فیلدی که سرور برمی‌گرداند
            public string Message { get; set; }
        }

        public static async Task<bool> GetAccess(string Project, string MicroService, string ControllerName, string method, string token = null)
        {
            try
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };

                using (var client = new HttpClient(handler))
                {
                    string url = "https://localhost:7218/Internal/GetAccess";

                    var myObject = new AccessDTO
                    {
                        Project = Project,
                        MicroService = MicroService,
                        ControllerName = ControllerName,
                        method = method,
                        token = token ?? " "
                    };

                    var json = JsonSerializer.Serialize(myObject);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);

                    if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
                        return false;

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<AccessResponse>();
                        return result != null && result.Result;
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return false;
            }
        }
    }
}
