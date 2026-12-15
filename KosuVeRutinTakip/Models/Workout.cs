using System;
using System.ComponentModel;

namespace KosuVeRutinTakip.Models
{
    /// <summary>
    /// Kullanıcının gerçekleştirdiği koşu, yürüyüş ve diğer antrenman kayıtlarını temsil eden model sınıfıdır.
    /// Veritabanı sütunlarına ek olarak tempo (pace) ve tahmini kalori hesaplamalarını da içerir.
    /// </summary>
    public class Workout
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ActivityTypeId { get; set; }

        [DisplayName("Aktivite Türü")]
        public string ActivityTypeName { get; set; }

        [DisplayName("Birim")]
        public string Unit { get; set; }

        [DisplayName("Tarih")]
        public DateTime WorkoutDate { get; set; }

        [DisplayName("Mesafe (km)")]
        public decimal DistanceKm { get; set; }

        [DisplayName("Süre (dk)")]
        public int DurationMinutes { get; set; }

        [DisplayName("Notlar")]
        public string Notes { get; set; }

        /// <summary>
        /// Mesafe ve süre verisinden otomatik hesaplanan kilometre başına ortalama dakika (Tempo / Pace) bilgisidir.
        /// </summary>
        [DisplayName("Tempo (dk/km)")]
        public string PaceText
        {
            get
            {
                if (DistanceKm <= 0 || DurationMinutes <= 0) return "-";
                decimal pace = DurationMinutes / DistanceKm;
                int mins = (int)Math.Floor(pace);
                int secs = (int)Math.Round((pace - mins) * 60);
                if (secs == 60) { mins++; secs = 0; }
                return $"{mins}:{secs:00} dk/km";
            }
        }

        /// <summary>
        /// Aktivite türü, mesafe ve süreye göre bilimsel MET katsayılarıyla hesaplanan tahmini yakılan kaloridir.
        /// </summary>
        [DisplayName("Tahmini Kalori")]
        public string EstimatedCaloriesText
        {
            get
            {
                int kcal = CalculateCalories();
                return kcal > 0 ? $"{kcal} kcal" : "-";
            }
        }

        /// <summary>
        /// İstatistik ve grafik hesaplamalarında kullanılmak üzere sayısal kalori değerini döndürür.
        /// </summary>
        public int CalculateCalories()
        {
            if (DurationMinutes <= 0) return 0;

            string type = (ActivityTypeName ?? "").ToLower();
            double kcalPerMinute = 7.0;

            if (type.Contains("koşu") || type.Contains("kosu"))
                kcalPerMinute = 11.5;
            else if (type.Contains("yürüyüş") || type.Contains("yuruyus"))
                kcalPerMinute = 5.2;
            else if (type.Contains("meditasyon") || type.Contains("esneme"))
                kcalPerMinute = 2.5;

            double baseCalories = DurationMinutes * kcalPerMinute;
            if (DistanceKm > 0)
            {
                double distanceCalories = (double)DistanceKm * 62.0;
                return (int)Math.Round((baseCalories + distanceCalories) / 2.0);
            }

            return (int)Math.Round(baseCalories);
        }
    }
}