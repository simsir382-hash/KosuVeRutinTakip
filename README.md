# 🏃‍♂️ Koşu ve Günlük Rutin Takip Sistemi

Görsel Programlama II dersi kapsamında **C# Windows Forms** ve **MySQL** kullanılarak **Çok Katmanlı Mimari (N-Tier Architecture)** prensiplerine uygun olarak geliştirilmiş kişiselleştirilmiş spor antrenmanı, tempo/kalori analizi, uyku ve günlük alışkanlık takip masaüstü uygulamasıdır.

---

## ✨ Temel Özellikler

* **Çoklu Kimlik Doğrulama & Güvenli Oturum Yönetimi:**
  * Kullanıcı adı, e-posta veya telefon numarası ile giriş yapabilme.
  * Regex ve format doğrulamalı yeni üyelik kaydı.
  * Oturum kapatıldığında önceki kullanıcının giriş bilgilerini otomatik temizleyen güvenli çıkış akışı.
* **Antrenman Takibi & Fizyolojik Analiz:**
  * Başlangıç ve bitiş saatinden otomatik antrenman süresi (`dk`) hesaplama.
  * Aktivite türüne özel **MET (Metabolic Equivalent of Task)** katsayıları ile tahmini yakılan kalori (`kcal`) ve ortalama tempo (`dk/km`) hesaplama.
  * Aktivite türü, tarih aralığı ve not içeriğine göre **çok kriterli anlık LINQ filtreleme ve arama**.
* **Uyku ve Günlük Alışkanlık Takibi:**
  * Uyku başlangıç ve bitiş saatinden otomatik **dakika (`dk`)** bazlı uyku süresi hesaplama.
  * Soğuk duş, meditasyon ve kitap okuma alışkanlıklarının günlük kaydı ve takibi.
* **Dinamik İstatistik & GDI+ Grafikler:**
  * Harici kütüphane kullanmadan saf `System.Drawing` (GDI+) ile çizilen **Son 7 Gün (Haftalık)** ve **Son 30 Gün (Aylık)** performans grafikleri.
  * Seçilen aktivite türüne göre mesafe (`km`) veya süre (`dk`) bazlı otomatik eksen uyarlaması ve günlük uyku trendi çizgi grafiği.

---

## 🏗️ Mimari Yapı

Uygulama sorumlulukların ayrılması (*Separation of Concerns*) ilkesiyle 5 ana katmandan oluşur:

* **Forms (UI):** `LoginForm` ve `MainDashboardForm` kullanıcı arayüzleri, dinamik GDI+ grafik çizimleri ve duyarlı (responsive) ekran yerleşimi.
* **Validators:** Kullanıcı, antrenman ve günlük rutin verileri için iş kuralı ve alan doğrulamaları (`UserValidator`, `WorkoutValidator`, `DailyRoutineValidator`).
* **Services:** İş mantığı, LINQ filtreleme ve istatistik hesaplamaları (`UserService`, `ActivityTypeService`, `WorkoutService`, `DailyRoutineService`).
* **Repositories:** Parametreli SQL sorguları (`MySqlCommand` & `Parameters.AddWithValue`) ile SQL Injection korumalı veritabanı CRUD işlemleri ve `INNER JOIN` sorguları.
* **Models:** Veritabanı tablolarını temsil eden varlık sınıfları (`User`, `ActivityType`, `Workout`, `DailyRoutine`).

---

## 🗄️ Veritabanı Şeması (`kosuverutindb`)

* `Users`: Kullanıcı kimlik, iletişim ve oturum bilgileri
* `ActivityTypes`: Aktivite kategorileri ve ölçü birimleri
* `Workouts`: Kullanıcı ve aktivite türüyle ilişkili antrenman kayıtları (`Foreign Key`)
* `DailyRoutines`: Günlük uyku süresi ve alışkanlık (soğuk duş, meditasyon, kitap okuma) kayıtları (`Foreign Key`)

---

## 🛠️ Kullanılan Teknolojiler

* **Dil & Framework:** C# / .NET Framework (Windows Forms)
* **Veritabanı:** MySQL (`MySql.Data` Connector)
* **Veri Erişimi & Sorgulama:** ADO.NET (Parametreli Sorgular), LINQ
* **Görselleştirme:** GDI+ Custom Painting (`System.Drawing.Drawing2D`)

---

## 🚀 Kurulum ve Çalıştırma

1. Yerel sunucuda (**WampServer** / **XAMPP**) MySQL servisini başlatın ve `kosuverutindb` veritabanını oluşturun.
2. `Repositories/DbConnectionHelper.cs` içindeki bağlantı cümlesini kendi yerel ayarlarınıza göre kontrol edin.
3. Visual Studio üzerinden NuGet paketlerini (`MySql.Data`) geri yükleyip projeyi başlatın (`F5`).
4. Varsayılan test hesabı: **Kullanıcı Adı:** `metehan` | **Şifre:** `1234`