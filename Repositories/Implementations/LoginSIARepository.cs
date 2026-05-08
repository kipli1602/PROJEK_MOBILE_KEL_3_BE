using astratech_apps_backend.DTOs.LoginSIA.Request;
using astratech_apps_backend.DTOs.LoginSIA.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class LoginSIARepository(DatabaseConfig dbConfig, ILogger<LoginSIARepository> logger) : ILoginSIARepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<LoginSIARepository> _logger = logger;

        public async Task<LoginSIAResponse?> LoginSIAAsync(LoginSIARequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "sso_getAuthenticationSIA",
                    new { username = request.Username },
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                // Cek apakah mahasiswa atau karyawan
                LoginSIAResponse response = new();

                if (request.Username.StartsWith("0"))
                {
                    // Mahasiswa
                    var mhsResult = await conn.QueryFirstOrDefaultAsync<dynamic>(
                        "sia_detailMahasiswa",
                        new { nim = request.Username },
                        commandType: CommandType.StoredProcedure);

                    response = new LoginSIAResponse
                    {
                        Result = "TRUE",
                        Npk = request.Username,
                        Username = request.Username,
                        Nama = mhsResult?.mhs_nama ?? "",
                        Email = "",
                        Struktur = mhsResult?.kon_nama ?? "",
                        Jabatan = "MAHASISWA",
                        StrukturId = "",
                        JabatanId = "",
                        Role = "MAHASISWA"
                    };
                }
                else
                {
                    // Karyawan
                    var kryResult = await conn.QueryFirstOrDefaultAsync<dynamic>(
                        "all_getIdentityByUserName2",
                        new { username = request.Username },
                        commandType: CommandType.StoredProcedure);

                    response = new LoginSIAResponse
                    {
                        Result = "TRUE",
                        Npk = kryResult?.kry_id ?? "",
                        Username = request.Username,
                        Nama = kryResult?.nama ?? "",
                        Email = "",
                        Struktur = kryResult?.str_desc ?? "",
                        Jabatan = kryResult?.jab_desc ?? "",
                        StrukturId = kryResult?.str_id?.ToString() ?? "",
                        JabatanId = kryResult?.jab_id?.ToString() ?? "",
                        Role = "KARYAWAN"
                    };
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal login SIA. Username: {Username}", request.Username);
                return null;
            }
        }
    }
}