using Domain.Interfaces;
using Domain.Models;
using Getway.DTO;
using Microsoft.AspNetCore.Hosting.Server;

namespace Getway.DataAcess
{
    public class Configmanager(IRepositoryOfWork repository) : IConfigmanager
    {
        public async Task<List<ProjectDTO>> GetConfig()
        {
            var result = await repository.FindQueryable<Project, ProjectDTO>(selector: S => new ProjectDTO
            {
                ID = S.Id,
                ProectGUID = S.Guid,
                Name = S.Name,
                Microservices = S.MicroserviceProjects.Select(M => new MicroserviceDTO
                {
                    DestinationPath = M.IdMicroservicesNavigation.DestinationPath,
                    DestinationPort = M.IdMicroservicesNavigation.DestinationPort,
                    ID = M.IdMicroservicesNavigation.Id,
                    ISHttp = M.IdMicroservicesNavigation.Ishttp,
                    ISHttps = M.IdMicroservicesNavigation.Ishttps,
                    LoadBalancingPolicy = M.IdMicroservicesNavigation.LoadBalancingPolicy,
                    MicroserviceGUID = M.IdMicroservicesNavigation.Guid,
                    Name = M.IdMicroservicesNavigation.Name,
                    Server = M.IdMicroservicesNavigation.MicroserviceServers.Select(X => new ServerDTO
                    {
                        ID = X.IdServerNavigation.Id,
                        ServerGUID = X.IdServerNavigation.Guid,
                        Name = X.IdServerNavigation.Name,
                        Address = X.IdServerNavigation.Address,
                    }).ToList()
                }).ToList()
            });

            return result.ToList();
        }

        //======================================================================
        public async Task<ServerDTO> Add_Server(ServerDTO dto)
        {
            var server = new Domain.Models.Server
            {
                Name = dto.Name,
                Address = dto.Address
            };

            await repository.Add(server);

            return new ServerDTO
            {
                ID = server.Id,
                ServerGUID = server.Guid,
                Address = server.Address,
                Name = server.Name,
            };
        }

        public async Task<bool> Delete_Server(ServerDTO dto)
        {
            var server = new Domain.Models.Server
            {
                Id = dto.ID,
                Guid = dto.ServerGUID,
                Name = dto.Name,
                Address = dto.Address
            };

            return await repository.Remove(server);
        }

        public async Task<ServerDTO> Update_Server(ServerDTO dto)
        {
            var server = new Domain.Models.Server
            {
                Id = dto.ID,
                Guid = dto.ServerGUID,
                Name = dto.Name,
                Address = dto.Address
            };

            await repository.Update(server);

            return new ServerDTO
            {
                ID = server.Id,
                ServerGUID = server.Guid,
                Address = server.Address,
                Name = server.Name,
            };
        }

        public async Task<List<ServerDTO>> GetAll_Server()
        {
            var result = await repository.FindQueryable<Domain.Models.Server, ServerDTO>(selector: S => new ServerDTO
            {
                ID = S.Id,
                ServerGUID = S.Guid,
                Name = S.Name,
                Address = S.Address
            });

            return result.ToList();
        }

        public async Task<ServerDTO> Get_Server(int ID)
        {
            var result = await repository.GetById<Domain.Models.Server>(ID);
            return result is not null ? new ServerDTO
            {
                ID = result.Id,
                ServerGUID = result.Guid,
                Name = result.Name,
                Address = result.Address
            } : new ServerDTO { };
        }

        //======================================================================

        public async Task<ProjectDTO> Add_Project(ProjectDTO dto)
        {
            var project = new Domain.Models.Project
            {
                Name = dto.Name,
            };

            await repository.Add(project);

            return new ProjectDTO
            {
                ID = project.Id,
                ProectGUID = project.Guid,
                Name = project.Name,
            };
        }

        public async Task<bool> Delete_Project(ProjectDTO dto)
        {
            var project = new Domain.Models.Project
            {
                Id = dto.ID,
                Guid = dto.ProectGUID,
                Name = dto.Name
            };

            return await repository.Remove(project);
        }

        public async Task<ProjectDTO> Update_Project(ProjectDTO dto)
        {
            var project = new Domain.Models.Project
            {
                Id = dto.ID,
                Guid = dto.ProectGUID,
                Name = dto.Name,
            };

            await repository.Update(project);

            return new ProjectDTO
            {
                ID = project.Id,
                ProectGUID = project.Guid,
                Name = project.Name,
            };
        }

