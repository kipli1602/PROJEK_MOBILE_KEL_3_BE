namespace astratech_apps_backend.DTOs.Performa.Response
{
    public record PerformaPelanggaranResponse
    {
        public string Semester { get; init; } = string.Empty;
        public int Total { get; init; }
        public int Teguran { get; init; }
        public int Sp1 { get; init; }
        public int Sp2 { get; init; }
        public int Sp3 { get; init; }
    }
}