namespace AppointmentSystem.Application.DTOs;

public record ApproveRejectDto
{
    public string? RejectionReason { get; init; }
}
