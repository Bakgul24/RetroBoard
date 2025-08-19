using Business.Abstract;
using Entity.Concrete;
using Entity.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RetroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetrosController : ControllerBase
    {
        IRetroService _retroService;

        public RetrosController(IRetroService retroService)
        {
            _retroService = retroService; 
        }

        [HttpGet("team/{teamId}/retros")]
        public IActionResult Get(Guid teamId)
        {
            var result = _retroService.GetAllByTeamId(teamId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Post(Retro retro)
        {
            var result = _retroService.Add(retro);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpDelete("delete/{retroId}")]
        public IActionResult DeleteByRetroId(Guid retroId)
        {
            var result =_retroService.DeleteByRetroId(retroId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add/retroWithSetting")]
        public IActionResult AddRetroWithSetting(RetroWithSettingDto retroWithSetting)
        {
            var result = _retroService.AddRetroWithSettings(retroWithSetting);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
