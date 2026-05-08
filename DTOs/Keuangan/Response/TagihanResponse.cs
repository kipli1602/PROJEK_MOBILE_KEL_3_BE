namespace astratech_apps_backend.DTOs.Keuangan.Response
{
    public record TagihanResponse
    {
        public string JenisTagihan { get; init; } = string.Empty;
        public decimal Nominal { get; init; }
        public decimal Terbayar { get; init; }
        public decimal SisaTagihan { get; init; }
        public DateTime JatuhTempo { get; init; }
        public string Status { get; init; } = string.Empty;
    }
}