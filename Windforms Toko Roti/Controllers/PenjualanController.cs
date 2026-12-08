using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using Windforms_Toko_Roti.Database;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Controllers
{
    public class PenjualanController
    {
        // Daftar roti untuk ComboBox di form tambah penjualan
        public List<DisplayRoti> GetDaftarRoti()
        {
            var list = new List<DisplayRoti>();
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id_display, nama_roti, deskripsi, harga, stok
                    FROM display
                    ORDER BY nama_roti ASC;";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DisplayRoti
                        {
                            IdDisplay = Convert.ToInt32(reader["id_display"]),
                            NamaRoti = reader["nama_roti"].ToString(),
                            Deskripsi = reader["deskripsi"].ToString(),
                            Harga = Convert.ToDecimal(reader["harga"]),
                            Stok = Convert.ToInt32(reader["stok"])
                        });
                    }
                }
            }
            return list;
        }

        // Data tabel penjualan (dipakai kasir & owner)
        public DataTable GetDataPenjualan()
        {
            string sql = @"
                SELECT
                    p.id_penjualan AS ""ID"",
                    TO_CHAR(p.tanggal, 'DD/MM/YYYY HH24:MI') AS ""Tanggal"",
                    d.nama_roti AS ""Nama Roti"",
                    dp.jumlah AS ""Jumlah"",
                    d.harga AS ""Harga Satuan"",
                    (dp.jumlah * d.harga) AS ""Subtotal""
                FROM detail_penjualan dp
                INNER JOIN penjualan p ON dp.id_penjualan = p.id_penjualan
                INNER JOIN display d ON dp.id_display = d.id_display
                ORDER BY p.tanggal DESC, p.id_penjualan DESC;";

            var dt = new DataTable();
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                using (var adapter = new NpgsqlDataAdapter(sql, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // Simpan isi daftar penjualan: 1 data penjualan + banyak detail_penjualan
        // (semuanya terhubung ke id_penjualan yang sama) + kurangi stok display,
        // dalam satu transaksi. Jika ada stok yang kurang atau terjadi error,
        // semuanya dibatalkan (rollback) dan tidak ada data yang tersimpan.
        public int SimpanPenjualan(List<Penjualan> daftar)
        {
            if (daftar == null || daftar.Count == 0)
                throw new Exception("Belum ada roti di daftar penjualan!");

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Kurangi stok tiap roti. Syarat "stok >= jumlah" mencegah stok minus
                        //    sekaligus aman jika ada dua kasir menjual roti yang sama bersamaan.
                        string sqlStok = @"
                            UPDATE display
                            SET stok = stok - @jumlah
                            WHERE id_display = @id_display AND stok >= @jumlah;";

                        foreach (var item in daftar)
                        {
                            int terubah;
                            using (var cmdStok = new NpgsqlCommand(sqlStok, conn, trans))
                            {
                                cmdStok.Parameters.AddWithValue("@jumlah", item.Jumlah);
                                cmdStok.Parameters.AddWithValue("@id_display", item.IdDisplay);
                                terubah = cmdStok.ExecuteNonQuery();
                            }

                            if (terubah == 0)
                            {
                                throw new Exception(CekPenyebabGagal(conn, trans, item.IdDisplay));
                            }
                        }

                        // 2. Catat header penjualan (sekali saja)
                        string sqlPenjualan = @"
                            INSERT INTO penjualan (tanggal)
                            VALUES (CURRENT_TIMESTAMP)
                            RETURNING id_penjualan;";

                        int idPenjualanBaru;
                        using (var cmdPenjualan = new NpgsqlCommand(sqlPenjualan, conn, trans))
                        {
                            idPenjualanBaru = Convert.ToInt32(cmdPenjualan.ExecuteScalar());
                        }

                        // 3. Catat semua detail dengan id_penjualan yang sama
                        string sqlDetail = @"
                            INSERT INTO detail_penjualan (id_display, id_penjualan, jumlah)
                            VALUES (@id_display, @id_penjualan, @jumlah);";

                        foreach (var item in daftar)
                        {
                            using (var cmdDetail = new NpgsqlCommand(sqlDetail, conn, trans))
                            {
                                cmdDetail.Parameters.AddWithValue("@id_display", item.IdDisplay);
                                cmdDetail.Parameters.AddWithValue("@id_penjualan", idPenjualanBaru);
                                cmdDetail.Parameters.AddWithValue("@jumlah", item.Jumlah);
                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return idPenjualanBaru;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        private string CekPenyebabGagal(NpgsqlConnection conn, NpgsqlTransaction trans, int idDisplay)
        {
            string sql = "SELECT nama_roti, stok FROM display WHERE id_display = @id;";
            using (var cmd = new NpgsqlCommand(sql, conn, trans))
            {
                cmd.Parameters.AddWithValue("@id", idDisplay);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return $"Stok {reader["nama_roti"]} tidak cukup! Sisa stok: {reader["stok"]}.";
                    }
                }
            }
            return "Roti tidak ditemukan di display.";
        }
    }
}