namespace astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response
{
    public record GetRpsResponse
    {
        public string RpsId { get; init; } = string.Empty;
        public string KodeMataKuliah { get; init; } = string.Empty;
        public string MataKuliah { get; init; } = string.Empty;
        public int Sks { get; init; }
        public string DosenPengampu { get; init; } = string.Empty;
        public string Kelas { get; init; } = string.Empty;
    }
} 