using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Domain.Entities;

public class AppointmentHistory
{
    public int Id { get; set; }
    
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
    
    public AppointmentStatus FromStatus { get; set; }
    public AppointmentStatus ToStatus { get; set; }
    
    public string ChangedBy { get; set; } = string.Empty;
    public string? Comment { get; set; }
    
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}