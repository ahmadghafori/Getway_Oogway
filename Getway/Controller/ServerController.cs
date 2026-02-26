using Getway.DataAcess;
using Getway.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Getway.Controller
{
    [Route("API/[controller]")]
    [ApiController]
    public class ServerController(IConfigmanager CFManager) : ControllerBase
    {
        [HttpPost("AddServer")]
        public async Task<IActionResult> AddServer([FromBody] ServerDTO entity)
         => Ok(await CFManager.Add_Server(entity));

        [HttpPut("UpdateServer")]
        public async Task<IActionResult> UpdateServer([FromBody] ServerDTO entity)
            => Ok(await CFManager.Update_Server(entity));

        [HttpDelete("DeleteServer")]
        public async Task<IActionResult> DeleteServer([FromBody] ServerDTO entity)
            => Ok(await CFManager.Delete_Server(entity));

        [HttpGet("GetServer")]
        public async Task<IActionResult> GetServer()
            => Ok(await CFManager.GetAll_Server());
    }
}
