using astratech_apps_backend.DTOs.Keuangan.Request;
using astratech_apps_backend.DTOs.Keuangan.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IKeuanganRepository
    {
        Task<List<TagihanResponse>?> GetTagihanAsync(TagihanRequest request);
        Task<List<VirtualAccountResponse>?> GetVirtualAccountAsync(VirtualAccountRequest request);
    }
}