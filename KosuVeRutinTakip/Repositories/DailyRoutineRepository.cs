using System;
using System.Collections.Generic;
using KosuVeRutinTakip.Models;
using MySql.Data.MySqlClient;

namespace KosuVeRutinTakip.Repositories
{
    /// <summary>
    /// Veritabanındaki 'DailyRoutines' tablosu üzerinde günlük uyku ve alışkanlık kayıtlarının 
    /// ekleme, listeleme, güncelleme ve silme (CRUD) sorgularını çalıştıran Repository sınıfıdır.
    /// </summary>
    public class DailyRoutineRepository
    {
        /// <summary>
        /// Belirtilen kullanıcıya ait tüm günlük rutin kayıtlarını en yeniden en eskiye sıralayarak veritabanından çeker.
        /// </summary>
        public List<DailyRoutine> GetAllByUserId(int userId)
        {
            var list = new List<DailyRoutine>();

            // using bloğu işlem tamamlandığında veritabanı bağlantısını güvenli şekilde kapatır
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM DailyRoutines WHERE UserId = @userId ORDER BY RoutineDate DESC";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    // SQL Injection koruması için kullanıcı ID'si parametre (@) üzerinden atanır
                    cmd.Parameters.AddWithValue("@userId", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Okunan her veritabanı satırını DailyRoutine nesnesine dönüştürüp listeye ekler
                        while (reader.Read())
                        {
                            list.Add(new DailyRoutine
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserId = Convert.ToInt32(reader["UserId"]),
                                RoutineDate = Convert.ToDateTime(reader["RoutineDate"]),
                                SleepHours = Convert.ToDecimal(reader["SleepHours"]),
                                ColdShowerDone = Convert.ToBoolean(reader["ColdShowerDone"]),
                                MeditationDone = Convert.ToBoolean(reader["MeditationDone"]),
                                ReadingDone = Convert.ToBoolean(reader["ReadingDone"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Kullanıcının seçtiği tarihte daha önce oluşturulmuş bir rutin kaydı olup olmadığını kontrol eder.
        /// Güncelleme sırasında kaydın kendi ID'si 'excludeId' parametresi ile kontrol dışı bırakılır.
        /// </summary>
        public bool ExistsForDate(int userId, DateTime date, int excludeId = 0)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM DailyRoutines WHERE UserId = @userId AND RoutineDate = @date AND Id != @excludeId";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@date", date.Date);
                    cmd.Parameters.AddWithValue("@excludeId", excludeId);

                    // Eşleşen kayıt sayısı 0'dan büyükse true (kayıt var) döner
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>
        /// Yeni günlük rutin kaydını parametreli INSERT sorgusu ile 'DailyRoutines' tablosuna ekler.
        /// </summary>
        public void Add(DailyRoutine routine)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO DailyRoutines 
                    (UserId, RoutineDate, SleepHours, ColdShowerDone, MeditationDone, ReadingDone) 
                    VALUES (@userId, @routineDate, @sleepHours, @coldShower, @meditation, @reading)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", routine.UserId);
                    cmd.Parameters.AddWithValue("@routineDate", routine.RoutineDate.Date);
                    cmd.Parameters.AddWithValue("@sleepHours", routine.SleepHours);
                    cmd.Parameters.AddWithValue("@coldShower", routine.ColdShowerDone);
                    cmd.Parameters.AddWithValue("@meditation", routine.MeditationDone);
                    cmd.Parameters.AddWithValue("@reading", routine.ReadingDone);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Mevcut bir günlük rutin kaydını ID numarasına göre veritabanında günceller.
        /// </summary>
        public void Update(DailyRoutine routine)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE DailyRoutines SET 
                    RoutineDate = @routineDate, 
                    SleepHours = @sleepHours, 
                    ColdShowerDone = @coldShower, 
                    MeditationDone = @meditation, 
                    ReadingDone = @reading 
                    WHERE Id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", routine.Id);
                    cmd.Parameters.AddWithValue("@routineDate", routine.RoutineDate.Date);
                    cmd.Parameters.AddWithValue("@sleepHours", routine.SleepHours);
                    cmd.Parameters.AddWithValue("@coldShower", routine.ColdShowerDone);
                    cmd.Parameters.AddWithValue("@meditation", routine.MeditationDone);
                    cmd.Parameters.AddWithValue("@reading", routine.ReadingDone);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Verilen ID numarasına sahip günlük rutin kaydını veritabanından kalıcı olarak siler.
        /// </summary>
        public void Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM DailyRoutines WHERE Id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}