using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Informasi.Request
{
    public record InformasiDetailRequest
    {
        [Required(ErrorMessage = "ID informasi harus diisi.")]
        public string Id { get; init; } = string.Empty;
    }
}