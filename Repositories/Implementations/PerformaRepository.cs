using astratech_apps_backend.DTOs.Performa;
using astratech_apps_backend.DTOs.Performa.Request;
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

        public async Task<(IEnumerable<Performa>, int totalData)> GetIPAsync(PerformaIPRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var parameters = new
                {
                    IdMahasiswa = dto.Nim
                };

                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaIP",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var list = new List<Performa>();
                int totalData = 0;

                if (result.Any())
                {
                    totalData = result.Count();

                    list = result.Select(row =>
                    {
                        string semesterStr = row.semester?.ToString() ?? "";
                        int semesterNumber = semesterStr.StartsWith("Semester ") ?
                            int.Parse(semesterStr.Replace("Semester ", "")) : 0;

                        return new Performa
                        {
                            Semester = semesterNumber.ToString(),
                            Ipk = row.ipk != null ? Convert.ToDecimal(row.ipk) : null,
                            Ip = row.ip != null ? Convert.ToDecimal(row.ip) : null
                        };
                    }).ToList();
                }

                return (list, totalData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan data performa IP. | [{Username}]", username);
                return ([], 0);
            }
        }

        public async Task<(IEnumerable<Performa>, int totalData)> GetKehadiranAsync(PerformaKehadiranRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var parameters = new
                {
                    IdMahasiswa = dto.Nim
                };

                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaKehadiran",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var list = new List<Performa>();
                int totalData = 0;

                if (result.Any())
                {
                    totalData = result.Count();

                    list = result.Select(row => new Performa
                    {
                        Semester = row.semester?.ToString() ?? "",
                        PersentaseKehadiran = row.persentase != null ? Convert.ToDecimal(row.persentase) : null
                    }).ToList();
                }

                return (list, totalData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan data performa kehadiran. | [{Username}]", username);
                return ([], 0);
            }
        }

        public async Task<(IEnumerable<Performa>, int totalData)> GetJamPlusMinusAsync(PerformaJamPlusMinusRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var parameters = new
                {
                    MahasiswaId = dto.Nim
                };

                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaJamMinus",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var list = new List<Performa>();
                int totalData = 0;

                if (result.Any())
                {
                    totalData = result.Count();

                    list = result.Select(row => new Performa
                    {
                        Semester = row.semester?.ToString() ?? "",
                        JamMinus = row.minus != null ? Convert.ToDecimal(row.minus) : null
                    }).ToList();
                }

                return (list, totalData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan data performa jam plus minus. | [{Username}]", username);
                return ([], 0);
            }
        }

        public async Task<(IEnumerable<Performa>, int totalData)> GetPelanggaranAsync(PerformaPelanggaranRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var parameters = new
                {
                    MahasiswaId = dto.Nim
                };

                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataPerformaPelanggaran",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var list = new List<Performa>();
                int totalData = 0;

                if (result.Any())
                {
                    totalData = result.Count();

                    list = result.Select(row => new Performa
                    {
                        Semester = row.semester?.ToString() ?? "",
                        TotalPelanggaran = row.total != null ? Convert.ToInt32(row.total) : null,
                        Teguran = row.teguran != null ? Convert.ToInt32(row.teguran) : null,
                        Sp1 = row.sp1 != null ? Convert.ToInt32(row.sp1) : null,
                        Sp2 = row.sp2 != null ? Convert.ToInt32(row.sp2) : null,
                        Sp3 = row.sp3 != null ? Convert.ToInt32(row.sp3) : null
                    }).ToList();
                }

                return (list, totalData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan data performa pelanggaran. | [{Username}]", username);
                return ([], 0);
            }
        }
    }
}