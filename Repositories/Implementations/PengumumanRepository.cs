using astratech_apps_backend.DTOs.Pengumuman.Request;
using astratech_apps_backend.DTOs.Pengumuman.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class PengumumanRepository(DatabaseConfig dbConfig, ILogger<PengumumanRepository> logger) : IPengumumanRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<PengumumanRepository> _logger = logger;

        public async Task<List<GetAllPengumumanResponse>?> GetAllPengumumanAsync(GetAllPengumumanRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);

                var result = await conn.QueryAsync<dynamic>(
                    "PGN_MST_GET",
                    new { Username = request.Nim },
                    commandType: CommandType.StoredProcedure);

                var resultList = result.ToList();

                if (resultList.Count == 0)
                {
                    return [];
                }

                var mappedResult = new List<GetAllPengumumanResponse>();

                foreach (var row in resultList)
                {
                    // Parse tanggal dengan aman
                    DateTime tanggal = DateTime.MinValue;
                    if (row.tanggal != null)
                    {
                        DateTime.TryParse(row.tanggal.ToString(), out tanggal);
                    }

                    DateTime date = DateTime.MinValue;
                    if (row.date != null)
                    {
                        DateTime.TryParse(row.date.ToString(), out date);
                    }

                    mappedResult.Add(new GetAllPengumumanResponse
                    {
                        Id = row.id?.ToString() ?? "",
                        Subyek = row.subyek?.ToString() ?? "",
                        Status = row.status?.ToString() ?? "",
                        Tanggal = tanggal,
                        Date = date,
                        IsRead = row.status_baca?.ToString() == "1"
                    });
                }

                return mappedResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get all pengumuman. NIM: {Nim}", request.Nim);
                return [];
            }
        }

        public async Task<GetDetailPengumumanResponse?> GetDetailPengumumanAsync(GetDetailPengumumanRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "PGN_MST_DETAIL",
                    new { IdPengumuman = request.Id },
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                return new GetDetailPengumumanResponse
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
                    Pengumuman = result.pengumuman?.ToString() ?? ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get detail pengumuman. ID: {Id}", request.Id);
                return null;
            }
        }

        public async Task<SetBacaPengumumanResponse?> SetBacaPengumumanAsync(SetBacaPengumumanRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                await conn.ExecuteAsync(
                    "PGN_MST_SET",
                    new
                    {
                        PenId = request.PenId,  // Harus sama dengan nama parameter di SP: @PenId
                        UserId = request.Nim    // Harus sama dengan nama parameter di SP: @UserId
                    },
                    commandType: CommandType.StoredProcedure);

                return new SetBacaPengumumanResponse
                {
                    Success = true,
                    Message = "Berhasil menandai pengumuman telah dibaca."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal set baca pengumuman. PenId: {PenId}, NIM: {Nim}", request.PenId, request.Nim);
                return new SetBacaPengumumanResponse
                {
                    Success = false,
                    Message = "Gagal menandai pengumuman telah dibaca."
                };
            }
        }
    }
}