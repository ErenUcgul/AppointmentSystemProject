using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Application.DTOs;

public record AppointmentDetailDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string BranchName { get; init; } = string.Empty;
    public DateTime RequestDate { get; init; }
    public TimeSpan StartTime { get; init; }
    public TimeSpan EndTime { get; init; }
    public AppointmentStatus Status { get; init; }
    public string RequestedBy { get; init; } = string.Empty;
    public string? RejectionReason { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public string? UpdatedBy { get; init; }
    public List<AppointmentHistoryDto> History { get; init; } = new();
}

public record AppointmentHistoryDto
{
    public int Id { get; init; }
    public AppointmentStatus FromStatus { get; init; }
    public AppointmentStatus ToStatus { get; init; }
    public string ChangedBy { get; init; } = string.Empty;
    public string? Comment { get; init; }
    public DateTime ChangedAt { get; init; }
}