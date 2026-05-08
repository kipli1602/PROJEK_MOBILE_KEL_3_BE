using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request
{
    public record GetRpsRequest
    {
        public string Status { get; init; } = string.Empty;
        public string OrderBy { get; init; } = string.Empty;
        public string ThAjaran { get; init; } = string.Empty;
        public string Semester { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public string KonId { get; init; } = string.Empty;
    }
}