using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Jadwal.Request
{
    public record JadwalDetailRequest
    {
        public string JadId { get; init; } = string.Empty;
        public string OrderBy { get; init; } = string.Empty;
        public string Semester { get; init; } = string.Empty;
        public string Kelas { get; init; } = string.Empty;
        public string WaktuAwal { get; init; } = string.Empty;
        public string WaktuAkhir { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public string Mode { get; init; } = string.Empty;
    }
}