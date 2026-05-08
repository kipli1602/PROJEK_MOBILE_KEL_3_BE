using astratech_apps_backend.DTOs.Performa.Request;
using astratech_apps_backend.DTOs.Performa.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class PerformaRepository(DatabaseConfig dbConfig, ILogger<PerformaRepository> logger) : IPerformaRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<PerformaRepository> _logger = logger;

        public async Task<List<PerformaIPResponse>?> GetPerformaIPAsync(PerformaIPRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaIP",
                    new { IdMahasiswa = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                var responseList = new List<PerformaIPResponse>();
                foreach (var row in result)
                {
                    string semesterStr = row.semester?.ToString() ?? "";
                    int semesterNumber = semesterStr.StartsWith("Semester ") ?
                        int.Parse(semesterStr.Replace("Semester ", "")) : 0;

                    responseList.Add(new PerformaIPResponse
                    {
                        Semester = semesterNumber,
                        Ipk = row.ipk != null ? Convert.ToDecimal(row.ipk) : 0,
                        Ip = row.ip != null ? Convert.ToDecimal(row.ip) : 0
                    });
                }
                return responseList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get performa IP. NIM: {Nim}", request.Nim);
                return [];
            }
        }

        public async Task<List<PerformaKehadiranResponse>?> GetPerformaKehadiranAsync(PerformaKehadiranRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaKehadiran",
                    new { IdMahasiswa = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new PerformaKehadiranResponse
                {
                    Semester = row.semester?.ToString() ?? "",
                    Persentase = row.persentase != null ? Convert.ToDecimal(row.persentase) : 0
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get performa kehadiran. NIM: {Nim}", request.Nim);
                return [];
            }
        }

        public async Task<List<PerformaJamPlusMinusResponse>?> GetPerformaJamPlusMinusAsync(PerformaJamPlusMinusRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaJamMinus",
                    new { MahasiswaId = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new PerformaJamPlusMinusResponse
                {
                    Semester = row.semester?.ToString() ?? "",
                    JamMinus = row.minus != null ? Convert.ToDecimal(row.minus) : 0
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get performa jam plus minus. NIM: {Nim}", request.Nim);
                return [];
            }
        }

        public async Task<List<PerformaPelanggaranResponse>?> GetPerformaPelanggaranAsync(PerformaPelanggaranRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaPelanggaran",
                    new { MahasiswaId = request.Nim },  // Parameter SP: @MahasiswaId
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new PerformaPelanggaranResponse
                {
                    Semester = row.semester?.ToString() ?? "",
                    Total = row.total != null ? Convert.ToInt32(row.total) : 0,
                    Teguran = row.teguran != null ? Convert.ToInt32(row.teguran) : 0,
                    Sp1 = row.sp1 != null ? Convert.ToInt32(row.sp1) : 0,
                    Sp2 = row.sp2 != null ? Convert.ToInt32(row.sp2) : 0,
                    Sp3 = row.sp3 != null ? Convert.ToInt32(row.sp3) : 0
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get performa pelanggaran. NIM: {Nim}", request.Nim);
                return [];
            }
        }
    }
}