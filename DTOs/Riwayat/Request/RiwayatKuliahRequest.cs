using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Riwayat.Request
{
    public record RiwayatKuliahRequest
    {
        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20)]
        public string Nim { get; init; } = string.Empty;
    }
}