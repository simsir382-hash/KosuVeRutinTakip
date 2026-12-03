namespace KosuVeRutinTakip.Models
{
    /// <summary>
    /// Sistemde tanımlı egzersiz ve antrenman türlerini (Koşu, Yürüyüş, Kuvvet vb.) temsil eden model sınıfıdır.
    /// Veritabanındaki 'ActivityTypes' tablosuna karşılık gelir.
    /// </summary>
    public class ActivityType
    {
        // Aktivite türünün veritabanındaki benzersiz birincil anahtar (Primary Key) numarası
        public int Id { get; set; }

        // Egzersiz türünün ekranda görünecek adı (Örn: Açık Hava Koşusu, Tempolu Yürüyüş)
        public string TypeName { get; set; }

        // İlgili egzersiz türünün ölçü birimi (Örn: km, dk)
        public string Unit { get; set; }
    }
}