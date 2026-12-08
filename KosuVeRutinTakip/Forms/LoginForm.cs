using System;
using System.Windows.Forms;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Services;

namespace KosuVeRutinTakip.Forms
{
    /// <summary>
    /// Kullanıcının 'Giriş Yap' sekmesinden (kullanıcı adı, e-posta veya telefon ile) oturum açmasını 
    /// ve 'Yeni Kayıt Ol' sekmesinden iletişim bilgileriyle yeni hesap oluşturmasını sağlayan form sınıfıdır.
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
        /// 'Giriş Yap' sekmesindeki butona tıklandığında kimlik bilgisini (kullanıcı adı, e-posta veya telefon) 
        /// ve şifreyi doğrular; başarılıysa ana kontrol panelini açar.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Giriş sekmesindeki kutulardan alınan bilgileri UserService katmanına gönderir
                User user = _userService.Login(txtLoginIdentifier.Text.Trim(), txtLoginPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Giriş bilgileri veya şifre hatalı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Giriş başarılıysa oturum açan kullanıcı nesnesini ana kontrol paneline aktarır
                MainDashboardForm dashboard = new MainDashboardForm(user);
                this.Hide();

                // Ana panel kapatıldığında arka planda gizlenen giriş formunun da bellekten kapanmasını sağlar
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
        /// 'Yeni Kayıt Ol' sekmesindeki butona tıklandığında iletişim bilgileriyle birlikte yeni kullanıcı hesabı oluşturur.
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Kayıt sekmesindeki metin kutularından yeni bir User model nesnesi oluşturur
                User newUser = new User
                {
                    FullName = txtRegFullName.Text.Trim(),
                    Username = txtRegUsername.Text.Trim(),
                    Email = txtRegEmail.Text.Trim(),
                    PhoneNumber = txtRegPhone.Text.Trim(),
                    PasswordHash = txtRegPassword.Text
                };

                // Doğrulama ve veritabanı kayıt işlemi için nesneyi UserService katmanına iletir
                _userService.Register(newUser);
                MessageBox.Show("Kayıt başarıyla tamamlandı! Şimdi giriş yapabilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kayıt kutularını temizler ve kullanıcıyı otomatik olarak 'Giriş Yap' sekmesine yönlendirir
                txtRegFullName.Clear();
                txtRegUsername.Clear();
                txtRegEmail.Clear();
                txtRegPhone.Clear();
                txtRegPassword.Clear();
                tabAuth.SelectedTab = tabLogin;
            }
            catch (Exception ex)
            {
                // Eksik veya format dışı veri girişlerinde (hatalı e-posta/telefon vb.) kullanıcıyı uyarır
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}