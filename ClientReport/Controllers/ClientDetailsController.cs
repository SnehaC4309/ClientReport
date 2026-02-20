
using ClientReport.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ClientReport.Controllers
{
    [ApiController]
    [Route("api/clientdetails")]
    public class ClientDetailsController : ControllerBase
    {

        private readonly IClientReportService _service;

        public ClientDetailsController(IClientReportService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadReport(IFormFile file, [FromQuery] string scoUserId)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is required.");
            var report = await _service.UploadReportAsync(file, scoUserId);
            return Ok(report);
        }
        [HttpGet("Get")]
        public async Task<IActionResult> GetByScoUserId(
            string scoUserId)
        {
            var report = await _service.GetByScoUserIdAsync( scoUserId);
            return Ok(report);
            
        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateClient(int id,[FromBody] ClientDetails input,[FromQuery] List<string> providedFields)
        {
            var report = await _service.UpdateAsync(id, input, providedFields);
            return Ok(report);
        }


    }
}
