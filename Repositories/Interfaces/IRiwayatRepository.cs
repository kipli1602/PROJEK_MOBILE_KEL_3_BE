using astratech_apps_backend.DTOs.Riwayat.Request;
using astratech_apps_backend.DTOs.Riwayat.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IRiwayatRepository
    {
        Task<List<RiwayatKuliahResponse>?> GetRiwayatKuliahAsync(RiwayatKuliahRequest request);
        Task<List<RiwayatStudiResponse>?> GetRiwayatStudiAsync(RiwayatStudiRequest request);
    }
}