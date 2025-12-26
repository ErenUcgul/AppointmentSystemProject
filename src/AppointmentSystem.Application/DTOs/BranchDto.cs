namespace AppointmentSystem.Application.DTOs;

public record BranchDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
}