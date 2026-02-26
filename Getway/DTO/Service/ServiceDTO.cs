namespace Getway.DTO.Service
{
    public class ServiceDTO
    {
        public int project_ID { get; set; }  
        public ProjectDTO project {  get; set; }

        public int microservice_ID { get; set; }
        public MicroserviceDTO microservice { get; set; }

        public bool ISAutorize { get; set; }
    }
}
