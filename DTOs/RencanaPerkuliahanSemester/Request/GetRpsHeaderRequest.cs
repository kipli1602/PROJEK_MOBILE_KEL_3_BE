using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request
{
    public record GetRpsHeaderRequest
    {
        [Required(ErrorMessage = "RPS ID harus diisi.")]
        public string RpsId { get; init; } = string.Empty;
    }
}