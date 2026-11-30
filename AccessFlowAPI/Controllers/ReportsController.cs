using System.Security.Claims;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlowAPI.Controllers
{
    [ApiController]
    [Route("api/reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IAccessGrantService _accessGrantService;

        public ReportsController(IAccessGrantService accessGrantService)
        {
            _accessGrantService = accessGrantService;
        }

        [HttpGet("complaints")]
        public async Task<IActionResult> GetComplaintsReport()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var hasAccess = await _accessGrantService.HasActiveGrantAsync(
                userId,
                resourceCode: "complaints-report",
                operation: "Read");

            if (!hasAccess)
                return StatusCode(403, new
                {
                    message = "Access denied. You need an active 'Read' grant on 'complaints-report'."
                });

            return Ok(new
            {
                Report = "Customer Complaints Report",
                GeneratedAtUtc = DateTime.UtcNow,
                Records = new[]
                {
                    new { TicketId = "CMP-101", Customer = "Nile Tech", Status = "Open" },
                    new { TicketId = "CMP-102", Customer = "Delta Retail", Status = "Resolved" }
                }
            });
        }
    }
}