using astratech_apps_backend.DTOs.Performa.Request;
using astratech_apps_backend.DTOs.Performa.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IPerformaRepository
    {
        Task<List<PerformaIPResponse>?> GetPerformaIPAsync(PerformaIPRequest request);
        Task<List<PerformaKehadiranResponse>?> GetPerformaKehadiranAsync(PerformaKehadiranRequest request);
        Task<List<PerformaJamPlusMinusResponse>?> GetPerformaJamPlusMinusAsync(PerformaJamPlusMinusRequest request);
        Task<List<PerformaPelanggaranResponse>?> GetPerformaPelanggaranAsync(PerformaPelanggaranRequest request);
    }
}