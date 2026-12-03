using System;
using System.Collections.Generic;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Repositories;

namespace KosuVeRutinTakip.Services
{
    /// <summary>
    /// Egzersiz ve antrenman türlerinin listelenmesi ve yeni tür eklenmesi süreçlerini yöneten iş mantığı (Service) sınıfıdır.
    /// Arayüz (Form) ile veritabanı (ActivityTypeRepository) arasında köprü görevi görür.
    /// </summary>
    public class ActivityTypeService
    {
        // Veritabanı işlemlerini yürüten Repository nesnesi
        private readonly ActivityTypeRepository _repo = new ActivityTypeRepository();

        /// <summary>
        /// Sistemde kayıtlı tüm aktivite türlerini (Koşu, Yürüyüş vb.) veritabanından getirir.
        /// </summary>
        public List<ActivityType> GetAll()
        {
            return _repo.GetAll();
        }

        /// <summary>
        /// Yeni bir aktivite türü eklemeden önce ad ve birim alanlarının dolu olduğunu kontrol eder,
        /// kurallara uygunsa veritabanına kaydedilmek üzere Repository katmanına gönderir.
        /// </summary>
        public void Add(ActivityType type)
        {
            // Aktivite adının boş veya yalnızca boşluk karakterinden oluşmasını engeller
            if (string.IsNullOrWhiteSpace(type.TypeName))
                throw new Exception("Aktivite adı boş bırakılamaz.");

            // Ölçü biriminin (km veya dakika) belirtilmesini zorunlu kılar
            if (string.IsNullOrWhiteSpace(type.Unit))
                throw new Exception("Birim seçilmelidir (km veya dakika).");

            // Doğrulamadan geçen kaydı veritabanına ekler
            _repo.Add(type);
        }
    }
}