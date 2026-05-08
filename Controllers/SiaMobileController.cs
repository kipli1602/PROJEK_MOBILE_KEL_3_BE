using astratech_apps_backend.DTOs.Imp.Request;
using astratech_apps_backend.DTOs.Imp.Response;
using astratech_apps_backend.DTOs.Jadwal.Request;
using astratech_apps_backend.DTOs.Jadwal.Response;
using astratech_apps_backend.DTOs.JamPlusMinus.Request;
using astratech_apps_backend.DTOs.JamPlusMinus.Response;
using astratech_apps_backend.DTOs.KalenderAkademik.Request;
using astratech_apps_backend.DTOs.KalenderAkademik.Response;
using astratech_apps_backend.DTOs.Keuangan.Request;
using astratech_apps_backend.DTOs.Keuangan.Response;
using astratech_apps_backend.DTOs.LoginSIA.Request;
using astratech_apps_backend.DTOs.LoginSIA.Response;
using astratech_apps_backend.DTOs.Pengumuman.Request;
using astratech_apps_backend.DTOs.Pengumuman.Response;
using astratech_apps_backend.DTOs.Performa.Request;
using astratech_apps_backend.DTOs.Performa.Response;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Request;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Response;
using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request;
using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response;
using astratech_apps_backend.DTOs.Riwayat.Request;
using astratech_apps_backend.DTOs.Riwayat.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace astratech_apps_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SiaMobileController : ControllerBase
    {
        private readonly ILoginSIARepository _loginSIARepo;
        private readonly IProfilMahasiswaRepository _profilMahasiswaRepo;
        private readonly IPerformaRepository _performaRepo;
        private readonly IKeuanganRepository _keuanganRepo;
        private readonly IPengumumanRepository _pengumumanRepo;
        private readonly IRiwayatRepository _riwayatRepo;
        private readonly IJadwalRepository _jadwalRepo;
        private readonly IKalenderAkademikRepository _kalenderAkademikRepo;
        private readonly IRencanaPerkuliahanSemesterRepository _rpsRepo;
        private readonly IImpRepository _impRepo;
        private readonly IJamPlusMinusRepository _jamPlusMinusRepo;

        public SiaMobileController(
            ILoginSIARepository loginSIARepo,
            IProfilMahasiswaRepository profilMahasiswaRepo,
            IPerformaRepository performaRepo,
            IKeuanganRepository keuanganRepo,
            IPengumumanRepository pengumumanRepo,
            IRiwayatRepository riwayatRepo,
            IJadwalRepository jadwalRepo,
            IKalenderAkademikRepository kalenderAkademikRepo,
            IRencanaPerkuliahanSemesterRepository rpsRepo,
            IImpRepository impRepo,
            IJamPlusMinusRepository jamPlusMinusRepo)
        {
            _loginSIARepo = loginSIARepo;
            _profilMahasiswaRepo = profilMahasiswaRepo;
            _performaRepo = performaRepo;
            _keuanganRepo = keuanganRepo;
            _pengumumanRepo = pengumumanRepo;
            _riwayatRepo = riwayatRepo;
            _jadwalRepo = jadwalRepo;
            _kalenderAkademikRepo = kalenderAkademikRepo;
            _rpsRepo = rpsRepo;
            _impRepo = impRepo;
            _jamPlusMinusRepo = jamPlusMinusRepo;
        }

        private string? GetCurrentUsername() => User.FindFirstValue("namaakun");

        // ==================== ENDPOINT 1: Login SIA ====================
        [AllowAnonymous]
        [HttpPost("login-sia")]
        public async Task<IActionResult> LoginSIA([FromBody] LoginSIARequest dto)
        {
            var result = await _loginSIARepo.LoginSIAAsync(dto);
            if (result == null || result.Result != "TRUE")
                return Unauthorized(new { message = "Username atau password tidak valid." });
            return Ok(result);
        }

        // ==================== ENDPOINT 2: Profil Mahasiswa ====================
        [HttpGet("GetProfilMahasiswa")]
        [RequiresPermission("profile.view")]
        public async Task<IActionResult> GetProfilMahasiswa([FromQuery] ProfilMahasiswaRequest dto)
        {
            var result = await _profilMahasiswaRepo.GetProfilMahasiswaAsync(dto);
            if (result == null)
                return NotFound(new { message = "Data mahasiswa tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 3: Performa IP ====================
        [HttpGet("performa-ip")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaIP([FromQuery] PerformaIPRequest dto)
        {
            var result = await _performaRepo.GetPerformaIPAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data performa IP tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 4: Performa Kehadiran ====================
        [HttpGet("performa-kehadiran")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaKehadiran([FromQuery] PerformaKehadiranRequest dto)
        {
            var result = await _performaRepo.GetPerformaKehadiranAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data performa kehadiran tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 5: Performa Jam Plus Minus ====================
        [HttpGet("performa-jam-plus-minus")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaJamPlusMinus([FromQuery] PerformaJamPlusMinusRequest dto)
        {
            var result = await _performaRepo.GetPerformaJamPlusMinusAsync(dto);
            if (result == null)
                return NotFound(new { message = "Data jam plus minus tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 6: Performa Pelanggaran ====================
        [HttpGet("performa-pelanggaran")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaPelanggaran([FromQuery] PerformaPelanggaranRequest dto)
        {
            var result = await _performaRepo.GetPerformaPelanggaranAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data pelanggaran tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 7: Tagihan Mahasiswa ====================
        [HttpGet("tagihan")]
        [RequiresPermission("keuangan.view")]
        public async Task<IActionResult> GetTagihan([FromQuery] TagihanRequest dto)
        {
            var result = await _keuanganRepo.GetTagihanAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data tagihan tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 8: Virtual Account ====================
        [HttpGet("virtual-account")]
        [RequiresPermission("keuangan.view")]
        public async Task<IActionResult> GetVirtualAccount([FromQuery] VirtualAccountRequest dto)
        {
            var result = await _keuanganRepo.GetVirtualAccountAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data virtual account tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 9: GetAll Pengumuman ====================
        [HttpGet("pengumuman")]
        [RequiresPermission("informasi.view")]
        public async Task<IActionResult> GetAllPengumuman([FromQuery] GetAllPengumumanRequest dto)
        {
            var result = await _pengumumanRepo.GetAllPengumumanAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data pengumuman tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 10: Get Detail Pengumuman ====================
        [HttpGet("pengumuman/{id}")]
        [RequiresPermission("informasi.view")]
        public async Task<IActionResult> GetDetailPengumuman(string id, [FromQuery] GetDetailPengumumanRequest dto)
        {
            dto = dto with { Id = id };
            var result = await _pengumumanRepo.GetDetailPengumumanAsync(dto);
            if (result == null)
                return NotFound(new { message = "Detail pengumuman tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 11: Set Baca Pengumuman ====================
        [HttpPost("pengumuman/baca")]
        [RequiresPermission("informasi.view")]
        public async Task<IActionResult> SetBacaPengumuman([FromBody] SetBacaPengumumanRequest dto)
        {
            var result = await _pengumumanRepo.SetBacaPengumumanAsync(dto);
            return Ok(result);
        }

        // ==================== ENDPOINT 12: Riwayat Kuliah ====================
        [HttpGet("riwayat-kuliah")]
        [RequiresPermission("riwayat_status_kuliah.view")]
        public async Task<IActionResult> GetRiwayatKuliah([FromQuery] RiwayatKuliahRequest dto)
        {
            var result = await _riwayatRepo.GetRiwayatKuliahAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data riwayat kuliah tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 13: Riwayat Studi ====================
        [HttpGet("riwayat-studi")]
        [RequiresPermission("riwayat_studi.view")]
        public async Task<IActionResult> GetRiwayatStudi([FromQuery] RiwayatStudiRequest dto)
        {
            var result = await _riwayatRepo.GetRiwayatStudiAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data riwayat studi tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 14: Jadwal Detail ====================
        [HttpGet("jadwal-detail")]
        [RequiresPermission("jadwal_perkuliahan.view")]
        public async Task<IActionResult> GetJadwalDetail([FromQuery] JadwalDetailRequest dto)
        {
            var result = await _jadwalRepo.GetJadwalDetailAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data jadwal tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 15: Kalender Akademik ====================
        [HttpGet("kalender-akademik")]
        [RequiresPermission("kalender_akademik.view")]
        public async Task<IActionResult> GetKalenderAkademik([FromQuery] KalenderAkademikRequest dto)
        {
            var result = await _kalenderAkademikRepo.GetKalenderAkademikAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data kalender akademik tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 16: Get RPS ====================
        [HttpGet("rps")]
        [RequiresPermission("rps.view")]
        public async Task<IActionResult> GetRps([FromQuery] GetRpsRequest dto)
        {
            var result = await _rpsRepo.GetRpsAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data RPS tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 17: Get RPS Detail ====================
        [HttpGet("rps-detail")]
        [RequiresPermission("rps.view")]
        public async Task<IActionResult> GetRpsDetail([FromQuery] GetRpsDetailRequest dto)
        {
            var result = await _rpsRepo.GetRpsDetailAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data detail RPS tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 18: Get RPS Header ====================
        [HttpGet("rps-header")]
        [RequiresPermission("rps.view")]
        public async Task<IActionResult> GetRpsHeader([FromQuery] GetRpsHeaderRequest dto)
        {
            var result = await _rpsRepo.GetRpsHeaderAsync(dto);
            if (result == null)
                return NotFound(new { message = "Data header RPS tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 19: Get IMP ====================
        [HttpGet("imp")]
        [RequiresPermission("izin_meninggalkan_perkuliahan.view")]
        public async Task<IActionResult> GetImp([FromQuery] ImpRequest dto)
        {
            var result = await _impRepo.GetImpAsync(dto);
            if (result == null || !result.Any())
                return NotFound(new { message = "Data IMP tidak ditemukan." });
            return Ok(result);
        }

        // ==================== ENDPOINT 20: Get Dashboard ====================
        [HttpGet("dashboard")]
        [RequiresPermission("dashboard.view")]
        public async Task<IActionResult> GetDashboard([FromQuery] JamPlusMinusRequest dto)
        {
            var jamPlusMinus = await _jamPlusMinusRepo.GetJamPlusMinusAsync(dto);
            var profil = await _profilMahasiswaRepo.GetProfilMahasiswaAsync(new ProfilMahasiswaRequest { Nim = dto.Nim });
            var performaIP = await _performaRepo.GetPerformaIPAsync(new PerformaIPRequest { Nim = dto.Nim });
            var performaKehadiran = await _performaRepo.GetPerformaKehadiranAsync(new PerformaKehadiranRequest { Nim = dto.Nim });
            var tagihan = await _keuanganRepo.GetTagihanAsync(new TagihanRequest { Nim = dto.Nim });

            return Ok(new
            {
                Profil = profil,
                JamPlusMinus = jamPlusMinus,
                PerformaIP = performaIP?.FirstOrDefault(),
                PerformaKehadiran = performaKehadiran,
                Tagihan = tagihan
            });
        }
    }
}