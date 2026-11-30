using AccessFlowAPI.DTOs;

namespace AccessFlowAPI.Services.Interfaces
{
    public interface IResourceService
    {
        Task<List<CategoryCatalogDto>> GetCatalogAsync();
    }
}