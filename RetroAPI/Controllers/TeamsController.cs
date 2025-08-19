using Business.Abstract;
using Business.Concrete;
using DataAccess.Concrete.EntityFrameWork;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RetroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        ITeamService _teamService;
        public TeamsController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        [HttpGet("getall")]
        public IActionResult Get()
        {
            var result = _teamService.GetAll();

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Post(Team team)
        {
            var result = _teamService.Add(team);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpDelete("delete")]
        public IActionResult Delete(Team team)
        {
            var result = _teamService.Delete(team);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpDelete("delete/{teamId}")]
        public IActionResult DeleteByTeamId(Guid teamId)
        {
            var result = _teamService.DeleteByTeamId(teamId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
