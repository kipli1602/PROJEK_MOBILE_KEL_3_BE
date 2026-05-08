using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Performa.Request
{
    public record PerformaPelanggaranRequest
    {
        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20)]
        public string Nim { get; init; } = string.Empty;
    }
}