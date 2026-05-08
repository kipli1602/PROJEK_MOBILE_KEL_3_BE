using astratech_apps_backend.DTOs.Jadwal.Request;
using astratech_apps_backend.DTOs.Jadwal.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class JadwalRepository(DatabaseConfig dbConfig, ILogger<JadwalRepository> logger) : IJadwalRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<JadwalRepository> _logger = logger;

        public async Task<List<JadwalDetailResponse>?> GetJadwalDetailAsync(JadwalDetailRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataJadwalDetail",
                    new
                    {
                        fieldCari = "",
                        jad_id = request.JadId,
                        orderBy = request.OrderBy,
                        semester = request.Semester,
                        kelas = request.Kelas,
                        waktu_awal = request.WaktuAwal,
                        waktu_akhir = request.WaktuAkhir,
                        role = request.Role,
                        username = request.Username,
                        mode = request.Mode
                    },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new JadwalDetailResponse
                {
                    Hari = row.hari ?? "",
                    WaktuMulai = row.waktu_mulai ?? "",
                    WaktuSelesai = row.waktu_selesai ?? "",
                    KodeMataKuliah = row.kode_mk ?? "",
                    MataKuliah = row.mata_kuliah ?? "",
                    Ruangan = row.ruangan ?? "",
                    Dosen = row.dosen ?? "",
                    Kelas = row.kelas ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get jadwal detail. Username: {Username}", request.Username);
                return [];
            }
        }
    }
}