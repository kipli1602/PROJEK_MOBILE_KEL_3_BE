using astratech_apps_backend.DTOs.Informasi;

namespace astratech_apps_backend.DTOs.Informasi.Response
{
    public record InformasiDetailResponse
    {
        public Informasi? Data { get; init; }
    }
}