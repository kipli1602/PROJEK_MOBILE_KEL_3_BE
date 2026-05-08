using astratech_apps_backend.DTOs.JamPlusMinus.Request;
using astratech_apps_backend.DTOs.JamPlusMinus.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IJamPlusMinusRepository
    {
        Task<JamPlusMinusResponse?> GetJamPlusMinusAsync(JamPlusMinusRequest request);
    }
}