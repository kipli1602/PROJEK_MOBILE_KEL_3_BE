using astratech_apps_backend.DTOs.Pengumuman.Request;
using astratech_apps_backend.DTOs.Pengumuman.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IPengumumanRepository
    {
        Task<List<GetAllPengumumanResponse>?> GetAllPengumumanAsync(GetAllPengumumanRequest request);
        Task<GetDetailPengumumanResponse?> GetDetailPengumumanAsync(GetDetailPengumumanRequest request);
        Task<SetBacaPengumumanResponse?> SetBacaPengumumanAsync(SetBacaPengumumanRequest request);
    }
}