namespace astratech_apps_backend.DTOs.JamPlusMinus.Response
{
    public record JamPlusMinusResponse
    {
        public int JamPlus { get; init; }
        public int JamMinus { get; init; }
        public string Keterangan { get; init; } = string.Empty;
    }
}