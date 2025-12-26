namespace AppointmentSystem.Application.DTOs;

public record CreateAppointmentDto
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int BranchId { get; init; }
    public DateTime RequestDate { get; init; }
    public TimeSpan StartTime { get; init; }
    public TimeSpan EndTime { get; init; }
}