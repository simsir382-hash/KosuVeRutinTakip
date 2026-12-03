using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Repositories;
using KosuVeRutinTakip.Validators;

namespace KosuVeRutinTakip.Services
{
    /// <summary>
    /// Kullanıcı giriş (Login) ve yeni hesap oluşturma (Register) süreçlerinin iş mantığını yöneten servis sınıfıdır.
    /// Form katmanından gelen istekleri önce Validator ile doğrular, ardından Repository katmanına iletir.
    /// </summary>
    public class UserService
    {
        // Veritabanı işlemlerini gerçekleştiren Repository ve giriş/kayıt kurallarını denetleyen Validator nesneleri
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly UserValidator _validator = new UserValidator();

        /// <summary>
        /// Kullanıcı adı ve şifre bilgilerini doğrular ve veritabanında eşleşen kullanıcıyı döndürür.
        /// </summary>
        public User Login(string username, string password)
        {
            // Alanların boş bırakılmadığını Validator katmanı üzerinden denetler
            _validator.ValidateLogin(username, password);

            // Doğrulama geçerse veritabanından kullanıcı bilgilerini sorgular
            return _userRepo.Login(username, password);
        }

        /// <summary>
        /// Yeni kullanıcı bilgilerinin kurallara uygunluğunu denetler ve kaydı veritabanına ekler.
        /// </summary>
        public void Register(User user)
        {
            // Ad soyad, kullanıcı adı ve şifre uzunluğu kurallarını Validator ile kontrol eder
            _validator.ValidateRegister(user);

            // Kurallardan geçen yeni kullanıcıyı veritabanına kaydeder
            _userRepo.Add(user);
        }
    }
}