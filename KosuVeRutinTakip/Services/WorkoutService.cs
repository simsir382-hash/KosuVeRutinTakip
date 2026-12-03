using System.Collections.Generic;
using System.Linq;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Repositories;
using KosuVeRutinTakip.Validators;

namespace KosuVeRutinTakip.Services
{
    /// <summary>
    /// Antrenman kayıtlarının ekleme, listeleme, güncelleme, silme (CRUD) süreçlerini ve 
    /// toplam mesafe/süre istatistiklerini yöneten iş mantığı (Service) sınıfıdır.
    /// </summary>
    public class WorkoutService
    {
        // Veritabanı işlemlerini yürüten Repository ve iş kurallarını denetleyen Validator nesneleri
        private readonly WorkoutRepository _repo = new WorkoutRepository();
        private readonly WorkoutValidator _validator = new WorkoutValidator();

        /// <summary>
        /// Oturum açmış kullanıcıya ait tüm antrenman kayıtlarını listeler.
        /// </summary>
        public List<Workout> GetAllByUser(int userId)
        {
            return _repo.GetAllByUserId(userId);
        }

        /// <summary>
        /// Yeni antrenman kaydını kurallara göre doğrular ve veritabanına ekler.
        /// </summary>
        public void Add(Workout workout)
        {
            // Aktivite türü, tarih, süre ve mesafe sınırlarını Validator katmanı ile denetler
            _validator.Validate(workout);

            // Doğrulamadan geçen kaydı veritabanına kaydedilmek üzere Repository katmanına iletir
            _repo.Add(workout);
        }

        /// <summary>
        /// Seçili antrenman kaydını doğrular ve veritabanında günceller.
        /// </summary>
        public void Update(Workout workout)
        {
            // Güncellenen antrenman bilgilerinin kurallara uygunluğunu denetler
            _validator.Validate(workout);

            _repo.Update(workout);
        }

        /// <summary>
        /// Verilen ID değerine sahip antrenman kaydını veritabanından siler.
        /// </summary>
        public void Delete(int id)
        {
            _repo.Delete(id);
        }

        /// <summary>
        /// Kullanıcının tüm antrenmanlarındaki toplam koşu/yürüyüş mesafesini (km) hesaplar.
        /// </summary>
        public decimal GetTotalDistanceKm(int userId)
        {
            var list = _repo.GetAllByUserId(userId);
            return list.Sum(w => w.DistanceKm);
        }

        /// <summary>
        /// Kullanıcının tüm antrenmanlarındaki toplam aktif süreyi (dakika) hesaplar.
        /// </summary>
        public int GetTotalDurationMinutes(int userId)
        {
            var list = _repo.GetAllByUserId(userId);
            return list.Sum(w => w.DurationMinutes);
        }
    }
}