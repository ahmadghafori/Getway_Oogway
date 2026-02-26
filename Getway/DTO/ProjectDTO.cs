namespace Getway.DTO
{
    public class ProjectDTO
    {
        public int ID { get; set; }
        public Guid ProectGUID { get; set; }
        public string Name { get; set; }
        public List<MicroserviceDTO>? Microservices { get; set; }
    }

}
