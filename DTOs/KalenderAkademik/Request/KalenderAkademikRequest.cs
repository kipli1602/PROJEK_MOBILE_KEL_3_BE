using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.KalenderAkademik.Request
{
    public record KalenderAkademikRequest
    {
        public string Tahun { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }
}