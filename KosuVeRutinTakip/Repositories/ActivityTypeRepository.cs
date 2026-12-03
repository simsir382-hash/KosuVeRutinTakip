using System;
using System.Collections.Generic;
using KosuVeRutinTakip.Models;
using MySql.Data.MySqlClient;

namespace KosuVeRutinTakip.Repositories
{
    /// <summary>
    /// Veritabanındaki 'ActivityTypes' tablosu üzerinde egzersiz türlerini listeleme ve yeni tür ekleme işlemlerini yürüten Repository sınıfıdır.
    /// </summary>
    public class ActivityTypeRepository
    {
        /// <summary>
        /// Sistemde kayıtlı tüm aktivite türlerini alfabetik sıraya göre veritabanından çeker.
        /// </summary>
        public List<ActivityType> GetAll()
        {
            var list = new List<ActivityType>();

            // using bloğu işlem bittiğinde veritabanı bağlantısının bellekten otomatik kapatılmasını sağlar
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM ActivityTypes ORDER BY TypeName ASC";

                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    // Veritabanından dönen her bir satırı okuyarak ActivityType model nesnesine dönüştürür
                    while (reader.Read())
                    {
                        list.Add(new ActivityType
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            TypeName = reader["TypeName"].ToString(),
                            Unit = reader["Unit"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Yeni bir aktivite türünü parametreli SQL sorgusu kullanarak 'ActivityTypes' tablosuna ekler.
        /// </summary>
        public void Add(ActivityType activityType)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                // SQL Injection saldırılarını önlemek için değerler doğrudan metin olarak değil parametre (@) ile gönderilir
                string query = "INSERT INTO ActivityTypes (TypeName, Unit) VALUES (@typeName, @unit)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@typeName", activityType.TypeName);
                    cmd.Parameters.AddWithValue("@unit", activityType.Unit);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}