        public async Task<List<ProjectDTO>> GetAll_Project()
        {
            var result = await repository.FindQueryable<Domain.Models.Project, ProjectDTO>(W => W.Id > 0, S => new ProjectDTO
            {
                ID = S.Id,
                ProectGUID = S.Guid,
                Name = S.Name,
                Microservices = S.MicroserviceProjects.Select(S => new MicroserviceDTO
                {
                    DestinationPath = S.IdMicroservicesNavigation.DestinationPath,
                    DestinationPort = S.IdMicroservicesNavigation.DestinationPort,
                    ID = S.IdMicroservicesNavigation.Id,
                    ISHttp = S.IdMicroservicesNavigation.Ishttp,
                    ISHttps = S.IdMicroservicesNavigation.Ishttps,
                    LoadBalancingPolicy = S.IdMicroservicesNavigation.LoadBalancingPolicy,
                    MicroserviceGUID = S.IdMicroservicesNavigation.Guid,
                    Name = S.IdMicroservicesNavigation.Name,
                    Server = S.IdMicroservicesNavigation.MicroserviceServers.Select(M=>new ServerDTO
                    {
                        ID = M.IdServerNavigation.Id,
                        ServerGUID = M.IdServerNavigation.Guid,
                        Name = M.IdServerNavigation.Name,
                        Address = M.IdServerNavigation.Address
                    }).ToList()
                }).ToList()
            });

            return result.ToList();
        }

        public async Task<ProjectDTO> Get_Project(int ID)
        {
            var result = await repository.GetById<Domain.Models.Project>(ID);
            return result is not null ? new ProjectDTO
            {
                ID = result.Id,
                ProectGUID = result.Guid,
                Name = result.Name
            } : new ProjectDTO { };
        }

        //======================================================================

        public async Task<MicroserviceDTO> Add_Microservice(MicroserviceDTO dto)
        {
            var microservice = new Domain.Models.Microservice
            {
                Name = dto.Name,
                DestinationPath = dto.DestinationPath??"",
                LoadBalancingPolicy = dto.LoadBalancingPolicy,
                DestinationPort = dto.DestinationPort??80,
                Ishttp = dto.ISHttp,
                Ishttps = dto.ISHttps,
            };

            await repository.Add(microservice);

            return new MicroserviceDTO
            {
                ID = microservice.Id,
                MicroserviceGUID = microservice.Guid,
                Name = microservice.Name,
                DestinationPath = microservice.DestinationPath,
                DestinationPort = microservice.DestinationPort,
                ISHttp = microservice.Ishttps,
                ISHttps = microservice.Ishttps,
                LoadBalancingPolicy = microservice.LoadBalancingPolicy,
            };
        }

        public async Task<bool> Delete_Microservice(MicroserviceDTO dto)
        {
            var microservice = new Domain.Models.Microservice
            {
                Id = dto.ID,
                Guid = dto.MicroserviceGUID,
                Name = dto.Name,
                DestinationPath = dto.DestinationPath,
                LoadBalancingPolicy = dto.LoadBalancingPolicy,
                DestinationPort = dto.DestinationPort,
                Ishttp = dto.ISHttp,
                Ishttps = dto.ISHttps,
            };

            return await repository.Remove(microservice);
        }

        public async Task<MicroserviceDTO> Update_Microservice(MicroserviceDTO dto)
        {
            var microservice = new Domain.Models.Microservice
            {
                Id = dto.ID,
                Guid = dto.MicroserviceGUID,
                Name = dto.Name,
                DestinationPath = dto.DestinationPath,
                LoadBalancingPolicy = dto.LoadBalancingPolicy,
                DestinationPort = dto.DestinationPort,
                Ishttp = dto.ISHttp,
                Ishttps = dto.ISHttps,
            };

            await repository.Update(microservice);

            return new MicroserviceDTO
            {
                ID = microservice.Id,
                MicroserviceGUID = microservice.Guid,
                Name = microservice.Name,
                DestinationPath = microservice.DestinationPath,
                DestinationPort = microservice.DestinationPort,
                ISHttp = microservice.Ishttps,
                ISHttps = microservice.Ishttps,
                LoadBalancingPolicy = microservice.LoadBalancingPolicy,
            };
        }

        public async Task<List<MicroserviceDTO>> GetAll_Microservice()
        {
            var result = await repository.FindQueryable<Domain.Models.Microservice, MicroserviceDTO>(W => W.Id > 0, S => new MicroserviceDTO
            {
                ID = S.Id,
                MicroserviceGUID = S.Guid,
                Name = S.Name,
                DestinationPath = S.DestinationPath,
                DestinationPort = S.DestinationPort,
                ISHttp = S.Ishttps,
                ISHttps = S.Ishttps,
                LoadBalancingPolicy = S.LoadBalancingPolicy,
                Server = S.MicroserviceServers.Select(M => new ServerDTO
                {
                    ID = M.IdServerNavigation.Id,
                    Name = M.IdServerNavigation.Name,
                    Address = M.IdServerNavigation.Address,
                    ServerGUID = M.IdServerNavigation.Guid
                }).ToList()
            });

            return result.ToList();
        }

