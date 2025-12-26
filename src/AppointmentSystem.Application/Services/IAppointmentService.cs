using AppointmentSystem.Application.DTOs;
using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Application.Services;

public interface IAppointmentService
{
    Task<PagedResult<AppointmentListDto>> GetAppointmentsAsync(
        AppointmentStatus? status,
        DateTime? startDate,
        DateTime? endDate,
        string? searchTerm,
        int page,
        int pageSize);

    Task<int> CreateAppointmentAsync(CreateAppointmentDto dto, string userId);
    Task ApproveAsync(int id, string adminId);
    Task RejectAsync(int id, string reason, string adminId);
    Task<List<BranchDto>> GetBranchesAsync();

    Task<AppointmentDetailDto?> GetAppointmentDetailAsync(int id);
}
