using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Informasi.Request
{
    public record InformasiRequest
    {
        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20, ErrorMessage = "NIM maksimal 20 karakter.")]
        public string Nim { get; init; } = string.Empty;
    }
}