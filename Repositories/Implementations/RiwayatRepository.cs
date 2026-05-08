using astratech_apps_backend.DTOs.Riwayat.Request;
using astratech_apps_backend.DTOs.Riwayat.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class RiwayatRepository(DatabaseConfig dbConfig, ILogger<RiwayatRepository> logger) : IRiwayatRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<RiwayatRepository> _logger = logger;

        public async Task<List<RiwayatKuliahResponse>?> GetRiwayatKuliahAsync(RiwayatKuliahRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataRiwayatKuliah",
                    new { nim = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new RiwayatKuliahResponse
                {
                    TahunAjaran = row.tahun_ajaran ?? "",
                    Semester = row.semester ?? "",
                    KodeMataKuliah = row.kode_mk ?? "",
                    MataKuliah = row.mata_kuliah ?? "",
                    Sks = row.sks,
                    NilaiHuruf = row.nilai_huruf ?? "",
                    NilaiAngka = row.nilai_angka,
                    Bobot = row.bobot
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get riwayat kuliah. NIM: {Nim}", request.Nim);
                return [];
            }
        }

        public async Task<List<RiwayatStudiResponse>?> GetRiwayatStudiAsync(RiwayatStudiRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataRiwayatStudi",
                    new { nim = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new RiwayatStudiResponse
                {
                    Semester = row.semester,
                    Status = row.status ?? "",
                    SksSemester = row.sks_semester,
                    SksTotal = row.sks_total,
                    Ips = row.ips,
                    Ipk = row.ipk
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get riwayat studi. NIM: {Nim}", request.Nim);
                return [];
            }
        }
    }
}