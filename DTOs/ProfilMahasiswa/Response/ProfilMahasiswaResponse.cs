namespace astratech_apps_backend.DTOs.ProfilMahasiswa.Response
{
    public record ProfilMahasiswaResponse
    {
        public string Nim { get; init; } = string.Empty;
        public string Nama { get; init; } = string.Empty;
        public string TempatLahir { get; init; } = string.Empty;
        public DateTime TanggalLahir { get; init; }
        public string JenisKelamin { get; init; } = string.Empty;
        public string Agama { get; init; } = string.Empty;
        public string Alamat { get; init; } = string.Empty;
        public string NoHp { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Foto { get; init; } = string.Empty;
        public string ProgramStudi { get; init; } = string.Empty;
        public string Kelas { get; init; } = string.Empty;
        public string DosenWali { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public string KewargaNegaraan { get; init; } = string.Empty;
    }
}