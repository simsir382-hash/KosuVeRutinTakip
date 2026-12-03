using System;
using KosuVeRutinTakip.Models;

namespace KosuVeRutinTakip.Validators
{
    /// <summary>
    /// Antrenman ekleme ve güncelleme işlemlerinde formdan gelen verilerin iş kurallarına uygunluğunu denetleyen doğrulama sınıfıdır.
    /// </summary>
    public class WorkoutValidator
    {
        /// <summary>
        /// Girilen antrenman kaydının aktivite türü, tarih, süre ve mesafe değerlerini kontrol eder.
        /// Kural dışı bir durum varsa hata fırlatarak kaydın veritabanına yazılmasını önler.
        /// </summary>
        public void Validate(Workout workout)
        {
            // Açılır listeden (ComboBox) geçerli bir egzersiz türü seçilip seçilmediğini denetler
            if (workout.ActivityTypeId <= 0)
                throw new Exception("Lütfen geçerli bir aktivite türü seçiniz.");

            // Henüz gerçekleşmemiş ileri bir tarihe tamamlanmış antrenman eklenmesini engeller
            if (workout.WorkoutDate.Date > DateTime.Now.Date)
                throw new Exception("Gelecek bir tarih için tamamlanmış antrenman giremezsiniz.");

            // Antrenman süresinin sıfır veya negatif girilmesini önler
            if (workout.DurationMinutes <= 0)
                throw new Exception("Antrenman süresi 0 dakikadan büyük olmalıdır.");

            // Mesafe değerinin negatif olmasını engeller (kuvvet antrenmanları için 0 km girilmesine izin verir)
            if (workout.DistanceKm < 0)
                throw new Exception("Mesafe negatif bir değer olamaz.");
        }
    }
}