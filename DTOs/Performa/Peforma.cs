namespace astratech_apps_backend.DTOs.Performa
{
    public record Performa
    {
        public long RowNumber { get; init; } = 0;
        public string Semester { get; init; } = string.Empty;
        public decimal? Ipk { get; init; }
        public decimal? Ip { get; init; }
        public decimal? PersentaseKehadiran { get; init; }
        public decimal? JamMinus { get; init; }
        public int? TotalPelanggaran { get; init; }
        public int? Teguran { get; init; }
        public int? Sp1 { get; init; }
        public int? Sp2 { get; init; }
        public int? Sp3 { get; init; }
    }
}