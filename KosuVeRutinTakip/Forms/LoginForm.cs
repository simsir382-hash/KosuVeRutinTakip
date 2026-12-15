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

            // Form açıldığında Enter tuşunun varsayılan olarak 'Giriş Yap' butonunu tetiklemesini sağlar
            this.AcceptButton = btnLogin;

            // Sekme (Giriş / Kayıt) değiştirildiğinde Enter tuşunun aktif sekmedeki butona bağlanmasını sağlar
            tabAuth.SelectedIndexChanged += (s, e) =>
            {
                this.AcceptButton = (tabAuth.SelectedTab == tabLogin) ? btnLogin : btnRegister;
            };
        }

        /// <summary>
        /// 'Giriş Yap' sekmesindeki butona tıklandığında veya Enter tuşuna basıldığında kimlik bilgisini doğrular.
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

                // Ana panel 'Oturumu Kapat' ile kapanırsa giriş ekranını temizleyerek tekrar gösterir; çarpı (X) ile kapanırsa uygulamayı sonlandırır
                dashboard.FormClosed += (s, args) =>
                {
                    if (dashboard.IsLogout)
                    {
                        txtLoginIdentifier.Clear();
                        txtLoginPassword.Clear();
                        this.Show();
                        txtLoginIdentifier.Focus();
                    }
                    else
                    {
                        this.Close();
                    }
                };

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