namespace astratech_apps_backend.DTOs.Keuangan.Response
{
    public record VirtualAccountResponse
    {
        public string VirtualAccountNumber { get; init; } = string.Empty;
        public string BankName { get; init; } = string.Empty;
        public decimal TotalTagihan { get; init; }
    }
}