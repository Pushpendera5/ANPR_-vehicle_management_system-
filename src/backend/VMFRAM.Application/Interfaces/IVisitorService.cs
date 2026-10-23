using VMFRAM.Application.Common;
using VMFRAM.Application.DTOs;

namespace VMFRAM.Application.Interfaces;

public interface IVisitorService
{
    Task<PagedResult<VisitorDto>> GetVisitorsAsync(string? search, string? status, bool? expiringSoon, bool? currentlyInside, int page, int pageSize);
    Task<VisitorDto?> GetVisitorByIdAsync(Guid id);
    Task<VisitorDto> RegisterVisitorAsync(CreateVisitorDto dto, string username);
    Task<VisitorDto> UpdateVisitorAsync(Guid id, UpdateVisitorDto dto, string username);
    Task<bool> DeleteVisitorAsync(Guid id, string username);
    Task<bool> ApproveVisitorAsync(Guid id, VisitorApprovalActionDto dto, string username);
    Task<bool> RejectVisitorAsync(Guid id, VisitorApprovalActionDto dto, string username);
    Task<VisitorVisitDto> CheckInVisitorAsync(CheckInVisitorDto dto, string username);
    Task<VisitorVisitDto> CheckOutVisitorAsync(Guid visitId, CheckOutVisitorDto dto, string username);
    Task<PagedResult<VisitorVisitDto>> GetVisitorVisitsAsync(Guid? visitorId, int page, int pageSize);
    Task<List<VisitorDto>> GetExpiringPermissionsAsync(int daysThreshold);
    Task<List<VisitorVisitDto>> GetCurrentlyInsideVisitorsAsync();
}
