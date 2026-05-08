namespace astratech_apps_backend.DTOs.Performa.Response
{
    public record PerformaJamPlusMinusResponse
    {
        public string Semester { get; init; } = string.Empty;
        public decimal JamMinus { get; init; }
    }
}