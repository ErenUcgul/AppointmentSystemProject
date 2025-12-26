using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Application.DTOs;

public record AppointmentListDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string RequestedBy { get; init; } = string.Empty;
    public DateTime RequestDate { get; init; }
    public TimeSpan StartTime { get; init; }
    public TimeSpan EndTime { get; init; }
    public AppointmentStatus Status { get; init; }
    public string BranchName { get; init; } = string.Empty;
    public string? RejectionReason { get; init; }
}