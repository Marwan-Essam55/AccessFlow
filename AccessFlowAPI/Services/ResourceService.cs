using AccessFlow;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AccessFlowAPI.Services
{
    public class ResourceService : IResourceService
    {
        private readonly AppDbcontext _context;

        public ResourceService(AppDbcontext context)
        {
            _context = context;
        }

        public async Task<List<CategoryCatalogDto>> GetCatalogAsync()
        {
            return await _context.ResourceCategories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryCatalogDto
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Resources = c.Resources
                        .OrderBy(r => r.Name)
                        .Select(r => new ResourceItemDto
                        {
                            ResourceId = r.ResourceId,
                            Code = r.Code,
                            Name = r.Name,
                            Permissions = r.Permissions
                                .OrderBy(p => p.Operation)
                                .Select(p => new PermissionItemDto
                                {
                                    PermissionId = p.PermissionId,
                                    Operation = p.Operation
                                }).ToList()
                        }).ToList()
                })
                .ToListAsync();
        }
    }
}