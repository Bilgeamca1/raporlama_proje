using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using raporlama_proje.EntityLayer;

namespace raporlama_proje.DataAccessLayer
{
    public class SiloDAL
    {
        public List<Silo> GetAll()
        {
            List<Silo> list = new List<Silo>();
            string query = "SELECT * FROM silo ORDER BY id";
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(MapSilo(reader));
                        }
                    }
                }
            }
            return list;
        }

        public Silo GetById(int id)
        {
            string query = "SELECT * FROM silo WHERE id=@id";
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
                            return MapSilo(reader);
                        }
                    }
                }
            }
            return null;
        }

        public void Insert(Silo silo)
        {
            string query = @"INSERT INTO silo (kodu, adi, aktif) VALUES (@kodu, @adi, @aktif)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@kodu", silo.Kodu),
                new MySqlParameter("@adi", silo.Adi),
                new MySqlParameter("@aktif", silo.Aktif)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Update(Silo silo)
        {
            string query = "UPDATE silo SET kodu=@kodu, adi=@adi, aktif=@aktif WHERE id=@id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", silo.Id),
                new MySqlParameter("@kodu", silo.Kodu),
                new MySqlParameter("@adi", silo.Adi),
                new MySqlParameter("@aktif", silo.Aktif)
            };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM silo WHERE id=@id";
            MySqlParameter[] parameters = { new MySqlParameter("@id", id) };
            DbConnection.ExecuteNonQuery(query, parameters);
        }

        public int GetCount()
        {
            string query = "SELECT COUNT(*) FROM silo";
            object result = DbConnection.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }

        private Silo MapSilo(MySqlDataReader reader)
        {
            return new Silo
            {
                Id = Convert.ToInt32(reader["id"]),
                Kodu = reader["kodu"].ToString(),
                Adi = reader["adi"].ToString(),
                Aktif = Convert.ToBoolean(reader["aktif"])
            };
        }
    }
}
