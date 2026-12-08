using System;
using System.Globalization;

namespace Windforms_Toko_Roti.Models
{
    public class StokBahanBaku
    {
        public int IdStokBahanBaku { get; set; }
        public string NamaBahan { get; set; }
        public int Kuantitas { get; set; }
        public int IdSatuan { get; set; }
        public string NamaSatuan { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal BeratSatuan { get; set; }

        public string Kelipatan
        {
            get
            {
                decimal berat = BeratSatuan > 0 ? BeratSatuan : 1;
                string angka = berat.ToString("0.##", new CultureInfo("id-ID"));
                return $"Per {angka} {NamaSatuan}";
            }
        }

        public string StatusStok => Kuantitas <= 10 ? "Menipis" : "Aman";
    }

    public class SatuanBahan
    {
        public int IdSatuan { get; set; }
        public string NamaSatuan { get; set; }
    }

    public class MenuRoti
    {
        public int IdDisplay { get; set; }
        public string NamaRoti { get; set; }
        public int StokDisplay { get; set; }
    }

    public class ResepBahan
    {
        public int IdStokBahanBaku { get; set; }
        public string NamaBahan { get; set; }
        public int JumlahBahanPerResep { get; set; }
        public int StokTersedia { get; set; }
        public string NamaSatuan { get; set; }
    }
}