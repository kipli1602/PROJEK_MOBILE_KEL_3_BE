namespace astratech_apps_backend.DTOs.Informasi.Response
{
    public record SetBacaInformasiResponse
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
    }
}