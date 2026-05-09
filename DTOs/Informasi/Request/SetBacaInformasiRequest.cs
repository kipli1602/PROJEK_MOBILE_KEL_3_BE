using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Informasi.Request
{
    public record SetBacaInformasiRequest
    {
        [Required(ErrorMessage = "ID informasi harus diisi.")]
        public string PenId { get; init; } = string.Empty;

        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20, ErrorMessage = "NIM maksimal 20 karakter.")]
        public string Nim { get; init; } = string.Empty;
    }
}