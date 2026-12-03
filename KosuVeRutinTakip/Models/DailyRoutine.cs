using System;

namespace KosuVeRutinTakip.Models
{
    /// <summary>
    /// Kullanıcının günlük uyku süresini ve kişisel gelişim alışkanlıklarını (soğuk duş, meditasyon, okuma) temsil eden model sınıfıdır.
    /// Veritabanındaki 'DailyRoutines' tablosuna karşılık gelir.
    /// </summary>
    public class DailyRoutine
    {
        // Günlük rutin kaydının veritabanındaki benzersiz birincil anahtar (Primary Key) numarası
        public int Id { get; set; }

        // Rutin kaydının hangi kullanıcıya ait olduğunu belirten yabancı anahtar (Foreign Key - Users tablosu)
        public int UserId { get; set; }

        // Rutinin kaydedildiği günün tarihi
        public DateTime RoutineDate { get; set; }

        // Kullanıcının o gün uyuduğu toplam saat süresi (Örn: 7,5)
        public decimal SleepHours { get; set; }

        // Kullanıcının o gün soğuk duş rutinini tamamlayıp tamamlamadığı bilgisi (Evet/Hayır)
        public bool ColdShowerDone { get; set; }

        // Kullanıcının o gün meditasyon rutinini tamamlayıp tamamlamadığı bilgisi (Evet/Hayır)
        public bool MeditationDone { get; set; }

        // Kullanıcının o gün kitap okuma rutinini tamamlayıp tamamlamadığı bilgisi (Evet/Hayır)
        public bool ReadingDone { get; set; }
    }
}