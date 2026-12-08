using System;
using System.Collections.Generic;
using Npgsql;
using Windforms_Toko_Roti.Database;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Controllers
{
    public class StokController
    {
        // 1. Ambil daftar seluruh stok bahan baku (Owner, Baker, Restoker)
        public List<StokBahanBaku> GetAllStok()
        {
            var list = new List<StokBahanBaku>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        s.id_stok_bahan_baku,
                        s.nama_bahan,
                        s.stok AS kuantitas,
                        COALESCE(s.id_satuan, 1) AS id_satuan,
                        COALESCE(sa.nama_satuan, 'Kg') AS nama_satuan,
                        COALESCE(dp.harga_satuan, 0) AS harga_satuan,
                        COALESCE(dp.berat_satuan, 1) AS berat_satuan
                    FROM stok_bahan_baku s
                    LEFT JOIN satuan sa ON s.id_satuan = sa.id_satuan
                    LEFT JOIN (
                        SELECT DISTINCT ON (dp.id_stok_bahan_baku)
                            dp.id_stok_bahan_baku,
                            dp.harga_satuan,
                            dp.berat_satuan
                        FROM detail_pengeluaran dp
                        INNER JOIN pengeluaran p ON dp.id_pengeluaran = p.id_pengeluaran
                        WHERE p.status = TRUE
                        ORDER BY dp.id_stok_bahan_baku, dp.id_detail_pengeluaran DESC
                    ) dp ON s.id_stok_bahan_baku = dp.id_stok_bahan_baku
                    ORDER BY s.id_stok_bahan_baku ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new StokBahanBaku
                        {
                            IdStokBahanBaku = Convert.ToInt32(reader["id_stok_bahan_baku"]),
                            NamaBahan = reader["nama_bahan"].ToString(),
                            Kuantitas = Convert.ToInt32(reader["kuantitas"]),
                            IdSatuan = Convert.ToInt32(reader["id_satuan"]),
                            NamaSatuan = reader["nama_satuan"].ToString(),
                            HargaSatuan = Convert.ToDecimal(reader["harga_satuan"]),
                            BeratSatuan = Convert.ToDecimal(reader["berat_satuan"])
                        });
                    }
                }
            }

            return list;
        }

        // 2. OWNER: Ambil daftar satuan dari tabel satuan
        public List<SatuanBahan> GetAllSatuan()
        {
            var list = new List<SatuanBahan>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = "SELECT id_satuan, nama_satuan FROM satuan ORDER BY id_satuan ASC;";
                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new SatuanBahan
                        {
                            IdSatuan = Convert.ToInt32(reader["id_satuan"]),
                            NamaSatuan = reader["nama_satuan"].ToString()
                        });
                    }
                }
            }

            return list;
        }

        // 3. OWNER: Tambah master bahan baku baru ke stok_bahan_baku
        public void TambahBahanBaru(string namaBahan, int idSatuan, int stokAwal)
        {
            if (string.IsNullOrWhiteSpace(namaBahan))
                throw new ArgumentException("Nama bahan baku tidak boleh kosong.");

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();

                string sqlCek = "SELECT COUNT(*) FROM stok_bahan_baku WHERE LOWER(TRIM(nama_bahan)) = LOWER(TRIM(@nama));";
                using (var cmdCek = new NpgsqlCommand(sqlCek, conn))
                {
                    cmdCek.Parameters.AddWithValue("@nama", namaBahan.Trim());
                    long ada = Convert.ToInt64(cmdCek.ExecuteScalar());
                    if (ada > 0)
                        throw new InvalidOperationException($"Bahan baku '{namaBahan.Trim()}' sudah terdaftar.");
                }

                string sqlInsert = @"
                    INSERT INTO stok_bahan_baku (nama_bahan, stok, id_satuan)
                    VALUES (@nama, @stok, @id_satuan);";

                using (var cmdInsert = new NpgsqlCommand(sqlInsert, conn))
                {
                    cmdInsert.Parameters.AddWithValue("@nama", namaBahan.Trim());
                    cmdInsert.Parameters.AddWithValue("@stok", stokAwal);
                    cmdInsert.Parameters.AddWithValue("@id_satuan", idSatuan);
                    cmdInsert.ExecuteNonQuery();
                }
            }
        }

        // 4. BAKER: Ambil daftar roti dari tabel display
        public List<MenuRoti> GetDaftarRoti()
        {
            var list = new List<MenuRoti>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = "SELECT id_display, nama_roti, stok FROM display ORDER BY id_display ASC;";
                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuRoti
                        {
                            IdDisplay = Convert.ToInt32(reader["id_display"]),
                            NamaRoti = reader["nama_roti"].ToString(),
                            StokDisplay = Convert.ToInt32(reader["stok"])
                        });
                    }
                }
            }

            return list;
        }

        // 5. BAKER: Ambil rincian resep berdasarkan roti yang dipilih
        public List<ResepBahan> GetResepByDisplay(int idDisplay)
        {
            var list = new List<ResepBahan>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        r.id_stok_bahan_baku,
                        s.nama_bahan,
                        r.jumlah_bahan,
                        s.stok AS stok_tersedia,
                        COALESCE(sa.nama_satuan, 'Kg') AS nama_satuan
                    FROM resep r
                    INNER JOIN stok_bahan_baku s ON r.id_stok_bahan_baku = s.id_stok_bahan_baku
                    LEFT JOIN satuan sa ON s.id_satuan = sa.id_satuan
                    WHERE r.id_display = @id_display
                    ORDER BY r.id_stok_bahan_baku ASC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_display", idDisplay);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ResepBahan
                            {
                                IdStokBahanBaku = Convert.ToInt32(reader["id_stok_bahan_baku"]),
                                NamaBahan = reader["nama_bahan"].ToString(),
                                JumlahBahanPerResep = Convert.ToInt32(reader["jumlah_bahan"]),
                                StokTersedia = Convert.ToInt32(reader["stok_tersedia"]),
                                NamaSatuan = reader["nama_satuan"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }

        // 6. BAKER: Masak roti -> kurangi stok_bahan_baku sesuai resep & catat produksi
        public bool MasakRotiKurangiStok(int idDisplay, int jumlahMasak)
        {
            if (jumlahMasak <= 0)
                throw new ArgumentException("Jumlah masak harus minimal 1.");

            var daftarResep = GetResepByDisplay(idDisplay);
            if (daftarResep.Count == 0)
                throw new InvalidOperationException("Resep untuk roti ini belum terdaftar di tabel resep.");

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var bahan in daftarResep)
                        {
                            int totalDipakai = bahan.JumlahBahanPerResep * jumlahMasak;

                            string sqlKurang = @"
                                UPDATE stok_bahan_baku
                                SET stok = stok - @pakai
                                WHERE id_stok_bahan_baku = @id_bahan AND stok >= @pakai;";

                            using (var cmdKurang = new NpgsqlCommand(sqlKurang, conn, trans))
                            {
                                cmdKurang.Parameters.AddWithValue("@pakai", totalDipakai);
                                cmdKurang.Parameters.AddWithValue("@id_bahan", bahan.IdStokBahanBaku);

                                if (cmdKurang.ExecuteNonQuery() == 0)
                                {
                                    throw new InvalidOperationException(
                                        $"Stok '{bahan.NamaBahan}' tidak mencukupi (butuh {totalDipakai} {bahan.NamaSatuan}, tersedia {bahan.StokTersedia} {bahan.NamaSatuan}).");
                                }
                            }
                        }

                        string sqlProduksi = @"
                            INSERT INTO produksi (id_display, tanggal, kuantitas_produksi)
                            VALUES (@id_display, NOW(), @qty);";

                        using (var cmdProd = new NpgsqlCommand(sqlProduksi, conn, trans))
                        {
                            cmdProd.Parameters.AddWithValue("@id_display", idDisplay);
                            cmdProd.Parameters.AddWithValue("@qty", jumlahMasak);
                            cmdProd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}