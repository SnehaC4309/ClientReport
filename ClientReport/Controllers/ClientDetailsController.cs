
//using Microsoft.AspNetCore.Mvc;

//namespace ClientReport.Controllers
//{
//    [ApiController]
//    [Route("api/clientdetails")]
//    public class ClientDetailsController : ControllerBase
//    {

//        private readonly IClientReportService _service;

//        public ClientDetailsController(IClientReportService service)
//        {
//            _service = service;
//        }

//        [HttpPost("upload")]
//        public async Task<IActionResult> UploadReport(IFormFile file, [FromQuery] string scoUserId)
//        {
//            if (file == null || file.Length == 0)
//                return BadRequest("File is required.");
//            var report = await _service.UploadReportAsync(file, scoUserId);
//            return Ok(report);
//        }

//    }
//}
