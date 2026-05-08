namespace astratech_apps_backend.DTOs.Performa.Response
{
    public record PerformaIPResponse
    {
        public int Semester { get; init; }
        public decimal Ipk { get; init; }
        public decimal Ip { get; init; }
    }
}