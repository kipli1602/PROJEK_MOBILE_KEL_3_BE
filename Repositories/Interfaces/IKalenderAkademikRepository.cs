using astratech_apps_backend.DTOs.KalenderAkademik.Request;
using astratech_apps_backend.DTOs.KalenderAkademik.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IKalenderAkademikRepository
    {
        Task<List<KalenderAkademikResponse>?> GetKalenderAkademikAsync(KalenderAkademikRequest request);
    }
}