using astratech_apps_backend.DTOs.KalenderAkademik.Request;
using astratech_apps_backend.DTOs.KalenderAkademik.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class KalenderAkademikRepository(DatabaseConfig dbConfig, ILogger<KalenderAkademikRepository> logger) : IKalenderAkademikRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<KalenderAkademikRepository> _logger = logger;

        public async Task<List<KalenderAkademikResponse>?> GetKalenderAkademikAsync(KalenderAkademikRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_detailKalenderAkademik",
                    new { tahun = request.Tahun, status = request.Status },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new KalenderAkademikResponse
                {
                    Kegiatan = row.kegiatan ?? "",
                    TanggalMulai = row.tanggal_mulai,
                    TanggalSelesai = row.tanggal_selesai,
                    Keterangan = row.keterangan ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get kalender akademik. Tahun: {Tahun}, Status: {Status}", request.Tahun, request.Status);
                return [];
            }
        }
    }
}