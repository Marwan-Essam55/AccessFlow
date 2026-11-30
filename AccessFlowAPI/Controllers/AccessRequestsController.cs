using System.Security.Claims;
using AccessFlowAPI.Common;
using AccessFlowAPI.DTOs.AccessRequests;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlowAPI.Controllers
{
    [ApiController]
    [Route("api/access-requests")]
    [Authorize]
    public class AccessRequestsController : ControllerBase
    {
        private readonly IAccessRequestService _accessRequestService;

        public AccessRequestsController(IAccessRequestService accessRequestService)
        {
            _accessRequestService = accessRequestService;
        }

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<ActionResult<AccessRequestResponseDto>> Create([FromBody] CreateAccessRequestDto dto)
        {
            var result = await _accessRequestService.CreateAsync(GetCurrentUserId(), dto);
            return ToActionResult(result);
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<AccessRequestResponseDto>>> GetMyRequests()
        {
            var requests = await _accessRequestService.GetMyRequestsAsync(GetCurrentUserId());
            return Ok(requests);
        }

        [HttpGet("pending-manager")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<List<AccessRequestResponseDto>>> GetPendingForManager()
        {
            var requests = await _accessRequestService.GetPendingForManagerAsync(GetCurrentUserId());
            return Ok(requests);
        }

        [HttpPost("{id:int}/manager-decision")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<AccessRequestResponseDto>> ManagerDecision(
            int id, [FromBody] RequestDecisionDto dto)
        {
            var result = await _accessRequestService.ManagerDecisionAsync(id, GetCurrentUserId(), dto);
            return ToActionResult(result);
        }

        [HttpGet("pending-it")]
        [Authorize(Roles = "IT")]
        public async Task<ActionResult<List<AccessRequestResponseDto>>> GetPendingForIt()
        {
            var requests = await _accessRequestService.GetPendingForItAsync();
            return Ok(requests);
        }

        [HttpPost("{id:int}/it-decision")]
        [Authorize(Roles = "IT")]
        public async Task<ActionResult<AccessRequestResponseDto>> ItDecision(
            int id, [FromBody] RequestDecisionDto dto)
        {
            var result = await _accessRequestService.ItDecisionAsync(id, GetCurrentUserId(), dto);
            return ToActionResult(result);
        }

        private int GetCurrentUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private ActionResult<T> ToActionResult<T>(ServiceResult<T> result)
        {
            if (result.IsSuccess)
                return StatusCode(result.StatusCode, result.Data);

            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }
    }
}