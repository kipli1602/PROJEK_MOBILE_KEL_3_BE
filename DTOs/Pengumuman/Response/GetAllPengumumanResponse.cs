namespace astratech_apps_backend.DTOs.Pengumuman.Response
{
    public record GetAllPengumumanResponse
    {
        public string Id { get; init; } = string.Empty;
        public string Subyek { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTime Tanggal { get; init; }
        public DateTime Date { get; init; }
        public bool IsRead { get; init; }
    }
}