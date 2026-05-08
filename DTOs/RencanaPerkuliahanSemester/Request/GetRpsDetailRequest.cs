using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request
{
    public record GetRpsDetailRequest
    {
        [Required(ErrorMessage = "RPS ID harus diisi.")]
        public string RpsId { get; init; } = string.Empty;

        public string Kelas { get; init; } = string.Empty;

        public string Username { get; init; } = string.Empty;
    }
}