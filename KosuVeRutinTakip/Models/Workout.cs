using System;

namespace KosuVeRutinTakip.Models
{
    /// <summary>
    /// Kullanıcının gerçekleştirdiği koşu, yürüyüş ve diğer egzersiz kayıtlarını temsil eden model sınıfıdır.
    /// Veritabanındaki 'Workouts' tablosuna karşılık gelir ve ilişkisel aktivite bilgilerini de taşır.
    /// </summary>
    public class Workout
    {
        // Antrenman kaydının veritabanındaki benzersiz birincil anahtar (Primary Key) numarası
        public int Id { get; set; }

        // Antrenmanı yapan kullanıcıyı 'Users' tablosuna bağlayan yabancı anahtar (Foreign Key)
        public int UserId { get; set; }

        // Yapılan egzersizin türünü 'ActivityTypes' tablosuna bağlayan yabancı anahtar (Foreign Key)
        public int ActivityTypeId { get; set; }

        // Antrenmanın gerçekleştirildiği tarih
        public DateTime WorkoutDate { get; set; }

        // Antrenmanda kat edilen toplam mesafe (kilometre cinsinden)
        public decimal DistanceKm { get; set; }

        // Antrenmanın toplam süresi (dakika cinsinden)
        public int DurationMinutes { get; set; }

        // Kullanıcının antrenmanla ilgili eklediği kısa açıklama veya notlar
        public string Notes { get; set; }

        // SQL JOIN sorgusu ile 'ActivityTypes' tablosundan çekilen egzersiz türü adı (Örn: Açık Hava Koşusu)
        public string ActivityTypeName { get; set; }

        // SQL JOIN sorgusu ile 'ActivityTypes' tablosundan çekilen ölçü birimi (Örn: km, dk)
        public string Unit { get; set; }
    }
}