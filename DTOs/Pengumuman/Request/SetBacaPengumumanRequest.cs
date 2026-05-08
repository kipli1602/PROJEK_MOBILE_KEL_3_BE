using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Pengumuman.Request
{
    public record SetBacaPengumumanRequest
    {
        [Required(ErrorMessage = "ID pengumuman harus diisi.")]
        public string PenId { get; init; } = string.Empty;

        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20)]
        public string Nim { get; init; } = string.Empty;
    }
}