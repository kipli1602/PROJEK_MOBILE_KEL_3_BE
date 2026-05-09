using astratech_apps_backend.DTOs.Informasi;

namespace astratech_apps_backend.DTOs.Informasi.Response
{
    public record InformasiResponse
    {
        public List<Informasi> Data { get; init; } = [];
        public int TotalData { get; init; } = 0;
    }
}