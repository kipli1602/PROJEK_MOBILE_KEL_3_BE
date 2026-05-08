using astratech_apps_backend.DTOs.Jadwal.Request;
using astratech_apps_backend.DTOs.Jadwal.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IJadwalRepository
    {
        Task<List<JadwalDetailResponse>?> GetJadwalDetailAsync(JadwalDetailRequest request);
    }
}