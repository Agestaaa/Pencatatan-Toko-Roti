using System;
using System.Collections.Generic;
using Npgsql;
using Windforms_Toko_Roti.Database;
using Windforms_Toko_Roti.Models;

namespace Windforms_Toko_Roti.Controllers
{
    public class PengeluaranController
    {
        // 1. Ambil history pengeluaran (hanyaDisetujui = true untuk Owner, false untuk seluruh riwayat Restoker)
        public List<Pengeluaran> GetHistoryPengeluaran(bool hanyaDisetujui)
        {
            var list = new List<Pengeluaran>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string filterWhere = hanyaDisetujui ? "WHERE p.status = TRUE" : "";
                string query = $@"
                    SELECT 
                        dp.id_detail_pengeluaran,
                        p.id_pengeluaran,
                        p.tanggal,
                        p.status,
                        s.nama_bahan,
                        dp.kuantitas,
                        COALESCE(dp.berat_satuan, 1) AS berat_satuan,
                        COALESCE(sa.nama_satuan, 'Kg') AS nama_satuan,
                        dp.harga_satuan,
                        (dp.harga_satuan * dp.kuantitas) AS harga_total
                    FROM detail_pengeluaran dp
                    INNER JOIN pengeluaran p ON dp.id_pengeluaran = p.id_pengeluaran
                    INNER JOIN stok_bahan_baku s ON dp.id_stok_bahan_baku = s.id_stok_bahan_baku
                    LEFT JOIN satuan sa ON s.id_satuan = sa.id_satuan
                    {filterWhere}
                    ORDER BY p.tanggal DESC, dp.id_detail_pengeluaran DESC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Pengeluaran
                        {
                            IdDetailPengeluaran = Convert.ToInt32(reader["id_detail_pengeluaran"]),
                            IdPengeluaran = Convert.ToInt32(reader["id_pengeluaran"]),
                            Tanggal = Convert.ToDateTime(reader["tanggal"]),
                            StatusAcc = Convert.ToBoolean(reader["status"]),
                            NamaBahan = reader["nama_bahan"].ToString(),
                            Kuantitas = Convert.ToInt32(reader["kuantitas"]),
                            BeratSatuan = Convert.ToDecimal(reader["berat_satuan"]),
                            NamaSatuan = reader["nama_satuan"].ToString(),
                            HargaSatuan = Convert.ToDecimal(reader["harga_satuan"]),
                            HargaTotal = Convert.ToDecimal(reader["harga_total"])
                        });
                    }
                }
            }

            return list;
        }

        // 2. OWNER: Ambil daftar pengajuan pembelian dari Restoker yang menunggu ACC
        public List<PengajuanPengeluaran> GetPengajuanMenungguAcc()
        {
            var list = new List<PengajuanPengeluaran>();

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        p.id_pengeluaran,
                        p.tanggal,
                        p.status,
                        COALESCE(STRING_AGG(s.nama_bahan || ' (' || dp.kuantitas || 'x ' || dp.berat_satuan || ' ' || COALESCE(sa.nama_satuan, '') || ')', ', '), '-') AS rincian_bahan,
                        COALESCE(SUM(dp.harga_satuan * dp.kuantitas), 0) AS total_estimasi
                    FROM pengeluaran p
                    LEFT JOIN detail_pengeluaran dp ON p.id_pengeluaran = dp.id_pengeluaran
                    LEFT JOIN stok_bahan_baku s ON dp.id_stok_bahan_baku = s.id_stok_bahan_baku
                    LEFT JOIN satuan sa ON s.id_satuan = sa.id_satuan
                    WHERE p.status = FALSE
                    GROUP BY p.id_pengeluaran, p.tanggal, p.status
                    ORDER BY p.tanggal DESC;";

                using (var cmd = new NpgsqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PengajuanPengeluaran
                        {
                            IdPengeluaran = Convert.ToInt32(reader["id_pengeluaran"]),
                            Tanggal = Convert.ToDateTime(reader["tanggal"]),
                            StatusAcc = Convert.ToBoolean(reader["status"]),
                            RincianBahan = reader["rincian_bahan"].ToString(),
                            TotalEstimasi = Convert.ToDecimal(reader["total_estimasi"])
                        });
                    }
                }
            }

            return list;
        }

        // 3. RESTOKER: Ajukan pengeluaran pembelian bahan baku baru ke Owner
        public void AjukanPengeluaran(List<ItemPengajuanRestoker> daftarItem)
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

        // 4. OWNER: ACC pengajuan Restoker -> status TRUE & otomatis menambah stok_bahan_baku
        public bool AccPengeluaran(int idPengeluaran)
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

                        using (var cmdStatus = new NpgsqlCommand(sqlStatus, conn, trans))
                        {
                            cmdStatus.Parameters.AddWithValue("@id", idPengeluaran);
                            if (cmdStatus.ExecuteNonQuery() == 0)
                            {
                                trans.Rollback();
                                return false;
                            }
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

        // 5. OWNER: Tolak pengajuan Restoker
        public bool TolakPengeluaran(int idPengeluaran)
        {
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string sqlDetail = "DELETE FROM detail_pengeluaran WHERE id_pengeluaran = @id;";
                        using (var cmdDetail = new NpgsqlCommand(sqlDetail, conn, trans))
                        {
                            cmdDetail.Parameters.AddWithValue("@id", idPengeluaran);
                            cmdDetail.ExecuteNonQuery();
                        }

                        string sqlHeader = "DELETE FROM pengeluaran WHERE id_pengeluaran = @id AND status = FALSE;";
                        int hasil;
                        using (var cmdHeader = new NpgsqlCommand(sqlHeader, conn, trans))
                        {
                            cmdHeader.Parameters.AddWithValue("@id", idPengeluaran);
                            hasil = cmdHeader.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return hasil > 0;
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