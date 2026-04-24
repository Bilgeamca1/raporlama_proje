using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.DataAccessLayer
{
    public class RaporTipiDAL
    {
        public List<RaporTipi> GetAll()
        {
            List<RaporTipi> list = new List<RaporTipi>();
            string query = "SELECT * FROM rapor_tipi ORDER BY id";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapRaporTipi(reader));
                        }
                    }
                }
            }
            return list;
        }

        public RaporTipi GetById(int id)
        {
            string query = "SELECT * FROM rapor_tipi WHERE id=@id";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapRaporTipi(reader);
                        }
                    }
                }
            }
            return null;
        }

        public void UpdateAktif(int id, bool aktif)
        {
            string query = "UPDATE rapor_tipi SET aktif=@aktif WHERE id=@id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", id),
                new MySqlParameter("@aktif", aktif)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Insert(RaporTipi raporTipi)
        {
            string query = @"INSERT INTO rapor_tipi (adi, aciklama, aktif) VALUES (@adi, @aciklama, @aktif)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@adi", raporTipi.Adi),
                new MySqlParameter("@aciklama", raporTipi.Aciklama),
                new MySqlParameter("@aktif", raporTipi.Aktif)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM rapor_tipi WHERE id=@id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        private RaporTipi MapRaporTipi(MySqlDataReader reader)
        {
            return new RaporTipi
            {
                Id = Convert.ToInt32(reader["id"]),
                Adi = reader["adi"].ToString(),
                Aciklama = reader["aciklama"].ToString(),
                Aktif = Convert.ToBoolean(reader["aktif"])
            };
        }
    }
}
