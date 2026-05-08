namespace astratech_apps_backend.DTOs.Imp.Response
{
    public record ImpResponse
    {
        public string ImpId { get; init; } = string.Empty;
        public string MataKuliah { get; init; } = string.Empty;
        public DateTime WaktuMulai { get; init; }
        public DateTime WaktuSelesai { get; init; }
        public string Jenis { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string Alasan { get; init; } = string.Empty;
    }
} 