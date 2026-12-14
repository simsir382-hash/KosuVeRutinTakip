using System;
using System.Windows.Forms;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Services;

namespace KosuVeRutinTakip.Forms
{
    /// <summary>
    /// Oturum açan kullanıcının antrenman ve günlük rutin kayıtlarını yönettiği ana kontrol paneli (Form) sınıfıdır.
    /// Arayüz olaylarını yönetir; iş mantığı ve veritabanı işlemleri için yalnızca Service katmanını kullanır.
    /// </summary>
    public partial class MainDashboardForm : Form
    {
        // Oturum açan aktif kullanıcı bilgisi ve katmanlı mimari servis nesneleri
        private readonly User _currentUser;
        private readonly WorkoutService _workoutService = new WorkoutService();
        private readonly DailyRoutineService _routineService = new DailyRoutineService();
        private readonly ActivityTypeService _activityService = new ActivityTypeService();

        // Tablolardan (DataGridView) seçilen kayıtların güncelleme ve silme işlemleri için tutulan ID değerleri
        private int _selectedWorkoutId = 0;
        private int _selectedRoutineId = 0;

        /// <summary>
        /// Kullanıcının formu 'Oturumu Kapat' butonuyla mı yoksa pencere çarpısı (X) ile mi kapattığını belirtir.
        /// </summary>
        public bool IsLogout { get; private set; } = false;

        /// <summary>
        /// Giriş ekranından (LoginForm) aktarılan kullanıcı nesnesi ile ana formu başlatır.
        /// </summary>
        public MainDashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        /// <summary>
        /// Form ilk yüklendiğinde karşılama mesajını yazar, varsayılan başlangıç/bitiş saatlerini ayarlar ve tabloları doldurur.
        /// </summary>
        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Hoş geldin, {_currentUser.FullName}";

            // Antrenman için varsayılan başlangıç ve bitiş saatleri (30 dakikalık aralık)
            dtpStartTime.Value = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);
            dtpEndTime.Value = dtpStartTime.Value.AddMinutes(30);

            // Uyku için varsayılan başlangıç (23:30) ve bitiş (07:00) saatleri
            dtpSleepStart.Value = DateTime.Today.AddHours(23).AddMinutes(30);
            dtpSleepEnd.Value = DateTime.Today.AddHours(7);

