using Business.Abstract;
using Entity.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RetroAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        ICommentService _commentService;
        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("feedback/{feedbackId}/comments")]
        public IActionResult GetAll(Guid feedbackId)
        {
            var result = _commentService.GetAllByFeedbackId(feedbackId);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPost("add")]
        public IActionResult Post(Comment comment)
        {
            var result = _commentService.Add(comment);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpDelete("delete")]
        public IActionResult Delete(Comment comment)
        {
            var result = _commentService.Delete(comment);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}
