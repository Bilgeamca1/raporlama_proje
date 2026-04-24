using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.DataAccessLayer
{
    public class MamulDAL
    {
        public List<Mamul> GetAll()
        {
            List<Mamul> list = new List<Mamul>();
            string query = "SELECT * FROM mamul ORDER BY tarih DESC, saat DESC";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapMamul(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Mamul> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            List<Mamul> list = new List<Mamul>();
            string query = @"SELECT * FROM mamul 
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
                            list.Add(MapMamul(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Mamul> GetFiltered(string filterColumn, string filterValue)
        {
            List<Mamul> list = new List<Mamul>();
            string query = $"SELECT * FROM mamul WHERE {filterColumn} LIKE @filterValue ORDER BY tarih DESC, saat DESC";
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
                            list.Add(MapMamul(reader));
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Mamul mamul)
        {
            string query = @"INSERT INTO mamul (tarih, saat, kodu, adi, talep_kg, verilen_kg, hata_kg, sure) 
                           VALUES (@tarih, @saat, @kodu, @adi, @talep_kg, @verilen_kg, @hata_kg, @sure)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@tarih", mamul.Tarih),
                new MySqlParameter("@saat", mamul.Saat),
                new MySqlParameter("@kodu", mamul.Kodu),
                new MySqlParameter("@adi", mamul.Adi),
                new MySqlParameter("@talep_kg", mamul.TalepKg),
                new MySqlParameter("@verilen_kg", mamul.VerilenKg),
                new MySqlParameter("@hata_kg", mamul.HataKg),
                new MySqlParameter("@sure", mamul.Sure)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Update(Mamul mamul)
        {
            string query = @"UPDATE mamul SET tarih=@tarih, saat=@saat, kodu=@kodu, adi=@adi, 
                           talep_kg=@talep_kg, verilen_kg=@verilen_kg, hata_kg=@hata_kg, sure=@sure WHERE id=@id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", mamul.Id),
                new MySqlParameter("@tarih", mamul.Tarih),
                new MySqlParameter("@saat", mamul.Saat),
                new MySqlParameter("@kodu", mamul.Kodu),
                new MySqlParameter("@adi", mamul.Adi),
                new MySqlParameter("@talep_kg", mamul.TalepKg),
                new MySqlParameter("@verilen_kg", mamul.VerilenKg),
                new MySqlParameter("@hata_kg", mamul.HataKg),
                new MySqlParameter("@sure", mamul.Sure)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM mamul WHERE id=@id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        private Mamul MapMamul(MySqlDataReader reader)
        {
            return new Mamul
            {
                Id = Convert.ToInt32(reader["id"]),
                Tarih = Convert.ToDateTime(reader["tarih"]),
                Saat = Convert.ToDateTime(reader["saat"]),
                Kodu = reader["kodu"].ToString(),
                Adi = reader["adi"].ToString(),
                TalepKg = Convert.ToDouble(reader["talep_kg"]),
                VerilenKg = Convert.ToDouble(reader["verilen_kg"]),
                HataKg = Convert.ToDouble(reader["hata_kg"]),
                Sure = Convert.ToInt32(reader["sure"])
            };
        }
    }
}
