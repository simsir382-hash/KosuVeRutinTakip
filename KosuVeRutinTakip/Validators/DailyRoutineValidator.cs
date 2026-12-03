using System;
using KosuVeRutinTakip.Models;

namespace KosuVeRutinTakip.Validators
{
    /// <summary>
    /// Günlük uyku ve alışkanlık kayıtlarının veritabanına gönderilmeden önce mantıksal kurallara uygunluğunu denetleyen doğrulama sınıfıdır.
    /// </summary>
    public class DailyRoutineValidator
    {
        /// <summary>
        /// Girilen günlük rutin kaydının tarih ve uyku süresi kurallarına uyup uymadığını kontrol eder.
        /// Kural ihlali varsa hata fırlatarak işlemin veritabanına ulaşmasını engeller.
        /// </summary>
        public void Validate(DailyRoutine routine)
        {
            // Bugünden ileri bir tarihe günlük rutin kaydı girilmesini engeller
            if (routine.RoutineDate.Date > DateTime.Now.Date)
                throw new Exception("Gelecek bir tarih için günlük rutin kaydı oluşturulamaz.");

            // Bir gün 24 saat olduğu için uyku süresinin 0'dan büyük ve en fazla 24 saat olmasını zorunlu kılar
            if (routine.SleepHours <= 0 || routine.SleepHours > 24)
                throw new Exception("Uyku süresi 0 ile 24 saat arasında olmalıdır.");
        }
    }
}