        public async Task<MicroserviceDTO> Get_Microservice(int ID)
        {
            var result = await repository.GetById<Domain.Models.Microservice>(ID);
            return result is not null ? new MicroserviceDTO
            {
                ID = result.Id,
                MicroserviceGUID = result.Guid,
                Name = result.Name,
                DestinationPath = result.DestinationPath,
                DestinationPort = result.DestinationPort,
                ISHttp = result.Ishttps,
                ISHttps = result.Ishttps,
                LoadBalancingPolicy = result.LoadBalancingPolicy,
            } : new MicroserviceDTO { };
        }

        //======================================================================

        public async Task<MicroserviceServerDTO> Add_MicroserviceServer(int server,int microservice)
        {
            var microserviceserver = new Domain.Models.MicroserviceServer
            {
                IdServer = server,
                IdMicroservices = microservice,
            };

            await repository.Add(microserviceserver);

            return new MicroserviceServerDTO
            {
                ID = microserviceserver.Id,
                microservice = await Get_Microservice(microservice),
                server = await Get_Server(server),
            };
        }

        public async Task<bool> Delete_MicroserviceServer(int ID)
        {
            var microservice = await repository.GetById<Domain.Models.MicroserviceServer>(ID);

            return await repository.Remove(microservice);
        }

        public async Task<MicroserviceProjectDTO> Add_MicroserviceProject(int project, int microservice)
        {
            var projectmicro = new Domain.Models.MicroserviceProject
            {
                IdProject = project,
                IdMicroservices = microservice,
            };

            await repository.Add(projectmicro);

            return new MicroserviceProjectDTO
            {
                ID = projectmicro.Id,
                microservice = await Get_Microservice(microservice),
                project = await Get_Project(project),
            };
        }

        public async Task<bool> Delete_MicroserviceProject(int ID)
        {
            var microservice = await repository.GetById<Domain.Models.MicroserviceProject>(ID);

            return await repository.Remove(microservice);
        }

        public async Task<ProjectDTO> Get_ConfigProject(int IDProject)
        {
            var result = await repository.FindQueryable<Project, ProjectDTO>(W=>W.Id==IDProject , S => new ProjectDTO
            {
                ID = S.Id,
                ProectGUID = S.Guid,
                Name = S.Name,
                Microservices = S.MicroserviceProjects.Select(M => new MicroserviceDTO
                {
                    DestinationPath = M.IdMicroservicesNavigation.DestinationPath,
                    DestinationPort = M.IdMicroservicesNavigation.DestinationPort,
                    ID = M.IdMicroservicesNavigation.Id,
                    ISHttp = M.IdMicroservicesNavigation.Ishttp,
                    ISHttps = M.IdMicroservicesNavigation.Ishttps,
                    LoadBalancingPolicy = M.IdMicroservicesNavigation.LoadBalancingPolicy,
                    MicroserviceGUID = M.IdMicroservicesNavigation.Guid,
                    Name = M.IdMicroservicesNavigation.Name,
                    Server = M.IdMicroservicesNavigation.MicroserviceServers.Select(X => new ServerDTO
                    {
                        ID = X.IdServerNavigation.Id,
                        ServerGUID = X.IdServerNavigation.Guid,
                        Name = X.IdServerNavigation.Name,
                        Address = X.IdServerNavigation.Address,
                    }).ToList()
                }).ToList()
            });

            return result.FirstOrDefault();
        }

        public async Task<List<ProjectDTO>> GetAll_ConfigProject()
        {
            var result = await repository.FindQueryable<Project, ProjectDTO>(selector:S => new ProjectDTO
            {
                ID = S.Id,
                ProectGUID = S.Guid,
                Name = S.Name,
                Microservices = S.MicroserviceProjects.Select(M => new MicroserviceDTO
                {
                    DestinationPath = M.IdMicroservicesNavigation.DestinationPath,
                    DestinationPort = M.IdMicroservicesNavigation.DestinationPort,
                    ID = M.IdMicroservicesNavigation.Id,
                    ISHttp = M.IdMicroservicesNavigation.Ishttp,
                    ISHttps = M.IdMicroservicesNavigation.Ishttps,
                    LoadBalancingPolicy = M.IdMicroservicesNavigation.LoadBalancingPolicy,
                    MicroserviceGUID = M.IdMicroservicesNavigation.Guid,
                    Name = M.IdMicroservicesNavigation.Name,
                    Server = M.IdMicroservicesNavigation.MicroserviceServers.Select(X => new ServerDTO
                    {
                        ID = X.IdServerNavigation.Id,
                        ServerGUID = X.IdServerNavigation.Guid,
                        Name = X.IdServerNavigation.Name,
                        Address = X.IdServerNavigation.Address,
                    }).ToList()
                }).ToList()
            });

            return result.ToList();
        }
    }
}
