using System;
using System.Collections.Generic;
using System.Linq;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Repositories;
using KosuVeRutinTakip.Validators;

namespace KosuVeRutinTakip.Services
{
    /// <summary>
    /// Antrenman kayıtlarıyla ilgili doğrulama, filtreleme, tempo/kalori analizi ve veri erişim süreçlerini yöneten servis sınıfıdır.
    /// </summary>
    public class WorkoutService
    {
        private readonly WorkoutRepository _repository = new WorkoutRepository();
        private readonly WorkoutValidator _validator = new WorkoutValidator();

        /// <summary>
        /// Belirtilen kullanıcıya ait tüm antrenman kayıtlarını getirir.
        /// </summary>
        public List<Workout> GetAllByUser(int userId)
        {
            return _repository.GetAllByUserId(userId);
        }

        /// <summary>
        /// Aktivite türü, tarih aralığı ve not içeriğine göre antrenman kayıtlarını LINQ ile filtreler.
        /// </summary>
        public List<Workout> FilterWorkouts(int userId, int? activityTypeId, DateTime? startDate, DateTime? endDate, string searchText)
        {
            IEnumerable<Workout> query = _repository.GetAllByUserId(userId);

            if (activityTypeId.HasValue && activityTypeId.Value > 0)
                query = query.Where(w => w.ActivityTypeId == activityTypeId.Value);

            if (startDate.HasValue)
                query = query.Where(w => w.WorkoutDate.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(w => w.WorkoutDate.Date <= endDate.Value.Date);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim().ToLower();
                query = query.Where(w =>
                    (!string.IsNullOrEmpty(w.Notes) && w.Notes.ToLower().Contains(term)) ||
                    (!string.IsNullOrEmpty(w.ActivityTypeName) && w.ActivityTypeName.ToLower().Contains(term)));
            }

            return query.ToList();
        }

        /// <summary>
        /// Yeni antrenman kaydını iş kurallarına göre doğrular ve veritabanına ekler.
        /// </summary>
        public void Add(Workout workout)
        {
            _validator.Validate(workout);
            _repository.Add(workout);
        }

        /// <summary>
        /// Mevcut antrenman kaydını iş kurallarına göre doğrular ve günceller.
        /// </summary>
        public void Update(Workout workout)
        {
            _validator.Validate(workout);
            _repository.Update(workout);
        }

        /// <summary>
        /// Belirtilen ID değerine sahip antrenman kaydını siler.
        /// </summary>
        public void Delete(int id)
        {
            _repository.Delete(id);
        }

        /// <summary>
        /// Kullanıcının tüm antrenmanlarındaki toplam mesafeyi (km) hesaplar.
        /// </summary>
        public decimal GetTotalDistanceKm(int userId)
        {
            return _repository.GetAllByUserId(userId).Sum(w => w.DistanceKm);
        }

        /// <summary>
        /// Kullanıcının tüm antrenmanlarındaki toplam süreyi (dakika) hesaplar.
        /// </summary>
        public int GetTotalDurationMinutes(int userId)
        {
            return _repository.GetAllByUserId(userId).Sum(w => w.DurationMinutes);
        }

        /// <summary>
        /// Kullanıcının tüm antrenmanlarında yaktığı toplam tahmini kaloriyi (kcal) hesaplar.
        /// </summary>
        public int GetTotalCalories(int userId)
        {
            return _repository.GetAllByUserId(userId).Sum(w => w.CalculateCalories());
        }
    }
}