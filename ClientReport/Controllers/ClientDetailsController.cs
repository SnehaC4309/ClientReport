//using Microsoft.AspNetCore.Mvc;

//namespace ClientReport.Controllers
//{
//    [ApiController]
//    [Route("[controller]")]
//    public class ClientDetailsController : Controller
//    {
//        private readonly IClientReportService _service;

//        public ClientDetailsController(IClientReportService service)
//        {
//            _service = service;
//        }

//        [HttpPost]
//        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string scoUserId)
//        {
//            if (file == null)
//                return BadRequest("No file uploaded.");

//            try
//            {
//                var result = await _service.UploadReportAsync(file, scoUserId);
//                return Ok(new { Message = "Upload successful", result.Id });
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new { Message = "Upload failed", Error = ex.Message });
//            }
//        }
//    }
//}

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

    }
}
