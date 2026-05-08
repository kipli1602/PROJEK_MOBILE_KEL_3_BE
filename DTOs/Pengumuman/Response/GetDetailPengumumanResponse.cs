namespace astratech_apps_backend.DTOs.Pengumuman.Response
{
    public record GetDetailPengumumanResponse
    {
        public string Id { get; init; } = string.Empty;
        public string Subyek { get; init; } = string.Empty;
        public string AppId { get; init; } = string.Empty;
        public string AppNama { get; init; } = string.Empty;
        public string Untuk { get; init; } = string.Empty;
        public string Dari { get; init; } = string.Empty;
        public string Sampai { get; init; } = string.Empty;
        public string Darif { get; init; } = string.Empty;
        public string Sampaif { get; init; } = string.Empty;
        public int Wajib { get; init; }
        public string Pengumuman { get; init; } = string.Empty;
    }
}