using System;
using System.Collections.Generic;
using System.Linq;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Repositories;
using KosuVeRutinTakip.Validators;

namespace KosuVeRutinTakip.Services
{
    /// <summary>
    /// Günlük uyku ve kişisel alışkanlık (soğuk duş, meditasyon, okuma) kayıtlarının iş mantığını yöneten servis sınıfıdır.
    /// Doğrulama (Validator) ve veritabanı (Repository) katmanlarını koordine eder.
    /// </summary>
    public class DailyRoutineService
    {
        // Veritabanı işlemlerini yürüten Repository ve doğrulama kurallarını işleten Validator nesneleri
        private readonly DailyRoutineRepository _repo = new DailyRoutineRepository();
        private readonly DailyRoutineValidator _validator = new DailyRoutineValidator();

        /// <summary>
        /// Oturum açmış kullanıcıya ait tüm günlük rutin kayıtlarını listeler.
        /// </summary>
        public List<DailyRoutine> GetAllByUser(int userId)
        {
            return _repo.GetAllByUserId(userId);
        }

        /// <summary>
        /// Yeni rutin kaydını kurallara göre doğrular, aynı tarihte mükerrer kayıt olup olmadığını kontrol eder ve veritabanına ekler.
        /// </summary>
        public void Add(DailyRoutine routine)
        {
            // Önce tarih ve uyku süresi sınırlarını Validator ile denetler
            _validator.Validate(routine);

            // Aynı gün için birden fazla günlük rutin kaydı oluşturulmasını iş kuralı gereği engeller
            if (_repo.ExistsForDate(routine.UserId, routine.RoutineDate))
                throw new Exception("Bu tarih için zaten bir günlük rutin kaydı mevcut. Güncelleme yapabilirsiniz.");

            _repo.Add(routine);
        }

        /// <summary>
        /// Mevcut bir rutin kaydını doğrular, seçilen tarihte başka bir kayıtla çakışmadığından emin olur ve günceller.
        /// </summary>
        public void Update(DailyRoutine routine)
        {
            // Güncellenen verilerin kurallara uygunluğunu denetler
            _validator.Validate(routine);

            // Güncellenen kaydın kendi ID'si hariç, seçilen tarihte başka bir kayıt varsa çakışmayı önler
            if (_repo.ExistsForDate(routine.UserId, routine.RoutineDate, routine.Id))
                throw new Exception("Seçilen tarihte başka bir rutin kaydı zaten var.");

            _repo.Update(routine);
        }

        /// <summary>
        /// Verilen ID değerine sahip günlük rutin kaydını veritabanından siler.
        /// </summary>
        public void Delete(int id)
        {
            _repo.Delete(id);
        }

        /// <summary>
        /// Kullanıcının kayıtlı tüm günlerindeki ortalama uyku süresini hesaplar ve 1 ondalık basamağa yuvarlar.
        /// </summary>
        public decimal GetAverageSleepHours(int userId)
        {
            var list = _repo.GetAllByUserId(userId);

            // Henüz hiç kayıt yoksa sıfıra bölünme (DivideByZero) hatasını önlemek için 0 döndürür
            if (list.Count == 0) return 0;

            return Math.Round(list.Average(r => r.SleepHours), 1);
        }
    }
}