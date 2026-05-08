using astratech_apps_backend.DTOs.ProfilMahasiswa.Request;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Response;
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

        public async Task<ProfilMahasiswaResponse?> GetProfilMahasiswaAsync(ProfilMahasiswaRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "sia_getProfilMahasiswa",
                    new { Nim = request.Nim },  // Perhatikan: parameter SP pakai @Nim (huruf besar N)
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                return new ProfilMahasiswaResponse
                {
                    Nim = result.mhs_id?.ToString() ?? "",
                    Nama = result.mhs_nama?.ToString() ?? "",
                    TempatLahir = result.ttl?.ToString() ?? "",  // SP pakai alias 'ttl' (tempat + tgl lahir)
                    TanggalLahir = result.mhs_tgl_lahir != null ? Convert.ToDateTime(result.mhs_tgl_lahir) : DateTime.MinValue,
                    JenisKelamin = result.mhs_jenis_kelamin?.ToString() ?? "",  // nama kolom: mhs_jenis_kelamin
                    Agama = result.dul_agama?.ToString() ?? "",  // nama kolom: dul_agama
                    Alamat = result.dul_alamat?.ToString() ?? "",  // nama kolom: dul_alamat
                    NoHp = result.dul_hp?.ToString() ?? "",  // nama kolom: dul_hp
                    Email = result.dul_email?.ToString() ?? "",  // nama kolom: dul_email
                    ProgramStudi = result.prodi?.ToString() ?? "",  // SP pakai alias 'prodi'
                    DosenWali = result.mhs_dosen_akademik?.ToString() ?? "",  // nama kolom: mhs_dosen_akademik
                    Status = result.mhs_status_kuliah?.ToString() ?? "",  // nama kolom: mhs_status_kuliah
                    KewargaNegaraan = result.dul_kewarganegaraan?.ToString() ?? ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get profil mahasiswa. NIM: {Nim}", request.Nim);
                return null;
            }
        }
    }
}