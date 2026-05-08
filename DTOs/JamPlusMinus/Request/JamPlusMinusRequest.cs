using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.JamPlusMinus.Request
{
    public record JamPlusMinusRequest
    {
        [Required(ErrorMessage = "NIM harus diisi.")]
        [StringLength(20)]
        public string Nim { get; init; } = string.Empty;
    }
}