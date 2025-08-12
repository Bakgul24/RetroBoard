using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RetroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbacksController : ControllerBase
    {
        IFeedbackService _feedbackService;

        public FeedbacksController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        [HttpGet("retro/{retroId}/feedbacks")]
        public IActionResult GetAll(Guid retroId)
        {
            var result = _feedbackService.GetAllByRetroId(retroId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
        [HttpGet("category/{categoryId}/feedback")]
        public IActionResult GetFeedbackByCategoryId(Guid categoryId)
        {
            var result = _feedbackService.GetFeedbackByCategoryId(categoryId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPatch("feedback/{id}/delete-status")]
        public IActionResult SetFeedbackDeletionStatus(Feedback feedback)
        {
            var result = _feedbackService.SetFeedbackDeletionStatus(feedback);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPatch("vote")]
        public IActionResult VoteForFeedback(Feedback feedback)
        {
            var result = _feedbackService.VoteForFeedback(feedback);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Add(Feedback feedback)
        {
            var result = _feedbackService.Add(feedback);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
