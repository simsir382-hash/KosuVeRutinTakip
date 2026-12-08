using System;
using System.Linq;
using KosuVeRutinTakip.Models;

namespace KosuVeRutinTakip.Validators
{
    /// <summary>
    /// Kullanıcı giriş ve yeni hesap oluşturma işlemlerinde formdan gelen verilerin kurallara uygunluğunu denetleyen doğrulama sınıfıdır.
    /// </summary>
    public class UserValidator
    {
        /// <summary>
        /// Giriş ekranında kimlik bilgisinin (kullanıcı adı, e-posta veya telefon) ve şifre alanının boş olmadığını kontrol eder.
        /// </summary>
        public void ValidateLogin(string loginIdentifier, string password)
        {
            // Giriş bilgisi boş girilmişse veritabanına sorgu atılmadan işlemi durdurur
            if (string.IsNullOrWhiteSpace(loginIdentifier))
                throw new Exception("Kullanıcı adı, e-posta veya telefon numarası boş bırakılamaz.");

            // Şifre alanı boş girilmişse kullanıcıyı uyarır
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Şifre boş bırakılamaz.");
        }

        /// <summary>
        /// Yeni kullanıcı kaydı öncesinde ad soyad, kullanıcı adı, e-posta, telefon numarası ve şifre kurallarını denetler.
        /// </summary>
        public void ValidateRegister(User user)
        {
            // Ad Soyad alanının boş bırakılmasını engeller
            if (string.IsNullOrWhiteSpace(user.FullName))
                throw new Exception("Ad Soyad alanı boş bırakılamaz.");

            // Kullanıcı adı alanının boş bırakılmasını engeller
            if (string.IsNullOrWhiteSpace(user.Username))
                throw new Exception("Kullanıcı adı boş bırakılamaz.");

            // E-posta adresinin girildiğini ve temel '@' ile '.' formatını taşıdığını doğrular
            if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@") || !user.Email.Contains("."))
                throw new Exception("Geçerli bir e-posta adresi giriniz (örnek: ad@site.com).");

            // Telefon numarasının boş olmadığını ve yalnızca rakamlardan oluşup en az 10 haneli olduğunu kontrol eder
            if (string.IsNullOrWhiteSpace(user.PhoneNumber))
                throw new Exception("Telefon numarası boş bırakılamaz.");

            string cleanedPhone = user.PhoneNumber.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            if (cleanedPhone.Length < 10 || !cleanedPhone.All(char.IsDigit))
                throw new Exception("Geçerli bir telefon numarası giriniz (en az 10 haneli rakam).");

            // Şifrenin boş olmadığını ve en az 4 karakter uzunluğunda olduğunu kontrol eder
            if (string.IsNullOrWhiteSpace(user.PasswordHash) || user.PasswordHash.Length < 4)
                throw new Exception("Şifre en az 4 karakter olmalıdır.");
        }
    }
}