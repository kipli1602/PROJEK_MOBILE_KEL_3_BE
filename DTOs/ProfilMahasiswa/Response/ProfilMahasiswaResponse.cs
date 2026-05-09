using astratech_apps_backend.DTOs.ProfilMahasiswa;

namespace astratech_apps_backend.DTOs.ProfilMahasiswa.Response
{
    public record ProfilMahasiswaResponse
    {
        public ProfilMahasiswa? Data { get; init; }
    }
}