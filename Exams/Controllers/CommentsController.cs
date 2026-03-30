using Exams.Models;
using Exams.Services;
using Microsoft.AspNetCore.Mvc;

namespace Exams.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentsController : ControllerBase
    {
        private readonly PredictionService _service;

        public CommentsController(PredictionService service)
        {
            _service = service;
        }

        [HttpPost("predict")]
        public IActionResult Predict([FromBody] CommentRequest request)
        {
            var result = _service.Predict(request.Text);

            return Ok(new PredictionResponse
            {
                Prediction = result.PredictedLabel,
                Probability = result.Probability
            });
        }
    }
}
