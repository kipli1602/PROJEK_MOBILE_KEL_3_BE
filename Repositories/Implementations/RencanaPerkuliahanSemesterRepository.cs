using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request;
using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace astratech_apps_backend.Repositories.Implementations
{
    public class RencanaPerkuliahanSemesterRepository(DatabaseConfig dbConfig, ILogger<RencanaPerkuliahanSemesterRepository> logger) : IRencanaPerkuliahanSemesterRepository
    {
        private readonly string _conn = dbConfig.ConnectionStringSIA;
        private readonly ILogger<RencanaPerkuliahanSemesterRepository> _logger = logger;

        public async Task<List<GetRpsResponse>?> GetRpsAsync(GetRpsRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataRPS",
                    new
                    {
                        fieldCari = "",
                        status = request.Status,
                        orderBy = request.OrderBy,
                        konId = request.KonId,
                        thAjaran = request.ThAjaran,
                        semester = request.Semester,
                        username = request.Username,
                        kosong = "",
                        role = request.Role
                    },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                return result.Select(row => new GetRpsResponse
                {
                    RpsId = row.rps_id?.ToString() ?? "",
                    KodeMataKuliah = row.kode_mk ?? "",
                    MataKuliah = row.mata_kuliah ?? "",
                    Sks = row.sks,
                    DosenPengampu = row.dosen_pengampu ?? "",
                    Kelas = row.kelas ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get RPS. Username: {Username}", request.Username);
                return [];
            }
        }

        public async Task<List<GetRpsDetailResponse>?> GetRpsDetailAsync(GetRpsDetailRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryAsync<dynamic>(
                    "sia_getDataRPSDetail",
                    new
                    {
                        rpsId = request.RpsId,
                        kelas = request.Kelas,
                        username = request.Username
                    },
                    commandType: CommandType.StoredProcedure);

                if (!result.Any()) return [];

                int pertemuan = 1;
                return result.Select(row => new GetRpsDetailResponse
                {
                    PertemuanKe = pertemuan++,
                    SubCpmk = row.rde_sub_cpmk ?? "",
                    Materi = row.rde_materi ?? "",
                    MetodePembelajaran = row.rde_metode ?? "",
                    Penilaian = row.rde_penilaian ?? ""
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get RPS detail. RpsId: {RpsId}", request.RpsId);
                return [];
            }
        }

        public async Task<GetRpsHeaderResponse?> GetRpsHeaderAsync(GetRpsHeaderRequest request)
        {
            try
            {
                await using var conn = new SqlConnection(_conn);
                var result = await conn.QueryFirstOrDefaultAsync<dynamic>(
                    "sia_detailSilabus",
                    new { rpsId = request.RpsId },
                    commandType: CommandType.StoredProcedure);

                if (result == null) return null;

                // Perbaikan: cek null manual tanpa operator ??
                string kodeMk = result.kode_mk != null ? result.kode_mk.ToString() : "";
                string mataKuliah = result.mata_kuliah != null ? result.mata_kuliah.ToString() : "";
                int sks = result.sks != null ? Convert.ToInt32(result.sks) : 0;
                string semester = result.semester != null ? result.semester.ToString() : "";
                string deskripsi = result.deskripsi != null ? result.deskripsi.ToString() : "";

                // Perbaikan untuk CapaianPembelajaran
                List<string> capaianList = [];
                if (result.capaian != null)
                {
                    string capaianStr = result.capaian.ToString();
                    if (!string.IsNullOrEmpty(capaianStr))
                    {
                        capaianList = capaianStr.Split('|').ToList();
                    }
                }

                // Perbaikan untuk Pustaka
                List<string> pustakaList = [];
                if (result.pustaka != null)
                {
                    string pustakaStr = result.pustaka.ToString();
                    if (!string.IsNullOrEmpty(pustakaStr))
                    {
                        pustakaList = pustakaStr.Split('|').ToList();
                    }
                }

                return new GetRpsHeaderResponse
                {
                    KodeMataKuliah = kodeMk,
                    MataKuliah = mataKuliah,
                    Sks = sks,
                    Semester = semester,
                    Deskripsi = deskripsi,
                    CapaianPembelajaran = capaianList,
                    Pustaka = pustakaList
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal get RPS header. RpsId: {RpsId}", request.RpsId);
                return null;
            }
        }
    }
}