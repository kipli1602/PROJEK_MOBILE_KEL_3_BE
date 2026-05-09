using astratech_apps_backend.DTOs.Informasi;
using astratech_apps_backend.DTOs.Informasi.Request;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class InformasiRepository(DatabaseConfig dbConfig, ILogger<InformasiRepository> logger) : IInformasiRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<InformasiRepository> _logger = logger;

        public async Task<(IEnumerable<Informasi>, int totalData)> GetAllAsync(InformasiRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var result = await conn.QueryAsync<dynamic>(
                    "PGN_MST_GET",
                    new { Username = dto.Nim },
                    commandType: CommandType.StoredProcedure);

                var resultList = result.ToList();
                var list = new List<Informasi>();
                int totalData = 0;

                if (resultList.Count > 0)
                {
                    totalData = resultList.Count;

                    list = resultList.Select(row =>
                    {
                        DateTime tanggal = DateTime.MinValue;
                        if (row.tanggal != null)
                            DateTime.TryParse(row.tanggal.ToString(), out tanggal);

                        DateTime date = DateTime.MinValue;
                        if (row.date != null)
                            DateTime.TryParse(row.date.ToString(), out date);

                        return new Informasi
                        {
                            Id = row.id?.ToString() ?? "",
                            Subyek = row.subyek?.ToString() ?? "",
                            Status = row.status?.ToString() ?? "",
                            Tanggal = tanggal,
                            Date = date,
                            IsRead = row.status_baca?.ToString() == "1"
                        };
                    }).ToList();
                }

                return (list, totalData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan data informasi. | [{Username}]", username);
                return ([], 0);
            }
        }

        public async Task<Informasi?> GetDetailAsync(InformasiDetailRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "PGN_MST_DETAIL",
                    new { IdPengumuman = dto.Id },
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                return new Informasi
                {
                    Id = result.id?.ToString() ?? "",
                    Subyek = result.subyek?.ToString() ?? "",
                    AppId = result.appid?.ToString() ?? "",
                    AppNama = result.appnama?.ToString() ?? "",
                    Untuk = result.untuk?.ToString() ?? "",
                    Dari = result.dari?.ToString() ?? "",
                    Sampai = result.sampai?.ToString() ?? "",
                    Darif = result.darif?.ToString() ?? "",
                    Sampaif = result.sampaif?.ToString() ?? "",
                    Wajib = result.wajib != null ? Convert.ToInt32(result.wajib) : 0,
                    IsiPengumuman = result.pengumuman?.ToString() ?? ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan detail informasi. | [{Username}]", username);
                return null;
            }
        }

        public async Task<bool> SetBacaAsync(SetBacaInformasiRequest dto, string username)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                await conn.ExecuteAsync(
                    "PGN_MST_SET",
                    new
                    {
                        PenId = dto.PenId,
                        UserId = dto.Nim
                    },
                    commandType: CommandType.StoredProcedure);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal menandai informasi telah dibaca. | [{Username}]", username);
                return false;
            }
        }
    }
}