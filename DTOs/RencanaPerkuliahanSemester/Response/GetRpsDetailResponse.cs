namespace astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response
{
    public record GetRpsDetailResponse
    {
        public int PertemuanKe { get; init; }
        public string SubCpmk { get; init; } = string.Empty;
        public string Materi { get; init; } = string.Empty;
        public string MetodePembelajaran { get; init; } = string.Empty;
        public string Penilaian { get; init; } = string.Empty;
    }
}   