using astratech_apps_backend.DTOs.ProfilMahasiswa;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Request;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class ProfilMahasiswaRepository(DatabaseConfig dbConfig, ILogger<ProfilMahasiswaRepository> logger) : IProfilMahasiswaRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<ProfilMahasiswaRepository> _logger = logger;

        public async Task<ProfilMahasiswa?> GetAsync(ProfilMahasiswaRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "sia_getProfilMahasiswa",
                    new { Nim = dto.Nim },
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                return new ProfilMahasiswa
                {
                    Nim = result.mhs_id?.ToString() ?? "",
                    Nama = result.mhs_nama?.ToString() ?? "",
                    TempatLahir = result.ttl?.ToString() ?? "",
                    TanggalLahir = result.mhs_tgl_lahir != null ? Convert.ToDateTime(result.mhs_tgl_lahir) : DateTime.MinValue,
                    JenisKelamin = result.mhs_jenis_kelamin?.ToString() ?? "",
                    Agama = result.dul_agama?.ToString() ?? "",
                    Alamat = result.dul_alamat?.ToString() ?? "",
                    NoHp = result.dul_hp?.ToString() ?? "",
                    Email = result.dul_email?.ToString() ?? "",
                    ProgramStudi = result.prodi?.ToString() ?? "",
                    DosenWali = result.mhs_dosen_akademik?.ToString() ?? "",
                    Status = result.mhs_status_kuliah?.ToString() ?? "",
                    KewargaNegaraan = result.dul_kewarganegaraan?.ToString() ?? ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan data profil mahasiswa. | [{Username}]", username);
                return null;
            }
        }
    }
}