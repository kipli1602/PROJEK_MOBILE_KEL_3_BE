namespace astratech_apps_backend.DTOs.LoginSIA.Response
{
    public record LoginSIAResponse
    {
        public string Result { get; init; } = string.Empty;
        public string Npk { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public string Nama { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Struktur { get; init; } = string.Empty;
        public string Jabatan { get; init; } = string.Empty;
        public string StrukturId { get; init; } = string.Empty;
        public string JabatanId { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
    }
}