using astratech_apps_backend.DTOs.Performa;

namespace astratech_apps_backend.DTOs.Performa.Response
{
    public record PerformaJamPlusMinusResponse
    {
        public List<Performa> Data { get; init; } = [];
        public int TotalData { get; init; } = 0;
    }
}