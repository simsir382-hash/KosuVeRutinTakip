namespace KosuVeRutinTakip.Models
{
    /// <summary>
    /// Sistemdeki kayıtlı kullanıcıların temel kimlik, iletişim ve giriş bilgilerini taşıyan model sınıfıdır.
    /// Veritabanındaki 'Users' tablosunun C# tarafındaki nesne karşılığıdır.
    /// </summary>
    public class User
    {
        // Veritabanındaki benzersiz birincil anahtar (Primary Key) numarası
        public int Id { get; set; }

        // Kullanıcının sisteme giriş yaparken kullandığı benzersiz kullanıcı adı
        public string Username { get; set; }

        // Kullanıcının giriş şifresini tutan alan
        public string PasswordHash { get; set; }

        // Kullanıcının uygulama içinde görünecek adı ve soyadı
        public string FullName { get; set; }

        // Kullanıcının iletişim ve giriş için kullanabileceği e-posta adresi
        public string Email { get; set; }

        // Kullanıcının iletişim ve giriş için kullanabileceği telefon numarası
        public string PhoneNumber { get; set; }
    }
}