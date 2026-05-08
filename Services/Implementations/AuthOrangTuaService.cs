using astratech_apps_backend.DTOs.Auth;
using astratech_apps_backend.DTOs.Auth.Request;
using astratech_apps_backend.DTOs.Auth.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace astratech_apps_backend.Services.Implementations
{
    public class AuthOrangTuaService(IConfiguration config, IOrangTuaService orangTuaService, ILogger<AuthOrangTuaService> logger) : IAuthOrangTuaService
    {
        private readonly IConfiguration _config = config;
        private readonly IOrangTuaService _orangTuaService = orangTuaService;
        private readonly ILogger<AuthOrangTuaService> _logger = logger;

        public async Task<LoginOrtuResponse?> AuthOrangTuaAsync(LoginOrtuRequest dto)
        {
            try
            {
                var (isSuccess, mahasiswa, errorMessage) = await _orangTuaService.GetMahasiswaByNimAsync(dto.Username);

                if (!isSuccess || mahasiswa == null)
                    return new LoginOrtuResponse { ErrorMessage = errorMessage ?? "NIM tidak ditemukan" };

                DateTime tgl = Convert.ToDateTime(mahasiswa.mhs_tgl_lahir);
                string tglLahir = tgl.ToString("ddMMyyyy");
                string expectedPassword = "astratech" + tglLahir;

                if ((dto.Password ?? "").Trim() != expectedPassword)
                    return new LoginOrtuResponse { ErrorMessage = "Password salah" };

                var claims = new List<Claim>
                {
                    new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new("nim", mahasiswa.mhs_id?.ToString() ?? dto.Username),
                    new("nama", mahasiswa.mhs_nama?.ToString() ?? "")
                };

                var currentIssuer = _config.GetSection("Key:jwtIssuer").Get<List<string>>()?.FirstOrDefault() ?? "";
                var (token, expiresAt) = GenerateJwtToken(claims, currentIssuer);

                return new LoginOrtuResponse
                {
                    Token = token,
                    Nama = mahasiswa.mhs_nama,
                    Nim = mahasiswa.mhs_id,
                    ListAplikasi = [],
                    ExpiresAt = null,
                    ErrorMessage = ""
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error login orang tua | [{Username}]", dto.Username);
                return new LoginOrtuResponse
                {
                    ErrorMessage = "Terjadi kesalahan sistem"
                };
            }
        }

        public async Task<PermissionResponse?> GetPermissionAsync(PermissionRequest dto, string currentIssuer)
        {
            try
            {
                const string username = "orangtua";
                const string appId = "APP06";
                const string roleId = "ROL023";

                var (IsSuccess, ListPermission, ErrorMessage) = await _orangTuaService.GetPermissionAsync(dto.Username, dto.AppId, dto.RoleId);
                if (!IsSuccess) return new PermissionResponse { ErrorMessage = ErrorMessage! };

                var allowedIssuers = _config.GetSection("Key:jwtIssuer").Get<List<string>>() ?? [];
                if (!allowedIssuers.Contains(currentIssuer))
                {
                    return new PermissionResponse { ErrorMessage = "Domain tidak diizinkan." };
                }

                var claims = new List<Claim>
                {
                    new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new("namaakun", dto.Username),
                    new("idrole", dto.RoleId),
                    new("idapp", dto.AppId)
                };

                var (token, expiresAt) = GenerateJwtToken(claims, currentIssuer);

                return new PermissionResponse
                {
                    Token = token,
                    ListPermission = ListPermission,
                    ExpiresAt = expiresAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan daftar hak akses. | [{Username}]", dto.Username);
                return null;
            }
        }

        public async Task<MenuResponse?> GetMenuAsync(PermissionRequest dto)
        {
            try
            {
                const string username = "orangtua";
                const string appId = "APP06";
                const string roleId = "ROL023";

                var (IsSuccess, ListMenu, ErrorMessage) = await _orangTuaService.GetListMenuAsync(dto.Username, dto.AppId, dto.RoleId);
                if (!IsSuccess) return new MenuResponse { ErrorMessage = ErrorMessage! };

                return new MenuResponse { ListMenu = ListMenu };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mendapatkan daftar menu. | [{Username}]", dto.Username);
                return null;
            }
        }

        private (string Token, DateTime ExpiresAt) GenerateJwtToken(IEnumerable<Claim> claims, string issuer)
        {
            var key = Environment.GetEnvironmentVariable("DECRYPT_KEY_JWT")!;
            var audience = _config["Key:jwtAudience"]!;
            var minutes = int.Parse(_config["Key:jwtLifeTime"] ?? "480");
            var expiresAt = DateTime.UtcNow.AddMinutes(minutes);
            var token = JwtHelper.GenerateToken(key, issuer, audience, TimeSpan.FromMinutes(minutes), claims);

            return (token, expiresAt);
        }
    }
}