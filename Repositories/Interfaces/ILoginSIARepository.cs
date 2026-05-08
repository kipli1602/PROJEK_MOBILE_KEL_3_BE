using astratech_apps_backend.DTOs.LoginSIA.Request;
using astratech_apps_backend.DTOs.LoginSIA.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface ILoginSIARepository
    {
        Task<LoginSIAResponse?> LoginSIAAsync(LoginSIARequest request);
    }
}