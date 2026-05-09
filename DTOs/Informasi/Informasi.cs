namespace astratech_apps_backend.DTOs.Informasi
{
    public record Informasi
    {
        public long RowNumber { get; init; } = 0;
        public string Id { get; init; } = string.Empty;
        public string Subyek { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTime Tanggal { get; init; }
        public DateTime Date { get; init; }
        public bool IsRead { get; init; }
        public string AppId { get; init; } = string.Empty;
        public string AppNama { get; init; } = string.Empty;
        public string Untuk { get; init; } = string.Empty;
        public string Dari { get; init; } = string.Empty;
        public string Sampai { get; init; } = string.Empty;
        public string Darif { get; init; } = string.Empty;
        public string Sampaif { get; init; } = string.Empty;
        public int Wajib { get; init; }
        public string IsiPengumuman { get; init; } = string.Empty;
    }
}