namespace astratech_apps_backend.DTOs.Riwayat.Response
{
    public record RiwayatStudiResponse
    {
        public int Semester { get; init; }
        public string Status { get; init; } = string.Empty;
        public int SksSemester { get; init; }
        public int SksTotal { get; init; }
        public decimal Ips { get; init; }
        public decimal Ipk { get; init; }
    }
}