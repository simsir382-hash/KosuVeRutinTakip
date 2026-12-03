using System;
using KosuVeRutinTakip.Models;

namespace KosuVeRutinTakip.Validators
{
    /// <summary>
    /// Kullanıcı giriş ve yeni hesap oluşturma işlemlerinde formdan gelen verilerin kurallara uygunluğunu denetleyen doğrulama sınıfıdır.
    /// </summary>
    public class UserValidator
    {
        /// <summary>
        /// Giriş ekranında kullanıcı adı ve şifre alanlarının boş veya yalnızca boşluk karakterinden oluşmadığını kontrol eder.
        /// </summary>
        public void ValidateLogin(string username, string password)
        {
            // Kullanıcı adı boş girilmişse veritabanına sorgu atılmadan işlemi durdurur
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("Kullanıcı adı boş bırakılamaz.");

            // Şifre alanı boş girilmişse kullanıcıyı uyarır
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Şifre boş bırakılamaz.");
        }

        /// <summary>
        /// Yeni kullanıcı kaydı öncesinde ad soyad, kullanıcı adı ve şifre uzunluğu kurallarını denetler.
        /// </summary>
        public void ValidateRegister(User user)
        {
            // Ad Soyad alanının boş bırakılmasını engeller
            if (string.IsNullOrWhiteSpace(user.FullName))
                throw new Exception("Ad Soyad alanı boş bırakılamaz.");

            // Kullanıcı adı ve şifre boşluk kontrolleri için mevcut ValidateLogin metodunu tekrar kullanır (kod tekrarını önler)
            ValidateLogin(user.Username, user.PasswordHash);

            // Güvenlik gereği şifrenin en az 4 karakter uzunluğunda olmasını zorunlu kılar
            if (user.PasswordHash.Length < 4)
                throw new Exception("Şifre en az 4 karakter olmalıdır.");
        }
    }
}