using astratech_apps_backend.DTOs.Keuangan.Request;
using astratech_apps_backend.DTOs.Keuangan.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class KeuanganRepository(DatabaseConfig dbConfig, ILogger<KeuanganRepository> logger) : IKeuanganRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<KeuanganRepository> _logger = logger;

        public async Task<List<TagihanResponse>?> GetTagihanAsync(TagihanRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataTagihanMahasiswa",
                    new { nim = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new TagihanResponse
                {
                    JenisTagihan = row.jenis_tagihan ?? "",
                    Nominal = row.nominal,
                    Terbayar = row.terbayar,
                    SisaTagihan = row.sisa_tagihan,
                    JatuhTempo = row.jatuh_tempo,
                    Status = row.status ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get tagihan. NIM: {Nim}", request.Nim);
                return [];
            }
        }

        public async Task<List<VirtualAccountResponse>?> GetVirtualAccountAsync(VirtualAccountRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataVirtualAccount",
                    new { nim = request.Nim },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new VirtualAccountResponse
                {
                    VirtualAccountNumber = row.va_number ?? "",
                    BankName = row.bank_name ?? "",
                    TotalTagihan = row.total_tagihan
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get virtual account. NIM: {Nim}", request.Nim);
                return [];
            }
        }
    }
}