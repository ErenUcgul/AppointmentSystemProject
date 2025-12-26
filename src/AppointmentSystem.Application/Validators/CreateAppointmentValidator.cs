using FluentValidation;
using AppointmentSystem.Application.DTOs;

namespace AppointmentSystem.Application.Validators;

public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDto>
{
    public CreateAppointmentValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Başlık zorunludur")
            .MaximumLength(200).WithMessage("Başlık en fazla 200 karakter olabilir");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir");

        RuleFor(x => x.BranchId)
            .GreaterThan(0).WithMessage("Şube seçimi zorunludur");

        RuleFor(x => x.RequestDate)
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("Talep tarihi bugünden önce olamaz");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime)
            .WithMessage("Bitiş saati, başlangıç saatinden sonra olmalı");

        RuleFor(x => x.StartTime)
            .Must(time => time >= TimeSpan.Zero && time < TimeSpan.FromHours(24))
            .WithMessage("Başlangıç saati geçerli bir saat olmalı (00:00 - 23:59)");

        RuleFor(x => x.EndTime)
            .Must(time => time >= TimeSpan.Zero && time <= TimeSpan.FromHours(24))
            .WithMessage("Bitiş saati geçerli bir saat olmalı (00:00 - 24:00)");
    }
}