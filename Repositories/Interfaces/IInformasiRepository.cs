using astratech_apps_backend.DTOs.Informasi;
using astratech_apps_backend.DTOs.Informasi.Request;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IInformasiRepository
    {
        Task<(IEnumerable<Informasi>, int totalData)> GetAllAsync(InformasiRequest dto, string username);
        Task<Informasi?> GetDetailAsync(InformasiDetailRequest dto, string username);
        Task<bool> SetBacaAsync(SetBacaInformasiRequest dto, string username);
    }
}