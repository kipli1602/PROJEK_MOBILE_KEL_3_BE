using astratech_apps_backend.DTOs.Imp.Request;
using astratech_apps_backend.DTOs.Imp.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IImpRepository
    {
        Task<List<ImpResponse>?> GetImpAsync(ImpRequest request);
    }
}