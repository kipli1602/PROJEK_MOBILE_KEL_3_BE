using astratech_apps_backend.DTOs.Performa;
using astratech_apps_backend.DTOs.Performa.Request;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IPerformaRepository
    {
        Task<(IEnumerable<Performa>, int totalData)> GetIPAsync(PerformaIPRequest dto, string username);
        Task<(IEnumerable<Performa>, int totalData)> GetKehadiranAsync(PerformaKehadiranRequest dto, string username);
        Task<(IEnumerable<Performa>, int totalData)> GetJamPlusMinusAsync(PerformaJamPlusMinusRequest dto, string username);
        Task<(IEnumerable<Performa>, int totalData)> GetPelanggaranAsync(PerformaPelanggaranRequest dto, string username);
    }
}