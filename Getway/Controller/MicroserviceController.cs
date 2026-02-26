using Getway.DataAcess;
using Getway.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Getway.Controller
{
    [Route("API/[controller]")]
    [ApiController]
    public class MicroserviceController(IConfigmanager CFManager) : ControllerBase
    {
        [HttpPost("AddMicroservice")]
        public async Task<IActionResult> AddMicroservice([FromBody] MicroserviceDTO entity)
            => Ok(await CFManager.Add_Microservice(entity));

        [HttpPut("UpdateMicroservice")]
        public async Task<IActionResult> UpdateMicroservice([FromBody] MicroserviceDTO entity)
            => Ok(await CFManager.Update_Microservice(entity));

        [HttpDelete("DeleteMicroservice")]
        public async Task<IActionResult> DeleteMicroservice([FromBody] MicroserviceDTO entity)
            => Ok(await CFManager.Delete_Microservice(entity));

        [HttpGet("GetMicroservice")]
        public async Task<IActionResult> GetMicroservice()
            => Ok(await CFManager.GetAll_Microservice());
    }
}
