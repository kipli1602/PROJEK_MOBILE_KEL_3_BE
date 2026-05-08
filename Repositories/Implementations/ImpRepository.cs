using astratech_apps_backend.DTOs.Imp.Request;
using astratech_apps_backend.DTOs.Imp.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class ImpRepository(DatabaseConfig dbConfig, ILogger<ImpRepository> logger) : IImpRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<ImpRepository> _logger = logger;

        public async Task<List<ImpResponse>?> GetImpAsync(ImpRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataIMP",
                    new
                    {
                        cari = "",
                        status = "",
                        orderBy = "",
                        thAjaran = "",
                        semester = "",
                        nim = request.Nim,
                        kosong = "",
                        role = request.Role
                    },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new ImpResponse
                {
                    ImpId = row.imp_id?.ToString() ?? "",
                    MataKuliah = row.mata_kuliah ?? "",
                    WaktuMulai = row.imp_waktu_mulai,
                    WaktuSelesai = row.imp_waktu_selesai,
                    Jenis = row.imp_jenis ?? "",
                    Status = row.imp_status ?? "",
                    Alasan = row.imp_alasan ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get IMP. NIM: {Nim}, Role: {Role}", request.Nim, request.Role);
                return [];
            }
        }
    }
}