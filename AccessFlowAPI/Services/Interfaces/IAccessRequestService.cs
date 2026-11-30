using AccessFlowAPI.Common;
using AccessFlowAPI.DTOs.AccessRequests;

namespace AccessFlowAPI.Services.Interfaces
{
    public interface IAccessRequestService
    {
        Task<ServiceResult<AccessRequestResponseDto>> CreateAsync(int requesterId, CreateAccessRequestDto dto);
        Task<List<AccessRequestResponseDto>> GetMyRequestsAsync(int requesterId);

        Task<List<AccessRequestResponseDto>> GetPendingForManagerAsync(int managerId);
        Task<ServiceResult<AccessRequestResponseDto>> ManagerDecisionAsync(int requestId, int managerId, RequestDecisionDto dto);

        Task<List<AccessRequestResponseDto>> GetPendingForItAsync();
        Task<ServiceResult<AccessRequestResponseDto>> ItDecisionAsync(int requestId, int itUserId, RequestDecisionDto dto);
    }
}