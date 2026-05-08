namespace astratech_apps_backend.DTOs.Jadwal.Response
{
    public record JadwalDetailResponse
    {
        public string Hari { get; init; } = string.Empty;
        public string WaktuMulai { get; init; } = string.Empty;
        public string WaktuSelesai { get; init; } = string.Empty;
        public string KodeMataKuliah { get; init; } = string.Empty;
        public string MataKuliah { get; init; } = string.Empty;
        public string Ruangan { get; init; } = string.Empty;
        public string Dosen { get; init; } = string.Empty;
        public string Kelas { get; init; } = string.Empty;
    }
}