using AppointmentSystem.Domain.Entities;
using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Infrastructure.Repositories;

public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync(
        AppointmentStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null,
        int skip = 0,
        int take = 10);
    
    Task<int> GetCountAsync(
        AppointmentStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null);
    
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment> CreateAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task<List<Branch>> GetBranchesAsync();
}
