namespace Getway.DTO
{
    public class MicroserviceProjectDTO
    {
        public int ID { get; set; }
        public ProjectDTO project { get; set; }
        public MicroserviceDTO microservice { get; set; }
    }
}
