using AccessFlowAPI.DTOs.AuditEvents;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlowAPI.Controllers
{
    [ApiController]
    [Route("api/audit-events")]
    [Authorize(Roles = "IT")]
    public class AuditEventsController : ControllerBase
    {
        private readonly IAuditService _auditService;

        public AuditEventsController(IAuditService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet]
        public async Task<ActionResult<AuditEventsPageDto>> GetEvents(
            [FromQuery] int? requestId,
            [FromQuery] string? eventType,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _auditService.GetEventsAsync(requestId, eventType, page, pageSize);
            return Ok(result);
        }
    }
}