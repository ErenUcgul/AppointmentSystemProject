using AppointmentSystem.Application.DTOs;
using AppointmentSystem.Domain.Entities;
using AppointmentSystem.Domain.Enums;
using AppointmentSystem.Infrastructure.Repositories;

namespace AppointmentSystem.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<AppointmentListDto>> GetAppointmentsAsync(
        AppointmentStatus? status,
        DateTime? startDate,
        DateTime? endDate,
        string? searchTerm,
        int page,
        int pageSize)
    {
        var skip = (page - 1) * pageSize;
        var appointments = await _repository.GetAllAsync(status, startDate, endDate, searchTerm, skip, pageSize);
        var totalCount = await _repository.GetCountAsync(status, startDate, endDate, searchTerm);

        var items = appointments.Select(a => new AppointmentListDto
        {
            Id = a.Id,
            Title = a.Title,
            RequestedBy = a.RequestedBy,
            RequestDate = a.RequestDate,
            StartTime = a.StartTime,
            EndTime = a.EndTime,
            Status = a.Status,
            BranchName = a.Branch.Name,
            RejectionReason = a.RejectionReason
        }).ToList();

        return new PagedResult<AppointmentListDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<int> CreateAppointmentAsync(CreateAppointmentDto dto, string userId)
{
    var appointment = new Appointment
    {
        Title = dto.Title,
        Description = dto.Description,
        BranchId = dto.BranchId,
        RequestDate = dto.RequestDate.ToUniversalTime(), // BURAYI DEĞİŞTİR
        StartTime = dto.StartTime,
        EndTime = dto.EndTime,
        Status = AppointmentStatus.Pending,
        RequestedBy = userId,
        CreatedAt = DateTime.UtcNow
    };

    var created = await _repository.CreateAsync(appointment);
    return created.Id;
}

    public async Task ApproveAsync(int id, string adminId)
    {
        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı");

        if (appointment.Status != AppointmentStatus.Pending)
            throw new Exception("Sadece beklemedeki randevular onaylanabilir");

        var oldStatus = appointment.Status;
        appointment.Status = AppointmentStatus.Approved;
        appointment.UpdatedAt = DateTime.UtcNow;
        appointment.UpdatedBy = adminId;

        appointment.History.Add(new AppointmentHistory
        {
            FromStatus = oldStatus,
            ToStatus = AppointmentStatus.Approved,
            ChangedBy = adminId,
            Comment = "Randevu onaylandı",
            ChangedAt = DateTime.UtcNow
        });

        await _repository.UpdateAsync(appointment);
    }

    public async Task RejectAsync(int id, string reason, string adminId)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new Exception("Red nedeni zorunludur");

        var appointment = await _repository.GetByIdAsync(id);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı");

        if (appointment.Status != AppointmentStatus.Pending)
            throw new Exception("Sadece beklemedeki randevular reddedilebilir");

        var oldStatus = appointment.Status;
        appointment.Status = AppointmentStatus.Rejected;
        appointment.RejectionReason = reason;
        appointment.UpdatedAt = DateTime.UtcNow;
        appointment.UpdatedBy = adminId;

        appointment.History.Add(new AppointmentHistory
        {
            FromStatus = oldStatus,
            ToStatus = AppointmentStatus.Rejected,
            ChangedBy = adminId,
            Comment = reason,
            ChangedAt = DateTime.UtcNow
        });

        await _repository.UpdateAsync(appointment);
    }

    public async Task<List<BranchDto>> GetBranchesAsync()
    {
        var branches = await _repository.GetBranchesAsync();
        return branches.Select(b => new BranchDto
        {
            Id = b.Id,
            Name = b.Name,
            Location = b.Location
        }).ToList();
    }
    public async Task<AppointmentDetailDto?> GetAppointmentDetailAsync(int id)
{
    var appointment = await _repository.GetByIdAsync(id);
    if (appointment == null)
        return null;

    return new AppointmentDetailDto
    {
        Id = appointment.Id,
        Title = appointment.Title,
        Description = appointment.Description,
        BranchName = appointment.Branch.Name,
        RequestDate = appointment.RequestDate,
        StartTime = appointment.StartTime,
        EndTime = appointment.EndTime,
        Status = appointment.Status,
        RequestedBy = appointment.RequestedBy,
        RejectionReason = appointment.RejectionReason,
        CreatedAt = appointment.CreatedAt,
        UpdatedAt = appointment.UpdatedAt,
        UpdatedBy = appointment.UpdatedBy,
        History = appointment.History
            .OrderByDescending(h => h.ChangedAt)
            .Select(h => new AppointmentHistoryDto
            {
                Id = h.Id,
                FromStatus = h.FromStatus,
                ToStatus = h.ToStatus,
                ChangedBy = h.ChangedBy,
                Comment = h.Comment,
                ChangedAt = h.ChangedAt
            })
            .ToList()
    };
}
}