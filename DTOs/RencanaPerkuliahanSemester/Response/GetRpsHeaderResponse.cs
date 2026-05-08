namespace astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response
{
    public record GetRpsHeaderResponse
    {
        public string KodeMataKuliah { get; init; } = string.Empty;
        public string MataKuliah { get; init; } = string.Empty;
        public int Sks { get; init; }
        public string Semester { get; init; } = string.Empty;
        public string Deskripsi { get; init; } = string.Empty;
        public List<string> CapaianPembelajaran { get; init; } = [];
        public List<string> Pustaka { get; init; } = [];
    }
}