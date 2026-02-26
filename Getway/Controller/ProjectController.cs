using Getway.DataAcess;
using Getway.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Getway.Controller
{
    [Route("API/[controller]")]
    [ApiController]
    public class ProjectController(IConfigmanager CFManager) : ControllerBase
    {
        [HttpPost("AddProject")]
        public async Task<IActionResult> AddProject([FromBody] ProjectDTO entity)
            => Ok(await CFManager.Add_Project(entity));

        [HttpPut("UpdateProject")]
        public async Task<IActionResult> UpdateProject([FromBody] ProjectDTO entity)
            => Ok(await CFManager.Update_Project(entity));

        [HttpDelete("DeleteProject")]
        public async Task<IActionResult> DeleteProject([FromBody] ProjectDTO entity)
            => Ok(await CFManager.Delete_Project(entity));

        [HttpGet("GetProject")]
        public async Task<IActionResult> GetProject()
            => Ok(await CFManager.GetAll_Project());
    }
}
