using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    
    public DateTime RequestDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Draft;
    
    public string RequestedBy { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    
    public ICollection<AppointmentHistory> History { get; set; } = new List<AppointmentHistory>();
}