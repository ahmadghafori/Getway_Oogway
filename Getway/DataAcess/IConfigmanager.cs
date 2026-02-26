using Getway.DTO;

namespace Getway.DataAcess
{
    public interface IConfigmanager
    {
        Task<List<ProjectDTO>> GetConfig();
        Task<ServerDTO> Add_Server(ServerDTO dto);
        Task<bool> Delete_Server(ServerDTO dto);
        Task<ServerDTO> Update_Server(ServerDTO dto);
        Task<List<ServerDTO>> GetAll_Server();
        Task<ServerDTO> Get_Server(int ID);
        Task<ProjectDTO> Add_Project(ProjectDTO dto);
        Task<bool> Delete_Project(ProjectDTO dto);
        Task<ProjectDTO> Update_Project(ProjectDTO dto);
        Task<List<ProjectDTO>> GetAll_Project();
        Task<ProjectDTO> Get_Project(int ID);
        Task<MicroserviceDTO> Add_Microservice(MicroserviceDTO dto);
        Task<bool> Delete_Microservice(MicroserviceDTO dto);
        Task<MicroserviceDTO> Update_Microservice(MicroserviceDTO dto);
        Task<List<MicroserviceDTO>> GetAll_Microservice();
        Task<MicroserviceDTO> Get_Microservice(int ID);
        Task<MicroserviceServerDTO> Add_MicroserviceServer(int server, int microservice);
        Task<bool> Delete_MicroserviceServer(int IDMicroserviceServer);
        Task<MicroserviceProjectDTO> Add_MicroserviceProject(int project, int microservice);
        Task<bool> Delete_MicroserviceProject(int ID);
        Task<ProjectDTO> Get_ConfigProject(int IDProject);
        Task<List<ProjectDTO>> GetAll_ConfigProject();
    }
}
