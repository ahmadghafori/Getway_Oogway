namespace Getway.DTO
{
    public class MicroserviceServerDTO
    {
        public int ID { get; set; }
        public ServerDTO server {  get; set; }
        public MicroserviceDTO microservice { get; set; }
    }
}
