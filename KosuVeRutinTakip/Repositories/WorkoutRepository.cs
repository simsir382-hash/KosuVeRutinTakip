using System;
using System.Collections.Generic;
using KosuVeRutinTakip.Models;
using MySql.Data.MySqlClient;

namespace KosuVeRutinTakip.Repositories
{
    /// <summary>
    /// Veritabanındaki 'Workouts' tablosu üzerinde antrenman kayıtlarının ekleme, listeleme, 
    /// güncelleme ve silme (CRUD) sorgularını çalıştıran Repository sınıfıdır.
    /// </summary>
    public class WorkoutRepository
    {
        /// <summary>
        /// Belirtilen kullanıcıya ait antrenman kayıtlarını 'ActivityTypes' tablosuyla ilişkisel (INNER JOIN) 
        /// olarak birleştirip aktivite adı ve birimiyle birlikte getirir.
        /// </summary>
        public List<Workout> GetAllByUserId(int userId)
        {
            var list = new List<Workout>();

            // using bloğu işlem bittiğinde veritabanı bağlantısını güvenli şekilde kapatır
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                // İlişkisel tablodan aktivite adını ve birimini çekmek için INNER JOIN kullanılır
                string query = @"
                    SELECT w.*, a.TypeName AS ActivityTypeName, a.Unit 
                    FROM Workouts w
                    INNER JOIN ActivityTypes a ON w.ActivityTypeId = a.Id
                    WHERE w.UserId = @userId
                    ORDER BY w.WorkoutDate DESC, w.Id DESC";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    // SQL Injection koruması için kullanıcı ID'si parametre (@) üzerinden atanır
                    cmd.Parameters.AddWithValue("@userId", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Veritabanından dönen her satırı okuyarak Workout model nesnesine dönüştürür
                        while (reader.Read())
                        {
                            list.Add(new Workout
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserId = Convert.ToInt32(reader["UserId"]),
                                ActivityTypeId = Convert.ToInt32(reader["ActivityTypeId"]),
                                WorkoutDate = Convert.ToDateTime(reader["WorkoutDate"]),
                                DistanceKm = Convert.ToDecimal(reader["DistanceKm"]),
                                DurationMinutes = Convert.ToInt32(reader["DurationMinutes"]),
                                Notes = reader["Notes"]?.ToString(),
                                ActivityTypeName = reader["ActivityTypeName"].ToString(),
                                Unit = reader["Unit"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Yeni antrenman kaydını parametreli INSERT sorgusu kullanarak 'Workouts' tablosuna ekler.
        /// </summary>
        public void Add(Workout workout)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Workouts 
                    (UserId, ActivityTypeId, WorkoutDate, DistanceKm, DurationMinutes, Notes) 
                    VALUES (@userId, @activityTypeId, @workoutDate, @distanceKm, @durationMinutes, @notes)";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", workout.UserId);
                    cmd.Parameters.AddWithValue("@activityTypeId", workout.ActivityTypeId);
                    cmd.Parameters.AddWithValue("@workoutDate", workout.WorkoutDate.Date);
                    cmd.Parameters.AddWithValue("@distanceKm", workout.DistanceKm);
                    cmd.Parameters.AddWithValue("@durationMinutes", workout.DurationMinutes);
                    cmd.Parameters.AddWithValue("@notes", workout.Notes ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Mevcut bir antrenman kaydını ID numarasına göre veritabanında günceller.
        /// </summary>
        public void Update(Workout workout)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"UPDATE Workouts SET 
                    ActivityTypeId = @activityTypeId, 
                    WorkoutDate = @workoutDate, 
                    DistanceKm = @distanceKm, 
                    DurationMinutes = @durationMinutes, 
                    Notes = @notes 
                    WHERE Id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", workout.Id);
                    cmd.Parameters.AddWithValue("@activityTypeId", workout.ActivityTypeId);
                    cmd.Parameters.AddWithValue("@workoutDate", workout.WorkoutDate.Date);
                    cmd.Parameters.AddWithValue("@distanceKm", workout.DistanceKm);
                    cmd.Parameters.AddWithValue("@durationMinutes", workout.DurationMinutes);
                    cmd.Parameters.AddWithValue("@notes", workout.Notes ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Belirtilen ID numarasına sahip antrenman kaydını veritabanından kalıcı olarak siler.
        /// </summary>
        public void Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Workouts WHERE Id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}