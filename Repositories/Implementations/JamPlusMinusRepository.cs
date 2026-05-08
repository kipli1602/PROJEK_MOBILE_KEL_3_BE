using astratech_apps_backend.DTOs.JamPlusMinus.Request;
using astratech_apps_backend.DTOs.JamPlusMinus.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class JamPlusMinusRepository(DatabaseConfig dbConfig, ILogger<JamPlusMinusRepository> logger) : IJamPlusMinusRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<JamPlusMinusRepository> _logger = logger;

        public async Task<JamPlusMinusResponse?> GetJamPlusMinusAsync(JamPlusMinusRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "sia_getJamPlusMinus",
                    new { nim = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                return new JamPlusMinusResponse
                {
                    JamPlus = result.jam_plus,
                    JamMinus = result.jam_minus,
                    Keterangan = result.keterangan ?? ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get jam plus minus. NIM: {Nim}", request.Nim);
                return null;
            }
        }
    }
}