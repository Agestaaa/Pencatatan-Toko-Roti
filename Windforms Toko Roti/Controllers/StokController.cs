using System;
using System.Collections.Generic;
using Npgsql;
using Windforms_Toko_Roti.Database;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Controllers
{
    public class StokController
    {
        // 1. Ambil daftar seluruh stok bahan baku (Owner & Baker)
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
                        SELECT DISTINCT ON (id_stok_bahan_baku)
                            id_stok_bahan_baku,
                            harga_satuan,
                            berat_satuan
                        FROM detail_pengeluaran
                        ORDER BY id_stok_bahan_baku, id_detail_pengeluaran DESC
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

        // 2. Ambil daftar roti dari tabel display untuk dipilih Baker saat memasak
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

        // 3. Ambil rincian resep berdasarkan roti yang dipilih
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

        // 4. BAKER: Masak roti -> kurangi stok_bahan_baku sesuai resep & catat produksi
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

                                int affected = cmdKurang.ExecuteNonQuery();
                                if (affected == 0)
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

        // 5. OWNER: Ambil daftar permintaan pembelian bahan dari Baker yang menunggu ACC
        public List<PermintaanBahan> GetPermintaanMenungguAcc()
        {
            var list = new List<PermintaanBahan>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        p.id_pengeluaran,
                        p.tanggal,
                        p.status,
                        p.sampaai,
                        COALESCE(STRING_AGG(s.nama_bahan || ' (' || dp.kuantitas || 'x ' || dp.berat_satuan || ' ' || COALESCE(sa.nama_satuan, '') || ')', ', '), '-') AS rincian_bahan,
                        COALESCE(SUM(dp.harga_satuan * dp.kuantitas), 0) AS total_estimasi
                    FROM pengeluaran p
                    LEFT JOIN detail_pengeluaran dp ON p.id_pengeluaran = dp.id_pengeluaran
                    LEFT JOIN stok_bahan_baku s ON dp.id_stok_bahan_baku = s.id_stok_bahan_baku
                    LEFT JOIN satuan sa ON s.id_satuan = sa.id_satuan
                    WHERE p.status = FALSE
                    GROUP BY p.id_pengeluaran, p.tanggal, p.status, p.sampaai
                    ORDER BY p.tanggal DESC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PermintaanBahan
                        {
                            IdPengeluaran = Convert.ToInt32(reader["id_pengeluaran"]),
                            Tanggal = Convert.ToDateTime(reader["tanggal"]),
                            StatusAcc = Convert.ToBoolean(reader["status"]),
                            SudahSampai = Convert.ToBoolean(reader["sampaai"]),
                            RincianBahan = reader["rincian_bahan"].ToString(),
                            TotalEstimasi = Convert.ToDecimal(reader["total_estimasi"])
                        });
                    }
                }
            }

            return list;
        }

        // 6. BAKER: Ambil riwayat status pengajuan pembelian
        public List<PermintaanBahan> GetSemuaRiwayatPermintaan()
        {
            var list = new List<PermintaanBahan>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        p.id_pengeluaran,
                        p.tanggal,
                        p.status,
                        p.sampaai,
                        COALESCE(STRING_AGG(s.nama_bahan || ' (' || dp.kuantitas || 'x)', ', '), '-') AS rincian_bahan,
                        COALESCE(SUM(dp.harga_satuan * dp.kuantitas), 0) AS total_estimasi
                    FROM pengeluaran p
                    LEFT JOIN detail_pengeluaran dp ON p.id_pengeluaran = dp.id_pengeluaran
                    LEFT JOIN stok_bahan_baku s ON dp.id_stok_bahan_baku = s.id_stok_bahan_baku
                    GROUP BY p.id_pengeluaran, p.tanggal, p.status, p.sampaai
                    ORDER BY p.id_pengeluaran DESC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PermintaanBahan
                        {
                            IdPengeluaran = Convert.ToInt32(reader["id_pengeluaran"]),
                            Tanggal = Convert.ToDateTime(reader["tanggal"]),
                            StatusAcc = Convert.ToBoolean(reader["status"]),
                            SudahSampai = Convert.ToBoolean(reader["sampaai"]),
                            RincianBahan = reader["rincian_bahan"].ToString(),
                            TotalEstimasi = Convert.ToDecimal(reader["total_estimasi"])
                        });
                    }
                }
            }

            return list;
        }

        // 7. OWNER: ACC pengajuan Baker -> status pengeluaran TRUE & stok_bahan_baku otomatis bertambah
        public bool AccPermintaan(int idPengeluaran)
        {
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlStatus = @"
                            UPDATE pengeluaran 
                            SET status = TRUE, sampaai = TRUE 
                            WHERE id_pengeluaran = @id AND status = FALSE;";

                        int barisTerupdate;
                        using (var cmdStatus = new NpgsqlCommand(sqlStatus, conn, trans))
                        {
                            cmdStatus.Parameters.AddWithValue("@id", idPengeluaran);
                            barisTerupdate = cmdStatus.ExecuteNonQuery();
                        }

                        if (barisTerupdate == 0)
                        {
                            trans.Rollback();
                            return false;
                        }

                        string sqlTambahStok = @"
                            UPDATE stok_bahan_baku s
                            SET stok = s.stok + dp.total_qty
                            FROM (
                                SELECT id_stok_bahan_baku, SUM(kuantitas) AS total_qty
                                FROM detail_pengeluaran
                                WHERE id_pengeluaran = @id
                                GROUP BY id_stok_bahan_baku
                            ) dp
                            WHERE s.id_stok_bahan_baku = dp.id_stok_bahan_baku;";

                        using (var cmdStok = new NpgsqlCommand(sqlTambahStok, conn, trans))
                        {
                            cmdStok.Parameters.AddWithValue("@id", idPengeluaran);
                            cmdStok.ExecuteNonQuery();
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

        // 8. OWNER: Tolak pengajuan Baker
        public bool TolakPermintaan(int idPengeluaran)
        {
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM pengeluaran WHERE id_pengeluaran = @id AND status = FALSE;";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idPengeluaran);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 9. BAKER: Ajukan permintaan pembelian bahan baku baru ke Owner
        public void AjukanPembelian(List<ItemPengajuanBaker> daftarItem)
        {
            if (daftarItem == null || daftarItem.Count == 0)
                throw new ArgumentException("Daftar bahan yang diajukan masih kosong.");

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlHeader = @"
                            INSERT INTO pengeluaran (tanggal, status, sampaai)
                            VALUES (NOW(), FALSE, FALSE)
                            RETURNING id_pengeluaran;";

                        int idPengeluaranBaru;
                        using (var cmdHeader = new NpgsqlCommand(sqlHeader, conn, trans))
                        {
                            idPengeluaranBaru = Convert.ToInt32(cmdHeader.ExecuteScalar());
                        }

                        string sqlDetail = @"
                            INSERT INTO detail_pengeluaran 
                                (id_stok_bahan_baku, id_pengeluaran, harga_satuan, berat_satuan, kuantitas)
                            VALUES 
                                (@id_bahan, @id_pengeluaran, @harga, @berat, @kuantitas);";

                        foreach (var item in daftarItem)
                        {
                            using (var cmdDetail = new NpgsqlCommand(sqlDetail, conn, trans))
                            {
                                cmdDetail.Parameters.AddWithValue("@id_bahan", item.IdStokBahanBaku);
                                cmdDetail.Parameters.AddWithValue("@id_pengeluaran", idPengeluaranBaru);
                                cmdDetail.Parameters.AddWithValue("@harga", item.HargaSatuan);
                                cmdDetail.Parameters.AddWithValue("@berat", item.BeratSatuan);
                                cmdDetail.Parameters.AddWithValue("@kuantitas", item.Kuantitas);
                                cmdDetail.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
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