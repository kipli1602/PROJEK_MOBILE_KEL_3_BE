namespace astratech_apps_backend.DTOs.Riwayat.Response
{
    public record RiwayatKuliahResponse
    {
        public string TahunAjaran { get; init; } = string.Empty;
        public string Semester { get; init; } = string.Empty;
        public string KodeMataKuliah { get; init; } = string.Empty;
        public string MataKuliah { get; init; } = string.Empty;
        public int Sks { get; init; }
        public string NilaiHuruf { get; init; } = string.Empty;
        public decimal NilaiAngka { get; init; }
        public int Bobot { get; init; }
    }
}