using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RetroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetroCategoriesController : ControllerBase
    {
        IRetroCategoryService _retroCategoryService;

        public RetroCategoriesController(IRetroCategoryService retroCategoryService)
        {
            _retroCategoryService = retroCategoryService;   
        }

        [HttpGet("common-id/{retroId}/{categoryId}")]
        public IActionResult Get(Guid categoryId, Guid retroId)
        {
            var result = _retroCategoryService.GetByIds(retroId, categoryId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Add(RetroCategory retroCategory)
        {
            var result = _retroCategoryService.Add(retroCategory);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
        [HttpDelete("delete")]
        public IActionResult Delete(RetroCategory retroCategory)
        {
            var result = _retroCategoryService.Delete(retroCategory);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpGet("retro/{retroId}/categories")]
        public IActionResult GetByRetroId(Guid retroId)
        {
            var result = _retroCategoryService.GetCategoryIdsByRetroId(retroId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
