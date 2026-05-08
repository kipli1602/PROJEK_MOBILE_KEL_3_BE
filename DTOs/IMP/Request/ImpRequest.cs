using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Imp.Request
{
    public record ImpRequest
    {
        public string Role { get; init; } = string.Empty;

        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20)]
        public string Nim { get; init; } = string.Empty;
    }
}