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

        [HttpPatch("feedback/{id}/delete-status")]
        public IActionResult SetFeedbackDeletionStatus(Feedback feedback, bool status)
        {
            var result = _feedbackService.SetFeedbackDeletionStatus(feedback, status);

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

        [HttpGet("get/{categoryId}/{retroId}")]
        public IActionResult GetFeedbackById(Guid categoryId, Guid retroId)
        {
            var result = _feedbackService.GetFeedbackById(categoryId, retroId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpDelete("delete/{feedbackId}")]
        public IActionResult Delete(Guid feedbackId)
        {
            var result = _feedbackService.Delete(feedbackId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
