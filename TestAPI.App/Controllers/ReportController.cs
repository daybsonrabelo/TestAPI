using Microsoft.AspNetCore.Mvc;
using TestAPI.Application.DTO;
using TestAPI.Application.Interfaces;
using TestAPI.Application.Response;

namespace TestAPI.App.Controllers
{
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("api/reports/{status}")]
        public Task<List<ReportResponse>> GetReportsByStatus(string status)
        {
            var data = _reportService.GetReportsByStatus(status);
            return data;
        }

        [HttpPost("api/reports")]
        public Task<bool> CreateReport(CreateReportDTO request)
        {
            var data = _reportService.CreateReport(request);
            if (data != null)
            {
                return data;
            }
            return null;
            //return BadRequest();
        }
    }
}
