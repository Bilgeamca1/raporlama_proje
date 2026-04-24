using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.DataAccessLayer
{
    public class HammaddeDAL
    {
        public List<Hammadde> GetAll()
        {
            List<Hammadde> list = new List<Hammadde>();
            string query = "SELECT * FROM hammadde ORDER BY tarih DESC, saat DESC";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapHammadde(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Hammadde> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            List<Hammadde> list = new List<Hammadde>();
            string query = @"SELECT * FROM hammadde 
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
                            list.Add(MapHammadde(reader));
                        }
                    }
                }
            }
            return list;
        }

        public List<Hammadde> GetFiltered(string filterColumn, string filterValue)
        {
            List<Hammadde> list = new List<Hammadde>();
            string query = $"SELECT * FROM hammadde WHERE {filterColumn} LIKE @filterValue ORDER BY tarih DESC, saat DESC";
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
                            list.Add(MapHammadde(reader));
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Hammadde hammadde)
        {
            string query = @"INSERT INTO hammadde (tarih, saat, kodu, adi, talep_kg, verilen_kg, hata_kg, sure) 
                           VALUES (@tarih, @saat, @kodu, @adi, @talep_kg, @verilen_kg, @hata_kg, @sure)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@tarih", hammadde.Tarih),
                new MySqlParameter("@saat", hammadde.Saat),
                new MySqlParameter("@kodu", hammadde.Kodu),
                new MySqlParameter("@adi", hammadde.Adi),
                new MySqlParameter("@talep_kg", hammadde.TalepKg),
                new MySqlParameter("@verilen_kg", hammadde.VerilenKg),
                new MySqlParameter("@hata_kg", hammadde.HataKg),
                new MySqlParameter("@sure", hammadde.Sure)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Update(Hammadde hammadde)
        {
            string query = @"UPDATE hammadde SET tarih=@tarih, saat=@saat, kodu=@kodu, adi=@adi, 
                           talep_kg=@talep_kg, verilen_kg=@verilen_kg, hata_kg=@hata_kg, sure=@sure WHERE id=@id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", hammadde.Id),
                new MySqlParameter("@tarih", hammadde.Tarih),
                new MySqlParameter("@saat", hammadde.Saat),
                new MySqlParameter("@kodu", hammadde.Kodu),
                new MySqlParameter("@adi", hammadde.Adi),
                new MySqlParameter("@talep_kg", hammadde.TalepKg),
                new MySqlParameter("@verilen_kg", hammadde.VerilenKg),
                new MySqlParameter("@hata_kg", hammadde.HataKg),
                new MySqlParameter("@sure", hammadde.Sure)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM hammadde WHERE id=@id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        private Hammadde MapHammadde(MySqlDataReader reader)
        {
            return new Hammadde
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
