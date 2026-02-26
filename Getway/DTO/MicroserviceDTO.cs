namespace Getway.DTO
{
    public class MicroserviceDTO
    {
        public int ID { get; set; }
        public Guid MicroserviceGUID { get; set; }
        public string Name { get; set; }
        public int? DestinationPort { get; set; }
        public string? DestinationPath { get; set; }
        public bool ISHttp { get; set; } = true;
        public bool ISHttps { get; set; } = false;
        public int LoadBalancingPolicy { get; set; } = 3;
        public List<ServerDTO>? Server { get; set; }
    }
}
