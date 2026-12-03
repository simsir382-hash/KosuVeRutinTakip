using System;
using System.Windows.Forms;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Services;

namespace KosuVeRutinTakip.Forms
{
    /// <summary>
    /// Kullanıcının sisteme giriş yapmasını ve yeni hesap oluşturmasını sağlayan başlangıç arayüz (Form) sınıfıdır.
    /// Veritabanı veya SQL işlemleri barındırmaz; tüm işlemleri UserService katmanı üzerinden yürütür.
    /// </summary>
    public partial class LoginForm : Form
    {
        // Kullanıcı giriş ve kayıt iş mantığını yöneten servis katmanı nesnesi
        private readonly UserService _userService = new UserService();

        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 'Giriş Yap' butonuna tıklandığında kullanıcı bilgilerini doğrular ve oturum açar.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Form üzerindeki metin kutularından alınan bilgileri servis katmanına göndererek kullanıcıyı sorgular
                User user = _userService.Login(txtUsername.Text.Trim(), txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Giriş başarılıysa oturum açan kullanıcı bilgisini ana kontrol paneline (MainDashboardForm) aktarır
                MainDashboardForm dashboard = new MainDashboardForm(user);
                this.Hide();

                // Ana panel kapatıldığında arka planda gizlenen giriş formunun da bellekten tamamen kapanmasını sağlar
                dashboard.FormClosed += (s, args) => this.Close();
                dashboard.Show();
            }
            catch (Exception ex)
            {
                // Validator veya veritabanı bağlantısından fırlatılan hata mesajlarını kullanıcıya gösterir
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 'Yeni Kayıt Ol' butonuna tıklandığında girilen bilgilerle yeni bir kullanıcı hesabı oluşturur.
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Form kutularındaki verilerden yeni bir User model nesnesi oluşturur
                User newUser = new User
                {
                    FullName = txtFullName.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    PasswordHash = txtPassword.Text
                };

                // Doğrulama ve kayıt işlemi için nesneyi UserService katmanına iletir
                _userService.Register(newUser);
                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kayıt tamamlandıktan sonra Ad Soyad kutusunu temizler
                txtFullName.Clear();
            }
            catch (Exception ex)
            {
                // Eksik veya kural dışı veri girişlerinde kullanıcıyı uyarır
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}