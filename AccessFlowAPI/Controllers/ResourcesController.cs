using AccessFlowAPI.DTOs;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class ResourcesController : ControllerBase
    {
        private readonly IResourceService _resourceService;

        public ResourcesController(IResourceService resourceService)
        {
            _resourceService = resourceService;
        }

        [HttpGet("catalog")]
        public async Task<ActionResult<List<CategoryCatalogDto>>> GetCatalog()
        {
            var catalog = await _resourceService.GetCatalogAsync();
            return Ok(catalog);
        }
    }
}