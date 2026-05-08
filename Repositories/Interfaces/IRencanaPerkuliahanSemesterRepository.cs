using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request;
using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IRencanaPerkuliahanSemesterRepository
    {
        Task<List<GetRpsResponse>?> GetRpsAsync(GetRpsRequest request);
        Task<List<GetRpsDetailResponse>?> GetRpsDetailAsync(GetRpsDetailRequest request);
        Task<GetRpsHeaderResponse?> GetRpsHeaderAsync(GetRpsHeaderRequest request);
    }
}