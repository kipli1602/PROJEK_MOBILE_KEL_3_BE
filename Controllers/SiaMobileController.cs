using astratech_apps_backend.DTOs.Imp.Request;
using astratech_apps_backend.DTOs.Imp.Response;
using astratech_apps_backend.DTOs.Informasi;
using astratech_apps_backend.DTOs.Informasi.Request;
using astratech_apps_backend.DTOs.Informasi.Response;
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
using astratech_apps_backend.DTOs.Performa;
using astratech_apps_backend.DTOs.Performa.Request;
using astratech_apps_backend.DTOs.Performa.Response;
using astratech_apps_backend.DTOs.ProfilMahasiswa;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Request;
using astratech_apps_backend.DTOs.ProfilMahasiswa.Response;
using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Request;
using astratech_apps_backend.DTOs.RencanaPerkuliahanSemester.Response;
using astratech_apps_backend.DTOs.Riwayat.Request;
using astratech_apps_backend.DTOs.Riwayat.Response;
using astratech_apps_backend.Helpers;
using astratech_apps_backend.Repositories.Interfaces;
using AutoMapper;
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
        private readonly IInformasiRepository _informasiRepo;
        private readonly IRiwayatRepository _riwayatRepo;
        private readonly IJadwalRepository _jadwalRepo;
        private readonly IKalenderAkademikRepository _kalenderAkademikRepo;
        private readonly IRencanaPerkuliahanSemesterRepository _rpsRepo;
        private readonly IImpRepository _impRepo;
        private readonly IJamPlusMinusRepository _jamPlusMinusRepo;
        private readonly IMapper _mapper;

        public SiaMobileController(
            ILoginSIARepository loginSIARepo,
            IProfilMahasiswaRepository profilMahasiswaRepo,
            IPerformaRepository performaRepo,
            IKeuanganRepository keuanganRepo,
            IInformasiRepository informasiRepo,
            IRiwayatRepository riwayatRepo,
            IJadwalRepository jadwalRepo,
            IKalenderAkademikRepository kalenderAkademikRepo,
            IRencanaPerkuliahanSemesterRepository rpsRepo,
            IImpRepository impRepo,
            IJamPlusMinusRepository jamPlusMinusRepo,
            IMapper mapper)
        {
            _loginSIARepo = loginSIARepo;
            _profilMahasiswaRepo = profilMahasiswaRepo;
            _performaRepo = performaRepo;
            _keuanganRepo = keuanganRepo;
            _informasiRepo = informasiRepo;
            _riwayatRepo = riwayatRepo;
            _jadwalRepo = jadwalRepo;
            _kalenderAkademikRepo = kalenderAkademikRepo;
            _rpsRepo = rpsRepo;
            _impRepo = impRepo;
            _jamPlusMinusRepo = jamPlusMinusRepo;
            _mapper = mapper;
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
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var data = await _profilMahasiswaRepo.GetAsync(dto, username);
            if (data == null)
                return NotFound(new { message = "Data mahasiswa tidak ditemukan." });

            var dataDTO = _mapper.Map<ProfilMahasiswa>(data);

            var response = new ProfilMahasiswaResponse
            {
                Data = dataDTO
            };

            return Ok(response);
        }

        // ==================== ENDPOINT 3: Performa IP ====================
        [HttpGet("performa-ip")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaIP([FromQuery] PerformaIPRequest dto)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var (list, totalData) = await _performaRepo.GetIPAsync(dto, username);

            var dataDTO = _mapper.Map<List<Performa>>(list);

            var response = new PerformaIPResponse
            {
                Data = dataDTO,
                TotalData = totalData
            };

            return Ok(response);
        }

        // ==================== ENDPOINT 4: Performa Kehadiran ====================
        [HttpGet("performa-kehadiran")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaKehadiran([FromQuery] PerformaKehadiranRequest dto)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var (list, totalData) = await _performaRepo.GetKehadiranAsync(dto, username);

            var dataDTO = _mapper.Map<List<Performa>>(list);

            var response = new PerformaKehadiranResponse
            {
                Data = dataDTO,
                TotalData = totalData
            };

            return Ok(response);
        }

        // ==================== ENDPOINT 5: Performa Jam Plus Minus ====================
        [HttpGet("performa-jam-plus-minus")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaJamPlusMinus([FromQuery] PerformaJamPlusMinusRequest dto)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var (list, totalData) = await _performaRepo.GetJamPlusMinusAsync(dto, username);

            var dataDTO = _mapper.Map<List<Performa>>(list);

            var response = new PerformaJamPlusMinusResponse
            {
                Data = dataDTO,
                TotalData = totalData
            };

            return Ok(response);
        }

        // ==================== ENDPOINT 6: Performa Pelanggaran ====================
        [HttpGet("performa-pelanggaran")]
        [RequiresPermission("performa.view")]
        public async Task<IActionResult> GetPerformaPelanggaran([FromQuery] PerformaPelanggaranRequest dto)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var (list, totalData) = await _performaRepo.GetPelanggaranAsync(dto, username);

            var dataDTO = _mapper.Map<List<Performa>>(list);

            var response = new PerformaPelanggaranResponse
            {
                Data = dataDTO,
                TotalData = totalData
            };

            return Ok(response);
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

        // ==================== ENDPOINT 9: GetAll Informasi ====================
        [HttpGet("informasi")]
        [RequiresPermission("informasi.view")]
        public async Task<IActionResult> GetAllInformasi([FromQuery] InformasiRequest dto)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var (list, totalData) = await _informasiRepo.GetAllAsync(dto, username);

            var dataDTO = _mapper.Map<List<Informasi>>(list);

            var response = new InformasiResponse
            {
                Data = dataDTO,
                TotalData = totalData
            };

            return Ok(response);
        }

        // ==================== ENDPOINT 10: Get Detail Informasi ====================
        [HttpGet("informasi/{id}")]
        [RequiresPermission("informasi.view")]
        public async Task<IActionResult> GetDetailInformasi(string id)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var data = await _informasiRepo.GetDetailAsync(new InformasiDetailRequest { Id = id }, username);
            if (data == null)
                return NotFound(new { message = "Data informasi tidak ditemukan." });

            var dataDTO = _mapper.Map<Informasi>(data);

            var response = new InformasiDetailResponse
            {
                Data = dataDTO
            };

            return Ok(response);
        }

        // ==================== ENDPOINT 11: Set Baca Informasi ====================
        [HttpPost("informasi/baca")]
        [RequiresPermission("informasi.view")]
        public async Task<IActionResult> SetBacaInformasi([FromBody] SetBacaInformasiRequest dto)
        {
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var success = await _informasiRepo.SetBacaAsync(dto, username);
            if (!success)
                return BadRequest(new { message = "Gagal menandai informasi telah dibaca." });

            return Ok(new { message = "Berhasil menandai informasi telah dibaca." });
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
            var username = GetCurrentUsername();
            if (string.IsNullOrEmpty(username)) return Unauthorized();

            var jamPlusMinus = await _jamPlusMinusRepo.GetJamPlusMinusAsync(dto);
            var profil = await _profilMahasiswaRepo.GetAsync(new ProfilMahasiswaRequest { Nim = dto.Nim }, username);
            var (performaIP, _) = await _performaRepo.GetIPAsync(new PerformaIPRequest { Nim = dto.Nim }, username);
            var (performaKehadiran, _) = await _performaRepo.GetKehadiranAsync(new PerformaKehadiranRequest { Nim = dto.Nim }, username);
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