namespace astratech_apps_backend.DTOs.Performa.Response
{
    public record PerformaKehadiranResponse
    {
        public string Semester { get; init; } = string.Empty;
        public decimal Persentase { get; init; }
    }
}