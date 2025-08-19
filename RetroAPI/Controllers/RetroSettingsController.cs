using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RetroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetroSettingsController : ControllerBase
    {
        IRetroSettingService _retroSettingService;

        public RetroSettingsController(IRetroSettingService retroSettingService)
        {
            _retroSettingService = retroSettingService;
        }

        [HttpGet("team/{teamId}/settings")]
        public IActionResult Get(Guid teamId)
        {
            var result = _retroSettingService.GetRetroSettingByRetroId(teamId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Post(RetroSetting retroSetting)
        {
            var result = _retroSettingService.Add(retroSetting);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpDelete("delete")]
        public IActionResult Delete(RetroSetting retroSetting)
        {
            var result = _retroSettingService.Delete(retroSetting);

            if(result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
