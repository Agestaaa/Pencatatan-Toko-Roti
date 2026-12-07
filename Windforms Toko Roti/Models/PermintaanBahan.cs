using System;

namespace Windforms_Toko_Roti.Models
{
    public class PermintaanBahan
    {
        public int IdPengeluaran { get; set; }
        public DateTime Tanggal { get; set; }
        public bool StatusAcc { get; set; }
        public bool SudahSampai { get; set; }
        public string RincianBahan { get; set; }
        public decimal TotalEstimasi { get; set; }

        public string KeteranganStatus
        {
            get
            {
                if (!StatusAcc) return "Menunggu ACC Owner";
                return SudahSampai ? "Disetujui & Sudah Sampai" : "Disetujui Owner";
            }
        }
    }

    public class ItemPengajuanBaker
    {
        public int IdStokBahanBaku { get; set; }
        public string NamaBahan { get; set; }
        public string NamaSatuan { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal BeratSatuan { get; set; }
        public int Kuantitas { get; set; }

        public decimal Subtotal => HargaSatuan * Kuantitas;
    }
}