using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.DataAccessLayer
{
    public class UretimDAL
    {
        public List<Uretim> GetAll()
        {
            List<Uretim> list = new List<Uretim>();
            string query = "SELECT * FROM uretim ORDER BY tarih DESC, saat DESC";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapUretim(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Uretim> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            List<Uretim> list = new List<Uretim>();
            string query = @"SELECT * FROM uretim 
                           WHERE tarih BETWEEN @startDate AND @endDate 
                           ORDER BY tarih DESC, saat DESC";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@startDate", startDate);
                    cmd.Parameters.AddWithValue("@endDate", endDate);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapUretim(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Uretim> GetFiltered(string filterColumn, string filterValue)
        {
            List<Uretim> list = new List<Uretim>();
            string query = $"SELECT * FROM uretim WHERE {filterColumn} LIKE @filterValue ORDER BY tarih DESC, saat DESC";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@filterValue", "%" + filterValue + "%");
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapUretim(reader));
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Uretim uretim)
        {
            string query = @"INSERT INTO uretim (tarih, saat, kodu, adi, talep_part, verilen_part, talep_kg, verilen_kg, hata_kg, sure) 
                           VALUES (@tarih, @saat, @kodu, @adi, @talep_part, @verilen_part, @talep_kg, @verilen_kg, @hata_kg, @sure)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@tarih", uretim.Tarih),
                new MySqlParameter("@saat", uretim.Saat),
                new MySqlParameter("@kodu", uretim.Kodu),
                new MySqlParameter("@adi", uretim.Adi),
                new MySqlParameter("@talep_part", uretim.TalepPart),
                new MySqlParameter("@verilen_part", uretim.VerilenPart),
                new MySqlParameter("@talep_kg", uretim.TalepKg),
                new MySqlParameter("@verilen_kg", uretim.VerilenKg),
                new MySqlParameter("@hata_kg", uretim.HataKg),
                new MySqlParameter("@sure", uretim.Sure)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Update(Uretim uretim)
        {
            string query = @"UPDATE uretim SET tarih=@tarih, saat=@saat, kodu=@kodu, adi=@adi, 
                           talep_part=@talep_part, verilen_part=@verilen_part,
                           talep_kg=@talep_kg, verilen_kg=@verilen_kg, hata_kg=@hata_kg, sure=@sure WHERE id=@id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", uretim.Id),
                new MySqlParameter("@tarih", uretim.Tarih),
                new MySqlParameter("@saat", uretim.Saat),
                new MySqlParameter("@kodu", uretim.Kodu),
                new MySqlParameter("@adi", uretim.Adi),
                new MySqlParameter("@talep_part", uretim.TalepPart),
                new MySqlParameter("@verilen_part", uretim.VerilenPart),
                new MySqlParameter("@talep_kg", uretim.TalepKg),
                new MySqlParameter("@verilen_kg", uretim.VerilenKg),
                new MySqlParameter("@hata_kg", uretim.HataKg),
                new MySqlParameter("@sure", uretim.Sure)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM uretim WHERE id=@id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        private Uretim MapUretim(MySqlDataReader reader)
        {
            return new Uretim
            {
                Id = Convert.ToInt32(reader["id"]),
                Tarih = Convert.ToDateTime(reader["tarih"]),
                Saat = Convert.ToDateTime(reader["saat"]),
                Kodu = reader["kodu"].ToString(),
                Adi = reader["adi"].ToString(),
                TalepPart = Convert.ToInt32(reader["talep_part"]),
                VerilenPart = Convert.ToInt32(reader["verilen_part"]),
                TalepKg = Convert.ToDouble(reader["talep_kg"]),
                VerilenKg = Convert.ToDouble(reader["verilen_kg"]),
                HataKg = Convert.ToDouble(reader["hata_kg"]),
                Sure = Convert.ToInt32(reader["sure"])
            };
        }
    }
}
