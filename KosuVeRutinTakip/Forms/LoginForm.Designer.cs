namespace KosuVeRutinTakip.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TabControl tabAuth;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.TabPage tabRegister;

        // Giriş Yap Sekmesi Kontrolleri
        private System.Windows.Forms.Label lblLoginIdentifier;
        private System.Windows.Forms.Label lblLoginPassword;
        private System.Windows.Forms.TextBox txtLoginIdentifier;
        private System.Windows.Forms.TextBox txtLoginPassword;
        private System.Windows.Forms.Button btnLogin;

        // Yeni Kayıt Ol Sekmesi Kontrolleri
        private System.Windows.Forms.Label lblRegFullName;
        private System.Windows.Forms.Label lblRegUsername;
        private System.Windows.Forms.Label lblRegEmail;
        private System.Windows.Forms.Label lblRegPhone;
        private System.Windows.Forms.Label lblRegPassword;
        private System.Windows.Forms.TextBox txtRegFullName;
        private System.Windows.Forms.TextBox txtRegUsername;
        private System.Windows.Forms.TextBox txtRegEmail;
        private System.Windows.Forms.TextBox txtRegPhone;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.tabAuth = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.tabRegister = new System.Windows.Forms.TabPage();

            this.lblLoginIdentifier = new System.Windows.Forms.Label();
            this.lblLoginPassword = new System.Windows.Forms.Label();
            this.txtLoginIdentifier = new System.Windows.Forms.TextBox();
            this.txtLoginPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();

            this.lblRegFullName = new System.Windows.Forms.Label();
            this.lblRegUsername = new System.Windows.Forms.Label();
            this.lblRegEmail = new System.Windows.Forms.Label();
            this.lblRegPhone = new System.Windows.Forms.Label();
            this.lblRegPassword = new System.Windows.Forms.Label();
            this.txtRegFullName = new System.Windows.Forms.TextBox();
            this.txtRegUsername = new System.Windows.Forms.TextBox();
            this.txtRegEmail = new System.Windows.Forms.TextBox();
            this.txtRegPhone = new System.Windows.Forms.TextBox();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();

            this.tabAuth.SuspendLayout();
            this.tabLogin.SuspendLayout();
            this.tabRegister.SuspendLayout();
            this.SuspendLayout();

            // Form Başlığı
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(95, 20);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Koşu ve Rutin Takip Sistemi";

            // Ana Sekme Kontrolü (Giriş / Kayıt Ayrımı)
            this.tabAuth.Location = new System.Drawing.Point(25, 60);
            this.tabAuth.Name = "tabAuth";
            this.tabAuth.SelectedIndex = 0;
            this.tabAuth.Size = new System.Drawing.Size(390, 290);
            this.tabAuth.Controls.Add(this.tabLogin);
            this.tabAuth.Controls.Add(this.tabRegister);

            // --- 1. SEKME: GİRİŞ YAP ---
            this.tabLogin.Name = "tabLogin";
            this.tabLogin.Padding = new System.Windows.Forms.Padding(3);
            this.tabLogin.Size = new System.Drawing.Size(382, 264);
            this.tabLogin.Text = "Giriş Yap";
            this.tabLogin.UseVisualStyleBackColor = true;

            this.lblLoginIdentifier.AutoSize = true;
            this.lblLoginIdentifier.Location = new System.Drawing.Point(25, 45);
            this.lblLoginIdentifier.Text = "Kullanıcı Adı / E-posta / Tel:";

            this.txtLoginIdentifier.Location = new System.Drawing.Point(185, 42);
            this.txtLoginIdentifier.Name = "txtLoginIdentifier";
            this.txtLoginIdentifier.Size = new System.Drawing.Size(170, 23);

            this.lblLoginPassword.AutoSize = true;
            this.lblLoginPassword.Location = new System.Drawing.Point(25, 88);
            this.lblLoginPassword.Text = "Şifre:";

            this.txtLoginPassword.Location = new System.Drawing.Point(185, 85);
            this.txtLoginPassword.Name = "txtLoginPassword";
            this.txtLoginPassword.Size = new System.Drawing.Size(170, 23);
            this.txtLoginPassword.UseSystemPasswordChar = true;

            this.btnLogin.Location = new System.Drawing.Point(185, 130);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(170, 35);
            this.btnLogin.Text = "Giriş Yap";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.tabLogin.Controls.Add(this.lblLoginIdentifier);
            this.tabLogin.Controls.Add(this.txtLoginIdentifier);
            this.tabLogin.Controls.Add(this.lblLoginPassword);
            this.tabLogin.Controls.Add(this.txtLoginPassword);
            this.tabLogin.Controls.Add(this.btnLogin);

            // --- 2. SEKME: YENİ KAYIT OL ---
            this.tabRegister.Name = "tabRegister";
            this.tabRegister.Padding = new System.Windows.Forms.Padding(3);
            this.tabRegister.Size = new System.Drawing.Size(382, 264);
            this.tabRegister.Text = "Yeni Kayıt Ol";
            this.tabRegister.UseVisualStyleBackColor = true;

            this.lblRegFullName.AutoSize = true;
            this.lblRegFullName.Location = new System.Drawing.Point(35, 25);
            this.lblRegFullName.Text = "Ad Soyad:";

            this.txtRegFullName.Location = new System.Drawing.Point(155, 22);
            this.txtRegFullName.Name = "txtRegFullName";
            this.txtRegFullName.Size = new System.Drawing.Size(190, 23);

            this.lblRegUsername.AutoSize = true;
            this.lblRegUsername.Location = new System.Drawing.Point(35, 60);
            this.lblRegUsername.Text = "Kullanıcı Adı:";

            this.txtRegUsername.Location = new System.Drawing.Point(155, 57);
            this.txtRegUsername.Name = "txtRegUsername";
            this.txtRegUsername.Size = new System.Drawing.Size(190, 23);

            this.lblRegEmail.AutoSize = true;
            this.lblRegEmail.Location = new System.Drawing.Point(35, 95);
            this.lblRegEmail.Text = "E-posta Adresi:";

            this.txtRegEmail.Location = new System.Drawing.Point(155, 92);
            this.txtRegEmail.Name = "txtRegEmail";
            this.txtRegEmail.Size = new System.Drawing.Size(190, 23);

            this.lblRegPhone.AutoSize = true;
            this.lblRegPhone.Location = new System.Drawing.Point(35, 130);
            this.lblRegPhone.Text = "Telefon Numarası:";

            this.txtRegPhone.Location = new System.Drawing.Point(155, 127);
            this.txtRegPhone.Name = "txtRegPhone";
            this.txtRegPhone.Size = new System.Drawing.Size(190, 23);

            this.lblRegPassword.AutoSize = true;
            this.lblRegPassword.Location = new System.Drawing.Point(35, 165);
            this.lblRegPassword.Text = "Şifre:";

            this.txtRegPassword.Location = new System.Drawing.Point(155, 162);
            this.txtRegPassword.Name = "txtRegPassword";
            this.txtRegPassword.Size = new System.Drawing.Size(190, 23);
            this.txtRegPassword.UseSystemPasswordChar = true;

            this.btnRegister.Location = new System.Drawing.Point(155, 202);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(190, 35);
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.tabRegister.Controls.Add(this.lblRegFullName);
            this.tabRegister.Controls.Add(this.txtRegFullName);
            this.tabRegister.Controls.Add(this.lblRegUsername);
            this.tabRegister.Controls.Add(this.txtRegUsername);
            this.tabRegister.Controls.Add(this.lblRegEmail);
            this.tabRegister.Controls.Add(this.txtRegEmail);
            this.tabRegister.Controls.Add(this.lblRegPhone);
            this.tabRegister.Controls.Add(this.txtRegPhone);
            this.tabRegister.Controls.Add(this.lblRegPassword);
            this.tabRegister.Controls.Add(this.txtRegPassword);
            this.tabRegister.Controls.Add(this.btnRegister);

            // Form Ayarları
            this.ClientSize = new System.Drawing.Size(440, 375);
            this.Controls.Add(this.tabAuth);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kullanıcı Girişi ve Kayıt";

            this.tabAuth.ResumeLayout(false);
            this.tabLogin.ResumeLayout(false);
            this.tabLogin.PerformLayout();
            this.tabRegister.ResumeLayout(false);
            this.tabRegister.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}