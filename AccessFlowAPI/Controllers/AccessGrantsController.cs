using AccessFlowAPI.Common;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AccessFlowAPI.Controllers
{
    [ApiController]
    [Route("api/access-grants")]
    [Authorize]
    public class AccessGrantsController : ControllerBase
    {
        private readonly IAccessGrantService _accessGrantService;

        public AccessGrantsController(IAccessGrantService accessGrantService)
        {
            _accessGrantService = accessGrantService;
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<AccessGrantResponseDto>>> GetMyGrants()
        {
            var grants = await _accessGrantService.GetMyGrantsAsync(GetCurrentUserId());
            return Ok(grants);
        }

        [HttpGet("active")]
        [Authorize(Roles = "IT")]
        public async Task<ActionResult<List<AccessGrantResponseDto>>> GetActiveGrants()
        {
            var grants = await _accessGrantService.GetActiveGrantsAsync();
            return Ok(grants);
        }

        [HttpPost("{id:int}/revoke")]
        [Authorize(Roles = "IT,Manager")]
        public async Task<ActionResult<AccessGrantResponseDto>> Revoke(int id)
        {
            var isIt = User.IsInRole("IT");
            var result = await _accessGrantService.RevokeAsync(id, GetCurrentUserId(), isIt);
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