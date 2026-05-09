using astratech_apps_backend.DTOs.ProfilMahasiswa;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Request;

namespace astratech_apps_backend.Repositories.Interfaces
{
    public interface IProfilMahasiswaRepository
    {
        Task<ProfilMahasiswa?> GetAsync(ProfilMahasiswaRequest dto, string username);
    }
}