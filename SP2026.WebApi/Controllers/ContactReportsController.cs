using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;

namespace SP2026.WebApi.Controllers
{
    [ApiController]
    [Route("api/contact-reports")]
    public class ContactReportsController : Controller
    {
        private readonly IContactReportService _reportService;

        public ContactReportsController( IContactReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ContactReportModel>>> Get()
        {
            var reports = await _reportService.GetReportsAsync();

            return Ok(reports);
        }
    }
}
