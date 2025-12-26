using System.Net.Http.Json;
using AppointmentSystem.Application.DTOs;
using AppointmentSystem.Domain.Enums;

namespace AppointmentSystem.Web.Services;

public class AppointmentApiService
{
    private readonly HttpClient _http;

    public AppointmentApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<PagedResult<AppointmentListDto>?> GetAppointmentsAsync(
        AppointmentStatus? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? searchTerm = null,
        int page = 1,
        int pageSize = 10)
    {
        var queryParams = new List<string> { $"page={page}", $"pageSize={pageSize}" };

        if (status.HasValue) queryParams.Add($"status={status.Value}");
        if (startDate.HasValue) queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        if (!string.IsNullOrWhiteSpace(searchTerm))
            queryParams.Add($"searchTerm={Uri.EscapeDataString(searchTerm)}");

        var url = $"api/appointments?{string.Join("&", queryParams)}";
        return await _http.GetFromJsonAsync<PagedResult<AppointmentListDto>>(url);
    }

    public async Task<int> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/appointments", dto);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<CreateResponse>();
        return result?.Id ?? 0;
    }

    public async Task ApproveAppointmentAsync(int id)
    {
        var response = await _http.PostAsync($"api/appointments/{id}/approve", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task RejectAppointmentAsync(int id, string reason)
    {
        var response = await _http.PostAsJsonAsync($"api/appointments/{id}/reject",
            new ApproveRejectDto { RejectionReason = reason });
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<BranchDto>?> GetBranchesAsync()
    {
        return await _http.GetFromJsonAsync<List<BranchDto>>("api/branches");
    }


    private record CreateResponse(int Id);
    public async Task<AppointmentDetailDto?> GetAppointmentDetailAsync(int id)
{
    return await _http.GetFromJsonAsync<AppointmentDetailDto>($"api/appointments/{id}");
}
}