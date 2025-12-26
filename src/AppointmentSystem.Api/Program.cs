using Microsoft.EntityFrameworkCore;
using FluentValidation;
using AppointmentSystem.Infrastructure.Data;
using AppointmentSystem.Infrastructure.Repositories;
using AppointmentSystem.Application.Services;
using AppointmentSystem.Application.DTOs;
using AppointmentSystem.Application.Validators;
using AppointmentSystem.Domain.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateAppointmentValidator>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("http://localhost:5274", "https://localhost:5274")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowBlazor");

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await context.Database.EnsureDeletedAsync();
    await context.Database.EnsureCreatedAsync();
}

app.MapGet("/api/appointments", async (
    IAppointmentService service,
    AppointmentStatus? status,
    DateTime? startDate,
    DateTime? endDate,
    string? searchTerm,
    int page = 1,
    int pageSize = 10) =>
{
    var result = await service.GetAppointmentsAsync(status, startDate, endDate, searchTerm, page, pageSize);
    return Results.Ok(result);
})
.WithName("GetAppointments")
.WithTags("Appointments");

app.MapPost("/api/appointments", async (
    CreateAppointmentDto dto,
    IAppointmentService service,
    IValidator<CreateAppointmentDto> validator) =>
{
    var validationResult = await validator.ValidateAsync(dto);
    if (!validationResult.IsValid)
    {
        return Results.BadRequest(new
        {
            errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
        });
    }

    try
    {
        var userId = "user1";
        var id = await service.CreateAppointmentAsync(dto, userId);
        return Results.Created($"/api/appointments/{id}", new { id, message = "Randevu başarıyla oluşturuldu" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("CreateAppointment")
.WithTags("Appointments");

app.MapPost("/api/appointments/{id}/approve", async (
    int id,
    IAppointmentService service) =>
{
    try
    {
        var adminId = "admin";
        await service.ApproveAsync(id, adminId);
        return Results.Ok(new { message = "Randevu onaylandı" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("ApproveAppointment")
.WithTags("Admin");

app.MapPost("/api/appointments/{id}/reject", async (
    int id,
    ApproveRejectDto dto,
    IAppointmentService service) =>
{
    try
    {
        if (string.IsNullOrWhiteSpace(dto.RejectionReason))
        {
            return Results.BadRequest(new { message = "Red nedeni zorunludur" });
        }

        var adminId = "admin";
        await service.RejectAsync(id, dto.RejectionReason, adminId);
        return Results.Ok(new { message = "Randevu reddedildi" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("RejectAppointment")
.WithTags("Admin");

app.MapGet("/api/branches", async (IAppointmentService service) =>
{
    var branches = await service.GetBranchesAsync();
    return Results.Ok(branches);
})
.WithName("GetBranches")
.WithTags("Branches");

app.MapGet("/api/appointments/{id}", async (
    int id,
    IAppointmentService service) =>
{
    try
    {
        var appointment = await service.GetAppointmentDetailAsync(id);
        if (appointment == null)
            return Results.NotFound(new { message = "Randevu bulunamadı" });
        
        return Results.Ok(appointment);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("GetAppointmentDetail")
.WithTags("Appointments");

app.Run();