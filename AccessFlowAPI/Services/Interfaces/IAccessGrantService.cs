using AccessFlowAPI.Common;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.DTOs;

namespace AccessFlowAPI.Services.Interfaces
{
    public interface IAccessGrantService
    {
        Task<List<AccessGrantResponseDto>> GetMyGrantsAsync(int userId);
        Task<List<AccessGrantResponseDto>> GetActiveGrantsAsync();
        Task<ServiceResult<AccessGrantResponseDto>> RevokeAsync(int grantId, int actorUserId, bool isIt);
        Task<bool> HasActiveGrantAsync(int userId, string resourceCode, string operation);
    }
}