using Windforms_Toko_Roti.Database;
using Windforms_Toko_Roti.Models;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;

namespace Windforms_Toko_Roti.Controllers
{
    public class DisplayController
    {
        public List<DisplayRoti> GetAllDisplay()
        {
            var list = new List<DisplayRoti>();
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id_display, nama_roti, deskripsi, harga, stok, foto
                    FROM display 
                    ORDER BY id_display ASC;";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DisplayRoti
                        {
                            IdDisplay = Convert.ToInt32(reader["id_display"]),
                            NamaRoti = reader["nama_roti"].ToString(),
                            Deskripsi = reader["deskripsi"] == DBNull.Value ? "-" : reader["deskripsi"].ToString(),
                            Harga = Convert.ToDecimal(reader["harga"]),
                            Stok = Convert.ToInt32(reader["stok"]),
                            Foto = reader["foto"] == DBNull.Value ? null : reader["foto"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        private bool IsNamaRotiDuplikat(NpgsqlConnection conn, string namaRoti, int? excludeIdDisplay = null)
        {
            string sql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM display
                    WHERE LOWER(TRIM(nama_roti)) = LOWER(TRIM(@nama))
                      AND (@exclude_id::int IS NULL OR id_display <> @exclude_id::int)
                );";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nama", (namaRoti ?? string.Empty).Trim());

                var paramExclude = cmd.Parameters.Add("@exclude_id", NpgsqlDbType.Integer);
                paramExclude.Value = excludeIdDisplay.HasValue ? (object)excludeIdDisplay.Value : DBNull.Value;

                return (bool)cmd.ExecuteScalar();
            }
        }

        public void TambahDisplay(DisplayRoti data)
        {
            string namaBersih = (data.NamaRoti ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(namaBersih))
                throw new ArgumentException("Nama roti tidak boleh kosong.");

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();

                if (IsNamaRotiDuplikat(conn, namaBersih))
                {
                    throw new InvalidOperationException(
                        $"Roti \"{namaBersih}\" sudah ada di display. Nama roti yang sama tidak bisa ditambah baru, silakan edit roti tersebut.");
                }

                try
                {
                    string sql = @"
                        INSERT INTO display (nama_roti, deskripsi, harga, stok, foto)
                        VALUES (@nama, @deskripsi, @harga, @stok, @foto);";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", namaBersih);
                        cmd.Parameters.AddWithValue("@deskripsi", string.IsNullOrWhiteSpace(data.Deskripsi) ? "-" : data.Deskripsi.Trim());
                        cmd.Parameters.AddWithValue("@harga", data.Harga);
                        cmd.Parameters.AddWithValue("@stok", data.Stok);
                        cmd.Parameters.AddWithValue("@foto", string.IsNullOrWhiteSpace(data.Foto) ? (object)DBNull.Value : data.Foto.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (PostgresException ex) when (ex.SqlState == "23505")
                {
                    throw new InvalidOperationException(
                        $"Roti \"{namaBersih}\" sudah terdaftar di display dan tidak bisa ditambah ganda.");
                }
            }
        }

        public void UbahDisplay(DisplayRoti data)
        {
            string namaBersih = (data.NamaRoti ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(namaBersih))
                throw new ArgumentException("Nama roti tidak boleh kosong.");

            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();

                if (IsNamaRotiDuplikat(conn, namaBersih, data.IdDisplay))
                {
                    throw new InvalidOperationException(
                        $"Nama roti \"{namaBersih}\" sudah digunakan oleh roti lain di display.");
                }

                try
                {
                    string sql = @"
                        UPDATE display 
                        SET nama_roti = @nama, deskripsi = @deskripsi, harga = @harga, stok = @stok, foto = @foto
                        WHERE id_display = @id;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", namaBersih);
                        cmd.Parameters.AddWithValue("@deskripsi", string.IsNullOrWhiteSpace(data.Deskripsi) ? "-" : data.Deskripsi.Trim());
                        cmd.Parameters.AddWithValue("@harga", data.Harga);
                        cmd.Parameters.AddWithValue("@stok", data.Stok);
                        cmd.Parameters.AddWithValue("@foto", string.IsNullOrWhiteSpace(data.Foto) ? (object)DBNull.Value : data.Foto.Trim());
                        cmd.Parameters.AddWithValue("@id", data.IdDisplay);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (PostgresException ex) when (ex.SqlState == "23505")
                {
                    throw new InvalidOperationException(
                        $"Nama roti \"{namaBersih}\" sudah digunakan oleh roti lain di display.");
                }
            }
        }

        public void HapusDisplay(int idDisplay)
        {
            using (var conn = NYAMBUNG.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM display WHERE id_display = @id;";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idDisplay);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}