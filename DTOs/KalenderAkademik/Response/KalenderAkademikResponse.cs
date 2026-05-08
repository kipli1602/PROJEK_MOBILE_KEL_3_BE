namespace astratech_apps_backend.DTOs.KalenderAkademik.Response
{
    public record KalenderAkademikResponse
    {
        public string Kegiatan { get; init; } = string.Empty;
        public DateTime TanggalMulai { get; init; }
        public DateTime TanggalSelesai { get; init; }
        public string Keterangan { get; init; } = string.Empty;
    }
}