using astratech_apps_backend.DTOs.ProfilMahasiswa.Request;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Response;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IProfilMahasiswaRepository
    {
        Task<ProfilMahasiswaResponse?> GetProfilMahasiswaAsync(ProfilMahasiswaRequest request);
    }
}