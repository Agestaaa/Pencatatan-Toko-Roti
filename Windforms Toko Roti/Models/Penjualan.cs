using System;

namespace Windforms_Toko_Roti.Models
{
    public class Penjualan
    {
        private int _idDisplay;
        private int _jumlah;

        public int IdPenjualan { get; set; }
        public DateTime Tanggal { get; set; }

        public int IdDisplay
        {
            get => _idDisplay;
            set
            {
                if (value <= 0)
                    throw new Exception("Pilih roti yang akan dijual!");
                _idDisplay = value;
            }
        }

        public int Jumlah
        {
            get => _jumlah;
            set
            {
                if (value <= 0)
                    throw new Exception("Jumlah penjualan harus lebih dari 0!");
                _jumlah = value;
            }
        }
    }
}