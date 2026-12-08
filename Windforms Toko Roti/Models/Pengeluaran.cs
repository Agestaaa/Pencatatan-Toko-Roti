using System;
using System.Globalization;

namespace Windforms_Toko_Roti.Models
{
    public class Pengeluaran
    {
        public int IdDetailPengeluaran { get; set; }
        public int IdPengeluaran { get; set; }
        public DateTime Tanggal { get; set; }
        public string NamaBahan { get; set; }
        public int Kuantitas { get; set; }
        public decimal BeratSatuan { get; set; }
        public string NamaSatuan { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal HargaTotal { get; set; }
        public bool StatusAcc { get; set; }

        public string Kelipatan
        {
            get
            {
                decimal berat = BeratSatuan > 0 ? BeratSatuan : 1;
                string angka = berat.ToString("0.##", new CultureInfo("id-ID"));
                return $"Per {angka} {NamaSatuan}";
            }
        }

        public string KeteranganStatus => StatusAcc ? "Disetujui Owner" : "Menunggu ACC Owner";
    }

    public class PengajuanPengeluaran
    {
        public int IdPengeluaran { get; set; }
        public DateTime Tanggal { get; set; }
        public bool StatusAcc { get; set; }
        public string RincianBahan { get; set; }
        public decimal TotalEstimasi { get; set; }
        public string KeteranganStatus => StatusAcc ? "Disetujui Owner" : "Menunggu ACC Owner";
    }

    public class ItemPengajuanRestoker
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