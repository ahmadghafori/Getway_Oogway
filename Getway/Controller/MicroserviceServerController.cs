using Getway.DataAcess;
using Microsoft.AspNetCore.Mvc;

namespace Getway.Controller
{
    [Route("API/[controller]")]
    [ApiController]
    public class MicroserviceMicroserviceServerController(IConfigmanager CFManager) : ControllerBase
    {
        [HttpPost("AddMicroserviceServer")]
        public async Task<IActionResult> AddMicroserviceServer([FromHeader] int IDServer, [FromHeader] int IDMicroservice)
               => Ok(await CFManager.Add_MicroserviceServer(IDServer, IDMicroservice));

        [HttpDelete("DeleteMicroserviceServer")]
        public async Task<IActionResult> DeleteMicroserviceServer([FromHeader] int ID)
            => Ok(await CFManager.Delete_MicroserviceServer(ID));


        [HttpPost("AddMicroserviceProject")]
        public async Task<IActionResult> AddMicroserviceProject([FromHeader] int IDProject, [FromHeader] int IDMicroservice)
          => Ok(await CFManager.Add_MicroserviceProject(IDProject, IDMicroservice));

        [HttpDelete("DeleteMicroserviceProject")]
        public async Task<IActionResult> DeleteMicroserviceProject([FromHeader] int ID)
            => Ok(await CFManager.Delete_MicroserviceProject(ID));


        [HttpGet("GetProjectConfig")]
        public async Task<IActionResult> GetMicroserviceServer([FromHeader] int ID)
            => Ok(await CFManager.Get_ConfigProject(ID));


        [HttpGet("GetAllProjectConfig")]
        public async Task<IActionResult> GetAllProjectConfig()
            => Ok(await CFManager.GetAll_ConfigProject());
    }
}
