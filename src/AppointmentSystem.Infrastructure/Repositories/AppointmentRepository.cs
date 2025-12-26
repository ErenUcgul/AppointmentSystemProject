using Microsoft.EntityFrameworkCore;
using AppointmentSystem.Domain.Entities;
using AppointmentSystem.Domain.Enums;
using AppointmentSystem.Infrastructure.Data;

namespace AppointmentSystem.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _context;

    public AppointmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync(
        AppointmentStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null,
        int skip = 0,
        int take = 10)
    {
        var query = _context.Appointments
            .Include(a => a.Branch)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        if (startDate.HasValue)
            query = query.Where(a => a.RequestDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.RequestDate <= endDate.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(a =>
                a.Title.ToLower().Contains(searchTerm) ||
                a.RequestedBy.ToLower().Contains(searchTerm));
        }

        return await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync(
        AppointmentStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null)
    {
        var query = _context.Appointments.AsQueryable();

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        if (startDate.HasValue)
            query = query.Where(a => a.RequestDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.RequestDate <= endDate.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            query = query.Where(a =>
                a.Title.ToLower().Contains(searchTerm) ||
                a.RequestedBy.ToLower().Contains(searchTerm));
        }

        return await query.CountAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Branch)
            .Include(a => a.History)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Appointment> CreateAsync(Appointment appointment)
    {
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        _context.Appointments.Update(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Branch>> GetBranchesAsync()
    {
        return await _context.Branches
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .ToListAsync();
    }
}