using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.Pengumuman.Request
{
    public record GetDetailPengumumanRequest
    {
        [Required(ErrorMessage = "ID pengumuman harus diisi.")]
        public string Id { get; init; } = string.Empty;
    }
}