            LoadActivityTypes();
            RefreshAllData();
        }

        /// <summary>
        /// 'Oturumu Kapat' butonuna tıklandığında uygulamayı sonlandırmadan giriş ekranına geri döner.
        /// </summary>
        private void btnLogout_Click(object sender, EventArgs e)
        {
            IsLogout = true;
            this.Close();
        }

        /// <summary>
        /// Antrenman başlangıç veya bitiş saati değiştirildiğinde aradaki dakika farkını hesaplayıp 'Süre (dk)' kutusuna yazar.
        /// </summary>
        private void WorkoutTime_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan start = dtpStartTime.Value.TimeOfDay;
            TimeSpan end = dtpEndTime.Value.TimeOfDay;

            // Bitiş saati başlangıçtan küçükse (gece yarısını geçen antrenmanlar için) 1 gün ekler
            if (end < start)
            {
                end = end.Add(TimeSpan.FromDays(1));
            }

            int totalMinutes = (int)Math.Round((end - start).TotalMinutes);
            txtDuration.Text = totalMinutes.ToString();
        }

        /// <summary>
        /// Uyku başlangıç veya bitiş saati değiştirildiğinde aradaki farkı ondalıklı saat cinsinden hesaplayıp 'Uyku (saat)' kutusuna yazar.
        /// </summary>
        private void SleepTime_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan start = dtpSleepStart.Value.TimeOfDay;
            TimeSpan end = dtpSleepEnd.Value.TimeOfDay;

            // Gece uyuyup sabah uyanıldığında (bitiş saati başlangıçtan küçükse) 1 gün ekler
            if (end <= start)
            {
                end = end.Add(TimeSpan.FromDays(1));
            }

            double totalHours = Math.Round((end - start).TotalHours, 1);
            txtSleepHours.Text = totalHours.ToString("0.#");
        }

        /// <summary>
        /// Aktivite türlerini veritabanından çekerek açılır listeye (ComboBox) bağlar.
        /// </summary>
        private void LoadActivityTypes()
        {
            cmbActivityType.DataSource = _activityService.GetAll();
            cmbActivityType.DisplayMember = "TypeName";
            cmbActivityType.ValueMember = "Id";
        }

        /// <summary>
        /// Antrenman ve rutin tablolarını (DataGridView) yeniler ve üstteki özet istatistik çubuğunu günceller.
        /// </summary>
        private void RefreshAllData()
        {
            // Antrenman listesini kullanıcıya göre yeniler ve teknik ID sütunlarını gizler
            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = _workoutService.GetAllByUser(_currentUser.Id);
            if (dgvWorkouts.Columns["UserId"] != null) dgvWorkouts.Columns["UserId"].Visible = false;
            if (dgvWorkouts.Columns["ActivityTypeId"] != null) dgvWorkouts.Columns["ActivityTypeId"].Visible = false;

            // Günlük rutin listesini kullanıcıya göre yeniler ve UserId sütununu gizler
            dgvRoutines.DataSource = null;
            dgvRoutines.DataSource = _routineService.GetAllByUser(_currentUser.Id);
            if (dgvRoutines.Columns["UserId"] != null) dgvRoutines.Columns["UserId"].Visible = false;

            // İstatistik özetini Service katmanındaki iş mantığı metotlarıyla hesaplar
            decimal totalKm = _workoutService.GetTotalDistanceKm(_currentUser.Id);
            int totalMin = _workoutService.GetTotalDurationMinutes(_currentUser.Id);
            decimal avgSleep = _routineService.GetAverageSleepHours(_currentUser.Id);

            lblStats.Text = $"Toplam Mesafe: {totalKm} km  |  Toplam Süre: {totalMin} dk  |  Ortalama Uyku: {avgSleep} saat";
        }

        // --- ANTRENMAN CRUD (EKLEME, GÜNCELLEME, SİLME, SEÇME) İŞLEMLERİ ---

        /// <summary>
        /// Form alanlarındaki bilgilerle yeni bir antrenman kaydı oluşturur ve servis katmanına gönderir.
        /// </summary>
        private void btnAddWorkout_Click(object sender, EventArgs e)
        {
            try
            {
                var workout = new Workout
                {
                    UserId = _currentUser.Id,
                    ActivityTypeId = Convert.ToInt32(cmbActivityType.SelectedValue),
                    WorkoutDate = dtpWorkoutDate.Value,
                    DistanceKm = decimal.TryParse(txtDistance.Text, out decimal km) ? km : 0,
                    DurationMinutes = int.TryParse(txtDuration.Text, out int dk) ? dk : 0,
                    Notes = txtNotes.Text.Trim()
                };

                _workoutService.Add(workout);
                MessageBox.Show("Antrenman kaydedildi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Tablodan seçilmiş olan antrenman kaydını yeni girilen bilgilerle günceller.
        /// </summary>
        private void btnUpdateWorkout_Click(object sender, EventArgs e)
        {
            if (_selectedWorkoutId == 0) { MessageBox.Show("Listeden güncellenecek satırı seçin."); return; }
            try
            {
                var workout = new Workout
                {
                    Id = _selectedWorkoutId,
                    UserId = _currentUser.Id,
                    ActivityTypeId = Convert.ToInt32(cmbActivityType.SelectedValue),
                    WorkoutDate = dtpWorkoutDate.Value,
                    DistanceKm = decimal.TryParse(txtDistance.Text, out decimal km) ? km : 0,
                    DurationMinutes = int.TryParse(txtDuration.Text, out int dk) ? dk : 0,
                    Notes = txtNotes.Text.Trim()
                };

                _workoutService.Update(workout);
                MessageBox.Show("Antrenman güncellendi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Tablodan seçilmiş olan antrenman kaydını siler ve seçili ID değerini sıfırlar.
        /// </summary>
        private void btnDeleteWorkout_Click(object sender, EventArgs e)
        {
            if (_selectedWorkoutId == 0) { MessageBox.Show("Listeden silinecek satırı seçin."); return; }
            _workoutService.Delete(_selectedWorkoutId);
            _selectedWorkoutId = 0;
            MessageBox.Show("Antrenman silindi.");
            RefreshAllData();
        }

        /// <summary>
        /// Antrenman tablosunda bir satıra tıklandığında o satırın bilgilerini düzenleme kutularına aktarır.
        /// </summary>
        private void dgvWorkouts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvWorkouts.Rows[e.RowIndex];
            _selectedWorkoutId = Convert.ToInt32(row.Cells["Id"].Value);
            cmbActivityType.SelectedValue = Convert.ToInt32(row.Cells["ActivityTypeId"].Value);
            dtpWorkoutDate.Value = Convert.ToDateTime(row.Cells["WorkoutDate"].Value);
            txtDistance.Text = row.Cells["DistanceKm"].Value.ToString();
            txtDuration.Text = row.Cells["DurationMinutes"].Value.ToString();
            txtNotes.Text = row.Cells["Notes"].Value?.ToString();
        }

        // --- GÜNLÜK RUTİN CRUD (EKLEME, GÜNCELLEME, SİLME, SEÇME) İŞLEMLERİ ---

        /// <summary>
        /// Uyku süresi ve işaretlenen alışkanlık kutucuklarıyla yeni günlük rutin kaydı ekler.
        /// </summary>
        private void btnAddRoutine_Click(object sender, EventArgs e)
        {
            try
            {
                var routine = new DailyRoutine
                {
                    UserId = _currentUser.Id,
                    RoutineDate = dtpRoutineDate.Value,
                    SleepHours = decimal.TryParse(txtSleepHours.Text, out decimal sh) ? sh : 0,
                    ColdShowerDone = chkColdShower.Checked,
                    MeditationDone = chkMeditation.Checked,
                    ReadingDone = chkReading.Checked
                };

                _routineService.Add(routine);
                MessageBox.Show("Günlük rutin kaydedildi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Tablodan seçilmiş olan günlük rutin kaydını günceller.
        /// </summary>
        private void btnUpdateRoutine_Click(object sender, EventArgs e)
        {
            if (_selectedRoutineId == 0) { MessageBox.Show("Listeden güncellenecek satırı seçin."); return; }
            try
            {
                var routine = new DailyRoutine
                {
                    Id = _selectedRoutineId,
                    UserId = _currentUser.Id,
                    RoutineDate = dtpRoutineDate.Value,
                    SleepHours = decimal.TryParse(txtSleepHours.Text, out decimal sh) ? sh : 0,
                    ColdShowerDone = chkColdShower.Checked,
                    MeditationDone = chkMeditation.Checked,
                    ReadingDone = chkReading.Checked
                };

                _routineService.Update(routine);
                MessageBox.Show("Günlük rutin güncellendi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Tablodan seçilmiş olan günlük rutin kaydını siler ve seçili ID değerini sıfırlar.
        /// </summary>
        private void btnDeleteRoutine_Click(object sender, EventArgs e)
        {
            if (_selectedRoutineId == 0) { MessageBox.Show("Listeden silinecek satırı seçin."); return; }
            _routineService.Delete(_selectedRoutineId);
            _selectedRoutineId = 0;
            MessageBox.Show("Günlük rutin silindi.");
            RefreshAllData();
        }

        /// <summary>
        /// Günlük rutin tablosunda bir satıra tıklandığında ilgili verileri yukarıdaki kutulara ve onay kutularına doldurur.
        /// </summary>
        private void dgvRoutines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRoutines.Rows[e.RowIndex];
            _selectedRoutineId = Convert.ToInt32(row.Cells["Id"].Value);
            dtpRoutineDate.Value = Convert.ToDateTime(row.Cells["RoutineDate"].Value);
            txtSleepHours.Text = row.Cells["SleepHours"].Value.ToString();
            chkColdShower.Checked = Convert.ToBoolean(row.Cells["ColdShowerDone"].Value);
            chkMeditation.Checked = Convert.ToBoolean(row.Cells["MeditationDone"].Value);
            chkReading.Checked = Convert.ToBoolean(row.Cells["ReadingDone"].Value);
        }
    }
}