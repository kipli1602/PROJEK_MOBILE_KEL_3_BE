namespace astratech_apps_backend.DTOs.Pengumuman.Response
{
    public record SetBacaPengumumanResponse
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
    }
}