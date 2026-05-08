using System.ComponentModel.DataAnnotations;

namespace astratech_apps_backend.DTOs.LoginSIA.Request
{
    public record LoginSIARequest
    {
        [Required(ErrorMessage = "Username harus diisi.")]
        [StringLength(50)]
        public string Username { get; init; } = string.Empty;

        [Required(ErrorMessage = "Password harus diisi.")]
        public string Password { get; init; } = string.Empty;
    }
}